<script setup>
import { BTable, BBadge, BSpinner } from 'bootstrap-vue-next'
import { formatDate } from './format'

defineProps({
    users: { type: Array, default: () => [] },
    loading: { type: Boolean, default: false }
})

const emit = defineEmits(['select'])

const fields = [
    { key: 'name', label: 'Navn' },
    { key: 'auid', label: 'AUID' },
    { key: 'department', label: 'Afdeling' },
    { key: 'deviceCount', label: 'Enheder' },
    { key: 'lastLogon', label: 'Seneste logon' },
    { key: 'isActive', label: 'Status' }
]
</script>

<template>
    <div class="table-wrapper">
        <BTable
            class="table mb-0"
            thead-class="table-head"
            :items="users"
            :fields="fields"
            :busy="loading"
            hover
            responsive
            show-empty
            empty-text="Ingen brugere matcher filtrene"
            @row-clicked="(item) => emit('select', item)"
        >
            <template #table-busy>
                <div class="text-center my-4"><BSpinner small /> Henter brugere...</div>
            </template>

            <template #cell(name)="{ value }">
                <span class="fw-semibold">{{ value || '—' }}</span>
            </template>

            <template #cell(department)="{ value }">
                <span :class="{ 'text-muted': !value }">{{ value || 'Ukendt' }}</span>
            </template>

            <template #cell(deviceCount)="{ value }">
                <span class="device-count">{{ value }}</span>
            </template>

            <template #cell(lastLogon)="{ value }">
                {{ formatDate(value) }}
            </template>

            <template #cell(isActive)="{ value }">
                <BBadge :variant="value ? 'success' : 'secondary'" pill>
                    {{ value ? 'Aktiv' : 'Inaktiv' }}
                </BBadge>
            </template>
        </BTable>
    </div>
</template>

<style scoped>
    .table-wrapper {
        background: white;
        border: 1px solid rgba(222, 226, 230);
        border-radius: 10px;
        overflow: hidden;
    }

    :deep(.table-head th) {
        background-color: rgba(0, 37, 70);
        color: white;
        font-weight: 600;
        font-size: 0.85rem;
        padding-left: 20px;
    }

    :deep(td) {
        padding-left: 20px;
        font-size: 0.9rem;
        vertical-align: middle;
    }

    :deep(tbody tr) {
        cursor: pointer;
    }

    .device-count {
        display: inline-block;
        min-width: 28px;
        padding: 2px 8px;
        border-radius: 10px;
        background-color: #eef2fb;
        color: #294fa8;
        font-weight: 600;
        text-align: center;
    }
</style>
