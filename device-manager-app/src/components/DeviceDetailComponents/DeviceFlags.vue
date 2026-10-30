<script setup>
import { computed, ref } from 'vue'
import { BButton } from 'bootstrap-vue-next'
import DataFlagsModal from '../DashboardComponents/DataFlagsModal.vue'

const props = defineProps({
    device: {type: Object, required: true},
    flags: {type: Array, default: () => []}
})

const showFlags = ref(false)

const redCount = computed(() => props.flags.filter(f => f.severity === 'danger').length)
const yellowCount = computed(() => props.flags.length - redCount.value)

// Viser kun de farver der er advarsler i, fx "2 røde · 3 gule" eller "1 gul"
const label = computed(() => {
    const parts = []
    if (redCount.value > 0) parts.push(`${redCount.value} ${redCount.value === 1 ? 'rød' : 'røde'}`)
    if (yellowCount.value > 0) parts.push(`${yellowCount.value} ${yellowCount.value === 1 ? 'gul' : 'gule'}`)
    return parts.join(' · ')
})

const items = computed(() => [{ device: props.device, flags: props.flags, severity: props.flags[0]?.severity }])
</script>

<template>
    <template v-if="flags.length > 0">
        <BButton :variant="redCount > 0 ? 'danger' : 'warning'" size="sm" @click="showFlags = true">
            <i class="bi bi-exclamation-triangle"></i> {{ label }}
        </BButton>

        <DataFlagsModal v-model="showFlags" :items="items" single-device />
    </template>
</template>
