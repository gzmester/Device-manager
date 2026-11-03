import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { authApi } from '@/api/auth'
import { notify } from '@/composables/useNotify'

/**
 * Auth store — login med brugernavn/password (JWT).
 *
 * WEB: refresh-token i HttpOnly-cookie — sættes af API'et (withCredentials).
 * NATIVE (Capacitor): refresh-token gemmes i localStorage og sendes i body,
 * fordi SameSite=Strict-cookien blokeres på tværs af origins.
 */
export const useAuthStore = defineStore('auth', () => {
  const accessToken = ref(localStorage.getItem('access_token') || '')
  const user = ref(readStoredUser())

  const isAuthenticated = computed(() => accessToken.value.length > 0)
  const role = computed(() => user.value?.role || '')
  const isAdmin = computed(() => role.value === 'admin')
  const isManager = computed(() => role.value === 'admin' || role.value === 'manager')

  function setSession(session) {
    accessToken.value = session.accessToken
    localStorage.setItem('access_token', session.accessToken)
    setUser(session.user)
  }

  /** Opdatér gemte brugeroplysninger (fx efter "ret min profil") */
  function setUser(newUser) {
    user.value = newUser
    localStorage.setItem('auth_user', JSON.stringify(newUser))
  }

  async function login(username, password) {
    setSession(await authApi.login(username, password))
    notify.success(`Logget ind som ${user.value.fullName || user.value.username}`)
  }

  /** Forny access-token — kaldes automatisk af API-klienten ved 401 */
  async function refresh() {
    const session = await authApi.refresh()
    setSession(session)
    return session.accessToken
  }

  async function logout({ silent = false } = {}) {
    try {
      await authApi.logout()
    } catch {
      // Sessionen ryddes lokalt uanset hvad
    }
    clearSession()
    if (!silent) notify.info('Logget ud')
  }

  function clearSession() {
    accessToken.value = ''
    user.value = null
    localStorage.removeItem('access_token')
    localStorage.removeItem('auth_user')
    localStorage.removeItem('refresh_token')
  }

  return {
    accessToken,
    user,
    role,
    isAuthenticated,
    isAdmin,
    isManager,
    login,
    refresh,
    logout,
    setUser,
    clearSession
  }
})

function readStoredUser() {
  try {
    return JSON.parse(localStorage.getItem('auth_user')) || null
  } catch {
    return null
  }
}
