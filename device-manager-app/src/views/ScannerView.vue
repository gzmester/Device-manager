<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useDeviceStore } from '@/stores/devices'
import { notify } from '@/composables/useNotify'

const deviceStore = useDeviceStore()
const router = useRouter()

const scanning = ref(false)
const manualInput = ref('')

// TODO: Implementer Capacitor barcode scanner
// import { BarcodeScanner } from '@capacitor-community/barcode-scanner'

async function startScan() {
  scanning.value = true
  try {
    // TODO: Capacitor barcode scanner
    // const result = await BarcodeScanner.startScan()
    // if (result.hasResult) {
    //   manualInput.value = result.content
    //   await deviceStore.fetchBySerial(result.content)
    //   router.push(`/devices/${deviceStore.currentDevice.id}`)
    // }
    notify.info('Barcode scanner kræver Capacitor — brug manuel indtastning i web')
  } finally {
    scanning.value = false
  }
}

async function handleManualSearch() {
  if (manualInput.value.trim()) {
    await deviceStore.fetchBySerial(manualInput.value.trim())
    if (deviceStore.currentDevice) {
      router.push(`/devices/${deviceStore.currentDevice.id}`)
    }
  } else {
    notify.warning('Indtast et serienummer eller hostname')
  }
}
</script>

<template>
  <div>
    <h1>Scan enhed</h1>

    <BCard class="text-center mb-4" style="min-height: 200px;">
      <div v-if="scanning" class="d-flex align-items-center justify-content-center h-100">
        <BSpinner label="Scanner..." />
        <span class="ms-2">Scanner...</span>
      </div>
      <div v-else class="d-flex align-items-center justify-content-center h-100">
        <BButton size="lg" variant="primary" @click="startScan">
          📷 Start QR/Serienummer scanning
        </BButton>
      </div>
    </BCard>

    <BCard header="Manuel indtastning">
      <BFormInput
        v-model="manualInput"
        placeholder="Indtast serienummer eller hostname..."
        size="lg"
        @keyup.enter="handleManualSearch"
      />
      <BButton variant="primary" class="mt-3" @click="handleManualSearch">
        Søg
      </BButton>
    </BCard>
  </div>
</template>