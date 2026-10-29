import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { deviceApi } from '@/api/devices'
import { lookupApi } from '@/api/lookups'
import { notify } from '@/composables/useNotify'
import { statusLabel } from '@/constants/deviceStatus'

/**
 * Device store — håndterer enhedsdata og søgning.
 */
export const useDeviceStore = defineStore('devices', () => {
  const devices = ref([])
  const itDepartments = ref([])
  const departments = ref([])
  const categories = ref([])
  const operatingSystems = ref([])
  const currentDevice = ref(null)
  // Egen tilstand til detaljesiden, så lookups (fx fetchDepartments) ikke slukker spinneren
  const detailLoading = ref(false)
  const detailError = ref(null)
  const detailNotFound = ref(false)
  const loading = ref(false)
  const error = ref(null)
  const searchQuery = ref('')
  const page = ref(1)
  const pageSize = ref(25)
  const totalCount = ref(0)

  // Fuld side betyder, at der muligvis er flere — API'en giver ikke et samlet antal
  const hasNextPage = computed(() => devices.value.length === pageSize.value)

  async function load(query, targetPage) {
    loading.value = true
    error.value = null
    try {
      const result = await deviceApi.search(query, targetPage, pageSize.value)
      devices.value = result
      searchQuery.value = query
      page.value = targetPage
      notify.success(`Fandt ${result.length} enheder`)
    } catch (err) {
      error.value = err.response?.data?.error || 'Kunne ikke søge i enheder'
      notify.error(error.value)
    } finally {
      loading.value = false
    }
  }

  function search(query) {
    return load(query, 1)
  }

  function goToPage(targetPage) {
    return load(searchQuery.value, targetPage)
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
    detailLoading.value = true
    detailError.value = null
    detailNotFound.value = false
    currentDevice.value = null
    try {
      currentDevice.value = await deviceApi.getById(id)
    } catch (err) {
      // Backend svarer 404 uden body, når id'et ikke findes
      if (err.response?.status === 404) {
        detailNotFound.value = true
      } else {
        detailError.value = err.response?.data?.error || 'Kunne ikke hente enhed'
        notify.error(detailError.value)
      }
    } finally {
      detailLoading.value = false
    }
  }

  async function fetchItDepartments() {
    loading.value = true
    error.value = null
    try {
      itDepartments.value = await lookupApi.getItDepartments()
    } 
    catch (err) {
      error.value = err.response?.data?.error || 'Kunne ikke hente afdelinger'
    } finally {
      loading.value = false
    }
  }

  async function fetchDepartments() {
    loading.value = true
    error.value = null
    try {
      departments.value = await lookupApi.getDepartments()
    } 
    catch (err) {
      error.value = err.response?.data?.error || 'Kunne ikke hente afdelinger'
    } finally {
      loading.value = false
    }
  }

  async function fetchCategories() {
    loading.value = true
    error.value = null
    try {
      categories.value = await lookupApi.getCategories()
    } 
    catch (err) {
      error.value = err.response?.data?.error || 'Kunne ikke hente kategorier'
    } finally {
      loading.value = false
    }
  }

  async function fetchOperatingSystems() {
    loading.value = true
    error.value = null
    try {
      operatingSystems.value = await lookupApi.getOperatingSystems()
    } 
    catch (err) {
      error.value = err.response?.data?.error || 'Kunne ikke hente operativsystemer'
    } finally {
      loading.value = false
    }
  }

  async function createDevice(payload) {
  try {
    const created = await deviceApi.create(payload)
    notify.success('Enhed oprettet')
    return created
  } catch (err) {
    const message = err.response?.data?.error || 'Kunne ikke oprette enhed'
    notify.error(message)
    return null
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
    itDepartments,
    departments,
    categories,
    operatingSystems,
    currentDevice,
    detailLoading,
    detailError,
    detailNotFound,
    loading,
    error,
    searchQuery,
    page,
    pageSize,
    totalCount,
    hasNextPage,
    search,
    goToPage,
    fetchBySerial,
    fetchById,
    updateStatus,
    clearCurrent,
    fetchItDepartments,
    fetchDepartments,
    fetchCategories,
    fetchOperatingSystems,
    createDevice
  }
})