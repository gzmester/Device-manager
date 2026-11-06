<script setup>
import { computed } from 'vue'
import BarChart from './BarChart.vue';
import { daysSince } from '../../utils/devices.js';

const props = defineProps({
    devices: { type: Array, default: () => [] }
})

const AGE_GROUPS = ['Under 1 år', '1-2 år', '2-3 år', '3-4 år', '4-5 år', '5-6 år', '6-7 år', '7-8 år', '8+ år' ]

function deviceAgeInYears(device)
{
    const days = daysSince(device.bssDate)

    if(days == null)
    {
        return null
    }

    return Math.floor(days / 365)
}

function ageGroup(device)
{
    const currentAge = deviceAgeInYears(device)

    if (currentAge === null)
    {
        return null
    }

    if(currentAge >= AGE_GROUPS.length - 1)
    {
        return AGE_GROUPS[AGE_GROUPS.length - 1]
    }

    return AGE_GROUPS[currentAge]
}

const ageCounts = computed (() => {
    return AGE_GROUPS.map(group => ({
        name: group,
        count: props.devices.filter(device => 
            ageGroup(device) === group
        ).length
    }))
})

const ageColors = computed (() => 
    AGE_GROUPS.map((group, index) => index >= 5 ? '#dd8218' : '#1e3a8a')
)

</script>

<template>
    <BarChart :namesAndCounts="ageCounts" :horizontal="false" :colors="ageColors"/>
</template>

<style scoped>

</style>