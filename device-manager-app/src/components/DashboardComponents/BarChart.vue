<script setup>
import { Bar } from 'vue-chartjs'
import { computed } from 'vue'
import { Chart as ChartJS, BarElement, CategoryScale, LinearScale, Tooltip } from 'chart.js'

ChartJS.register(BarElement, CategoryScale, LinearScale, Tooltip)

const props = defineProps({
    namesAndCounts: { type: Array, default: () => [] },
    horizontal: { type: Boolean, default: true },
    colors: { type: Array, default: () => ['#1e3a8a'] }
})

const chartOptions = computed(() => ({
    indexAxis: props.horizontal ? 'y' : 'x',
    maintainAspectRatio: false,
    plugins: {
        legend: { display: false }
    }
}))

const chartData = computed(() => ({
    labels: props.namesAndCounts.map(item => item.name),
    datasets: [{label: 'Enheder', data: props.namesAndCounts.map(item => item.count), backgroundColor: props.colors.length === 1 ? props.colors[0] : props.colors, minBarLength: 4}]
}))


</script>

<template>
    <div class="chart-wrap">
        <Bar
            :data="chartData"
            :options="chartOptions"
        />
    </div>
</template>

<style scoped>
    .chart-wrap {
        position: relative;
        height: 100%;
    }
</style>