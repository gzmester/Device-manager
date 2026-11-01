import axios from 'axios'

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5207/api/v1'

/**
 * Axios instance med JWT-authentication.
 * Access-token gemmes i localStorage efter login; refresh-token er en
 * HttpOnly-cookie, derfor withCredentials.
 */
const apiClient = axios.create({
  baseURL: API_BASE_URL,
  withCredentials: true,
  headers: {
    'Content-Type': 'application/json'
  }
})

// Request interceptor — tilføj Bearer-token
apiClient.interceptors.request.use((config) => {
  const token = localStorage.getItem('access_token')
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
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
