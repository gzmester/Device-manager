<script setup>
import { BButton, BButtonGroup } from 'bootstrap-vue-next'

// 'all' | 'available' | 'loaned'
const status = defineModel({ type: String, default: 'all' })

const statusOptions = [
  { value: 'all', label: 'Alle' },
  { value: 'available', label: 'Tilgængelig' },
  { value: 'loaned', label: 'Udlånt' }
]
</script>

<template>
  <BButtonGroup size="sm">
    <BButton
      v-for="option in statusOptions"
      :key="option.value"
      :variant="null"
      :class="status === option.value ? 'btn-navy' : 'btn-outline-navy'"
      :aria-pressed="status === option.value"
      @click="status = option.value"
    >
      {{ option.label }}
    </BButton>
  </BButtonGroup>
</template>
