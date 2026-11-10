<script setup>
import { ref, computed, watch } from 'vue'
import { BModal, BFormGroup, BFormInput, BButton, BSpinner } from 'bootstrap-vue-next'
import { useQrCodeStore } from '@/stores/qrcodes'

const CODE_MAX = 100
const ITEM_NAME_MAX = 200

const props = defineProps({
  // null = opret, objekt = rediger
  qrCode: { type: Object, default: null }
})

const show = defineModel({ type: Boolean, default: false })

const qrCodeStore = useQrCodeStore()

const form = ref({ code: '', itemName: '' })
const touched = ref({ code: false, itemName: false })
const saveTried = ref(false)
const saving = ref(false)
const serverCodeError = ref(null)

const isEdit = computed(() => !!props.qrCode)
const title = computed(() => (isEdit.value ? 'Redigér udstyr' : 'Tilføj udstyr'))
const submitLabel = computed(() => (isEdit.value ? 'Gem' : 'Opret'))

function normalize(value) {
  return String(value ?? '').trim().toLowerCase()
}

// Lokalt dublet-tjek mod den hentede liste — ved redigering tæller rækken selv ikke med
const isDuplicateCode = computed(() => {
  const code = normalize(form.value.code)
  if (!code) return false
  return qrCodeStore.qrCodes.some(item =>
    item.id !== props.qrCode?.id && normalize(item.code) === code
  )
})

const codeError = computed(() => {
  const code = form.value.code.trim()
  if (!code) return 'QR-kode skal udfyldes'
  if (code.length > CODE_MAX) return `QR-kode må højst være ${CODE_MAX} tegn`
  if (isDuplicateCode.value) return 'QR-koden findes allerede'
  return serverCodeError.value
})

const itemNameError = computed(() => {
  const itemName = form.value.itemName.trim()
  if (!itemName) return 'Navn skal udfyldes'
  if (itemName.length > ITEM_NAME_MAX) return `Navn må højst være ${ITEM_NAME_MAX} tegn`
  return null
})

// Fejl vises først, når feltet er rørt eller man har prøvet at gemme. Serverfejl vises altid
function fieldState(error, field) {
  if (!error) return null
  if (field === 'code' && serverCodeError.value) return false
  return touched.value[field] || saveTried.value ? false : null
}

function resetForm() {
  form.value = {
    code: props.qrCode?.code ?? '',
    itemName: props.qrCode?.itemName ?? ''
  }
  touched.value = { code: false, itemName: false }
  saveTried.value = false
  serverCodeError.value = null
}

// Nulstil (eller udfyld ved redigering) hver gang modalen åbnes
watch(show, visible => {
  if (visible) resetForm()
})

// Serverens fejl gælder den kode, der blev sendt — ret i feltet, så forsvinder den
watch(() => form.value.code, () => {
  serverCodeError.value = null
})

async function handleSave() {
  if (saving.value) return
  saveTried.value = true
  if (codeError.value || itemNameError.value) return

  saving.value = true
  try {
    const payload = {
      code: form.value.code.trim(),
      itemName: form.value.itemName.trim()
    }
    const result = isEdit.value
      ? await qrCodeStore.updateQrCode(props.qrCode.id, {
          ...payload,
          // PUT kræver isAvailable — sendes uændret, udlån ændres ikke her
          isAvailable: props.qrCode.isAvailable
        })
      : await qrCodeStore.createQrCode(payload)
    if (result.ok) {
      show.value = false
    } else {
      serverCodeError.value = result.fieldErrors.code || null
    }
  } finally {
    saving.value = false
  }
}
</script>

<template>
  <BModal
    v-model="show"
    :title="title"
    centered
    :no-close-on-backdrop="saving"
    :no-close-on-esc="saving"
    :no-header-close="saving"
  >
    <form id="qr-code-form" @submit.prevent="handleSave">
      <BFormGroup label="QR-kode" :state="fieldState(codeError, 'code')" :invalid-feedback="codeError">
        <BFormInput
          v-model="form.code"
          :state="fieldState(codeError, 'code')"
          autocomplete="off"
          @blur="touched.code = true"
        />
      </BFormGroup>

      <BFormGroup label="Navn" :state="fieldState(itemNameError, 'itemName')" :invalid-feedback="itemNameError">
        <BFormInput
          v-model="form.itemName"
          :state="fieldState(itemNameError, 'itemName')"
          autocomplete="off"
          @blur="touched.itemName = true"
        />
      </BFormGroup>
    </form>

    <template #footer>
      <BButton variant="link" class="text-secondary" :disabled="saving" @click="show = false">
        Annullér
      </BButton>
      <BButton type="submit" form="qr-code-form" :variant="null" class="btn-navy" :disabled="saving">
        <BSpinner v-if="saving" small class="me-1" />
        {{ submitLabel }}
      </BButton>
    </template>
  </BModal>
</template>
