<script setup>
defineProps({
  title: {
    type: String,
    required: true
  },
  subtitle: {
    type: String,
    default: ''
  }
})
</script>

<template>
  <header class="page-header d-flex justify-content-between align-items-start">
    <div>
      <div class="d-flex align-items-center gap-2">
        <h4 class="page-header-title">{{ title }}</h4>
        <slot />
      </div>
      <p v-if="subtitle" class="page-header-subtitle text-secondary">{{ subtitle }}</p>
    </div>
    <div class="d-flex gap-3">
      <i class="bi bi-bell fs-5 text-secondary"></i>
      <i class="bi bi-person-circle fs-5 text-secondary"></i>
    </div>
  </header>
</template>

<style scoped>
  .page-header {
    background-color: white;
    margin-top: -1.5rem;
    padding-top: 1rem;
    padding-bottom: 0.75rem;
  }

  .page-header-title {
    font-weight: 700;
    margin: 0;
  }

  .page-header-subtitle {
    font-size: 0.85rem;
    margin: 2px 0 0;
  }
</style>