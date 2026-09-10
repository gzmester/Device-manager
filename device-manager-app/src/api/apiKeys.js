import apiClient from './client'

/**
 * API Key administration — kalder /api/v1/apikeys endpoints
 * Kun tilgængelig for admin-rolle.
 */
export const apiKeyApi = {
  /** Hent alle API-nøgler */
  async getAll() {
    const { data } = await apiClient.get('/apikeys')
    return data
  },

  /** Opret ny API-nøgle */
  async create(roleId, description = null, expiresAt = null) {
    const { data } = await apiClient.post('/apikeys', {
      roleId,
      description,
      expiresAt
    })
    return data
  },

  /** Deaktiver API-nøgle */
  async deactivate(id) {
    await apiClient.delete(`/apikeys/${id}`)
  }
}