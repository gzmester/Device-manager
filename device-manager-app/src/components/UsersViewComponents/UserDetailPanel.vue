<script setup>
import { ref, watch } from 'vue'
import { BOffcanvas, BBadge, BSpinner, BAlert } from 'bootstrap-vue-next'
import { employeeApi } from '@/api/employees'
import { formatDate, categoryIcon } from './format'
import { statusVariant, statusLabel } from '@/constants/deviceStatus'

const show = defineModel('show', { default: false })

const props = defineProps({
    auid: { type: String, default: null }
})

const detail = ref(null)
const loading = ref(false)
const error = ref(null)

watch(() => props.auid, async (auid) => {
    if (!auid) return
    detail.value = null
    error.value = null
    loading.value = true
    try {
        detail.value = await employeeApi.getByAuid(auid)
    } catch {
        error.value = 'Kunne ikke hente brugeren'
    } finally {
        loading.value = false
    }
}, { immediate: true })
</script>

<template>
    <BOffcanvas
        v-model="show"
        placement="end"
        class="user-panel"
        header-class="user-panel-header"
        body-class="user-panel-body"
        :title="detail?.employee.auid || auid || 'Bruger'"
    >
        <div v-if="loading" class="text-center my-5"><BSpinner small /> Henter bruger...</div>

        <BAlert v-else-if="error" variant="danger" :model-value="true">{{ error }}</BAlert>

        <template v-else-if="detail">
            <!-- Brugeroplysninger -->
            <div class="panel-card">
                <div class="panel-card-title">
                    <span>Brugeroplysninger</span>
                    <BBadge :variant="detail.employee.isActive ? 'success' : 'secondary'" pill>
                        {{ detail.employee.isActive ? 'Aktiv' : 'Inaktiv' }}
                    </BBadge>
                </div>
                <dl class="info-grid">
                    <dt>AUID</dt>
                    <dd>{{ detail.employee.auid }}</dd>
                    <dt>Afdeling</dt>
                    <dd :class="{ 'text-muted': !detail.employee.department }">{{ detail.employee.department || 'Ukendt' }}</dd>
                    <dt>Seneste enhedslogon</dt>
                    <dd>{{ formatDate(detail.employee.lastDeviceLogon) }}</dd>
                </dl>
            </div>

            <!-- Enheder -->
            <div class="panel-card">
                <div class="panel-card-title">
                    <span>Enheder</span>
                    <span class="panel-card-link">{{ detail.devices.length }} i alt</span>
                </div>

                <RouterLink
                    v-for="device in detail.devices"
                    :key="device.deviceId"
                    :to="`/devices/${device.deviceId}`"
                    class="device-row"
                >
                    <span class="device-icon"><i :class="['bi', categoryIcon(device.category)]"></i></span>
                    <div class="device-info">
                        <div class="device-hostname">{{ device.hostname }}</div>
                        <div class="device-meta">
                            {{ device.modelName || device.category }}
                            <template v-if="device.department && device.department !== detail.employee.department">
                                · {{ device.department }}
                            </template>
                        </div>
                        <div v-if="device.deviceLogon" class="device-meta">Sidst online {{ formatDate(device.deviceLogon) }}</div>
                    </div>
                    <BBadge :variant="statusVariant(device.status)" class="device-status">
                        {{ statusLabel(device.status) }}
                    </BBadge>
                </RouterLink>
            </div>
        </template>
    </BOffcanvas>
</template>

<style>
    /* Ikke scoped: offcanvas teleporteres ud af komponenten */
    .user-panel.offcanvas {
        --bs-offcanvas-width: 520px;
        background-color: #f4f6fa;
    }

    .user-panel .user-panel-header {
        background-color: white;
        border-bottom: 1px solid #e9edf3;
    }

    .user-panel .offcanvas-title {
        font-weight: 700;
    }
</style>

<style scoped>
    .panel-card {
        background: white;
        border-radius: 10px;
        padding: 20px;
        box-shadow: 0 1px 3px rgba(0,0,0,0.08);
        margin-bottom: 16px;
    }

    .panel-card-title {
        display: flex;
        justify-content: space-between;
        align-items: center;
        margin-bottom: 12px;
        font-weight: 700;
    }

    .panel-card-link {
        font-weight: 400;
        font-size: 0.8rem;
        color: #888;
    }

    .info-grid {
        display: grid;
        grid-template-columns: 120px 1fr;
        row-gap: 8px;
        margin: 0;
        font-size: 0.9rem;
    }

    .info-grid dt {
        color: #888;
        font-weight: 400;
    }

    .info-grid dd {
        margin: 0;
        word-break: break-word;
    }

    .device-row {
        display: flex;
        align-items: center;
        gap: 12px;
        padding: 10px;
        margin: 0 -10px;
        border-radius: 8px;
        color: inherit;
        text-decoration: none;
    }

    .device-row + .device-row {
        border-top: 1px solid #e9edf3;
    }

    .device-row:hover {
        background-color: #f5f7fc;
    }

    .device-icon {
        display: flex;
        justify-content: center;
        align-items: center;
        flex-shrink: 0;
        width: 34px;
        height: 34px;
        border-radius: 10px;
        background-color: #eef2fb;
        color: #7184b7;
    }

    .device-info {
        flex: 1;
        min-width: 0;
    }

    .device-hostname {
        font-weight: 600;
        font-size: 0.9rem;
        color: #294fa8;
    }

    .device-meta {
        font-size: 0.8rem;
        color: #888;
    }

    .device-status {
        flex-shrink: 0;
    }
</style>
