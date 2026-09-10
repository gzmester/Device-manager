import { defineStore } from 'pinia'
import { ref } from 'vue'
import { deviceApi } from '@/api/devices'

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
      // TODO: Opdater totalCount når API returnerer PagedResult
    } catch (err) {
      error.value = err.response?.data?.error || 'Kunne ikke søge i enheder'
    } finally {
      loading.value = false
    }
  }

  async function fetchBySerial(serialNumber) {
    loading.value = true
    error.value = null
    try {
      currentDevice.value = await deviceApi.getBySerial(serialNumber)
    } catch (err) {
      error.value = err.response?.data?.error || 'Kunne ikke hente enhed'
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
    } finally {
      loading.value = false
    }
  }

  async function updateStatus(id, status) {
    try {
      await deviceApi.updateStatus(id, status)
      if (currentDevice.value?.id === id) {
        currentDevice.value.status = status
      }
    } catch (err) {
      error.value = err.response?.data?.error || 'Kunne ikke opdatere status'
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