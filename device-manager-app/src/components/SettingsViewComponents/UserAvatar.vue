<script setup>
import { computed } from 'vue'

// Placeholder-billede: initialer i en farvet cirkel (der er intet profilbillede i databasen)
const props = defineProps({
    name: { type: String, default: '' },
    size: { type: Number, default: 40 }
})

const palette = [
    ['#eef2fb', '#3657a7'],
    ['#e9f9ef', '#15803d'],
    ['#f4eefe', '#7c3aed'],
    ['#fef3e2', '#c2620a'],
    ['#e6f6fb', '#0e7490'],
    ['#fdecef', '#be123c']
]

const initials = computed(() => {
    const parts = props.name.trim().split(/[\s._-]+/).filter(Boolean)
    if (parts.length === 0) return '?'
    if (parts.length === 1) return parts[0].slice(0, 2).toUpperCase()
    return (parts[0][0] + parts[parts.length - 1][0]).toUpperCase()
})

// Samme navn giver altid samme farve
const colors = computed(() => {
    const hash = [...props.name].reduce((h, c) => (h * 31 + c.charCodeAt(0)) >>> 0, 0)
    return palette[hash % palette.length]
})
</script>

<template>
    <span
        class="avatar"
        :style="{
            width: `${size}px`,
            height: `${size}px`,
            fontSize: `${size * 0.38}px`,
            backgroundColor: colors[0],
            color: colors[1]
        }"
        aria-hidden="true"
    >{{ initials }}</span>
</template>

<style scoped>
    .avatar {
        display: inline-flex;
        justify-content: center;
        align-items: center;
        flex-shrink: 0;
        border-radius: 50%;
        font-weight: 700;
        letter-spacing: 0.5px;
        user-select: none;
    }
</style>
