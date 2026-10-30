<script setup>
import { computed, onBeforeUnmount, ref } from 'vue'
import { BButton } from 'bootstrap-vue-next'
import { notify } from '@/composables/useNotify'
import { isMissing } from '@/utils/deviceFlags'

const props = defineProps({
    value: {type: String, default: ''},
    label: {type: String, required: true}
})

const COPIED_MS = 1500

const copied = ref(false)
let timer = null

// En pladsholder som "N/A" er ikke brugbar at kopiere
const canCopy = computed(() => !isMissing(props.value))

async function copy() {
    try {
        // navigator.clipboard findes kun på https og localhost
        await navigator.clipboard.writeText(props.value.trim())
        copied.value = true
        clearTimeout(timer)
        timer = setTimeout(() => { copied.value = false }, COPIED_MS)
    } catch {
        notify.error(`Kunne ikke kopiere ${props.label}`)
    }
}

onBeforeUnmount(() => clearTimeout(timer))
</script>

<template>
    <BButton
        v-if="canCopy"
        variant="link"
        size="sm"
        class="copy-button"
        :title="`Kopiér ${label}`"
        :aria-label="`Kopiér ${label}`"
        @click="copy"
    >
        <i :class="copied ? 'bi bi-check-lg text-success' : 'bi bi-clipboard'"></i>
    </BButton>
</template>

<style scoped>
    .copy-button {
        padding: 0;
        margin-left: 8px;
        color: #888;
    }
</style>
