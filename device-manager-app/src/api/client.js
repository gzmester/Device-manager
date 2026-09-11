import axios from 'axios'

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'https://localhost:5001/api/v1'

/**
 * Axios instance med API-nøgle authentication.
 * API-nøglen gemmes i localStorage efter login.
 */
const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json'
  }
})

// Request interceptor — tilføj API-nøgle header
apiClient.interceptors.request.use((config) => {
  const apiKey = localStorage.getItem('api_key')
  if (apiKey) {
    config.headers['X-API-Key'] = apiKey
  }
  return config
})

// Response interceptor — håndter fejl
apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    const authEnabled = import.meta.env.VITE_AUTH_ENABLED === 'true'

    if (authEnabled && error.response?.status === 401) {
      // Auth aktiveret: API-nøgle ugyldig — log ud
      localStorage.removeItem('api_key')
      window.location.href = '/login'
    }
    return Promise.reject(error)
  }
)

export default apiClient