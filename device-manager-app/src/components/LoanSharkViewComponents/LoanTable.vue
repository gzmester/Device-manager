<script setup>
import { BTable, BBadge, BButton } from 'bootstrap-vue-next'
import { displayText } from '@/utils/deviceFlags'

defineProps({
  qrCodes: { type: Array, default: () => [] },
  emptyText: { type: String, default: 'Ingen udstyr fundet' }
})

const emit = defineEmits(['edit', 'delete'])

const fields = [
  { key: 'code', label: 'QR-kode' },
  { key: 'itemName', label: 'Navn' },
  { key: 'isAvailable', label: 'Status' },
  { key: 'actions', label: 'Handlinger', thClass: 'text-end', tdClass: 'text-end actions-cell' }
]
</script>

<template>
  <div class="table-wrapper">
    <BTable
      class="table mb-0"
      thead-class="table-head"
      :items="qrCodes"
      :fields="fields"
      primary-key="id"
      hover
      responsive
      show-empty
      :empty-text="emptyText"
    >
      <template #cell(code)="{ value }">{{ displayText(value) }}</template>
      <template #cell(itemName)="{ value }">{{ displayText(value) }}</template>
      <template #cell(isAvailable)="{ value }">
        <BBadge v-if="value === true" variant="success" pill>Tilgængelig</BBadge>
        <BBadge v-else-if="value === false" variant="secondary" pill>Udlånt</BBadge>
        <span v-else>–</span>
      </template>
      <template #cell(actions)="{ item }">
        <BButton size="sm" :variant="null" class="btn-outline-navy" @click="emit('edit', item)">Redigér</BButton>
        <BButton size="sm" variant="outline-danger" class="ms-2" @click="emit('delete', item)">Slet</BButton>
      </template>
    </BTable>
  </div>
</template>

<style scoped>
  .table-wrapper {
    background: white;
    border: 1px solid rgba(222, 226, 230);
    border-radius: 10px;
    overflow: hidden;
  }

  :deep(.table-head th) {
    background-color: rgba(0, 37, 70);
    color: white;
    font-weight: 600;
    font-size: 0.85rem;
    padding-left: 20px;
  }

  :deep(td) {
    padding-left: 20px;
    font-size: 0.9rem;
    vertical-align: middle;
  }

  :deep(th.text-end),
  :deep(.actions-cell) {
    padding-right: 20px;
  }
</style>
