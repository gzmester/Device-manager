import { ref } from 'vue'

/**
 * Composable for barcode/QR scanning via Capacitor.
 * Fallback til manuel indtastning på web.
 */
export function useScanner() {
  const scanning = ref(false)
  const scanResult = ref(null)
  const error = ref(null)

  async function startScan() {
    scanning.value = true
    error.value = null
    try {
      // TODO: Implementer med @capacitor-community/barcode-scanner
      // const result = await BarcodeScanner.startScan()
      // scanResult.value = result.content
      throw new Error('Barcode scanner kræver Capacitor — brug manuel indtastning')
    } catch (err) {
      error.value = err.message
    } finally {
      scanning.value = false
    }
  }

  function setManualResult(value) {
    scanResult.value = value
  }

  return { scanning, scanResult, error, startScan, setManualResult }
}