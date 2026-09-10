<script setup>
import { onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { useDeviceStore } from '@/stores/devices'

const route = useRoute()
const deviceStore = useDeviceStore()

onMounted(() => {
  const id = route.params.id
  if (id) {
    deviceStore.fetchById(parseInt(id))
  }
})
</script>

<template>
  <div>
    <BButton variant="outline-secondary" to="/devices" class="mb-3">
      ← Tilbage til enheder
    </BButton>

    <BSpinner v-if="deviceStore.loading" class="d-block mx-auto" />

    <BAlert v-else-if="deviceStore.error" variant="danger" :model-value="true">
      {{ deviceStore.error }}
    </BAlert>

    <template v-else-if="deviceStore.currentDevice">
      <h1>{{ deviceStore.currentDevice.hostname }}</h1>

      <BRow>
        <BCol cols="12" md="8">
          <BCard header="Enhedsoplysninger" class="mb-3">
            <BTableSimple bordered>
              <BTbody>
                <BTr>
                  <BTd class="fw-bold w-25">Hostname</BTd>
                  <BTd>{{ deviceStore.currentDevice.hostname }}</BTd>
                </BTr>
                <BTr>
                  <BTd class="fw-bold">Serienummer</BTd>
                  <BTd>{{ deviceStore.currentDevice.serialNumber }}</BTd>
                </BTr>
                <BTr>
                  <BTd class="fw-bold">Status</BTd>
                  <BTd>
                    <BBadge :variant="deviceStore.currentDevice.status === 'Aktiv' ? 'success' : 'secondary'">
                      {{ deviceStore.currentDevice.status }}
                    </BBadge>
                  </BTd>
                </BTr>
                <BTr>
                  <BTd class="fw-bold">Kategori</BTd>
                  <BTd>{{ deviceStore.currentDevice.category }}</BTd>
                </BTr>
                <BTr>
                  <BTd class="fw-bold">OS</BTd>
                  <BTd>{{ deviceStore.currentDevice.os }}</BTd>
                </BTr>
                <BTr>
                  <BTd class="fw-bold">Model</BTd>
                  <BTd>{{ deviceStore.currentDevice.modelName }}</BTd>
                </BTr>
              </BTbody>
            </BTableSimple>
          </BCard>
        </BCol>

        <BCol cols="12" md="4">
          <BCard header="Bruger" class="mb-3">
            <p><strong>AUID:</strong> {{ deviceStore.currentDevice.auid }}</p>
            <p><strong>Navn:</strong> {{ deviceStore.currentDevice.name }}</p>
            <p><strong>Email:</strong> {{ deviceStore.currentDevice.userEmail }}</p>
            <p><strong>Afdeling:</strong> {{ deviceStore.currentDevice.department }}</p>
          </BCard>

          <BCard header="Handlinger">
            <BDropdown text="Skift status" variant="outline-primary" class="w-100">
              <BDropdownItem @click="deviceStore.updateStatus(deviceStore.currentDevice.id, 'Aktiv')">Aktiv</BDropdownItem>
              <BDropdownItem @click="deviceStore.updateStatus(deviceStore.currentDevice.id, 'Inaktiv')">Inaktiv</BDropdownItem>
              <BDropdownItem @click="deviceStore.updateStatus(deviceStore.currentDevice.id, 'Skrotkassen')">Skrotkassen</BDropdownItem>
              <BDropdownItem @click="deviceStore.updateStatus(deviceStore.currentDevice.id, 'TilRefurb')">Til Refurb</BDropdownItem>
            </BDropdown>
          </BCard>
        </BCol>
      </BRow>
    </template>
  </div>
</template>