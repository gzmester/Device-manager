import apiClient from './client'

/**
 * Employee API — kalder /api/v1/employees endpoints (Users-siden)
 * Medarbejdere udledes af enhedstildelingerne (device_users) grupperet på AUID.
 * Bemærk: /api/v1/users er login-konti — ikke medarbejdere.
 */
export const employeeApi = {
  /**
   * Søg i medarbejdere
   * @param {object} [filters]
   * @param {string} [filters.search] - Søgeterm (AUID)
   * @param {string|null} [filters.department]
   * @param {boolean|null} [filters.active]
   * @param {number} [page=1]
   * @param {number} [pageSize=25]
   */
  async search({ search, department, active } = {}, page = 1, pageSize = 25) {
    const { data } = await apiClient.get('/employees', {
      params: { search: search || undefined, department: department ?? undefined, active: active ?? undefined, page, pageSize }
    })
    return data
  },

  /** Nøgletal og afdelinger til brugersiden */
  async getStats() {
    const { data } = await apiClient.get('/employees/stats')
    return data
  },

  /** Hent medarbejder og tildelte enheder via AUID */
  async getByAuid(auid) {
    const { data } = await apiClient.get(`/employees/${encodeURIComponent(auid)}`)
    return data
  }
}
