<script setup>
import { computed } from 'vue'
import BarChart from './BarChart.vue';
import { currentAssignment } from '../../utils/devices.js';

const props = defineProps({
    devices: { type: Array, default: () => [] },
    departments: { type: Array, default: () => [] }
})

function departmentName(device)
{
    const currentOwner = currentAssignment(device)

    if(currentOwner === undefined)
    {
        return "Ukendt"
    }

    
    const currentDepartmentId = currentOwner.departmentId
    
    const foundDepartment = props.departments.find(d => d.id === currentDepartmentId)?.name
    
    if(foundDepartment !== undefined)
    {
       return foundDepartment
    }

    return "Ukendt"
}

const departmentCounts = computed(() => {
    const names = [...new Set(props.devices.map(device => departmentName(device)))]
    const sorted = names.map(name => ({
        name: name,
        count: props.devices.filter(device => 
            departmentName(device) === name 
        ).length
    })).sort((a, b) => b.count - a.count)

    const top = sorted.slice(0, 10)
    const rest = sorted.slice(10)

    if(rest.length === 0)
    {
        return top
    }

    const restCount = rest.reduce((sum, item) => sum + item.count, 0)

    return [...top, {name: `Andre (${rest.length} afdelinger)`, count: restCount }]

})

</script>

<template>
    <BarChart :namesAndCounts="departmentCounts" />
</template>

<style scoped>

</style>