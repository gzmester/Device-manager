<script setup>
import { ref, reactive, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { BRow, BCol, BFormGroup, BFormInput, BButton, BBadge, BSpinner, BAlert } from 'bootstrap-vue-next'
import { authApi } from '@/api/auth'
import { useAuthStore } from '@/stores/auth'
import { notify } from '@/composables/useNotify'
import { formatDate } from '../UsersViewComponents/format'
import UserAvatar from './UserAvatar.vue'
import { readFieldErrors, passwordProblem, ROLE_LABELS } from './fieldErrors'

const authStore = useAuthStore()
const router = useRouter()

const profile = ref(null)
const loading = ref(true)
const loadError = ref(null)

// ── Profiloplysninger ──
const form = reactive({ fullName: '', email: '' })
const profileErrors = ref({})
const savingProfile = ref(false)
const profileChanged = computed(() =>
    profile.value && (form.fullName !== (profile.value.fullName || '') || form.email !== profile.value.email))

// ── Adgangskode ──
const pw = reactive({ current: '', next: '', repeat: '' })
const pwErrors = ref({})
const savingPassword = ref(false)

const displayName = computed(() => profile.value?.fullName || profile.value?.username || '')
const roleLabel = computed(() => ROLE_LABELS[profile.value?.role] || { text: profile.value?.role, variant: 'secondary' })

function resetForm() {
    form.fullName = profile.value.fullName || ''
    form.email = profile.value.email
    profileErrors.value = {}
}

onMounted(async () => {
    try {
        profile.value = await authApi.me()
        resetForm()
    } catch {
        loadError.value = 'Kunne ikke hente din profil'
    } finally {
        loading.value = false
    }
})

async function saveProfile() {
    profileErrors.value = {}
    savingProfile.value = true
    try {
        profile.value = await authApi.updateMe({ fullName: form.fullName, email: form.email.trim() })
        authStore.setUser({ ...authStore.user, fullName: profile.value.fullName, email: profile.value.email })
        resetForm()
        notify.success('Profilen er gemt')
    } catch (err) {
        profileErrors.value = readFieldErrors(err)
        if (!Object.keys(profileErrors.value).length) notify.error('Kunne ikke gemme profilen')
    } finally {
        savingProfile.value = false
    }
}

async function changePassword() {
    const errors = {}
    if (!pw.current) errors.currentPassword = 'Udfyld din nuværende adgangskode'
    if (passwordProblem(pw.next)) errors.newPassword = passwordProblem(pw.next)
    else if (pw.next !== pw.repeat) errors.repeat = 'Adgangskoderne er ikke ens'
    pwErrors.value = errors
    if (Object.keys(errors).length) return

    savingPassword.value = true
    try {
        await authApi.changeMyPassword(pw.current, pw.next)
        // API'et logger alle sessioner ud — log ind igen med den nye adgangskode
        notify.success('Adgangskoden er skiftet. Log ind igen.')
        await authStore.logout({ silent: true })
        router.push({ name: 'login', query: { redirect: '/settings' } })
    } catch (err) {
        pwErrors.value = readFieldErrors(err)
        if (!Object.keys(pwErrors.value).length) notify.error('Kunne ikke skifte adgangskoden')
    } finally {
        savingPassword.value = false
    }
}

async function logout() {
    await authStore.logout()
    router.push('/login')
}
</script>

<template>
    <div v-if="loading" class="text-center my-5"><BSpinner small /> Henter profil...</div>

    <BAlert v-else-if="loadError" variant="danger" :model-value="true">{{ loadError }}</BAlert>

    <BRow v-else class="g-3">
        <!-- Profilkort -->
        <BCol :md="4">
            <div class="settings-card profile-card">
                <UserAvatar :name="displayName" :size="88" />
                <h5 class="profile-name">{{ displayName }}</h5>
                <span class="profile-username">@{{ profile.username }}</span>
                <BBadge :variant="roleLabel.variant" pill class="mt-2">{{ roleLabel.text }}</BBadge>

                <dl class="profile-meta">
                    <dt>Email</dt>
                    <dd>{{ profile.email }}</dd>
                    <dt>Oprettet</dt>
                    <dd>{{ formatDate(profile.createdAt) }}</dd>
                </dl>

                <BButton variant="outline-secondary" size="sm" class="w-100" @click="logout">
                    <i class="bi bi-box-arrow-right me-1"></i> Log ud
                </BButton>
            </div>
        </BCol>

        <BCol :md="8">
            <!-- Profiloplysninger -->
            <form class="settings-card mb-3" @submit.prevent="saveProfile">
                <div class="settings-card-title">Profiloplysninger</div>
                <BRow class="g-3">
                    <BCol :md="6">
                        <BFormGroup label="Fulde navn" label-for="profile-name" :invalid-feedback="profileErrors.fullName" :state="profileErrors.fullName ? false : null">
                            <BFormInput id="profile-name" v-model="form.fullName" :state="profileErrors.fullName ? false : null" />
                        </BFormGroup>
                    </BCol>
                    <BCol :md="6">
                        <BFormGroup label="Email" label-for="profile-email" :invalid-feedback="profileErrors.email" :state="profileErrors.email ? false : null">
                            <BFormInput id="profile-email" v-model="form.email" type="email" :state="profileErrors.email ? false : null" />
                        </BFormGroup>
                    </BCol>
                    <BCol :md="6">
                        <BFormGroup label="Brugernavn" label-for="profile-username" description="Kan kun ændres af en administrator">
                            <BFormInput id="profile-username" :model-value="profile.username" disabled />
                        </BFormGroup>
                    </BCol>
                    <BCol :md="6">
                        <BFormGroup label="Rolle" label-for="profile-role" description="Kan kun ændres af en administrator">
                            <BFormInput id="profile-role" :model-value="roleLabel.text" disabled />
                        </BFormGroup>
                    </BCol>
                </BRow>
                <div class="settings-form-actions">
                    <BButton variant="link" class="text-secondary" :disabled="!profileChanged || savingProfile" @click="resetForm">Fortryd</BButton>
                    <BButton type="submit" class="btn-navy" :disabled="!profileChanged || savingProfile">
                        <BSpinner v-if="savingProfile" small class="me-1" /> Gem ændringer
                    </BButton>
                </div>
            </form>

            <!-- Skift adgangskode -->
            <form class="settings-card" @submit.prevent="changePassword">
                <div class="settings-card-title">Skift adgangskode</div>
                <p class="settings-card-hint">Mindst 8 tegn med mindst ét tal og ét stort bogstav. Du bliver logget ud bagefter.</p>
                <BRow class="g-3">
                    <BCol :md="4">
                        <BFormGroup label="Nuværende" label-for="pw-current" :invalid-feedback="pwErrors.currentPassword" :state="pwErrors.currentPassword ? false : null">
                            <BFormInput id="pw-current" v-model="pw.current" type="password" autocomplete="current-password" :state="pwErrors.currentPassword ? false : null" />
                        </BFormGroup>
                    </BCol>
                    <BCol :md="4">
                        <BFormGroup label="Ny adgangskode" label-for="pw-new" :invalid-feedback="pwErrors.newPassword" :state="pwErrors.newPassword ? false : null">
                            <BFormInput id="pw-new" v-model="pw.next" type="password" autocomplete="new-password" :state="pwErrors.newPassword ? false : null" />
                        </BFormGroup>
                    </BCol>
                    <BCol :md="4">
                        <BFormGroup label="Gentag ny" label-for="pw-repeat" :invalid-feedback="pwErrors.repeat" :state="pwErrors.repeat ? false : null">
                            <BFormInput id="pw-repeat" v-model="pw.repeat" type="password" autocomplete="new-password" :state="pwErrors.repeat ? false : null" />
                        </BFormGroup>
                    </BCol>
                </BRow>
                <div class="settings-form-actions">
                    <BButton type="submit" class="btn-navy" :disabled="savingPassword || !pw.current || !pw.next">
                        <BSpinner v-if="savingPassword" small class="me-1" /> Skift adgangskode
                    </BButton>
                </div>
            </form>
        </BCol>
    </BRow>
</template>

<style scoped>
    .profile-card {
        display: flex;
        flex-direction: column;
        align-items: center;
        text-align: center;
        height: 100%;
    }

    .profile-name {
        font-weight: 700;
        margin: 14px 0 0;
    }

    .profile-username {
        color: #888;
        font-size: 0.9rem;
    }

    .profile-meta {
        width: 100%;
        margin: 20px 0;
        padding-top: 16px;
        border-top: 1px solid #e9edf3;
        text-align: left;
        font-size: 0.9rem;
    }

    .profile-meta dt {
        color: #888;
        font-weight: 400;
        font-size: 0.8rem;
    }

    .profile-meta dd {
        margin-bottom: 10px;
        word-break: break-word;
    }
</style>
