<script setup>
import { computed } from 'vue'
import { BCard } from 'bootstrap-vue-next'
import { currentAssignment, formatDate } from '@/utils/devices'

const props = defineProps({
    device: {type: Object, required: true},
    departments: {type: Array, default: () => []}
})

// Nuværende ejer er seneste tildeling; afdelingen slås op i afdelingslisten
const owner = computed(() => currentAssignment(props.device))
const ownerDepartment = computed(() =>
    props.departments.find(d => d.id === owner.value?.departmentId)?.name
)
</script>

<template>
    <BCard header="Nuværende ejer" class="mb-3">
        <template v-if="owner">
            <p><strong>AUID:</strong> {{ owner.auid || '-' }}</p>
            <p><strong>Afdeling:</strong> {{ ownerDepartment || '-' }}</p>
            <p class="mb-0"><strong>Tildelt:</strong> {{ formatDate(owner.assignedDate) }}</p>
        </template>
        <p v-else class="text-muted mb-0">Ingen ejer tildelt</p>
    </BCard>
</template>
