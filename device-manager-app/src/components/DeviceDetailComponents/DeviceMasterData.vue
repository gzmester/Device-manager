<script setup>
import { BCard, BTableSimple, BTbody, BTr, BTd } from 'bootstrap-vue-next'
import { formatDate } from '@/utils/devices'

defineProps({
    device: {type: Object, required: true}
})
</script>

<template>
    <BCard header="Stamdata" class="mb-3">
        <BTableSimple bordered class="mb-0">
            <BTbody>
                <BTr>
                    <BTd class="fw-bold w-25">Hostname</BTd>
                    <BTd>{{ device.hostname || '-' }}</BTd>
                </BTr>
                <BTr>
                    <BTd class="fw-bold">Serienummer</BTd>
                    <BTd>{{ device.serialNumber || '-' }}</BTd>
                </BTr>
                <BTr>
                    <BTd class="fw-bold">Model</BTd>
                    <BTd>{{ device.modelName || '-' }}</BTd>
                </BTr>
                <BTr>
                    <BTd class="fw-bold">Kategori</BTd>
                    <BTd>{{ device.category?.name || '-' }}</BTd>
                </BTr>
                <BTr>
                    <BTd class="fw-bold">OS</BTd>
                    <BTd>{{ device.os?.name || '-' }}</BTd>
                </BTr>
                <BTr>
                    <BTd class="fw-bold">IT-afdeling</BTd>
                    <BTd>{{ device.itDepartment?.name || '-' }}</BTd>
                </BTr>
                <BTr>
                    <BTd class="fw-bold">Modtaget dato</BTd>
                    <BTd>{{ formatDate(device.bssDate) }}</BTd>
                </BTr>
                <BTr>
                    <BTd class="fw-bold">Kommentar</BTd>
                    <BTd>{{ device.comment || '-' }}</BTd>
                </BTr>
            </BTbody>
        </BTableSimple>
    </BCard>
</template>
