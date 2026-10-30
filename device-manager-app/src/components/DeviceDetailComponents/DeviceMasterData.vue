<script setup>
import { BCard, BTableSimple, BTbody, BTr, BTd } from 'bootstrap-vue-next'
import { formatDate } from '@/utils/devices'
import CopyButton from '../CopyButton.vue'
import DeviceComment from './DeviceComment.vue'

defineProps({
    device: {type: Object, required: true}
})
</script>

<template>
    <BCard header="Stamdata" class="mb-3">
        <BTableSimple class="master-table mb-0">
            <BTbody>
                <BTr>
                    <BTd class="field-label">Hostname</BTd>
                    <BTd>
                        {{ device.hostname || '-' }}
                        <CopyButton :value="device.hostname" label="hostname" />
                    </BTd>
                </BTr>
                <BTr>
                    <BTd class="field-label">Serienummer</BTd>
                    <BTd>
                        {{ device.serialNumber || '-' }}
                        <CopyButton :value="device.serialNumber" label="serienummer" />
                    </BTd>
                </BTr>
                <BTr>
                    <BTd class="field-label">Model</BTd>
                    <BTd>{{ device.modelName || '-' }}</BTd>
                </BTr>
                <BTr>
                    <BTd class="field-label">Kategori</BTd>
                    <BTd>{{ device.category?.name || '-' }}</BTd>
                </BTr>
                <BTr>
                    <BTd class="field-label">OS</BTd>
                    <BTd>{{ device.os?.name || '-' }}</BTd>
                </BTr>
                <BTr>
                    <BTd class="field-label">IT-afdeling</BTd>
                    <BTd>{{ device.itDepartment?.name || '-' }}</BTd>
                </BTr>
                <BTr>
                    <BTd class="field-label">Modtaget dato</BTd>
                    <BTd>{{ formatDate(device.bssDate) }}</BTd>
                </BTr>
                <BTr>
                    <BTd class="field-label">Garanti</BTd>
                    <BTd>{{ formatDate(device.warranty) }}</BTd>
                </BTr>
                <BTr>
                    <BTd class="field-label comment-label">Kommentar</BTd>
                    <BTd>
                        <DeviceComment :key="device.id" :device="device" />
                    </BTd>
                </BTr>
            </BTbody>
        </BTableSimple>
    </BCard>
</template>

<style scoped>
    .master-table :deep(td) {
        padding: 12px 8px;
        vertical-align: middle;
        border-bottom-color: #eef0f4;
    }

    .master-table :deep(tr:last-child td) {
        border-bottom-width: 0;
    }

    .master-table :deep(.field-label) {
        width: 25%;
        color: #888;
    }

    .master-table :deep(.comment-label) {
        vertical-align: top;
    }
</style>
