<script setup>
import { onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useDeviceStore } from '@/stores/devices'
import { DEVICE_STATUSES, statusVariant, statusLabel } from '@/constants/deviceStatus'
import {
  BButton, BSpinner, BAlert, BRow, BCol, BCard, BBadge,
  BTableSimple, BTbody, BTr, BTd, BDropdown, BDropdownItem
} from 'bootstrap-vue-next'

const route = useRoute()
const router = useRouter()
const deviceStore = useDeviceStore()

// Gå tilbage til siden man kom fra (fx Users); ellers til enhedslisten
function goBack() {
  if (window.history.state?.back) router.back()
  else router.push('/devices')
}

onMounted(() => {
  const id = route.params.id
  if (id) {
    deviceStore.fetchById(parseInt(id))
  }
})
</script>

<template>
  <div>
    <BButton variant="outline-secondary" class="mb-3" @click="goBack">
      ← Tilbage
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
                    <BBadge :variant="statusVariant(deviceStore.currentDevice.status)">
                      {{ statusLabel(deviceStore.currentDevice.status) }}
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
              <BDropdownItem
                v-for="status in DEVICE_STATUSES"
                :key="status.value"
                :disabled="status.value === deviceStore.currentDevice.status"
                @click="deviceStore.updateStatus(deviceStore.currentDevice.id, status.value)"
              >
                {{ status.text }}
              </BDropdownItem>
            </BDropdown>
          </BCard>
        </BCol>
      </BRow>
    </template>
  </div>
</template>