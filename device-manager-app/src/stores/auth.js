import { defineStore } from 'pinia'
import { ref, computed } from 'vue'

/**
 * Auth store — håndterer API-nøgle authentication.
 * API-nøglen gemmes i localStorage mellem sessioner.
 */
export const useAuthStore = defineStore('auth', () => {
  const apiKey = ref(localStorage.getItem('api_key') || '')
  const roleId = ref(parseInt(localStorage.getItem('role_id') || '0'))

  const isAuthenticated = computed(() => apiKey.value.length > 0)
  const isAdmin = computed(() => roleId.value === 1)
  const isManager = computed(() => roleId.value <= 2)

  function setApiKey(key, role) {
    apiKey.value = key
    roleId.value = role
    localStorage.setItem('api_key', key)
    localStorage.setItem('role_id', String(role))
  }

  function clearApiKey() {
    apiKey.value = ''
    roleId.value = 0
    localStorage.removeItem('api_key')
    localStorage.removeItem('role_id')
  }

  return {
    apiKey,
    roleId,
    isAuthenticated,
    isAdmin,
    isManager,
    setApiKey,
    clearApiKey
  }
})