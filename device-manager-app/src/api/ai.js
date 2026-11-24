import apiClient from './client'

/**
 * AI API — kalder /api/v1/ai endpoints
 */
export const aiApi = {
  /** Er AI-søgningen slået til? → { enabled, model } */
  async status() {
    const { data } = await apiClient.get('/ai/status')
    return data
  },

  /** Stil et spørgsmål → { answer, toolsUsed: [{ name, args }], model, durationMs } */
  async ask(question) {
    // CPU-modeller kan være længe om at svare
    const { data } = await apiClient.post('/ai/ask', { question }, { timeout: 180000 })
    return data
  }
}
