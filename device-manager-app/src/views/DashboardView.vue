<script setup>
import { useAuthStore } from '@/stores/auth'
import DataConsistencyBanner from '../components/DashboardComponents/DataConsistencyBanner.vue';
import DeviceTypeChart from '../components/DashboardComponents/DeviceTypeChart.vue';
import FilterBar from '../components/DashboardComponents/FilterBar.vue';
import GraphCard from '../components/DashboardComponents/GraphCard.vue';
import KpiCard from '../components/DashboardComponents/KpiCard.vue';
import StatusDonutChart from '../components/DashboardComponents/StatusDonutChart.vue';
import VerticalBarChart from '../components/DashboardComponents/VerticalBarChart.vue';

const authStore = useAuthStore()

//Fix hardcoded data
const kpis = [
  { label: 'Enheder i alt', value: 5000, icon: 'bi-laptop', subtext: '+8 siden sidste måned'},
  { label: 'Aktive enheder', value: 4000, icon: 'bi-check-circle', subtext: '1000 enheder ikke i drift' },
  { label: 'Datainkonsistens', value: 12, icon: 'bi-exclamation-triangle', subtext: 'Manglende serienr. eller ejer' },
  { label: 'Refurb', value: 14, icon: 'bi-arrow-repeat', subtext: '6 klar til genudlevering' },
]


</script>

<template>
  <div class="dashboard-view">
    <header class="d-flex justify-content-between align-items-start mb-4">
      <div>
        <h2>Analyse</h2>
        <p class="text-secondary">Overblik over enhedsbestand, fordeling og datakvalitet</p>
      </div>
      <div class="d-flex gap-3">
        <i class="bi bi-bell fs-5"></i>
        <i class="bi bi-person-circle fs-5"></i>
      </div>
    </header>

    <!-- Kpi Kort -->
    <BRow class="g-3 mb-4">
      <BCol v-for="kpi in kpis" :key="kpi.label" :md="3">
        <KpiCard v-bind="kpi" />
      </BCol>  
    </BRow>
  

    <!-- Grafer: 2 pr. række -->
    <BRow class="g-3">
      <BCol :md="6">

      </BCol>
      <BCol :md="6">

      </BCol>
      <BCol :md="6">

      </BCol>
      <BCol :md="6">

      </BCol>
    </BRow>
  </div>

</template>