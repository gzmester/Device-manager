<script setup>
import { BTable } from 'bootstrap-vue-next';
import { currentAssignment, currentStatusLog, formatDate } from '@/utils/devices'
import StatusBadge from '@/components/StatusBadge.vue'
const props = defineProps({
    devices: {type: Array, default: () => []},
    itDepartments: {type: Array, default: () => []},
    departments: {type: Array, default: () => []}
})

function currentStatus(device)
{
    return currentStatusLog(device)?.status?.name
}

function currentUser(device)
{
    return currentAssignment(device)?.auid
}

function nameOfCurrentDepartment(device)
{
    const departmentId = currentAssignment(device)?.departmentId
    const name = props.departments.find(n => n.id === departmentId)?.name
    return name
}

function departmentName(id)
{
    const name = props.itDepartments.find(d => d.id === id)?.name
    return name
}
</script>

<template>
    <div class="table-wrapper">
        <BTable class="table" thead-class="table-head"
          :items="devices"
          :fields="[
            { key: 'hostname', label: 'Hostname' },
            { key: 'serialNumber', label: 'Serienummer' },
            { key: 'modelName', label: 'Model' },
            { key: 'category', label: 'Kategori' },
            { key: 'status', label: 'Status' },
            { key: 'deviceUsers', label: 'Bruger' },
            { key: 'department', label: 'Afdeling' },
            { key: 'createdDate', label: 'Dato'}
          ]"
          hover
          responsive
          @row-clicked="(item) => $router.push(`/devices/${item.id}`)"
        >
        <template #cell(category)="data">
            <span>{{ data.item.category?.name || 'Ukendt' }}</span>
        </template>
        <template #cell(createdDate)="data">
            <span>{{ formatDate(data.item.createdDate) }}</span>
        </template>
        <template #cell(modelName)="data">
            <span> {{ data.item.modelName || '-' }}</span>
        </template>
        <template #cell(status)="data">
            <StatusBadge v-if="currentStatus(data.item)" :status="currentStatus(data.item)" />
            <span v-else>–</span>
        </template>
        <template #cell(deviceUsers)="data">
            <span>{{ currentUser(data.item) || '-'}}</span>
        </template>
        <template #cell(department)="data">
            <span>{{ nameOfCurrentDepartment(data.item) || '-' }}</span>
        </template>
        </BTable>
      </div>
</template>

<style scoped>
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