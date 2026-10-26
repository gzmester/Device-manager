<script setup>
import { BBadge } from 'bootstrap-vue-next'
import { statusVariant, statusLabel } from '@/constants/deviceStatus'

defineProps({
  status: {
    type: String,
    required: true
  }
})
</script>

<template>
  <BBadge :variant="statusVariant(status)">
    {{ statusLabel(status) }}
  </BBadge>
</template>
