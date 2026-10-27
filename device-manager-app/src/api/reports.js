import apiClient from './client'

/**
 * Report API — kalder /api/v1/reports endpoints
 */
export const reportApi = {
  /** Hent alle afvigelser i enhedsbestanden */
  async getAll() {
    const { data } = await apiClient.get('/reports')
    return data
  }
}
