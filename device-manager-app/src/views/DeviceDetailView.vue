<script setup>
import { computed, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useDeviceStore } from '@/stores/devices'
import { currentStatusLog } from '@/utils/devices'
import PageHeader from '../components/PageHeader.vue'
import StatusBadge from '../components/StatusBadge.vue'
import DeviceMasterData from '../components/DeviceDetailComponents/DeviceMasterData.vue'
import DeviceOwnerCard from '../components/DeviceDetailComponents/DeviceOwnerCard.vue'
import DeviceTimeline from '../components/DeviceDetailComponents/DeviceTimeline.vue'
import { BButton, BSpinner, BAlert, BRow, BCol, BBadge } from 'bootstrap-vue-next'

const route = useRoute()
const router = useRouter()
const deviceStore = useDeviceStore()

const deviceId = computed(() => Number(route.params.id))
const invalidId = computed(() => !Number.isInteger(deviceId.value) || deviceId.value <= 0)
const notFound = computed(() => invalidId.value || deviceStore.detailNotFound)

// Normaliseret model: status er seneste post i statusloggen
const device = computed(() => deviceStore.currentDevice)
const currentStatus = computed(() => currentStatusLog(device.value)?.status?.name)

const title = computed(() => device.value?.modelName || device.value?.hostname || 'Enhed')

function load() {
  if (invalidId.value) return
  deviceStore.fetchById(deviceId.value)
  if (deviceStore.departments.length === 0) {
    deviceStore.fetchDepartments()
  }
}

// Gå tilbage til siden man kom fra (fx Users); ellers til enhedslisten
function goBack() {
  if (window.history.state?.back) router.back()
  else router.push('/devices')
}

// Watch i stedet for onMounted, så /devices/1 → /devices/2 også henter
watch(() => route.params.id, load, { immediate: true })
</script>

<template>
  <PageHeader :title="title" :subtitle="device?.serialNumber || ''">
    <template v-if="device">
      <StatusBadge v-if="currentStatus" :status="currentStatus" />
      <BBadge v-else variant="secondary">Ingen status</BBadge>
    </template>
  </PageHeader>

  <div class="content-wrapper">
    <BButton variant="outline-secondary" class="back-button" @click="goBack">
      ← Tilbage
    </BButton>

    <BSpinner v-if="deviceStore.detailLoading" class="d-block mx-auto" />

    <BAlert v-else-if="notFound" variant="warning" :model-value="true" class="detail-alert">
      Enheden med id {{ route.params.id }} blev ikke fundet.
      <BButton variant="outline-secondary" size="sm" class="ms-2" to="/devices">Til enhedslisten</BButton>
    </BAlert>

    <BAlert v-else-if="deviceStore.detailError" variant="danger" :model-value="true" class="detail-alert">
      {{ deviceStore.detailError }}
    </BAlert>

    <BRow v-else-if="device" class="detail-content">
      <BCol cols="12" md="8">
        <DeviceMasterData :device="device" />
      </BCol>

      <BCol cols="12" md="4">
        <DeviceOwnerCard :device="device" :departments="deviceStore.departments" />
        <DeviceTimeline :device="device" />
      </BCol>
    </BRow>
  </div>
</template>

<style scoped>
  .content-wrapper {
    background-color: #f4f6fa;
    min-height: 100vh;
    margin-left: -1.5rem;
    margin-right: -1.5rem;
    padding-left: 1.5rem;
    padding-right: 1.5rem;
    padding-top: 1px;
  }

  .back-button {
    margin: 20px 20px;
  }

  .detail-alert,
  .detail-content {
    margin: 0 20px;
  }
</style>
