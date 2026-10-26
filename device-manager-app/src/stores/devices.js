import { defineStore } from 'pinia'
import { ref } from 'vue'
import { deviceApi } from '@/api/devices'
import { notify } from '@/composables/useNotify'
import { statusLabel } from '@/constants/deviceStatus'

/**
 * Device store — håndterer enhedsdata og søgning.
 */
export const useDeviceStore = defineStore('devices', () => {
  const devices = ref([])
  const currentDevice = ref(null)
  const loading = ref(false)
  const error = ref(null)
  const searchQuery = ref('')
  const page = ref(1)
  const pageSize = ref(25)
  const totalCount = ref(0)

  async function search(query) {
    loading.value = true
    error.value = null
    searchQuery.value = query
    try {
      const result = await deviceApi.search(query, page.value, pageSize.value)
      devices.value = result
      notify.success(`Fandt ${result.length} enheder`)
    } catch (err) {
      error.value = err.response?.data?.error || 'Kunne ikke søge i enheder'
      notify.error(error.value)
    } finally {
      loading.value = false
    }
  }

  async function fetchBySerial(serialNumber) {
    loading.value = true
    error.value = null
    try {
      currentDevice.value = await deviceApi.getBySerial(serialNumber)
      notify.success('Enhed fundet')
    } catch (err) {
      error.value = err.response?.data?.error || 'Kunne ikke hente enhed'
      notify.error(error.value)
    } finally {
      loading.value = false
    }
  }

  async function fetchById(id) {
    loading.value = true
    error.value = null
    try {
      currentDevice.value = await deviceApi.getById(id)
    } catch (err) {
      error.value = err.response?.data?.error || 'Kunne ikke hente enhed'
      notify.error(error.value)
    } finally {
      loading.value = false
    }
  }

  async function updateStatus(id, status) {
    try {
      await deviceApi.updateStatus(id, status)
      // Status ligger i statusloggen — hent enheden igen så den nye post kommer med
      if (currentDevice.value?.id === id) {
        currentDevice.value = await deviceApi.getById(id)
      }
      notify.success(`Status opdateret til "${statusLabel(status)}"`)
    } catch (err) {
      notify.error(err.response?.data?.error || 'Kunne ikke opdatere status')
    }
  }

  function clearCurrent() {
    currentDevice.value = null
  }

  return {
    devices,
    currentDevice,
    loading,
    error,
    searchQuery,
    page,
    pageSize,
    totalCount,
    search,
    fetchBySerial,
    fetchById,
    updateStatus,
    clearCurrent
  }
})