<script setup>
import { computed } from 'vue'
import BarChart from './BarChart.vue';

const props = defineProps({
  devices: {type: Array, default: () => [] }
})

const categoryCounts = computed(() => {
    const names = [...new Set(props.devices.map(device => device.category?.name ?? "Ukendt"))]

    return names.map(name => ({
        name: name,
        count: props.devices.filter(device => 
            (device?.category?.name ?? "Ukendt") === name 
        ).length
    })).sort((a, b) => b.count - a.count)
})



</script>

<template>
    <BarChart :namesAndCounts="categoryCounts"/>
</template>

<style scoped>

</style>