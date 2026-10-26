import apiClient from './client'

/**
 * User API — kalder /api/v1/users endpoints
 * Brugere udledes af enhederne (itreg) grupperet på AUID.
 */
export const userApi = {
  /**
   * Søg i brugere
   * @param {object} [filters]
   * @param {string} [filters.search] - Søgeterm (navn eller AUID)
   * @param {string|null} [filters.department]
   * @param {boolean|null} [filters.active]
   * @param {number} [page=1]
   * @param {number} [pageSize=25]
   */
  async search({ search, department, active } = {}, page = 1, pageSize = 25) {
    const { data } = await apiClient.get('/users', {
      params: { search: search || undefined, department: department ?? undefined, active: active ?? undefined, page, pageSize }
    })
    return data
  },

  /** Nøgletal og afdelinger til brugersiden */
  async getStats() {
    const { data } = await apiClient.get('/users/stats')
    return data
  },

  /** Hent bruger og brugerens enheder via AUID */
  async getByAuid(auid) {
    const { data } = await apiClient.get(`/users/${encodeURIComponent(auid)}`)
    return data
  }
}
