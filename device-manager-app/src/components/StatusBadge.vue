<script setup>
const statusVariants = {
  Aktiv: 'success',
  Inaktiv: 'secondary',
  Skrotkassen: 'danger',
  TilRefurb: 'warning',
  Paavej: 'info',
  Lager: 'dark',
  Reparation: 'warning'
}

defineProps({
  status: {
    type: String,
    required: true
  }
})
</script>

<template>
  <BBadge :variant="statusVariants[status] || 'secondary'">
    {{ status }}
  </BBadge>
</template>