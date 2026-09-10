<script setup>
import { ref } from 'vue'

const query = ref('')

defineEmits(['search'])

function handleSearch() {
  if (query.value.trim()) {
    emit('search', query.value.trim())
  }
}
</script>

<template>
  <BInputGroup>
    <BFormInput
      v-model="query"
      placeholder="Søg på hostname, serienummer, AUID..."
      size="lg"
      @keyup.enter="handleSearch"
    />
    <BInputGroupAppend>
      <BButton variant="primary" @click="handleSearch">
        🔍 Søg
      </BButton>
    </BInputGroupAppend>
  </BInputGroup>
</template>