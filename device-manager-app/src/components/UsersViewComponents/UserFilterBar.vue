<script setup>
import { computed } from 'vue'
import { BFormInput, BFormSelect } from 'bootstrap-vue-next'

const search = defineModel('search', { default: '' })
const department = defineModel('department', { default: null })
const active = defineModel('active', { default: null })

const props = defineProps({
    departments: { type: Array, default: () => [] },
    shown: { type: Number, default: 0 },
    total: { type: Number, default: 0 }
})

const departmentOptions = computed(() => [
    { value: null, text: 'Alle afdelinger' },
    ...props.departments.map(d => ({ value: d, text: d }))
])

const activeOptions = [
    { value: null, text: 'Alle brugere' },
    { value: true, text: 'Aktive' },
    { value: false, text: 'Inaktive' }
]
</script>

<template>
    <div class="filter-wrap">
        <div class="searchbar">
            <BFormInput
                v-model="search"
                class="searchfield"
                size="sm"
                placeholder="Søg på navn eller AUID..."
            />
            <i class="search-icon bi bi-search"></i>
        </div>

        <div class="filter-item">
            <span class="filter-label">Afdeling</span>
            <BFormSelect v-model="department" :options="departmentOptions" size="sm" class="filter-select" />
        </div>

        <div class="filter-item">
            <span class="filter-label">Status</span>
            <BFormSelect v-model="active" :options="activeOptions" size="sm" class="filter-select" />
        </div>

        <span class="filter-subtext">Viser {{ shown }} af {{ total }} brugere</span>
    </div>
</template>

<style scoped>
    .filter-wrap {
        display: flex;
        align-items: center;
        gap: 1.5rem;

        background: white;
        border-radius: 10px;
        padding: 10px 20px;
        box-shadow: 0 1px 3px rgba(0,0,0,0.08);

        min-height: 52px;
        margin: 20px 0;
    }

    .searchbar {
        flex: 1;
        position: relative;
        min-width: 220px;
    }

    .searchfield {
        padding-left: 2.25rem;
    }

    .search-icon {
        position: absolute;
        left: 12px;
        top: 50%;
        transform: translateY(-50%);
        color: #888;
        pointer-events: none;
    }

    .filter-item {
        display: flex;
        align-items: center;
        gap: 8px;
    }

    .filter-label,
    .filter-subtext {
        color: #888;
        font-size: 14px;
        white-space: nowrap;
    }

    .filter-select {
        min-width: 170px;
    }
</style>
