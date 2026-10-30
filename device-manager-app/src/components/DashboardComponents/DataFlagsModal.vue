<script setup>
import { computed, ref, watch } from 'vue'
import { useRouter } from 'vue-router'
import { BAlert, BBadge, BButton, BFormSelect, BListGroup, BListGroupItem, BModal, BPagination, BSpinner } from 'bootstrap-vue-next'
import { FLAG_RULE_NAMES, isMissing } from '@/utils/deviceFlags'

const props = defineProps({
    items: {type: Array, default: () => []},
    loading: {type: Boolean, default: false},
    error: {type: String, default: null},
    // Enhedens egen side: kun den ene enhed, så filtre, statusnote og klik videre udelades
    singleDevice: {type: Boolean, default: false}
})

const emit = defineEmits(['retry'])
const show = defineModel()
const router = useRouter()

const PER_PAGE = 25

const severityOptions = [
    { value: 'all', text: 'Alle farver' },
    { value: 'danger', text: 'Røde' },
    { value: 'warning', text: 'Gule' }
]

const selectedSeverity = ref('all')
const selectedRule = ref('all')
const page = ref(1)

// Kun regler der faktisk har advarsler, så filteret aldrig giver en tom liste fra start
const ruleOptions = computed(() => {
    const keys = new Set(props.items.flatMap(item => item.flags.map(f => f.key)))
    const rules = Object.keys(FLAG_RULE_NAMES).filter(key => keys.has(key))
    return [
        { value: 'all', text: 'Alle regler' },
        ...rules.map(key => ({ value: key, text: FLAG_RULE_NAMES[key] }))
    ]
})

// Farvefilteret bruger enhedens værste farve, så tallene passer med KPI-kortet
const filtered = computed(() =>
    props.items.filter(item =>
        (selectedSeverity.value === 'all' || item.severity === selectedSeverity.value) &&
        (selectedRule.value === 'all' || item.flags.some(f => f.key === selectedRule.value))
    )
)

const visible = computed(() => {
    const start = (page.value - 1) * PER_PAGE
    return filtered.value.slice(start, start + PER_PAGE)
})

const title = computed(() => props.singleDevice ? 'Advarsler for enheden' : 'Datainkonsistens')

watch([selectedSeverity, selectedRule, () => props.items], () => {
    page.value = 1
})

function deviceName(device) {
    if (!isMissing(device.hostname)) return device.hostname
    if (!isMissing(device.serialNumber)) return device.serialNumber
    return `Enhed #${device.id}`
}

// Navigér først når modalen er helt lukket, så baggrunden ikke hænger ved på næste side
let pendingDeviceId = null

function openDevice(id) {
    if (props.singleDevice) return
    pendingDeviceId = id
    show.value = false
}

function onHidden() {
    if (pendingDeviceId === null) return
    router.push(`/devices/${pendingDeviceId}`)
    pendingDeviceId = null
}
</script>

<template>
    <BModal v-model="show" :title="title" size="xl" scrollable no-footer @hidden="onHidden">
        <BSpinner v-if="loading" class="d-block mx-auto" />

        <BAlert v-else-if="error" variant="danger" :model-value="true" class="mb-0">
            {{ error }}
            <BButton variant="outline-secondary" size="sm" class="ms-2" @click="emit('retry')">Prøv igen</BButton>
        </BAlert>

        <p v-else-if="items.length === 0" class="empty-text">Ingen advarsler</p>

        <template v-else>
            <template v-if="!singleDevice">
                <p class="status-note">
                    Regler, der kræver enhedens status (fx "aktiv, men ikke logget på"), tjekkes indtil videre kun på enhedens egen side.
                </p>

                <div class="filters">
                    <BFormSelect v-model="selectedSeverity" :options="severityOptions" size="sm" aria-label="Filtrér på farve" />
                    <BFormSelect v-model="selectedRule" :options="ruleOptions" size="sm" aria-label="Filtrér på regel" />
                    <span class="shown-count">{{ filtered.length }} enheder</span>
                </div>
            </template>

            <p v-if="filtered.length === 0" class="empty-text">Ingen advarsler matcher dit filter</p>

            <BListGroup v-else>
                <BListGroupItem
                    v-for="item in visible"
                    :key="item.device.id"
                    :button="!singleDevice"
                    @click="openDevice(item.device.id)"
                >
                    <div class="device-name">{{ deviceName(item.device) }}</div>
                    <div class="device-serial">{{ item.device.serialNumber || '–' }}</div>
                    <div class="flag-list">
                        <BBadge
                            v-for="flag in item.flags"
                            :key="flag.key"
                            :variant="flag.severity"
                            :class="['text-wrap', { 'text-dark': flag.severity === 'warning' }]"
                        >
                            {{ flag.label }}
                        </BBadge>
                    </div>
                </BListGroupItem>
            </BListGroup>

            <BPagination
                v-if="filtered.length > PER_PAGE"
                v-model="page"
                :total-rows="filtered.length"
                :per-page="PER_PAGE"
                align="center"
                class="mt-3 mb-0"
            />
        </template>
    </BModal>
</template>

<style scoped>
    .status-note {
        font-size: 0.85rem;
        color: #888;
    }

    .filters {
        display: flex;
        align-items: center;
        gap: 8px;
        margin-bottom: 12px;
    }

    .filters select {
        max-width: 220px;
    }

    .shown-count {
        margin-left: auto;
        font-size: 0.85rem;
        color: #888;
        white-space: nowrap;
    }

    .device-name {
        font-weight: 700;
    }

    .device-serial {
        font-size: 0.85rem;
        color: #888;
    }

    .flag-list {
        display: flex;
        flex-wrap: wrap;
        gap: 4px;
        margin-top: 6px;
    }

    .empty-text {
        text-align: center;
        color: #888;
        margin: 20px 0;
    }
</style>
