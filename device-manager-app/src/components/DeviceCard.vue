<script setup>
defineProps({
  device: {
    type: Object,
    required: true
  }
})

const statusVariants = {
  Aktiv: 'success',
  Inaktiv: 'secondary',
  Skrotkassen: 'danger',
  TilRefurb: 'warning',
  Paavej: 'info',
  Lager: 'dark',
  Reparation: 'warning'
}
</script>

<template>
  <BCard class="mb-3 device-card" @click="$emit('click', device)">
    <BCardBody>
      <div class="d-flex justify-content-between align-items-start">
        <div>
          <h5 class="mb-1">{{ device.hostname }}</h5>
          <p class="mb-1 text-muted">{{ device.serialNumber }}</p>
          <small>{{ device.category }} · {{ device.os }}</small>
        </div>
        <BBadge :variant="statusVariants[device.status] || 'secondary'">
          {{ device.status }}
        </BBadge>
      </div>
      <hr v-if="device.name || device.department" />
      <small v-if="device.name" class="d-block">{{ device.name }} · {{ device.department }}</small>
    </BCardBody>
  </BCard>
</template>

<style scoped>
.device-card {
  cursor: pointer;
  transition: transform 0.1s;
}
.device-card:hover {
  transform: translateY(-2px);
  box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
}
</style>