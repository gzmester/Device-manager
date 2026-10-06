<script setup>
import { BTable } from 'bootstrap-vue-next';
const deviceStore = defineProps({
    devices: {type: Array, default: () => []}
})
</script>

<template>
    <div class="table-wrapper">
        <BTable class="table" thead-class="table-head"
          :items="devices"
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