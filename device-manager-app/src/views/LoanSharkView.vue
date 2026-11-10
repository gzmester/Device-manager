<script setup>
import { ref, computed, onMounted } from 'vue'
import { BSpinner, BAlert } from 'bootstrap-vue-next'
import PageHeader from '../components/PageHeader.vue'
import LoanToolbar from '../components/LoanSharkViewComponents/LoanToolbar.vue'
import LoanTable from '../components/LoanSharkViewComponents/LoanTable.vue'
import QrCodeModal from '../components/LoanSharkViewComponents/QrCodeModal.vue'
import QrCodeDeleteModal from '../components/LoanSharkViewComponents/QrCodeDeleteModal.vue'
import '../components/LoanSharkViewComponents/loan.css'
import { useQrCodeStore } from '@/stores/qrcodes'
import { isMissing } from '@/utils/deviceFlags'

const qrCodeStore = useQrCodeStore()

const searchText = ref('')
const statusFilter = ref('all') // 'all' | 'available' | 'loaned'

const showModal = ref(false)
const selectedQrCode = ref(null) // null = opret, objekt = rediger

function openCreate() {
  selectedQrCode.value = null
  showModal.value = true
}

function openEdit(item) {
  selectedQrCode.value = item
  showModal.value = true
}

const showDeleteModal = ref(false)
const qrCodeToDelete = ref(null)

function openDelete(item) {
  qrCodeToDelete.value = item
  showDeleteModal.value = true
}

// Søgning og filter i ét — slår kun op i den allerede hentede liste
const filteredQrCodes = computed(() => {
  const term = searchText.value.trim().toLowerCase()
  return qrCodeStore.qrCodes.filter(item => {
    if (statusFilter.value === 'available' && item.isAvailable !== true) return false
    if (statusFilter.value === 'loaned' && item.isAvailable !== false) return false
    if (!term) return true
    return [item.code, item.itemName].some(value =>
      !isMissing(value) && String(value).toLowerCase().includes(term)
    )
  })
})

// Tom database og tomt filterresultat er to forskellige beskeder
const emptyText = computed(() =>
  qrCodeStore.qrCodes.length === 0 ? 'Ingen udstyr fundet' : 'Ingen resultater'
)

onMounted(() => {
  qrCodeStore.fetchAll()
})
</script>

<template>
  <PageHeader title="Udlån" subtitle="Udlån af enheder" />

  <QrCodeModal v-model="showModal" :qr-code="selectedQrCode" />
  <QrCodeDeleteModal v-model="showDeleteModal" :qr-code="qrCodeToDelete" />

  <div class="content-wrapper">
    <LoanToolbar
      v-model:search="searchText"
      v-model:status="statusFilter"
      @create="openCreate"
    />

    <BSpinner v-if="qrCodeStore.loading" class="d-block mx-auto" />

    <BAlert v-else-if="qrCodeStore.error" variant="danger" :model-value="true">
      {{ qrCodeStore.error }}
    </BAlert>

    <LoanTable
      v-else
      :qr-codes="filteredQrCodes"
      :empty-text="emptyText"
      @edit="openEdit"
      @delete="openDelete"
    />
  </div>
</template>

<style scoped>
  /* Samme grå baggrund i fuld bredde som UsersView og DevicesView */
  .content-wrapper {
    background-color: #f4f6fa;
    min-height: 100vh;
    margin-left: -1.5rem;
    margin-right: -1.5rem;
    padding-left: 1.5rem;
    padding-right: 1.5rem;
    padding-top: 1px;
    padding-bottom: 20px;
  }
</style>
