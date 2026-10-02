<script setup>
import { ref, onMounted } from 'vue'
import { settingsApi } from '@/api/settings'
import PageHeader from '../components/PageHeader.vue'

const settings = ref([])
const loading = ref(false)

onMounted(async () => {
  loading.value = true
  try {
    settings.value = await settingsApi.getAll()
  } finally {
    loading.value = false
  }
})
</script>

<template>
  <div>
    <PageHeader
      title="Indstillinger"
      subtitle="Systemkonfiguration (kun admin)" />

    <BSpinner v-if="loading" class="d-block mx-auto" />

    <BTable
      v-else-if="settings.length"
      :items="settings"
      :fields="[
        { key: 'key', label: 'Nøgle' },
        { key: 'value', label: 'Værdi' },
        { key: 'description', label: 'Beskrivelse' }
      ]"
      hover
      responsive
    />

    <BCard v-else class="text-center text-muted">
      <p>Ingen indstillinger fundet</p>
    </BCard>
  </div>
</template>