import apiClient from './client'

/**
 * Settings API — kalder /api/v1/settings endpoints
 */
export const settingsApi = {
  /** Hent alle indstillinger */
  async getAll() {
    const { data } = await apiClient.get('/settings')
    return data
  },

  /** Hent indstilling via key */
  async getByKey(key) {
    const { data } = await apiClient.get(`/settings/${key}`)
    return data
  },

  /** Opdater indstilling */
  async update(key, value) {
    await apiClient.put(`/settings/${key}`, { value })
  }
}