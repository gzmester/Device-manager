<script setup>
import { ref, computed, onMounted } from 'vue'
import { BRow, BCol } from 'bootstrap-vue-next'
import { reportApi } from '../api/reports'
import PageHeader from '../components/PageHeader.vue'
import KpiCard from '../components/DashboardComponents/KpiCard.vue'
import DashboardCard from '../components/DashboardComponents/DashboardCard.vue'
import ReportFilterBar from '../components/ReportsComponents/ReportFilterBar.vue'
import ReportCard from '../components/ReportsComponents/ReportCard.vue'
import ReportTypeList from '../components/ReportsComponents/ReportTypeList.vue'

// ═══════════════════════════════════════════════════════════
// RAPPORTTYPER — alle de afvigelser systemet kan rapportere.
// Senere kan en agent scanne efter dem løbende.
// ═══════════════════════════════════════════════════════════
const reportTypes = [
  // Udlån
  { key: 'inactive-loaned',   category: 'Udlån',        icon: 'bi-moon',               title: 'Inaktiv, men udlånt',           description: 'Udlånt enhed uden aktivitet i lang tid' },
  { key: 'frequent-swaps',    category: 'Udlån',        icon: 'bi-arrow-left-right',   title: 'Hyppige ind- og udleveringer',  description: 'Mange returneringer på kort tid, mulig defekt' },
  { key: 'overdue',           category: 'Udlån',        icon: 'bi-calendar-x',         title: 'Overskredet afleveringsfrist',  description: 'Lånet er ikke afleveret til tiden' },
  { key: 'former-employee',   category: 'Udlån',        icon: 'bi-person-x',           title: 'Fratrådt medarbejder har enhed', description: 'Ejeren er stoppet, men enheden er ikke returneret' },
  { key: 'many-devices',      category: 'Udlån',        icon: 'bi-people',             title: 'Mange enheder på én person',    description: 'Usædvanligt mange aktive enheder samtidig' },
  // Drift
  { key: 'long-repair',       category: 'Drift',        icon: 'bi-tools',              title: 'Længe i reparation',            description: 'Enheden har stået i Reparation længere end normalt' },
  { key: 'low-stock',         category: 'Drift',        icon: 'bi-box',                title: 'Lav reservebeholdning',         description: 'Få enheder på lager af en bestemt type' },
  // Livscyklus
  { key: 'warranty',          category: 'Livscyklus',   icon: 'bi-shield-exclamation', title: 'Garanti udløber snart',         description: 'Garantien udløber inden for 30 dage' },
  { key: 'end-of-life',       category: 'Livscyklus',   icon: 'bi-hourglass-bottom',   title: 'Over forventet levetid',        description: 'Enheden er ældre end anbefalet levetid' },
  { key: 'idle-stock',        category: 'Livscyklus',   icon: 'bi-box-seam',           title: 'Længe på lager',                description: 'Enheden har ligget ubrugt på lager længe' },
  // Sikkerhed
  { key: 'not-synced',        category: 'Sikkerhed',    icon: 'bi-cloud-slash',        title: 'Ikke set i Intune',             description: 'Enheden har ikke synkroniseret i lang tid' },
  // Datakvalitet
  { key: 'data-quality',      category: 'Datakvalitet', icon: 'bi-exclamation-triangle', title: 'Manglende eller dublet data', description: 'Fx manglende serienr., ejer eller dublet hostname' },
]

// ═══════════════════════════════════════════════════════════
// DATA — beregnes af API'et ud fra itreg (kun læsning)
// ═══════════════════════════════════════════════════════════
const reports = ref([])
const loading = ref(true)
const error = ref(null)

function formatDetected(value) {
  return new Date(value).toLocaleString('da-DK', { dateStyle: 'short', timeStyle: 'short' })
}

async function loadReports() {
  loading.value = true
  error.value = null
  try {
    const data = await reportApi.getAll()
    reports.value = data.map(r => ({ ...r, detected: formatDetected(r.detectedAt) }))
  } catch (err) {
    error.value = err.response?.data?.error || 'Kunne ikke hente rapporter'
  } finally {
    loading.value = false
  }
}

onMounted(loadReports)

// ═══════════════════════════════════════════════════════════
// FILTRE
// ═══════════════════════════════════════════════════════════
const categories = [...new Set(reportTypes.map(t => t.category))]
const selectedCategory = ref('Alle')
const selectedSeverity = ref('Alle')
const selectedStatus = ref('Alle')

function getType(key) {
  return reportTypes.find(t => t.key === key)
}

const filteredReports = computed(() =>
  reports.value.filter(r =>
    (selectedCategory.value === 'Alle' || getType(r.type).category === selectedCategory.value) &&
    (selectedSeverity.value === 'Alle' || r.severity === selectedSeverity.value) &&
    (selectedStatus.value === 'Alle' || r.status === selectedStatus.value)
  )
)

// ═══════════════════════════════════════════════════════════
// KPI'ER — beregnes ud fra rapporterne
// ═══════════════════════════════════════════════════════════
const openReports = computed(() => reports.value.filter(r => r.status !== 'Løst'))

const kpis = computed(() => [
  { label: 'Åbne rapporter',   value: openReports.value.length, icon: 'bi-flag',                 subtext: 'Kræver opmærksomhed',  iconBg: '#eef2fb', iconColor: '#7184b7' },
  { label: 'Kritiske',         value: openReports.value.filter(r => r.severity === 'Kritisk').length, icon: 'bi-exclamation-octagon', subtext: 'Bør håndteres i dag', iconBg: '#fdecec', iconColor: '#ef4444' },
  { label: 'Under behandling', value: reports.value.filter(r => r.status === 'Under behandling').length, icon: 'bi-hourglass-split', subtext: 'Nogen er i gang', iconBg: '#f4eefe', iconColor: '#8b51ef' },
  { label: 'Løst',             value: reports.value.filter(r => r.status === 'Løst').length, icon: 'bi-check-circle',         subtext: 'Seneste 30 dage',      iconBg: '#e9f9ef', iconColor: '#22c55e' },
])

// Rapporttyper med antal åbne rapporter (til kortet i højre side)
const typesWithCount = computed(() =>
  reportTypes.map(t => ({
    ...t,
    openCount: openReports.value.filter(r => r.type === t.key).length
  }))
)

// "Løst" gemmes kun i browseren indtil siden genindlæses — databasen ændres ikke
function resolveReport(id) {
  const report = reports.value.find(r => r.id === id)
  report.status = 'Løst'
}
</script>

<template>
  <div class="reports-view">
    <PageHeader
      title="Reports"
      subtitle="Afvigelser og opmærksomhedspunkter i enhedsbestanden" />

    <div class="reports-content">

      <ReportFilterBar
        v-model:category="selectedCategory"
        v-model:severity="selectedSeverity"
        v-model:status="selectedStatus"
        :categories="categories"
        :shown="filteredReports.length"
        :total="reports.length"
      />

      <!-- KPI-kort -->
      <BRow class="g-3 mb-4">
        <BCol v-for="kpi in kpis" :key="kpi.label" :md="3">
          <KpiCard v-bind="kpi" />
        </BCol>
      </BRow>

      <BRow class="g-3">
        <!-- Rapportliste -->
        <BCol :lg="8">
          <div class="report-list">
            <div v-if="loading" class="empty-state">
              <p>Henter rapporter…</p>
            </div>

            <div v-else-if="error" class="empty-state error-state">
              <i class="bi bi-exclamation-triangle"></i>
              <p>{{ error }}</p>
            </div>

            <template v-else>
            <ReportCard
              v-for="report in filteredReports"
              :key="report.id"
              :report="report"
              :type="getType(report.type)"
              @resolve="resolveReport"
            />

            <div v-if="filteredReports.length === 0" class="empty-state">
              <i class="bi bi-check2-circle"></i>
              <p>Ingen rapporter matcher dit filter</p>
            </div>
            </template>
          </div>
        </BCol>

        <!-- Oversigt over rapporttyper -->
        <BCol :lg="4">
          <div class="types-sidebar">
            <DashboardCard title="Rapporttyper" :link="`${reportTypes.length} typer`">
              <ReportTypeList :types="typesWithCount" />
            </DashboardCard>
          </div>
        </BCol>
      </BRow>

    </div>
  </div>
</template>

<style scoped>
  /* Samme baggrund og afstande som DashboardView */
  .reports-content {
    background-color: #f4f6fa;
    min-height: 100vh;
    margin-left: -1.5rem;
    margin-right: -1.5rem;
    padding-left: 1.5rem;
    padding-right: 1.5rem;
    padding-top: 1px;
    padding-bottom: 20px;
  }

  .report-list {
    display: flex;
    flex-direction: column;
    gap: 12px;
  }

  /* Kortet følger med ned, når man scroller i listen */
  .types-sidebar {
    position: sticky;
    top: 20px;
  }

  .empty-state {
    background: white;
    border-radius: 10px;
    padding: 40px 20px;
    box-shadow: 0 1px 3px rgba(0,0,0,0.08);
    text-align: center;
    color: #888;
  }

  .empty-state i {
    font-size: 2rem;
    color: #22c55e;
  }

  .error-state i {
    color: #ef4444;
  }

  .empty-state p {
    margin: 8px 0 0;
  }
</style>
