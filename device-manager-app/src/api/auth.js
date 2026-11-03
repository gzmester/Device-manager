import apiClient from './client'

/**
 * Auth API — login med brugernavn/password (JWT).
 *
 * WEB: refresh-token ligger i an HttpOnly-cookie (withCredentials: true),
 * som API'et selv sætter og læser.
 *
 * NATIVE (Capacitor iOS/Android): SameSite=Strict-cookien blokeres på tværs
 * af origins, så refresh-tokenen også returneres i login-body og sendes
 * med i refresh/logout-body. Backenden læser body FØR cookie.
 */
export const authApi = {
  /** Log ind — returnerer { accessToken, expiresAt, refreshToken?, user } */
  async login(username, password) {
    const { data } = await apiClient.post('/auth/login', { username, password })
    // Native: gem refresh-token fra body (web bruger HttpOnly-cookien)
    if (data?.refreshToken) {
      localStorage.setItem('refresh_token', data.refreshToken)
    }
    return data
  },

  /** Forny access-token — cookie (web) ELLER body (native) */
  async refresh() {
    const refreshToken = localStorage.getItem('refresh_token')
    const { data } = await apiClient.post('/auth/refresh', refreshToken ? { refreshToken } : {})
    if (data?.refreshToken) {
      localStorage.setItem('refresh_token', data.refreshToken) // rotation
    }
    return data
  },

  /** Log ud — ugyldiggør refresh-token (cookie og/eller body) */
  async logout() {
    const refreshToken = localStorage.getItem('refresh_token')
    try {
      await apiClient.post('/auth/logout', refreshToken ? { refreshToken } : {})
    } finally {
      localStorage.removeItem('refresh_token')
    }
  },

  /** Hent den indloggede brugers profil */
  async me() {
    const { data } = await apiClient.get('/auth/me')
    return data
  },

  /** Ret eget navn og email */
  async updateMe({ fullName, email }) {
    const { data } = await apiClient.put('/auth/me', { fullName, email })
    return data
  },

  /** Skift egen adgangskode (logger alle sessioner ud) */
  async changeMyPassword(currentPassword, newPassword) {
    await apiClient.post('/auth/me/password', { currentPassword, newPassword })
  }
}
