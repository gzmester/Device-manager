<script setup>
import { Bar } from 'vue-chartjs'
import { Chart as ChartJS, BarElement, CategoryScale, LinearScale, Tooltip } from 'chart.js'
import { computed } from 'vue'

ChartJS.register(BarElement, CategoryScale, LinearScale, Tooltip)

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

const chartOptions = {
    indexAxis: 'y',
    plugins: {
        legend: { display: false }
    }
}

const chartData = computed(() => ({
    labels: categoryCounts.value.map(item => item.name),
    datasets: [{label: 'Enheder', data: categoryCounts.value.map(item => item.count), backgroundColor: '#1e3a8a', minBarLength: 4}]
})
)

</script>

<template>
    <Bar 
        :data="chartData"
        :options="chartOptions"
    />
</template>

<style scoped>

</style>