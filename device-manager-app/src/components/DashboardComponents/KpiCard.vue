<script setup>
    defineProps({
        label: String,
        value: [String, Number],
        icon: String,
        subtext: String,
        iconBg: String,
        iconColor: String,
        clickable: Boolean
    })
</script>

<template>
    <div
        class="kpi-card"
        :class="{ clickable }"
        :role="clickable ? 'button' : undefined"
        :tabindex="clickable ? 0 : undefined"
        @keydown.enter="clickable && $event.currentTarget.click()"
    >
        <div class="kpi-header">
            <span class="kpi-label">{{ label }}</span>
            <span class="kpi-icon" :style="{ backgroundColor: iconBg, color: iconColor }"><i :class="icon"></i></span>
        </div>
        <div class="kpi-value">{{ value }}</div>
        <div class="kpi-subtext">{{ subtext }}</div>
    </div>
</template>

<style scoped>
    .kpi-card {
        background: white;
        border-radius: 10px;
        padding: 20px;
        box-shadow: 0 1px 3px rgba(0,0,0,0.08);
        height: 100%;
    }

    .kpi-card.clickable {
        cursor: pointer;
    }

    .kpi-card.clickable:hover {
        box-shadow: 0 2px 6px rgba(0,0,0,0.16);
    }

    .kpi-header {
        display: flex;
        justify-content: space-between;
        align-items: center;
        margin-bottom: 8px;
    }

    .kpi-icon {
        display: flex;
        justify-content: center;
        align-items: center;
        width: 30px;
        height: 30px;
        border-radius: 10px;
    }

    .kpi-label {
        font-size: 0.75rem;
        color: #888;
        text-transform: uppercase;
    }

    .kpi-value {
        font-size: 1.8rem;
        font-weight: 700;
    }

    .kpi-subtext {
        font-size: 0.85rem;
        color: #888;
        margin: 4px 0 0;
    }
</style>