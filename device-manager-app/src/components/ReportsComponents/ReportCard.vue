<script setup>
import { computed } from 'vue'
import { BButton } from 'bootstrap-vue-next'

const props = defineProps({
    report: Object, // én rapport (fra /api/v1/reports)
    type: Object    // rapporttypen, fx "Inaktiv, men udlånt" (giver ikon og titel)
})

const emit = defineEmits(['resolve'])

// Samme farvepalet som KPI-kortene på dashboardet
const severityStyles = {
    Kritisk:  { color: '#ef4444', bg: '#fdecec' },
    Advarsel: { color: '#dd8218', bg: '#fef3e2' },
    Info:     { color: '#7184b7', bg: '#eef2fb' }
}

const statusStyles = {
    'Ny':               { color: '#1e3a8a', bg: '#e8edf9' },
    'Under behandling': { color: '#8b51ef', bg: '#f4eefe' },
    'Løst':             { color: '#16a34a', bg: '#e9f9ef' }
}

const severity = computed(() => severityStyles[props.report.severity])
const status = computed(() => statusStyles[props.report.status])
const isResolved = computed(() => props.report.status === 'Løst')
</script>

<template>
    <div
        class="report-card"
        :class="{ resolved: isResolved }"
        :style="{ borderLeftColor: severity.color }"
    >
        <!-- Ikon for rapporttypen -->
        <span class="report-icon" :style="{ backgroundColor: severity.bg, color: severity.color }">
            <i :class="['bi', type.icon]"></i>
        </span>

        <div class="report-body">
            <div class="report-top">
                <div>
                    <p class="report-title">{{ type.title }}</p>
                    <p class="report-category">{{ type.category }}</p>
                </div>
                <div class="report-pills">
                    <span class="pill" :style="{ backgroundColor: severity.bg, color: severity.color }">
                        {{ report.severity }}
                    </span>
                    <span class="pill" :style="{ backgroundColor: status.bg, color: status.color }">
                        {{ report.status }}
                    </span>
                </div>
            </div>

            <p class="report-message">{{ report.message }}</p>

            <div class="report-bottom">
                <div class="report-meta">
                    <span><i class="bi bi-laptop"></i>{{ report.hostname }}</span>
                    <span><i class="bi bi-upc"></i>{{ report.serialNumber }}</span>
                    <span v-if="report.owner"><i class="bi bi-person"></i>{{ report.owner }}</span>
                    <span><i class="bi bi-clock"></i>{{ report.detected }}</span>
                </div>
                <div class="report-actions">
                    <BButton
                        v-if="report.deviceId"
                        size="sm"
                        variant="outline-secondary"
                        :to="{ name: 'device-detail', params: { id: report.deviceId } }"
                    >
                        Se enhed
                    </BButton>
                    <BButton
                        v-if="!isResolved"
                        size="sm"
                        class="resolve-button"
                        @click="emit('resolve', report.id)"
                    >
                        Markér som løst
                    </BButton>
                </div>
            </div>
        </div>
    </div>
</template>

<style scoped>
    /* Samme kort-stil som dashboardet + farvet venstrekant som DataConsistencyBanner */
    .report-card {
        display: flex;
        gap: 16px;
        background: white;
        border-radius: 10px;
        padding: 20px;
        box-shadow: 0 1px 3px rgba(0,0,0,0.08);
        border-left: 5px solid;
    }

    .report-card.resolved {
        opacity: 0.6;
    }

    .report-card p {
        margin: 0;
    }

    .report-icon {
        display: flex;
        justify-content: center;
        align-items: center;
        flex-shrink: 0;
        width: 36px;
        height: 36px;
        border-radius: 10px;
        font-size: 1.05rem;
    }

    .report-body {
        flex-grow: 1;
        min-width: 0;
    }

    .report-top {
        display: flex;
        justify-content: space-between;
        align-items: flex-start;
        gap: 12px;
    }

    .report-title {
        font-weight: 700;
    }

    .report-category {
        font-size: 0.75rem;
        color: #888;
        text-transform: uppercase;
        margin-top: 2px !important;
    }

    .report-pills {
        display: flex;
        gap: 6px;
        flex-shrink: 0;
    }

    .pill {
        font-size: 0.75rem;
        font-weight: 600;
        padding: 3px 10px;
        border-radius: 999px;
        white-space: nowrap;
    }

    .report-message {
        color: #555;
        font-size: 0.9rem;
        margin: 10px 0 14px !important;
    }

    .report-bottom {
        display: flex;
        justify-content: space-between;
        align-items: center;
        flex-wrap: wrap;
        gap: 12px;
    }

    .report-meta {
        display: flex;
        flex-wrap: wrap;
        gap: 16px;
        font-size: 0.8rem;
        color: #888;
    }

    .report-meta i {
        margin-right: 5px;
    }

    .report-actions {
        display: flex;
        gap: 8px;
    }

    .resolve-button {
        background-color: #1e3a8a;
        border-color: #1e3a8a;
    }
</style>
