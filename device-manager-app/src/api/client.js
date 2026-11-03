import axios from 'axios'

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'https://api.slottetsql.duckdns.org/api/v1'

/**
 * Axios instance med JWT-authentication.
 * - Access-token (JWT, ~8 min) sendes som Authorization: Bearer ...
 * - withCredentials: true — sender/læser HttpOnly refresh-cookie (web)
 * - Fallback: X-API-Key hvis ingen JWT er gemt (machine-to-machine)
 * - Ved 401: forsøg ÉN refresh, gentag derefter kaldet
 */
const apiClient = axios.create({
  baseURL: API_BASE_URL,
  withCredentials: true,
  headers: {
    'Content-Type': 'application/json'
  }
})

// Request interceptor — sæt auth-header
apiClient.interceptors.request.use((config) => {
  const accessToken = localStorage.getItem('access_token')
  if (accessToken) {
    config.headers.Authorization = `Bearer ${accessToken}`
  } else {
    const apiKey = localStorage.getItem('api_key')
    if (apiKey) {
      config.headers['X-API-Key'] = apiKey
    }
  }
  return config
})

// Login/refresh/logout skal aldrig selv udløse et refresh-forsøg
const isAuthCall = (url = '') => ['/auth/login', '/auth/refresh', '/auth/logout'].some(p => url.startsWith(p))

// Ét refresh ad gangen, selv om flere kald fejler samtidig
let refreshing = null

// Response interceptor — forny token ved 401, ellers log ud
apiClient.interceptors.response.use(
  (response) => response,
  async (error) => {
    const original = error.config
    if (error.response?.status !== 401 || !original || original._retried || isAuthCall(original.url)) {
      return Promise.reject(error)
    }

    // Dynamisk import undgår cirkulær afhængighed (store → api/auth → client)
    const { useAuthStore } = await import('@/stores/auth')
    const authStore = useAuthStore()

    if (authStore.isAuthenticated) {
      original._retried = true
      try {
        refreshing ??= authStore.refresh().finally(() => { refreshing = null })
        await refreshing
        return apiClient(original)
      } catch {
        authStore.clearSession()
      }
    }

    if (import.meta.env.VITE_AUTH_ENABLED === 'true') {
      window.location.href = '/login'
    }

    return Promise.reject(error)
  }
)

export default apiClient
