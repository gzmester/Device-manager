<script setup>
import { computed, onMounted, ref } from 'vue'
import { useAuthStore } from '@/stores/auth'
import { useDeviceStore } from '@/stores/devices'
import DataConsistencyBanner from '../components/DashboardComponents/DataConsistencyBanner.vue';
import DeviceTypeChart from '../components/DashboardComponents/DeviceTypeChart.vue';
import FilterBar from '../components/DashboardComponents/FilterBar.vue';
import GraphCard from '../components/DashboardComponents/GraphCard.vue';
import KpiCard from '../components/DashboardComponents/KpiCard.vue';
import StatusDonutChart from '../components/DashboardComponents/StatusDonutChart.vue';
import DashboardCard from '../components/DashboardComponents/DashboardCard.vue';
import DataFlagsModal from '../components/DashboardComponents/DataFlagsModal.vue';
import PageHeader from '../components/PageHeader.vue';
import AgeChart from '../components/DashboardComponents/AgeChart.vue';
import { BRow, BCol } from 'bootstrap-vue-next'
import { currentAssignment } from '../utils/devices.js';
import { daysSince } from '../utils/devices.js';
import { currentStatusLog } from '../utils/devices.js';
import DepartmentChart from '../components/DashboardComponents/DepartmentChart.vue';

const authStore = useAuthStore()
const deviceStore = useDeviceStore()

const showFlags = ref(false)
const selectedDepartmentId = ref(null)
const selectedCategoryId = ref(null)

// Hver enhed tæller i sin værste farve, så røde og gule tilsammen giver totalen
const flagKpi = computed(() => {
  // "…" og "–" i stedet for 0, som ville ligne, at alt er fint
  if (deviceStore.deviceLoading) return { value: '…', subtext: 'Henter advarsler' }
  if (deviceStore.deviceError) return { value: '–', subtext: 'Kunne ikke hente advarsler' }

  const flagged = deviceStore.flaggedDevices
  const red = flagged.filter(item => item.severity === 'danger').length
  return { value: flagged.length, subtext: `${red} røde · ${flagged.length - red} gule` }
})

//Fix hardcoded data
const kpis = computed(() => [
  { label: 'Enheder i alt', value: filteredDevices.value.length, icon: 'bi-laptop', subtext: `+${newLastMonth.value} siden sidste måned`, iconBg: '#eef2fb', iconColor: '#7184b7' },
  { label: 'Aktive enheder', value: currentlyActive.value, icon: 'bi-check-circle', subtext: `${notActive.value} enheder ikke aktive`, iconBg: '#e9f9ef', iconColor: '#22c55e' },
  { label: 'Datainkonsistens', ...flagKpi.value, icon: 'bi-exclamation-triangle', iconBg: '#fef3e2', iconColor: '#dd8218', clickable: true },
  { label: 'Refurb', value: atRefurb.value, icon: 'bi-arrow-repeat', subtext: `${readyToUse.value} klar til genudlevering`, iconBg: '#f4eefe', iconColor: '#8b51ef' },
])

const newLastMonth = computed (() => 
  filteredDevices.value.filter(device => {
    const days = daysSince(device.createdDate)
    return days !== null && days <= 30
  }).length
)

const currentlyActive = computed(() => 
  filteredDevices.value.filter(device => 
    currentStatusLog(device)?.status?.name === "Aktiv"
  ).length
)

const notActive = computed(() => 
  filteredDevices.value.filter(device => 
    currentStatusLog(device)?.status?.name !== "Aktiv"
  ).length
)

const atRefurb = computed(() => 
  filteredDevices.value.filter(device => 
    currentStatusLog(device)?.status?.name === "Til_Refurb" || currentStatusLog(device)?.status?.name === "Afhentet_af_Refurb"
  ).length
)

const readyToUse = computed(() => 
filteredDevices.value.filter(device => 
  currentStatusLog(device)?.status?.name === "Brugt_lager"
  ).length
)

onMounted(async() => {
  await deviceStore.fetchAllDevices()
  await deviceStore.fetchCategories()
  await deviceStore.fetchDepartments()
})

const filteredDevices = computed (() => 
  deviceStore.allDevices.filter(device => (selectedCategoryId.value === null ||device.categoryId === selectedCategoryId.value) && 
  (selectedDepartmentId.value === null || currentAssignment(device)?.departmentId === selectedDepartmentId.value))
)

const filteredDepartments = computed (() => {
  const departmentIds = (filteredDevices.value ?? [])
        .map(device => currentAssignment(device)?.departmentId)
        .filter(departmentId => departmentId !== undefined)

      return new Set(departmentIds).size
}
)

const shownCount = computed (() => filteredDevices.value.length)
const totalCount = computed (() => deviceStore.allDevices.length)

const filterText = computed(() => {
  const department =  deviceStore.departments.find(d => d.id === selectedDepartmentId.value)?.name
  const category = deviceStore.categories.find(c => c.id === selectedCategoryId.value)?.name

  return [department, category].filter(Boolean).join(' . ') || 'Hele bestanden'
})

const devicesWithNoAge = computed (() => {
  const currentlyNullCount = filteredDevices.value.filter(d => daysSince(d.bssDate) === null).length

  return currentlyNullCount
})

</script>

<template>
  <div class="dashboard-view">
    <PageHeader
      title="Analyse"
      subtitle="Overblik over enhedsbestand, fordeling og datakvalitet" />

    <div class="dashboard-content">
      <div class="dashboard-filter">
        <FilterBar 
        :categories="deviceStore.categories" 
        :departments="deviceStore.departments" 
        :shownCount="shownCount"
        :totalCount="totalCount"
        v-model:departmentId="selectedDepartmentId" 
        v-model:categoryId="selectedCategoryId"
        />
      </div>

      <!-- Kpi Kort -->
      <BRow class="g-3 mb-3">
        <BCol v-for="kpi in kpis" :key="kpi.label" :md="3">
          <KpiCard v-bind="kpi" @click="showFlags = !!kpi.clickable" />
        </BCol>
      </BRow>

      <DataFlagsModal
        v-model="showFlags"
        :items="deviceStore.flaggedDevices"
        :loading="deviceStore.deviceLoading"
        :error="deviceStore.deviceError"
        @retry="deviceStore.fetchAllDevices"
      />
    
  
      <!-- Grafer: 2 pr. række -->
      <BRow class="g-3 graph-row">
        <BCol :md="6" class="graph-col">
          <DashboardCard title="Enhedstyper" :link="filteredDevices.length" >
            <DeviceTypeChart :devices="filteredDevices" />
          </DashboardCard>
        </BCol>
        <BCol :md="6" class="graph-col">
          <DashboardCard title="Fordeling pr. afdeling" :link="`${filteredDepartments} afdelinger`">
            <DepartmentChart :devices="filteredDevices" :departments="deviceStore.departments"/>
          </DashboardCard>
        </BCol>
        <BCol :md="6" class="graph-col">
          <DashboardCard title="Status" :link="filterText">
            <StatusDonutChart :devices="filteredDevices" />
          </DashboardCard>
        </BCol>
        <BCol :md="6" class="graph-col">
          <DashboardCard title="Alderfordeling" :link="`${devicesWithNoAge} uden dato`">
            <AgeChart :devices="filteredDevices"/>
          </DashboardCard>
        </BCol>
      </BRow>
    </div>
  </div>

</template>

<style scoped>
  .dashboard-header {
    background-color: white;
    margin-top: -1.5rem;
    padding-top: 1rem;
    padding-bottom: 0.75rem;
  }

  .dashboard-content {
    background-color: #f4f6fa;
    /* Matcher BContainer fluid's padding (0.75rem), så den grå baggrund går ud til kanten uden at stikke udenfor */
    margin-left: -0.75rem;
    margin-right: -0.75rem;
    padding-left: 0.75rem;
    padding-right: 0.75rem;
    padding-top: 1px;
    padding-bottom: 1rem;
  }

  /* Mere kompakte kort og filter kun på denne side (komponenterne deles med andre views) */
  .dashboard-content :deep(.filter-wrap) {
    margin: 12px 0;
  }

  .dashboard-content :deep(.kpi-card) {
    padding: 14px 16px;
  }

  .dashboard-content :deep(.dashboard-card) {
    padding: 16px;
  }

  .dashboard-content :deep(.dashboard-card-header) {
    margin-bottom: 8px;
  }

  /* Små skærme: fast grafhøjde, siden må scrolle */
  .graph-col {
    height: 300px;
  }

  /* Store skærme (fx 1920x1080): alt skal passe på én skærm uden scroll */
  @media (min-width: 1200px) and (min-height: 850px) {
    .dashboard-view {
      /* App.vue's mt-4 (1.5rem) trækkes fra, så bunden flugter med skærmen */
      height: calc(100vh - 1.5rem);
      display: flex;
      flex-direction: column;
    }

    .dashboard-content {
      flex: 1;
      min-height: 0;
      display: flex;
      flex-direction: column;
    }

    .graph-row {
      flex: 1;
      min-height: 0;
    }

    /* To rækker deler højden; gutter-y trækkes fra pga. Bootstraps margin-top på kolonnerne */
    .graph-col {
      height: calc(50% - var(--bs-gutter-y));
    }
  }

  .header-titel {
    font-weight: 700;
    margin: 0;
  }

  .header-subtext {
    font-size: 0.85rem;
    margin: 2px 0 0;
  }

  .dataquality {
    padding: 20px 0;
  }
</style>