<script setup>
import { computed, ref, watch } from 'vue'
import { BFormSelect, BModal } from 'bootstrap-vue-next'
import { DEVICE_STATUSES, statusLabel } from '@/constants/deviceStatus'
import { useDeviceStore } from '@/stores/devices'
import { currentStatusLog } from '@/utils/devices'

const props = defineProps({
    device: {type: Object, required: true}
})

const deviceStore = useDeviceStore()

const currentStatus = computed(() => currentStatusLog(props.device)?.status?.name ?? null)
const selected = ref(currentStatus.value)
const saving = ref(false)
const showConfirm = ref(false)

const options = computed(() => {
    const statuses = DEVICE_STATUSES.map(s => ({ value: s.value, text: s.text }))
    if (!currentStatus.value) return [{ value: null, text: 'Vælg status', disabled: true }, ...statuses]

    // En status uden for listen skal stadig kunne vises, men ikke vælges igen
    const known = statuses.some(s => s.value === currentStatus.value)
    if (known) return statuses
    return [{ value: currentStatus.value, text: statusLabel(currentStatus.value), disabled: true }, ...statuses]
})

const currentText = computed(() => currentStatus.value ? statusLabel(currentStatus.value) : 'Ingen status')

watch(currentStatus, status => {
    selected.value = status
})

function requestChange(status) {
    selected.value = status
    if (status !== currentStatus.value) showConfirm.value = true
}

async function confirmChange() {
    saving.value = true
    await deviceStore.updateStatus(props.device.id, selected.value)
    saving.value = false
    // Fejlede kaldet, er status uændret, og dropdownen springer tilbage
    selected.value = currentStatus.value
}

// Annulleret — dropdownen skal vise den nuværende status igen
function onHidden() {
    if (!saving.value) selected.value = currentStatus.value
}
</script>

<template>
    <BFormSelect
        :model-value="selected"
        :options="options"
        :disabled="saving"
        size="sm"
        class="status-select"
        aria-label="Skift status"
        @update:model-value="requestChange"
    />

    <BModal
        v-model="showConfirm"
        title="Skift status"
        ok-title="Skift status"
        cancel-title="Annullér"
        @ok="confirmChange"
        @hidden="onHidden"
    >
        Vil du ændre status fra <strong>{{ currentText }}</strong> til <strong>{{ statusLabel(selected) }}</strong>?
        Skiftet gemmes i enhedens historik.
    </BModal>
</template>

<style scoped>
    .status-select {
        width: auto;
    }
</style>
