<script setup>
import { ref, onMounted } from 'vue'
import { useDeviceStore } from '@/stores/devices'
import PageHeader from '../components/PageHeader.vue'
import Filter from '../components/DeviceViewComponents/Filter.vue'
import SearchBar from '../components/DeviceViewComponents/SearchBar.vue'
import Tabel from '../components/DeviceViewComponents/Tabel.vue'
import { BButton, BSpinner, BAlert, BModal } from 'bootstrap-vue-next'
import CreateDeviceModal from '../components/DeviceViewComponents/CreateDeviceModal.vue'
import { usePermissions, LOCKED_MANAGER } from '@/composables/usePermissions'

const deviceStore = useDeviceStore()
const { canEditDevices } = usePermissions()
const searchQuery = ref('')
const selectedStatuses = ref([])
const selectedTypes = ref([])
const dateFrom = ref('')
const dateTo = ref('')
const showCreateModal = ref(false)

onMounted(() => {
  //Hent alle enheder ved mount
  deviceStore.search('')
  deviceStore.fetchItDepartments()
  deviceStore.fetchDepartments()
  deviceStore.fetchOperatingSystems()
  deviceStore.fetchCategories()
})

function handleSearch() {
    deviceStore.search(searchQuery.value.trim())
  
}

function openDeviceModal() {
  showCreateModal.value = true
}

</script>

<template>
  <PageHeader
    title="Enheder - under udvikling"
    subtitle="Oversigt over alle registrerede enheder" />
  
  <div class="device-side-wrapper">
    <div class="content-wrapper">
      <div class="search-area-wrapper">
        <SearchBar v-model="searchQuery" @search="handleSearch"/>

        <span :class="{ 'locked-wrapper': !canEditDevices }" :title="canEditDevices ? null : LOCKED_MANAGER">
          <BButton
            class="create-device"
            :class="{ 'locked-control': !canEditDevices }"
            :disabled="!canEditDevices"
            @click="openDeviceModal">Ny Enhed</BButton>
        </span>

        <CreateDeviceModal v-model="showCreateModal" :itDepartments="deviceStore.itDepartments" :categories="deviceStore.categories" :operatingSystems="deviceStore.operatingSystems">
            
        </CreateDeviceModal>
        

        <Filter 
          v-model:statuses="selectedStatuses"
          v-model:types="selectedTypes"
          v-model:dateFrom="dateFrom"
          v-model:dateTo="dateTo"
        />

        <BButton class="scan-button" variant="outline-secondary" to="/scanner">📷 Scan</BButton>
      </div>
  
      <BSpinner v-if="deviceStore.loading" class=" loading-spinner d-block mx-auto" />
  
      <BAlert class="alert" v-else-if="deviceStore.error" variant="danger" :model-value="true">
        {{ deviceStore.error }}
      </BAlert>

      <Tabel :devices="deviceStore.devices" :itDepartments="deviceStore.itDepartments" :departments="deviceStore.departments"/>

      <div class="pagination-wrapper">
        <BButton
          variant="outline-secondary"
          :disabled="deviceStore.page === 1 || deviceStore.loading"
          @click="deviceStore.goToPage(deviceStore.page - 1)">
          Forrige
        </BButton>
        <span>Side {{ deviceStore.page }}</span>
        <BButton
          variant="outline-secondary"
          :disabled="!deviceStore.hasNextPage || deviceStore.loading"
          @click="deviceStore.goToPage(deviceStore.page + 1)">
          Næste
        </BButton>
      </div>
    </div>
  </div>
</template>

<style scoped>
  .header-wrapper {
    display: flex;
    justify-content: space-between;
    align-items: flex-start;
  }

  .create-device {
    background-color: rgba(0, 37, 70);
  }

  .search-area-wrapper {
    display: flex;
    margin: 20px 20px;
    gap: 1rem;
    align-items: center;
  }

  .text-wrap {
    margin: 10px;
  }

  .device-title {
    font-weight: 700;
    font-size: 40px;
    margin-bottom: -10px;
  }

  .device-title-subtext {
    color: grey;
    padding-top: 10px;
  }

  .buttons-wrap {
    display: flex;
    gap: 1rem;
  }

  .content-wrapper {
    background-color: #f4f6fa;
    min-height: 100vh;
    margin-left: -1.5rem;
    margin-right: -1.5rem;
    padding-left: 1.5rem;
    padding-right: 1.5rem;
    padding-top: 1px;
  }

  .pagination-wrapper {
    display: flex;
    justify-content: center;
    align-items: center;
    gap: 1rem;
    margin: 20px;
  }


</style>