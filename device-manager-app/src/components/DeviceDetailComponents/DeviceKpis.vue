<script setup>
import { computed } from 'vue'
import { BRow, BCol } from 'bootstrap-vue-next'
import { statusLabel } from '@/constants/deviceStatus'
import { currentStatusLog, currentStatusSince, daysSince, formatDate, formatDuration, startOfDay, toDate } from '@/utils/devices'
import { isMissing } from '@/utils/deviceFlags'
import KpiCard from '../DashboardComponents/KpiCard.vue'

const props = defineProps({
    device: {type: Object, required: true}
})

const EXPECTED_LIFETIME_YEARS = 5

function isOverLifetime(received) {
    const limit = new Date(received)
    limit.setFullYear(limit.getFullYear() + EXPECTED_LIFETIME_YEARS)
    return startOfDay(limit) < startOfDay(new Date())
}

const ageKpi = computed(() => {
    const kpi = { label: 'Alder', icon: 'bi-hourglass-split', iconBg: '#eef2fb', iconColor: '#7184b7' }
    // Samme regel som rapporterne: modtaget dato, ellers registreringsdato
    const received = toDate(props.device.bssDate) ?? toDate(props.device.registration)
    const days = daysSince(received)

    if (days === null) return { ...kpi, value: 'Ukendt', subtext: 'Ingen gyldig modtaget dato' }
    if (isOverLifetime(received)) {
        return { ...kpi, value: formatDuration(days), subtext: `Over ${EXPECTED_LIFETIME_YEARS} år – overvej udskiftning`, iconBg: '#fdecec', iconColor: '#ef4444' }
    }
    return { ...kpi, value: formatDuration(days), subtext: `Under ${EXPECTED_LIFETIME_YEARS} år` }
})

const lastSeenKpi = computed(() => {
    const kpi = { label: 'Sidst set', icon: 'bi-wifi', iconBg: '#e9f9ef', iconColor: '#22c55e' }
    const days = daysSince(props.device.deviceLogon)

    if (days === null) return { ...kpi, value: 'Ukendt', subtext: 'Intet gyldigt logon registreret' }
    const subtext = formatDate(props.device.deviceLogon)
    if (days === 0) return { ...kpi, value: 'I dag', subtext }
    if (days === 1) return { ...kpi, value: 'I går', subtext }
    return { ...kpi, value: `${days} dage siden`, subtext }
})

const ownersKpi = computed(() => {
    const auids = (props.device.deviceUsers ?? [])
        .map(user => user.auid)
        .filter(auid => !isMissing(auid))
        .map(auid => auid.trim().toLowerCase())
    const owners = new Set(auids).size

    let subtext = 'Ingen tildelinger'
    if (auids.length === 1) subtext = '1 tildeling'
    if (auids.length > 1) subtext = `${auids.length} tildelinger`

    return { label: 'Antal ejere', value: owners, subtext, icon: 'bi-people', iconBg: '#f4eefe', iconColor: '#8b51ef' }
})

const statusKpi = computed(() => {
    const kpi = { label: 'Tid i status', icon: 'bi-clock-history', iconBg: '#fef3e2', iconColor: '#dd8218' }
    const log = currentStatusLog(props.device)
    if (!log) return { ...kpi, value: 'Ukendt', subtext: 'Ingen status' }

    const days = daysSince(currentStatusSince(props.device))
    if (days === null) return { ...kpi, value: 'Ukendt', subtext: 'Statusskiftet har ingen dato' }
    return { ...kpi, value: formatDuration(days), subtext: statusLabel(log.status?.name) }
})

const kpis = computed(() => [ageKpi.value, lastSeenKpi.value, ownersKpi.value, statusKpi.value])
</script>

<template>
    <BRow class="g-3 mb-3">
        <BCol v-for="kpi in kpis" :key="kpi.label" :md="3">
            <KpiCard v-bind="kpi" />
        </BCol>
    </BRow>
</template>
