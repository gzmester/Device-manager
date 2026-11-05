<script setup>
import { Bar } from 'vue-chartjs'
import { computed } from 'vue'
import { Chart as ChartJS, BarElement, CategoryScale, LinearScale, Tooltip } from 'chart.js'

ChartJS.register(BarElement, CategoryScale, LinearScale, Tooltip)

const props = defineProps({
    namesAndCounts: {type: Array, default: () => [] }
})

const chartOptions = {
    indexAxis: 'y',
    plugins: {
        legend: { display: false }
    }
}

const chartData = computed(() => ({
    labels: props.namesAndCounts.map(item => item.name),
    datasets: [{label: 'Enheder', data: props.namesAndCounts.map(item => item.count), backgroundColor: '#1e3a8a', minBarLength: 4}]
}))


</script>

<template>
    <Bar 
        :data="chartData"
        :options="chartOptions"
    />
</template>

<style scoped>

</style>