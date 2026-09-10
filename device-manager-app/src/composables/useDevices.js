import { ref } from 'vue'
import { deviceApi } from '@/api/devices'

/**
 * Composable for enhedssøgning.
 * Kan genbruges på tværs af views.
 */
export function useDevices() {
  const devices = ref([])
  const loading = ref(false)
  const error = ref(null)

  async function search(query) {
    loading.value = true
    error.value = null
    try {
      devices.value = await deviceApi.search(query)
    } catch (err) {
      error.value = err.response?.data?.error || 'Søgning fejlede'
    } finally {
      loading.value = false
    }
  }

  return { devices, loading, error, search }
}