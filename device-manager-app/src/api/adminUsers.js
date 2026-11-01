import apiClient from './client'

/**
 * Brugeradministration (kun admin) — login-konti i /api/v1/users.
 * Ikke at forveksle med medarbejdere på Users-siden (/api/v1/employees).
 */
export const adminUserApi = {
  /** Hent alle login-brugere */
  async getAll() {
    const { data } = await apiClient.get('/users')
    return data
  },

  /** Opret bruger */
  async create({ username, password, email, fullName, roleId }) {
    const { data } = await apiClient.post('/users', { username, password, email, fullName, roleId })
    return data
  },

  /** Skift rolle */
  async changeRole(id, roleId) {
    await apiClient.patch(`/users/${id}/role`, { roleId })
  },

  /** Nulstil adgangskode */
  async resetPassword(id, newPassword) {
    await apiClient.patch(`/users/${id}/password`, { newPassword })
  },

  /** Deaktivér bruger (kan ikke længere logge ind) */
  async deactivate(id) {
    await apiClient.delete(`/users/${id}`)
  },

  /** Hent roller (admin, manager, viewer) */
  async getRoles() {
    const { data } = await apiClient.get('/roles')
    return data
  }
}
