import apiClient from './client'

/**
 * QR-kode API — kalder /api/v1/qrcodes endpoints (udlånssiden)
 * Felter: id, code, itemName, isAvailable (boolean)
 */
export const qrCodeApi = {
  /** Hent alle QR-koder */
  async getAll() {
    const { data } = await apiClient.get('/qrcodes')
    return data
  },

  /** Opret QR-kode */
  async create(payload) {
    const { data } = await apiClient.post('/qrcodes', payload)
    return data
  },

  /** Opdater QR-kode */
  async update(id, payload) {
    const { data } = await apiClient.put(`/qrcodes/${id}`, payload)
    return data
  },

  /** Slet QR-kode */
  async remove(id) {
    await apiClient.delete(`/qrcodes/${id}`)
  }
}
