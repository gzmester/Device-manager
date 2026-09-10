<script setup>
import { ref, onMounted } from 'vue'
import { useDeviceStore } from '@/stores/devices'

const deviceStore = useDeviceStore()
const searchQuery = ref('')

onMounted(() => {
  // TODO: Hent alle enheder ved mount
  // deviceStore.search('')
})

function handleSearch() {
  if (searchQuery.value.trim()) {
    deviceStore.search(searchQuery.value.trim())
  }
}
</script>

<template>
  <div>
    <h1>Enheder</h1>

    <BInputGroup class="mb-4">
      <BFormInput
        v-model="searchQuery"
        placeholder="Søg på hostname, serienummer, AUID, navn..."
        size="lg"
        @keyup.enter="handleSearch"
      />
      <BInputGroupAppend>
        <BButton variant="primary" @click="handleSearch">Søg</BButton>
        <BButton variant="outline-secondary" to="/scanner">📷 Scan</BButton>
      </BInputGroupAppend>
    </BInputGroup>

    <BSpinner v-if="deviceStore.loading" class="d-block mx-auto" />

    <BAlert v-else-if="deviceStore.error" variant="danger" :model-value="true">
      {{ deviceStore.error }}
    </BAlert>

    <BTable
      v-else-if="deviceStore.devices.length"
      :items="deviceStore.devices"
      :fields="[
        { key: 'hostname', label: 'Hostname' },
        { key: 'serialNumber', label: 'Serienummer' },
        { key: 'status', label: 'Status' },
        { key: 'category', label: 'Kategori' },
        { key: 'name', label: 'Bruger' },
        { key: 'department', label: 'Afdeling' }
      ]"
      hover
      responsive
      @row-clicked="(item) => $router.push(`/devices/${item.id}`)"
    />

    <BCard v-else class="text-center text-muted">
      <p>Indtast en søgning eller scan en QR-kode</p>
    </BCard>
  </div>
</template>