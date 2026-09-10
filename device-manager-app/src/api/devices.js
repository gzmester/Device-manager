import apiClient from './client'

/**
 * Device API — kalder /api/v1/devices endpoints
 */
export const deviceApi = {
  /**
   * Søg i enheder
   * @param {string} query - Søgeterm (hostname, serial, AUID, navn)
   * @param {number} [page=1]
   * @param {number} [pageSize=25]
   */
  async search(query, page = 1, pageSize = 25) {
    const { data } = await apiClient.get('/devices', {
      params: { search: query, page, pageSize }
    })
    return data
  },

  /** Hent enhed via ID */
  async getById(id) {
    const { data } = await apiClient.get(`/devices/${id}`)
    return data
  },

  /** Hent enhed via serienummer */
  async getBySerial(serialNumber) {
    const { data } = await apiClient.get(`/devices/serial/${serialNumber}`)
    return data
  },

  /** Hent enhed via hostname */
  async getByHostname(hostname) {
    const { data } = await apiClient.get(`/devices/hostname/${hostname}`)
    return data
  },

  /** Opret ny enhed */
  async create(device) {
    const { data } = await apiClient.post('/devices', device)
    return data
  },

  /** Opdater enhed */
  async update(id, device) {
    const { data } = await apiClient.put(`/devices/${id}`, device)
    return data
  },

  /** Opdater enhedsstatus */
  async updateStatus(id, status) {
    await apiClient.patch(`/devices/${id}/status`, { status })
  },

  /** Slet enhed */
  async delete(id) {
    await apiClient.delete(`/devices/${id}`)
  }
}