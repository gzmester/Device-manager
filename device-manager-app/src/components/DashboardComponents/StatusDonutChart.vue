<script setup>
import { computed } from 'vue'
import { Doughnut } from 'vue-chartjs';
import { Chart as ChartJS, ArcElement, Tooltip, Legend } from 'chart.js'
import { currentStatusLog } from '../../utils/devices';
import { statusLabel } from '../../constants/deviceStatus';
import { DEVICE_STATUSES, VARIANT_COLORS} from '../../constants/deviceStatus';

ChartJS.register(ArcElement, Tooltip, Legend)

const props = defineProps({
    devices: {type: Array, default: () => []}
})

const statusCount = computed(() => {
    //De unikke statusser
    const statusser = [...new Set(props.devices.map(device => currentStatusLog(device)?.status?.name ?? "Ukendt"))]

    return statusser.map(name => ({
        name: name,
        count: props.devices.filter(device => (currentStatusLog(device)?.status?.name ?? "Ukendt") === name).length
    })).sort((a, b) => b.count - a.count)
})

const databaseLabels = computed(() => statusCount.value.map(s => s.name))

const counts = computed(() => statusCount.value.map(s => s.count))

const chartData = computed(() => ({
    labels: statusCount.value.map(item => statusLabel(item.name)),
    datasets: [{label: 'Statusser', data: counts.value, backgroundColor: statusCount.value.map(item => statusColor(item.name))} ]
})
)

const chartOptions = {
    maintainAspectRatio: false,
    plugins: {
        legend: { position: 'right'}
    }
}

function statusColor(name)
{
    const variant = DEVICE_STATUSES.find(s => s.value === name)?.variant

    return VARIANT_COLORS[variant] ?? '#ced4da'
}

</script>

<template>
    <div class="chart-wrap">
        <Doughnut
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