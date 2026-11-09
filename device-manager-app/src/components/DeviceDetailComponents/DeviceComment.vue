<script setup>
import { computed, onBeforeUnmount, ref, watch } from 'vue'
import { BFormTextarea } from 'bootstrap-vue-next'
import { useDeviceStore } from '@/stores/devices'
import { usePermissions, LOCKED_MANAGER } from '@/composables/usePermissions'

const props = defineProps({
    device: {type: Object, required: true}
})

const deviceStore = useDeviceStore()
const { canEditDevices } = usePermissions()

const SAVE_DELAY_MS = 1000
const MAX_LENGTH = 1000

const text = ref(props.device.comment ?? '')
const savedText = ref(text.value.trim())
const saveState = ref('idle')
let saving = false
let timer = null

const stateText = computed(() => ({
    saving: 'Gemmer…',
    saved: 'Gemt',
    error: 'Kunne ikke gemme. Prøver igen, når du skriver videre.'
})[saveState.value] || '')

function onInput(value) {
    text.value = value
    saveState.value = 'idle'
    clearTimeout(timer)
    timer = setTimeout(save, SAVE_DELAY_MS)
}

async function save() {
    clearTimeout(timer)
    // Der kører kun ét gem ad gangen — det nyeste gemmes, når det igangværende er færdigt
    if (saving) return

    const comment = text.value.trim()
    if (comment === savedText.value) return

    saving = true
    saveState.value = 'saving'
    const ok = await deviceStore.updateDeviceComment(props.device, comment || null)
    saving = false

    if (!ok) {
        saveState.value = 'error'
        return
    }
    savedText.value = comment
    saveState.value = 'saved'
    if (text.value.trim() !== comment) save()
}

// Enheden hentes igen ved statusskift — teksten må kun følge med, hvis brugeren ikke har ændret den
watch(() => props.device.comment, comment => {
    const value = comment ?? ''
    if (value === savedText.value) return
    if (text.value.trim() === savedText.value) text.value = value
    savedText.value = value.trim()
})

onBeforeUnmount(save)
</script>

<template>
    <div :class="{ 'locked-wrapper locked-block': !canEditDevices }" :title="canEditDevices ? null : LOCKED_MANAGER">
        <BFormTextarea
            :model-value="text"
            :maxlength="MAX_LENGTH"
            :disabled="!canEditDevices"
            :class="{ 'locked-control': !canEditDevices }"
            rows="3"
            aria-label="Kommentar"
            :placeholder="canEditDevices ? 'Skriv en kommentar' : 'Ingen kommentar'"
            @update:model-value="onInput"
            @blur="save"
        />
    </div>
    <div class="save-state" :class="{ 'text-danger': saveState === 'error' }" aria-live="polite">{{ stateText }}</div>
</template>

<style scoped>
    .save-state {
        min-height: 1.25rem;
        margin-top: 4px;
        font-size: 0.8rem;
        color: #888;
    }
</style>
