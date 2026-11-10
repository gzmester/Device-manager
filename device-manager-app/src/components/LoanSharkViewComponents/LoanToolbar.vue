<script setup>
import { BButton } from 'bootstrap-vue-next'
import LoanSearchBar from './LoanSearchBar.vue'
import LoanStatusFilter from './LoanStatusFilter.vue'

const search = defineModel('search', { type: String, default: '' })
const status = defineModel('status', { type: String, default: 'all' })

const emit = defineEmits(['create'])
</script>

<template>
  <div class="toolbar">
    <LoanSearchBar v-model="search" />
    <LoanStatusFilter v-model="status" />
    <BButton class="btn-navy" size="sm" :variant="null" @click="emit('create')">
      <i class="bi bi-plus-lg me-1"></i> Tilføj udstyr
    </BButton>
  </div>
</template>

<style scoped>
  /* Ligger direkte på den grå baggrund, som søgelinjen på DevicesView */
  .toolbar {
    display: flex;
    flex-wrap: wrap;
    align-items: center;
    gap: 1rem;
    margin: 20px 0;
  }
</style>
