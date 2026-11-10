<script setup>
import { BFormInput } from 'bootstrap-vue-next'

const searchText = defineModel({ type: String, default: '' })
</script>

<template>
  <div class="searchbar">
    <BFormInput
      class="searchfield"
      v-model="searchText"
      type="search"
      size="sm"
      placeholder="Søg på QR-kode eller navn..."
    />
    <i class="search-icon bi bi-search"></i>
  </div>
</template>

<style scoped>
  .searchbar {
    flex: 1;
    position: relative;
    min-width: 220px;
  }

  .searchfield {
    padding-left: 2.25rem;
  }

  .search-icon {
    position: absolute;
    left: 12px;
    top: 50%;
    transform: translateY(-50%);
    color: #888;
    pointer-events: none;
  }
</style>
