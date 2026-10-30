import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { deviceApi } from '@/api/devices'
import { lookupApi } from '@/api/lookups'
import { notify } from '@/composables/useNotify'
import { statusLabel } from '@/constants/deviceStatus'
import { flagsForDevice } from '@/utils/deviceFlags'

// Hele bestanden på én side — API'en har ikke et endpoint til alle enheder
const ALL_DEVICES_PAGE_SIZE = 10000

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
  // Hele bestanden til advarslerne — adskilt fra tabellens side og dens loading/error
  const flagDevices = ref([])
  const flagsLoading = ref(false)
  const flagsError = ref(null)
  const loading = ref(false)
  const error = ref(null)
  const searchQuery = ref('')
  const page = ref(1)
  const pageSize = ref(25)
  const totalCount = ref(0)

  // Fuld side betyder, at der muligvis er flere — API'en giver ikke et samlet antal
  const hasNextPage = computed(() => devices.value.length === pageSize.value)

  // Enheder med mindst én advarsel — røde først, derefter flest advarsler
  const flaggedDevices = computed(() =>
    flagDevices.value
      .map(device => {
        // Søgelisten sender ikke statuslogs med, så reglerne om status springes over
        const flags = flagsForDevice(device, { statusKnown: false })
        return { device, flags, severity: flags[0]?.severity }
      })
      .filter(item => item.flags.length > 0)
      .sort((a, b) =>
        (a.severity === 'danger' ? 0 : 1) - (b.severity === 'danger' ? 0 : 1)
        || b.flags.length - a.flags.length
        || a.device.id - b.device.id
      )
  )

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

  async function fetchFlagDevices() {
    if (flagsLoading.value) return
    flagsLoading.value = true
    flagsError.value = null
    try {
      const [result, systems] = await Promise.all([
        deviceApi.search('', 1, ALL_DEVICES_PAGE_SIZE),
        lookupApi.getOperatingSystems()
      ])
      // Søgelisten sender kun osId — OS slås op lokalt i stedet for pr. enhed
      const osById = new Map(systems.map(os => [os.id, os]))
      flagDevices.value = result.map(device => ({ ...device, os: osById.get(device.osId) }))
    } catch (err) {
      flagsError.value = err.response?.data?.error || 'Kunne ikke hente advarsler'
    } finally {
      flagsLoading.value = false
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

  // Enheden gives med som argument, da currentDevice nulstilles ved skift til en anden enhed
  async function updateDeviceComment(device, comment) {
    try {
      // PUT overskriver alle felter, så de andre skal sendes med uændret
      await deviceApi.update(device.id, {
        hostname: device.hostname,
        serialNumber: device.serialNumber,
        imei: device.imei,
        modelName: device.modelName,
        deviceActive: device.deviceActive,
        categoryId: device.categoryId,
        osId: device.osId,
        itDepartmentId: device.itDepartmentId,
        comment,
        registration: device.registration,
        bssDate: device.bssDate,
        warranty: device.warranty,
        deviceLogon: device.deviceLogon
      })
      if (currentDevice.value?.id === device.id) {
        currentDevice.value.comment = comment
      }
      return true
    } catch {
      return false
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
    flagDevices,
    flagsLoading,
    flagsError,
    flaggedDevices,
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
    fetchFlagDevices,
    updateStatus,
    updateDeviceComment,
    clearCurrent,
    fetchItDepartments,
    fetchDepartments,
    fetchCategories,
    fetchOperatingSystems,
    createDevice
  }
})