<script setup>
import { ref } from 'vue'
import { BModal, BButton, BSpinner } from 'bootstrap-vue-next'
import { useQrCodeStore } from '@/stores/qrcodes'
import { displayText } from '@/utils/deviceFlags'

const props = defineProps({
  qrCode: { type: Object, default: null }
})

const show = defineModel({ type: Boolean, default: false })

const qrCodeStore = useQrCodeStore()
const deleting = ref(false)

async function handleDelete() {
  // Dobbeltklik → kun ét kald
  if (deleting.value || !props.qrCode) return
  deleting.value = true
  try {
    const result = await qrCodeStore.deleteQrCode(props.qrCode.id)
    // Ved fejl bliver modalen åben, så man kan prøve igen eller annullere
    if (result.ok) show.value = false
  } finally {
    deleting.value = false
  }
}
</script>

<template>
  <BModal
    v-model="show"
    title="Slet udstyr"
    centered
    :no-close-on-backdrop="deleting"
    :no-close-on-esc="deleting"
    :no-header-close="deleting"
  >
    <p v-if="qrCode" class="mb-0">
      Vil du slette <strong>{{ displayText(qrCode.itemName) }}</strong> ({{ displayText(qrCode.code) }})?
    </p>

    <template #footer>
      <BButton variant="link" class="text-secondary" :disabled="deleting" @click="show = false">
        Annuller
      </BButton>
      <BButton variant="danger" :disabled="deleting || !qrCode" @click="handleDelete">
        <BSpinner v-if="deleting" small class="me-1" />
        Slet
      </BButton>
    </template>
  </BModal>
</template>
