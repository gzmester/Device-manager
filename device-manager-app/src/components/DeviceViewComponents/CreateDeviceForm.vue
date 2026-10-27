<script setup>
    import { BFormGroup, BFormInput, BFormTextarea, BFormSelect } from 'bootstrap-vue-next';
    import { ref } from 'vue'

    const props = defineProps({
        itDepartments: {type: Array, default: () => []},
        categories: {type: Array, default: () => []},
        operatingSystems: {type: Array, default: () => []}
    })

    const form = ref({
        hostname: '',
        serialNumber: '',
        modelName: '',
        bssDate: '',
        comment: '',
        imei: '',
        categoryId: null,
        osId: null,
        itDepartmentId: null
    })

</script>

<template>
    <BFormGroup label="Hostname">
        <BFormInput v-model="form.hostname" />
    </BFormGroup>
    <BFormGroup label="Serienummer">
        <BFormInput v-model="form.serialNumber" />
    </BFormGroup>
    <BFormGroup label="Modelnavn">
        <BFormInput v-model="form.modelName" />
    </BFormGroup>
    <BFormGroup label="Modtaget dato">
        <BFormInput v-model="form.bssDate" type="date" />
    </BFormGroup>
    <BFormGroup label="Kommentar">
        <BFormTextarea v-model="form.comment" />
    </BFormGroup>
    <BFormGroup label="IMEI">
        <BFormInput v-model="form.imei" />
    </BFormGroup>
    <BFormGroup label="Kategori">
        <BFormSelect
            v-model="form.categoryId"
            :options="props.categories"
            value-field="id"
            text-field="name"
        />
    </BFormGroup>
    <BFormGroup label="IT-afdeling">
        <BFormSelect
            v-model="form.itDepartmentId"
            :options="props.itDepartments"
            value-field="id"
            text-field="name"
        />
    </BFormGroup>
    <BFormGroup label="Operativsystem">
        <BFormSelect
            v-model="form.osId"
            :options="props.operatingSystems"
            value-field="id"
            text-field="name"
        />
    </BFormGroup>

    <pre>{{ form }}</pre>

</template>

<style scoped>

</style>