<script setup>
import { useAuthStore } from '@/stores/auth'
import DataConsistencyBanner from '../components/DashboardComponents/DataConsistencyBanner.vue';
import DeviceTypeChart from '../components/DashboardComponents/DeviceTypeChart.vue';
import FilterBar from '../components/DashboardComponents/FilterBar.vue';
import GraphCard from '../components/DashboardComponents/GraphCard.vue';
import KpiCard from '../components/DashboardComponents/KpiCard.vue';
import StatusDonutChart from '../components/DashboardComponents/StatusDonutChart.vue';
import VerticalBarChart from '../components/DashboardComponents/VerticalBarChart.vue';
import DashboardCard from '../components/DashboardComponents/DashboardCard.vue';
import { BRow, BCol } from 'bootstrap-vue-next'

const authStore = useAuthStore()

//Fix hardcoded data
const kpis = [
  { label: 'Enheder i alt', value: 5000, icon: 'bi-laptop', subtext: '+8 siden sidste måned', iconBg: '#eef2fb', iconColor: '#7184b7' },
  { label: 'Aktive enheder', value: 4000, icon: 'bi-check-circle', subtext: '1000 enheder ikke i drift', iconBg: '#e9f9ef', iconColor: '#22c55e' },
  { label: 'Datainkonsistens', value: 12, icon: 'bi-exclamation-triangle', subtext: 'Manglende serienr. eller ejer', iconBg: '#fef3e2', iconColor: '#dd8218' },
  { label: 'Refurb', value: 14, icon: 'bi-arrow-repeat', subtext: '6 klar til genudlevering', iconBg: '#f4eefe', iconColor: '#8b51ef' },
]


</script>

<template>
  <div class="dashboard-view">
    <header class="dashboard-header d-flex justify-content-between align-items-start ">
      <div>
        <h4 class="header-titel">Analyse</h4>
        <p class="header-subtext text-secondary">Overblik over enhedsbestand, fordeling og datakvalitet</p>
      </div>
      <div class="d-flex gap-3">
        <i class="bi bi-bell fs-5 text-secondary"></i>
        <i class="bi bi-person-circle fs-5 text-secondary"></i>
      </div>
    </header>

    <div class="dashboard-content">

      <div class="dashboard-filter">
        <FilterBar />
      </div>

      <!-- Kpi Kort -->
      <BRow class="g-3 mb-4">
        <BCol v-for="kpi in kpis" :key="kpi.label" :md="3">
          <KpiCard v-bind="kpi" />
        </BCol>  
      </BRow>
    
  
      <!-- Grafer: 2 pr. række -->
      <BRow class="g-3">
        <BCol :md="6">
          <DashboardCard title="Enhedstyper" link="5000">
            <DeviceTypeChart />
          </DashboardCard>
        </BCol>
        <BCol :md="6">
          <DashboardCard title="Fordeling pr. afdeling" link="5 afdelinger">
            <VerticalBarChart />
          </DashboardCard>
        </BCol>
        <BCol :md="6">
          <DashboardCard title="Status" link="Hele bestanden">
            <StatusDonutChart />
          </DashboardCard>
        </BCol>
        <BCol :md="6">
          <DashboardCard title="Alderfordeling">
            <VerticalBarChart />
          </DashboardCard>
        </BCol>
      </BRow>

      <div class="dataquality">
        <DataConsistencyBanner />
      </div>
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
    min-height: 100vh;
    margin-left: -1.5rem;
    margin-right: -1.5rem;
    padding-left: 1.5rem;
    padding-right: 1.5rem;
    padding-top: 1px;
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