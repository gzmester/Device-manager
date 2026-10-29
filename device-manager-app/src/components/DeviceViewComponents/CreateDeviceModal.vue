<script setup>
    import { BFormGroup, BFormInput, BFormTextarea, BFormSelect, BModal } from 'bootstrap-vue-next';
    import { computed, ref, watch } from 'vue'
    import { useDeviceStore } from '@/stores/devices'
    import { useRouter } from 'vue-router'

    const props = defineProps({
        itDepartments: {type: Array, default: () => []},
        categories: {type: Array, default: () => []},
        operatingSystems: {type: Array, default: () => []}
    })

    const saveTried = ref(false)

    // Sættes til true når brugeren forlader feltet (@blur), så fejl vises med det samme i stedet for først ved gem
    const touched = ref({
        hostname: false,
        serialNumber: false,
        modelName: false,
        bssDate: false,
        imei: false,
        categoryId: false,
        osId: false,
        itDepartmentId: false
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

    const router = useRouter()
    const deviceStore = useDeviceStore()

    const hostnameValid = computed(() => {
        const hostname = form.value.hostname.trim()
        return hostname.length >= 4 && /^[a-zA-Z0-9-]+$/.test(hostname)
    })

    const serialNumberValid = computed(() => {
        const serialNumber = form.value.serialNumber.trim()
        return serialNumber.length >= 6 && serialNumber.length <= 25 && /^[a-zA-Z0-9]+$/.test(serialNumber)
    })

    const modelNameValid = computed(() => {
        const modelName = form.value.modelName.trim()
        return modelName.length > 0 && modelName.length <= 200
    })

    // Dagens dato som "YYYY-MM-DD" i lokal tid, samme format som <input type="date">
    //Full year giver 2026, getmonth giver måned dag men starter ved 0 så fx oktober er 9. derfor plus 1 så det passer med 10
    //.padStart(2, '0') fylder op med nuller forfra, til teksten er 2 tegn: "9" bliver til "09", mens "10" forbliver "10".
    //Samme med getDate
    const now = new Date()
    const today = `${now.getFullYear()}-${String(now.getMonth() + 1).padStart(2, '0')}-${String(now.getDate()).padStart(2, '0')}`

    const bssDateValid = computed(() => {
        const bssDate = form.value.bssDate.trim()
        return bssDate.length > 0 && bssDate <= today
    })

    const categoryValid = computed(() => {
        const category = form.value.categoryId
        return category > 0
    })

    const itDepartmentValid = computed(() => {
        const itDepartment = form.value.itDepartmentId
        return itDepartment > 0
    })
    
    const osValid = computed(() => {
        const os = form.value.osId
        return os > 0
    })

    // Kategorinavne der kræver/tillader IMEI. Skrives med små bogstaver, da navnet sammenlignes i lowercase
    const phoneCategories = ['android phone', 'iphone', 'phone']
    const tabletCategories = ['ipad', 'android tablet', 'android']

    // Formen gemmer kun kategoriens id, så navnet slås op i listen af kategorier
    const categoryName = computed(() => {
        const category = props.categories.find(c => c.id === form.value.categoryId)
        return category ? category.name.trim().toLowerCase() : ''
    })

    const isPhone = computed(() => phoneCategories.includes(categoryName.value))
    const isTablet = computed(() => tabletCategories.includes(categoryName.value))
    const showImei = computed(() => isPhone.value || isTablet.value)
    const show = defineModel()

    // Telefon: IMEI er påkrævet. Tablet: valgfri (afhænger af mobilforbindelse), men skal være gyldig hvis udfyldt.
    // Andre kategorier: feltet er skjult og derfor altid gyldigt
    const IMEIValid = computed(() => {
        const imei = form.value.imei.trim()
        if (isPhone.value) return /^[0-9]{15}$/.test(imei)
        if (isTablet.value) return imei.length === 0 || /^[0-9]{15}$/.test(imei)
        return true
    })

    const formValid = computed(() => {
        return hostnameValid.value && serialNumberValid.value && modelNameValid.value && bssDateValid.value && categoryValid.value && itDepartmentValid.value && osValid.value && IMEIValid.value
    })

    // Skifter brugeren til en kategori uden IMEI (fx computer), ryddes feltet med det samme
    watch(showImei, (visible) => {
        if (!visible) {
            form.value.imei = ''
            touched.value.imei = false
        }
    })

    watch(show, (visible) => {
        if(!visible) {
            resetForm()
        }
    })

    function fieldState(isValid, fieldName)
    {
        return isValid ? true : (touched.value[fieldName]|| saveTried.value) ? false : null
    }

    async function handleSave(event)
    {
        event.preventDefault() //Modalen forbliver åben
        
        const valid = formValid.value

        if(!valid)
        {
            saveTried.value = true
            return 
        }    
        
        const payload = {
            hostname: form.value.hostname.trim(),
            serialNumber: form.value.serialNumber.trim(),
            modelName: form.value.modelName.trim(),
            bssDate: form.value.bssDate.trim(),
            categoryId: form.value.categoryId,
            osId: form.value.osId,
            itDepartmentId: form.value.itDepartmentId,
            comment: form.value.comment.trim() || null,
            imei: form.value.imei.trim() || null,
            deviceActive: true
        }

        const created =  await deviceStore.createDevice(payload)

        if(!created)
        {
            return 
        }

        show.value = false
        router.push(`/devices/${created.id}`)
    }

    function resetForm(){
        form.value = {
        hostname: '',
        serialNumber: '',
        modelName: '',
        bssDate: '',
        comment: '',
        imei: '',
        categoryId: null,
        osId: null,
        itDepartmentId: null
    }

    touched.value = {
        hostname: false,
        serialNumber: false,
        modelName: false,
        bssDate: false,
        imei: false,
        categoryId: false,
        osId: false,
        itDepartmentId: false
    }

    saveTried.value = false
    }

</script>

<template>
    <BModal v-model="show" title="Opret Enhed" ok-title="Opret Enhed" cancel-title="Afbryd" @ok="handleSave">
        <BFormGroup :state="fieldState(hostnameValid, 'hostname')" invalid-feedback="Hostname skal mindst være 4 tegn og må kun indeholde bogstaver, tal og -" label="Hostname" >
            <BFormInput :state="fieldState(hostnameValid, 'hostname')" v-model="form.hostname" @blur="touched.hostname = true" />
        </BFormGroup>
        <BFormGroup :state="fieldState(serialNumberValid, 'serialNumber')" invalid-feedback="Serienummer skal være 6-25 tegn og må kun indeholde bogstaver og tal" label="Serienummer">
            <BFormInput :state="fieldState(serialNumberValid, 'serialNumber')" v-model="form.serialNumber" @blur="touched.serialNumber = true" />
        </BFormGroup>
        <BFormGroup :state="fieldState(modelNameValid, 'modelName')" invalid-feedback="Modelnavn skal udfyldes og må højst være 200 tegn" label="Modelnavn">
            <BFormInput :state="fieldState(modelNameValid, 'modelName')" v-model="form.modelName" @blur="touched.modelName = true" />
        </BFormGroup>
        <BFormGroup :state="fieldState(bssDateValid, 'bssDate')" invalid-feedback="Modtaget dato skal udfyldes og må ikke ligge i fremtiden" label="Modtaget dato">
            <BFormInput :state="fieldState(bssDateValid, 'bssDate')" v-model="form.bssDate" type="date" :max="today" @blur="touched.bssDate = true" />
        </BFormGroup>
        <BFormGroup label="Kommentar">
            <BFormTextarea v-model="form.comment" />
        </BFormGroup>
        <BFormGroup :state="fieldState(categoryValid, 'categoryId')" invalid-feedback="Vælg en kategori" label="Kategori">
            <BFormSelect
            v-model="form.categoryId"
            :options="props.categories"
            :state="fieldState(categoryValid, 'categoryId')"
            value-field="id"
            text-field="name"
            @blur="touched.categoryId = true"
            />
        </BFormGroup>
        <BFormGroup v-if="showImei" :state="isTablet && !form.imei ? null : fieldState(IMEIValid, 'imei')" invalid-feedback="IMEI skal være præcis 15 cifre" :label="isTablet ? 'IMEI (valgfri)' : 'IMEI'">
            <BFormInput :state="isTablet && !form.imei ? null : fieldState(IMEIValid, 'imei')" v-model="form.imei" inputmode="numeric" maxlength="15" @blur="touched.imei = true" />
        </BFormGroup>
        <BFormGroup :state="fieldState(itDepartmentValid, 'itDepartmentId')" invalid-feedback="Vælg en IT-afdeling" label="IT-afdeling">
            <BFormSelect
                v-model="form.itDepartmentId"
                :options="props.itDepartments"
                :state="fieldState(itDepartmentValid, 'itDepartmentId')"
                value-field="id"
                text-field="name"
                @blur="touched.itDepartmentId = true"
            />
        </BFormGroup>
        <BFormGroup :state="fieldState(osValid, 'osId')" invalid-feedback="Vælg et operativsystem" label="Operativsystem">
            <BFormSelect
                v-model="form.osId"
                :options="props.operatingSystems"
                :state="fieldState(osValid, 'osId')"
                value-field="id"
                text-field="name"
                @blur="touched.osId = true"
            />
        </BFormGroup>
    </BModal>
</template>

<style scoped>

</style>