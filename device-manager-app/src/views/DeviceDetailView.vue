<script setup>
import { computed, onMounted } from 'vue'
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

// Normaliseret model: status er seneste post i statusloggen, bruger er seneste tildeling
const device = computed(() => deviceStore.currentDevice)
const currentStatus = computed(() =>
  [...(device.value?.deviceStatusLogs ?? [])]
    .sort((a, b) => new Date(b.date) - new Date(a.date) || b.id - a.id)[0]?.status?.name
)
const assignedUser = computed(() =>
  [...(device.value?.deviceUsers ?? [])]
    .sort((a, b) => new Date(b.assignedDate) - new Date(a.assignedDate))[0]
)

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

    <template v-else-if="device">
      <h1>{{ device.hostname }}</h1>

      <BRow>
        <BCol cols="12" md="8">
          <BCard header="Enhedsoplysninger" class="mb-3">
            <BTableSimple bordered>
              <BTbody>
                <BTr>
                  <BTd class="fw-bold w-25">Hostname</BTd>
                  <BTd>{{ device.hostname }}</BTd>
                </BTr>
                <BTr>
                  <BTd class="fw-bold">Serienummer</BTd>
                  <BTd>{{ device.serialNumber }}</BTd>
                </BTr>
                <BTr>
                  <BTd class="fw-bold">Status</BTd>
                  <BTd>
                    <BBadge :variant="statusVariant(currentStatus)">
                      {{ statusLabel(currentStatus) }}
                    </BBadge>
                  </BTd>
                </BTr>
                <BTr>
                  <BTd class="fw-bold">Kategori</BTd>
                  <BTd>{{ device.category?.name || "—" }}</BTd>
                </BTr>
                <BTr>
                  <BTd class="fw-bold">OS</BTd>
                  <BTd>{{ device.os?.name || "—" }}</BTd>
                </BTr>
                <BTr>
                  <BTd class="fw-bold">Model</BTd>
                  <BTd>{{ device.modelName || "—" }}</BTd>
                </BTr>
              </BTbody>
            </BTableSimple>
          </BCard>
        </BCol>

        <BCol cols="12" md="4">
          <BCard header="Bruger" class="mb-3">
            <template v-if="assignedUser">
              <p><strong>AUID:</strong> {{ assignedUser.auid }}</p>
              <p><strong>Afdeling:</strong> {{ assignedUser.department?.name || "Ukendt" }}</p>
            </template>
            <p v-else class="text-muted mb-0">Ingen bruger tildelt</p>
          </BCard>

          <BCard header="Handlinger">
            <BDropdown text="Skift status" variant="outline-primary" class="w-100">
              <BDropdownItem
                v-for="status in DEVICE_STATUSES"
                :key="status.value"
                :disabled="status.value === currentStatus"
                @click="deviceStore.updateStatus(device.id, status.value)"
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