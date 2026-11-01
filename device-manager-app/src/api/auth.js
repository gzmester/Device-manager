import apiClient from './client'

/**
 * Auth API — login med brugernavn/password (JWT) og "min profil".
 * Refresh-token ligger i en HttpOnly-cookie, som API'et selv sætter og læser.
 */
export const authApi = {
  /** Log ind — returnerer { accessToken, expiresAt, user } */
  async login(username, password) {
    const { data } = await apiClient.post('/auth/login', { username, password })
    return data
  },

  /** Forny access-token via refresh-cookie */
  async refresh() {
    const { data } = await apiClient.post('/auth/refresh', {})
    return data
  },

  /** Log ud — ugyldiggør refresh-token */
  async logout() {
    await apiClient.post('/auth/logout', {})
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
