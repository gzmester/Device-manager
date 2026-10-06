<script setup>
import { BDropdown, BDropdownForm, BFormGroup, BFormCheckboxGroup, BFormInput } from 'bootstrap-vue-next';

const selectedStatuses = defineModel('statusses', {default: () => []})
const selectedTypes = defineModel('types', {default: () => []})
const dateFrom = defineModel('dateFrom', {default: ''})
const dateTo = defineModel('dateTo', {default: ''})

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
</script>

<template>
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
</template>

<style scoped>
    .filter-columns {
        display: flex;
        gap: 2rem;
    }

    :deep(.dropdown-toggle) {
    --bs-btn-bg: rgb(0, 37, 70);
    --bs-btn-border-color: rgb(0, 37, 70);
    --bs-btn-hover-bg: rgb(0, 25, 50);
    --bs-btn-hover-border-color: rgb(0, 25, 50);
    --bs-btn-active-bg: rgb(0, 25, 50);
    --bs-btn-active-border-color: rgb(0, 25, 50);
}

    .date-fields {
        display: flex;
        gap: 2rem;
    }

    .devider {
        border-bottom: 1px solid rgba(222, 226, 230);
        padding-top: 15px;
        margin-bottom: 15px;
    }
</style>