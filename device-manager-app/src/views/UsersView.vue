<script setup>
import { ref, computed, watch, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { BRow, BCol, BAlert, BPagination } from 'bootstrap-vue-next'
import { employeeApi } from '@/api/employees'
import { notify } from '@/composables/useNotify'
import PageHeader from '../components/PageHeader.vue'
import KpiCard from '../components/DashboardComponents/KpiCard.vue'
import UserFilterBar from '../components/UsersViewComponents/UserFilterBar.vue'
import UserTable from '../components/UsersViewComponents/UserTable.vue'
import UserDetailPanel from '../components/UsersViewComponents/UserDetailPanel.vue'

const pageSize = 25

const stats = ref(null)
const result = ref({ items: [], totalCount: 0 })
const loading = ref(false)
const error = ref(null)

// Filtre, side og valgt bruger gemmes i URL'en (?user=...&page=...),
// så "Tilbage" fra en enhed lander samme sted med panelet åbent
const route = useRoute()
const router = useRouter()
const query = route.query

const search = ref(query.search ?? '')
const department = ref(query.department ?? null)
const active = ref(query.active === 'true' ? true : query.active === 'false' ? false : null)
const page = ref(Number(query.page) || 1)

const selectedAuid = ref(query.user ?? null)
const showPanel = ref(!!query.user)

watch([search, department, active, page, showPanel], () => {
  router.replace({
    query: {
      search: search.value.trim() || undefined,
      department: department.value ?? undefined,
      active: active.value ?? undefined,
      page: page.value > 1 ? page.value : undefined,
      user: showPanel.value ? selectedAuid.value : undefined
    }
  })
})

const kpis = computed(() => {
  const s = stats.value
  const pct = (n) => s?.totalEmployees ? Math.round(n / s.totalEmployees * 100) : 0
  return [
    { label: 'Brugere i alt', value: s?.totalEmployees ?? '–', icon: 'bi-people', subtext: `${s?.departments.length ?? 0} afdelinger`, iconBg: '#eef2fb', iconColor: '#7184b7' },
    { label: 'Aktive brugere', value: s?.activeEmployees ?? '–', icon: 'bi-person-check', subtext: `${pct(s?.activeEmployees)}% af alle brugere`, iconBg: '#e9f9ef', iconColor: '#22c55e' },
    { label: 'Flere enheder', value: s?.multiDeviceEmployees ?? '–', icon: 'bi-laptop', subtext: 'Brugere med 2+ enheder', iconBg: '#f4eefe', iconColor: '#8b51ef' },
    { label: 'Inaktive brugere', value: s?.inactiveEmployees ?? '–', icon: 'bi-person-dash', subtext: 'Ingen aktive enheder', iconBg: '#fef3e2', iconColor: '#dd8218' }
  ]
})

async function loadStats() {
  try {
    stats.value = await employeeApi.getStats()
  } catch {
    notify.error('Kunne ikke hente nøgletal')
  }
}

async function loadUsers() {
  loading.value = true
  error.value = null
  try {
    result.value = await employeeApi.search(
      { search: search.value.trim(), department: department.value, active: active.value },
      page.value,
      pageSize
    )
  } catch {
    error.value = 'Kunne ikke hente brugere'
    notify.error(error.value)
  } finally {
    loading.value = false
  }
}

function openUser(user) {
  selectedAuid.value = user.auid
  showPanel.value = true
}

// Søgning venter lidt, så vi ikke kalder API'et for hvert tastetryk
let searchTimer
watch(search, () => {
  clearTimeout(searchTimer)
  searchTimer = setTimeout(() => {
    if (page.value === 1) loadUsers()
    else page.value = 1
  }, 300)
})

watch([department, active], () => {
  if (page.value === 1) loadUsers()
  else page.value = 1
})

watch(page, () => {
  window.scrollTo({ top: 0, behavior: 'smooth' })
  loadUsers()
})

onMounted(() => {
  loadStats()
  loadUsers()
})
</script>

<template>
  <PageHeader
    title="Bruger oversigt"
    subtitle="Samlet oversigt over registrerede brugere" />

  <div class="content-wrapper">
    <UserFilterBar
      v-model:search="search"
      v-model:department="department"
      v-model:active="active"
      :departments="stats?.departments ?? []"
      :shown="result.items.length"
      :total="result.totalCount"
    />

    <!-- Kpi Kort -->
    <BRow class="g-3 mb-4">
      <BCol v-for="kpi in kpis" :key="kpi.label" :md="3">
        <KpiCard v-bind="kpi" />
      </BCol>
    </BRow>

    <BAlert v-if="error" variant="danger" :model-value="true">{{ error }}</BAlert>

    <UserTable :users="result.items" :loading="loading" @select="openUser" />

    <div v-if="result.totalCount > pageSize" class="pagination-wrap">
      <span class="pagination-text">
        Side {{ page }} af {{ result.totalPages }}
      </span>
      <BPagination
        v-model="page"
        :total-rows="result.totalCount"
        :per-page="pageSize"
        size="sm"
        class="mb-0"
      />
    </div>

    <UserDetailPanel v-model:show="showPanel" :auid="selectedAuid" />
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
    padding-bottom: 20px;
  }

  .pagination-wrap {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-top: 16px;
  }

  .pagination-text {
    color: #888;
    font-size: 14px;
  }

  .pagination-wrap :deep(.pagination) {
    --bs-pagination-color: rgb(0, 37, 70);
    --bs-pagination-hover-color: rgb(0, 37, 70);
    --bs-pagination-active-bg: rgb(0, 37, 70);
    --bs-pagination-active-border-color: rgb(0, 37, 70);
    --bs-pagination-focus-box-shadow: none;
  }
</style>
