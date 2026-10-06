<script setup>
import { BFormInput } from 'bootstrap-vue-next';

const searchQuery = defineModel({ default: ''})
const emit = defineEmits(['search'])
</script>

<template>
    <div class="searchbar">
        <BFormInput class="searchfield"
          v-model="searchQuery"
          placeholder="Søg på hostname, serienummer, AUID, navn, afdeling..."
          @keyup.enter="emit('search')"
        />
        <i class="search-icon bi bi-search"></i>
    </div>
</template>

<style scoped>

.searchbar {
    flex: 1;
    position: relative;
}

.searchfield {
    padding-left: 2.5rem;
}

.search-icon {
    position: absolute;
    left: 12px;
    top: 50%;
    transform: translateY(-50%);
    pointer-events: none;
  }
  

</style>