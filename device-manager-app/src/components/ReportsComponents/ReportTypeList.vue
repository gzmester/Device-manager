<script setup>
// Viser alle rapporttyper systemet kan lave, og hvor mange åbne rapporter der er af hver
defineProps({
    types: Array // [{ key, title, category, icon, description, openCount }]
})
</script>

<template>
    <ul class="type-list">
        <li v-for="type in types" :key="type.key" class="type-row">
            <span class="type-icon"><i :class="['bi', type.icon]"></i></span>
            <div class="type-text">
                <p class="type-title">{{ type.title }}</p>
                <p class="type-description">{{ type.description }}</p>
            </div>
            <span class="type-count" :class="{ empty: type.openCount === 0 }">
                {{ type.openCount }}
            </span>
        </li>
    </ul>
</template>

<style scoped>
    .type-list {
        list-style: none;
        padding: 0;
        margin: 0;
    }

    .type-row {
        display: flex;
        align-items: center;
        gap: 12px;
        padding: 10px 0;
        border-bottom: 1px solid #f0f2f6;
    }

    .type-row:last-child {
        border-bottom: none;
        padding-bottom: 0;
    }

    .type-row p {
        margin: 0;
    }

    .type-icon {
        display: flex;
        justify-content: center;
        align-items: center;
        flex-shrink: 0;
        width: 30px;
        height: 30px;
        border-radius: 10px;
        background-color: #eef2fb;
        color: #7184b7;
    }

    .type-text {
        flex-grow: 1;
        min-width: 0;
    }

    .type-title {
        font-size: 0.9rem;
        font-weight: 600;
    }

    .type-description {
        font-size: 0.75rem;
        color: #888;
    }

    .type-count {
        font-weight: 700;
        font-size: 0.85rem;
        min-width: 28px;
        text-align: center;
        padding: 2px 8px;
        border-radius: 999px;
        background-color: #e8edf9;
        color: #1e3a8a;
    }

    .type-count.empty {
        background-color: #f4f6fa;
        color: #aaa;
    }
</style>
