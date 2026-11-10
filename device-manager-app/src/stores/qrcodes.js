import { defineStore } from 'pinia'
import { ref } from 'vue'
import { qrCodeApi } from '@/api/qrcodes'
import { notify } from '@/composables/useNotify'

/**
 * QR-kode store — håndterer QR-koder til udlånssiden.
 */
export const useQrCodeStore = defineStore('qrcodes', () => {
  const qrCodes = ref([])
  const loading = ref(false)
  const error = ref(null)

  async function fetchAll() {
    // Dobbeltklik / to komponenter der kalder samtidig → kun ét kald
    if (loading.value) return
    loading.value = true
    error.value = null
    try {
      const result = await qrCodeApi.getAll()
      // Backenden kan svare med null eller tomt svar → altid en liste
      qrCodes.value = Array.isArray(result) ? result : []
    } catch (err) {
      error.value = err.response?.data?.error || 'Kunne ikke hente QR-koder'
      notify.error(error.value)
    } finally {
      loading.value = false
    }
  }

  // Fælles for opret/opdatér. Rører ikke loading/error — dem sætter fetchAll selv, når listen hentes igen
  async function save(request, successText, fallbackError) {
    try {
      await request()
    } catch (err) {
      // Backenden svarer 400 med { errors: { code: ["..."] } } ved feltfejl
      const codeError = err.response?.data?.errors?.code?.[0]
      if (codeError) return { ok: false, fieldErrors: { code: codeError } }
      notify.error(err.response?.data?.error || fallbackError)
      return { ok: false, fieldErrors: {} }
    }
    notify.success(successText)
    // Uden for try: fejler genhentningen, viser fetchAll sin egen fejl
    await fetchAll()
    return { ok: true }
  }

  function createQrCode(payload) {
    return save(() => qrCodeApi.create(payload), 'Udstyr oprettet', 'Kunne ikke oprette udstyr')
  }

  function updateQrCode(id, payload) {
    return save(() => qrCodeApi.update(id, payload), 'Udstyr opdateret', 'Kunne ikke opdatere udstyr')
  }

  function deleteQrCode(id) {
    return save(() => qrCodeApi.remove(id), 'Udstyr slettet', 'Kunne ikke slette udstyr')
  }

  return { qrCodes, loading, error, fetchAll, createQrCode, updateQrCode, deleteQrCode }
})
