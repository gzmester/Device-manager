<script setup>
import { BFormSelect } from 'bootstrap-vue-next'
import { computed } from 'vue'

const props = defineProps({
    departments: {type: Array, default: () => [] },
    categories: {type: Array, default: () => [] },
    shownCount: {type: Int16Array, default: () => []},
    totalCount: {type: Int16Array, default: () => []}
})

const departmentOptions = computed(() => [ { id: null, name: 'Alle afdelinger' }, ...props.departments])
const categoryOptions = computed (() => [ { id: null, name: 'Alle kategorier' }, ...props.categories])

const selectedDepartmentId = defineModel('departmentId')
const selectedCategoryId = defineModel('categoryId')

</script>

<template>
    <div class="filter-wrap">
        <div class="filter-header">
            <i class="bi bi-filter text-secondary"></i>
            <p class="filter-title">FILTER</p>
        </div>
        <div class="department">
            <p class="department-title">Afdeling</p>
            <BFormSelect
                v-model="selectedDepartmentId"
                text-field="name"
                value-field="id"
                :options="departmentOptions"
                size="sm"
                class="department-dropdown me-2"
            />
        </div>
        <div class="type">
            <p class="type-title">Kategori</p>
            <BFormSelect
                v-model="selectedCategoryId"
                text-field="name"
                value-field="id"
                :options="categoryOptions"
                size="sm"
                class="type-dropdown me-2"
            />
        </div>
        <div class="subtext">
            <p class="filter-subtext">Viser {{ props.shownCount}} af {{props.totalCount}} enheder</p>
        </div>
    </div>
</template>

<style scoped>
    .filter-wrap {
        display: flex;
        justify-content: space-between;
        align-items: center;

        background: white;
        border-radius: 10px;
        padding: 10px 20px;
        box-shadow: 0 1px 3px rgba(0,0,0,0.08);

        min-height: 52px;
        margin: 20px 0;
    }

    .filter-wrap p {
        margin: 0;
    }

    .filter-header {
        display: flex;
        align-items: center;
        gap: 8px;
        font-size: 14px;
    }

    .department {
        display: flex;
        align-items: center;
        gap: 8px;
        color: #888;
        font-size: 14px;
    }

    .type {
        display: flex;
        align-items: center;
        gap: 8px;
        color: #888;
        font-size: 14px;
    }

    .subtext {
        color: #888;
        font-size: 14px;
    }

    .filter-title {
        color: #888;
    }

</style>