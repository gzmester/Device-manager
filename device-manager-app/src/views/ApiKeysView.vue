<script setup>
import { ref, onMounted } from 'vue'
import { apiKeyApi } from '@/api/apiKeys'
import { useAuthStore } from '@/stores/auth'

const authStore = useAuthStore()
const apiKeys = ref([])
const loading = ref(false)

onMounted(async () => {
  if (authStore.isAdmin) {
    loading.value = true
    try {
      apiKeys.value = await apiKeyApi.getAll()
    } finally {
      loading.value = false
    }
  }
})
</script>

<template>
  <div>
    <h1>API-nøgler</h1>
    <p class="text-muted">Administration af API-nøgler (kun admin)</p>

    <BSpinner v-if="loading" class="d-block mx-auto" />

    <BTable
      v-else-if="apiKeys.length"
      :items="apiKeys"
      :fields="[
        { key: 'keyPrefix', label: 'Prefix' },
        { key: 'roleId', label: 'Rolle' },
        { key: 'description', label: 'Beskrivelse' },
        { key: 'createdAt', label: 'Oprettet' },
        { key: 'isActive', label: 'Aktiv' }
      ]"
      hover
      responsive
    />

    <BCard v-else class="text-center text-muted">
      <p>Ingen API-nøgler fundet</p>
    </BCard>
  </div>
</template>