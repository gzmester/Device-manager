<script setup>
    defineProps({title: String, link: String})
</script>

<template>
    <div class="dashboard-card">
        <div class="dashboard-card-header" v-if="title">
            <p>{{ title }}</p>
            <span v-if="link" class="dashboard-card-link">{{ link }}</span>
        </div>
        <div class="dashboard-card-body">
            <slot />
        </div>
    </div>
</template>

<style scoped>
    .dashboard-card {
        background: white;
        border-radius: 10px;
        padding: 20px;
        box-shadow: 0 1px 3px rgba(0,0,0,0.08);
        height: 100%;
        display: flex;
        flex-direction: column;
    }

    .dashboard-card-body {
        flex: 1;
        min-height: 0;
        position: relative;
    }

    .dashboard-card-header {
        display: flex;
        justify-content: space-between;
        align-items: center;
        margin-bottom: 16px;
        font-weight: 700;
    }

    .dashboard-card-header p {
        margin: 0;
        font-size: 1rem;
        line-height: 1.2;
    }

    .dashboard-card-link {
        font-weight: 400;
        font-size: 0.8rem;
        color: #888;
        
    }
</style>