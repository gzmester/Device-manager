<script setup>
import { BDropdown, BDropdownItem } from 'bootstrap-vue-next'

// Kategorierne kommer fra ReportsView, så listen altid passer til rapporttyperne
defineProps({
    categories: Array,
    shown: Number,
    total: Number
})

// v-model:category, v-model:severity og v-model:status fra ReportsView
const category = defineModel('category')
const severity = defineModel('severity')
const status = defineModel('status')

const severities = ['Alle', 'Kritisk', 'Advarsel', 'Info']
const statuses = ['Alle', 'Ny', 'Under behandling', 'Løst']
</script>

<template>
    <div class="filter-wrap">
        <div class="filter-header">
            <i class="bi bi-filter text-secondary"></i>
            <p class="filter-title">FILTER</p>
        </div>

        <div class="filter-group">
            <p>Kategori</p>
            <BDropdown
                :text="category === 'Alle' ? 'Alle kategorier' : category"
                variant="outline-secondary"
                size="sm"
                class="filter-dropdown"
            >
                <BDropdownItem @click="category = 'Alle'">Alle kategorier</BDropdownItem>
                <BDropdownItem v-for="c in categories" :key="c" @click="category = c">{{ c }}</BDropdownItem>
            </BDropdown>
        </div>

        <div class="filter-group">
            <p>Alvorlighed</p>
            <BDropdown
                :text="severity === 'Alle' ? 'Alle niveauer' : severity"
                variant="outline-secondary"
                size="sm"
                class="filter-dropdown"
            >
                <BDropdownItem v-for="s in severities" :key="s" @click="severity = s">
                    {{ s === 'Alle' ? 'Alle niveauer' : s }}
                </BDropdownItem>
            </BDropdown>
        </div>

        <div class="filter-group">
            <p>Status</p>
            <BDropdown
                :text="status === 'Alle' ? 'Alle statusser' : status"
                variant="outline-secondary"
                size="sm"
                class="filter-dropdown"
            >
                <BDropdownItem v-for="s in statuses" :key="s" @click="status = s">
                    {{ s === 'Alle' ? 'Alle statusser' : s }}
                </BDropdownItem>
            </BDropdown>
        </div>

        <div class="subtext">
            <p>Viser {{ shown }} af {{ total }} rapporter</p>
        </div>
    </div>
</template>

<style scoped>
    /* Samme look som FilterBar på dashboardet */
    .filter-wrap {
        display: flex;
        justify-content: space-between;
        align-items: center;
        flex-wrap: wrap;
        gap: 12px;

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

    .filter-title {
        color: #888;
    }

    .filter-group {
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

    .filter-dropdown :deep(.btn) {
        --bs-btn-color: #212529;
        --bs-btn-hover-color: #212529;
    }
</style>
