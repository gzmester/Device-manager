<script setup>
import { ref, onMounted } from 'vue'
import { useDeviceStore } from '@/stores/devices'
import PageHeader from '../components/PageHeader.vue'
import { BInputGroup, BFormInput, BButton, BSpinner, BAlert, BTable, BCard, BDropdown, BDropdownForm, BFormGroup, BFormCheckboxGroup } from 'bootstrap-vue-next'

const deviceStore = useDeviceStore()
const searchQuery = ref('')
const selectedStatuses = ref([])
const selectedTypes = ref([])
const dateFrom = ref('')
const dateTo = ref('')

//Fix hardcoded
const statusOptions = [ 
  {text: 'Aktiv', value: 'aktiv'},
  {text: 'Til Refurb', value: 'refurb'},
  {text: 'Afhentet af Refurb', value: 'afhentetrefurb'},
  {text: 'Brugt Lager', value: 'brugtlager'},
  {text: 'User Inaktiv', value: 'userinaktiv'},
  {text: 'Reservedele', value: 'reservedele'},
  {text: 'Tyveri', value: 'tyveri'}
]

const typeOptions = [ 
  {text: 'Mac', value: 'mac'},
  {text: 'Windows', value: 'windows'},
  {text: 'Computer', value: 'computer'},
  {text: 'Android Phone', value: 'androidphone'},
  {text: 'Android Tablet', value: 'androidtablet'},
  {text: 'Android', value: 'android'},
  {text: 'IPhone', value: 'iphone'},
  {text: 'IPad', value: 'ipad'},
  {text: 'Phone', value: 'phone'}
]

onMounted(() => {
  // TODO: Hent alle enheder ved mount
  // deviceStore.search('')
})

function handleSearch() {
  if (searchQuery.value.trim()) {
    deviceStore.search(searchQuery.value.trim())
  }
}

</script>

<template>
  <PageHeader
    title="Enheder - under udvikling"
    subtitle="Oversigt over alle registrerede enheder" />
  
  <div class="device-side-wrapper">
    <div class="content-wrapper">
      <div class="search-area-wrapper">
        <div class="searchbar">
          <BFormInput class="searchfield"
          v-model="searchQuery"
          placeholder="Søg på hostname, serienummer, AUID, navn, afdeling..."
          @keyup.enter="handleSearch"
          />
          <i class="search-icon bi bi-search"></i>
        </div>

        <BButton class="create-device">Ny Enhed</BButton>

        <BDropdown
          text="Filter"
          auto-close="outside"
          class=" dropdown-button">
          <BDropdownForm class="dropdown-form ">
            <div class="filter-columns">
              <BFormGroup class="status-form-group" label="Status">
                <BFormCheckboxGroup
                  id="checkbox-status-1"
                  v-model="selectedStatuses"
                  :options="statusOptions"
                  stacked
                  name="statusses" />
              </BFormGroup>

              <BFormGroup class="type-form-group" label="Type">
                <BFormCheckboxGroup
                  id="checkbox-type-1"
                  v-model="selectedTypes"
                  :options="typeOptions"
                  stacked
                  name="types" />
              </BFormGroup>
            </div>
            <div class="devider"></div>
            <BFormGroup label="Dato">
                <div class="date-fields">
                  <p class="date-from">Fra</p>
                  <BFormInput type="date" v-model="dateFrom" />
                  <p class="date-to">Til</p>
                  <BFormInput type="date" v-model="dateTo" /> 
                </div>
              </BFormGroup>
          </BDropdownForm>
        </BDropdown>

        <BButton class="scan-button" variant="outline-secondary" to="/scanner">📷 Scan</BButton>
      </div>
  
      <BSpinner v-if="deviceStore.loading" class=" loading-spinner d-block mx-auto" />
  
      <BAlert class="alert" v-else-if="deviceStore.error" variant="danger" :model-value="true">
        {{ deviceStore.error }}
      </BAlert>
  
      <div class="table-wrapper">
        <BTable class="table" thead-class="table-head"
          :items="deviceStore.devices"
          :fields="[
            { key: 'hostname', label: 'Hostname' },
            { key: 'serialNumber', label: 'Serienummer' },
            { key: 'model', label: 'Model' },
            { key: 'category', label: 'Kategori' },
            { key: 'status', label: 'Status' },
            { key: 'name', label: 'Bruger' },
            { key: 'department', label: 'Afdeling' },
            { key: 'dato', label: 'Dato'}
          ]"
          hover
          responsive
          @row-clicked="(item) => $router.push(`/devices/${item.id}`)"
        />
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

  .search-area-wrapper {
    display: flex;
    margin: 20px 20px;
    gap: 1rem;
    align-items: center;
  }

  .searchbar {
    flex: 1;
    position: relative;
  }

  .searchfield {
    padding-left: 2.5rem;
  }
  
  .search-icon {
    position: absolute;
    left: 12px;
    top: 50%;
    transform: translateY(-50%);
    pointer-events: none;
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

  .filter-columns {
    display: flex;
    gap: 2rem;
  }

  .date-fields {
    display: flex;
    gap: 2rem;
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

  .devider {
    border-bottom: 1px solid rgba(222, 226, 230);
    padding-top: 15px;
    margin-bottom: 15px;
  }

  .table-wrapper {
    border: 1px solid rgba(222, 226, 230);
    border-radius: 10px;
    overflow: hidden;
    margin: 20px 20px;
  }

  :deep(.table-head th) {
    background-color: rgba(0, 37, 70);
    color: white;
    padding-left: 20px;
  }

  :deep(table) {
    table-layout: fixed;
  }
</style>