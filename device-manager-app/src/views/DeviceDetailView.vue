<script setup>
import { computed, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useDeviceStore } from '@/stores/devices'
import { flagsForDevice } from '@/utils/deviceFlags'
import PageHeader from '../components/PageHeader.vue'
import DeviceMasterData from '../components/DeviceDetailComponents/DeviceMasterData.vue'
import DeviceOwnerCard from '../components/DeviceDetailComponents/DeviceOwnerCard.vue'
import DeviceTimeline from '../components/DeviceDetailComponents/DeviceTimeline.vue'
import DeviceFlags from '../components/DeviceDetailComponents/DeviceFlags.vue'
import DeviceKpis from '../components/DeviceDetailComponents/DeviceKpis.vue'
import DeviceStatusSelect from '../components/DeviceDetailComponents/DeviceStatusSelect.vue'
import { BButton, BSpinner, BAlert, BRow, BCol } from 'bootstrap-vue-next'

const route = useRoute()
const router = useRouter()
const deviceStore = useDeviceStore()

const deviceId = computed(() => Number(route.params.id))
const invalidId = computed(() => !Number.isInteger(deviceId.value) || deviceId.value <= 0)
const notFound = computed(() => invalidId.value || deviceStore.detailNotFound)

const device = computed(() => deviceStore.currentDevice)
const flags = computed(() => flagsForDevice(device.value))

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
      <DeviceStatusSelect :device="device" />
      <DeviceFlags :device="device" :flags="flags" />
    </template>
  </PageHeader>

  <div class="content-wrapper">
    <BButton variant="primary" class="back-button" @click="goBack">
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

    <template v-else-if="device">
      <DeviceKpis :device="device" class="detail-content" />

      <BRow class="detail-content">
        <BCol cols="12" md="8">
          <DeviceMasterData :device="device" />
        </BCol>

        <BCol cols="12" md="4">
          <DeviceOwnerCard :device="device" :departments="deviceStore.departments" />
          <DeviceTimeline :device="device" />
        </BCol>
      </BRow>
    </template>
  </div>
</template>

<style scoped>
  .content-wrapper {
    /* Samme blå som overskriften i enhedstabellen */
    --detail-blue: rgb(0, 37, 70);
    --detail-blue-hover: rgb(0, 58, 107);
    background-color: #f4f6fa;
    min-height: 100vh;
    margin-left: -1.5rem;
    margin-right: -1.5rem;
    padding-left: 1.5rem;
    padding-right: 1.5rem;
    padding-top: 1px;
  }

  .back-button {
    --bs-btn-color: white;
    --bs-btn-bg: var(--detail-blue);
    --bs-btn-border-color: var(--detail-blue);
    --bs-btn-hover-color: white;
    --bs-btn-hover-bg: var(--detail-blue-hover);
    --bs-btn-hover-border-color: var(--detail-blue-hover);
    --bs-btn-active-color: white;
    --bs-btn-active-bg: var(--detail-blue-hover);
    --bs-btn-active-border-color: var(--detail-blue-hover);
    margin: 20px 20px;
  }

  :deep(.card) {
    border-radius: 10px;
    overflow: hidden;
  }

  :deep(.card-header) {
    background-color: var(--detail-blue);
    color: white;
  }

  .detail-alert,
  .detail-content {
    margin: 0 20px;
  }
</style>
