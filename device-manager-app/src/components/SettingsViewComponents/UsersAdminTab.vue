<script setup>
import { ref, reactive, computed, onMounted } from 'vue'
import {
    BTable, BBadge, BButton, BSpinner, BAlert, BModal, BRow, BCol,
    BFormGroup, BFormInput, BFormSelect, BDropdown, BDropdownItem, BDropdownDivider
} from 'bootstrap-vue-next'
import { adminUserApi } from '@/api/adminUsers'
import { useAuthStore } from '@/stores/auth'
import { notify } from '@/composables/useNotify'
import { formatDate } from '../UsersViewComponents/format'
import UserAvatar from './UserAvatar.vue'
import { readFieldErrors, passwordProblem, ROLE_LABELS } from './fieldErrors'

const authStore = useAuthStore()

const users = ref([])
const roles = ref([])
const loading = ref(true)
const loadError = ref(null)

const fields = [
    { key: 'user', label: 'Bruger' },
    { key: 'email', label: 'Email' },
    { key: 'role', label: 'Rolle' },
    { key: 'isActive', label: 'Status' },
    { key: 'createdAt', label: 'Oprettet' },
    { key: 'actions', label: '', thClass: 'text-end', tdClass: 'text-end' }
]

const roleOptions = computed(() => roles.value.map(r => ({ value: r.id, text: ROLE_LABELS[r.name]?.text || r.name })))
const activeCount = computed(() => users.value.filter(u => u.isActive).length)

const roleLabel = (user) => ROLE_LABELS[user.role?.name] || { text: user.role?.name || '—', variant: 'secondary' }
const isMe = (user) => user.id === authStore.user?.id

async function load() {
    loading.value = true
    loadError.value = null
    try {
        const [userList, roleList] = await Promise.all([adminUserApi.getAll(), adminUserApi.getRoles()])
        users.value = [...userList].sort((a, b) => Number(b.isActive) - Number(a.isActive) || a.username.localeCompare(b.username))
        roles.value = roleList
    } catch (err) {
        loadError.value = err.response?.status === 403
            ? 'Du har ikke adgang til brugeradministration'
            : 'Kunne ikke hente brugere'
    } finally {
        loading.value = false
    }
}

onMounted(load)

// ── Dialoger: opret, skift rolle, nulstil adgangskode, deaktivér ──
const dialog = reactive({ open: false, type: null, user: null, saving: false, errors: {} })
const createForm = reactive({ username: '', fullName: '', email: '', password: '', roleId: null })
const roleForm = reactive({ roleId: null })
const passwordForm = reactive({ password: '', repeat: '' })

const dialogTitle = computed(() => ({
    create: 'Opret bruger',
    role: 'Skift rolle',
    password: 'Nulstil adgangskode',
    deactivate: 'Deaktivér bruger'
}[dialog.type]))

function openDialog(type, user = null) {
    Object.assign(dialog, { open: true, type, user, saving: false, errors: {} })
    if (type === 'create') {
        const viewer = roles.value.find(r => r.name === 'viewer')
        Object.assign(createForm, { username: '', fullName: '', email: '', password: '', roleId: viewer?.id ?? null })
    }
    if (type === 'role') roleForm.roleId = user.roleId
    if (type === 'password') Object.assign(passwordForm, { password: '', repeat: '' })
}

async function submitDialog() {
    const errors = {}
    if (dialog.type === 'create') {
        if (!createForm.username.trim()) errors.username = 'Udfyld brugernavn'
        if (!createForm.email.trim()) errors.email = 'Udfyld email'
        if (passwordProblem(createForm.password)) errors.password = passwordProblem(createForm.password)
    }
    if (dialog.type === 'password') {
        if (passwordProblem(passwordForm.password)) errors.password = passwordProblem(passwordForm.password)
        else if (passwordForm.password !== passwordForm.repeat) errors.repeat = 'Adgangskoderne er ikke ens'
    }
    dialog.errors = errors
    if (Object.keys(errors).length) return

    dialog.saving = true
    try {
        const name = dialog.user ? (dialog.user.fullName || dialog.user.username) : createForm.username
        if (dialog.type === 'create') {
            await adminUserApi.create({ ...createForm, username: createForm.username.trim(), email: createForm.email.trim() })
            notify.success(`Brugeren ${name} er oprettet`)
        } else if (dialog.type === 'role') {
            await adminUserApi.changeRole(dialog.user.id, roleForm.roleId)
            notify.success(`Rollen for ${name} er ændret`)
        } else if (dialog.type === 'password') {
            await adminUserApi.resetPassword(dialog.user.id, passwordForm.password)
            notify.success(`Adgangskoden for ${name} er nulstillet`)
        } else if (dialog.type === 'deactivate') {
            await adminUserApi.deactivate(dialog.user.id)
            notify.success(`${name} er deaktiveret`)
        }
        dialog.open = false
        await load()
    } catch (err) {
        dialog.errors = readFieldErrors(err)
        if (!Object.keys(dialog.errors).length) notify.error(err.response?.data?.error || 'Handlingen mislykkedes')
    } finally {
        dialog.saving = false
    }
}

const fieldState = (key) => (dialog.errors[key] ? false : null)
</script>

<template>
    <div class="settings-card">
        <div class="tab-header">
            <div>
                <div class="settings-card-title mb-0">Brugere</div>
                <span class="tab-subtext">{{ users.length }} brugere · {{ activeCount }} aktive</span>
            </div>
            <BButton class="btn-navy" size="sm" :disabled="loading || !!loadError" @click="openDialog('create')">
                <i class="bi bi-person-plus me-1"></i> Opret bruger
            </BButton>
        </div>

        <BAlert v-if="loadError" variant="danger" :model-value="true" class="mb-0">{{ loadError }}</BAlert>

        <div v-else class="table-wrapper">
            <BTable
                class="table mb-0"
                thead-class="table-head"
                :items="users"
                :fields="fields"
                :busy="loading"
                :tbody-tr-class="(item) => (item && !item.isActive ? 'row-inactive' : '')"
                responsive
                show-empty
                empty-text="Ingen brugere"
            >
                <template #table-busy>
                    <div class="text-center my-4"><BSpinner small /> Henter brugere...</div>
                </template>

                <template #cell(user)="{ item }">
                    <div class="user-cell">
                        <UserAvatar :name="item.fullName || item.username" :size="34" />
                        <div>
                            <div class="fw-semibold">
                                {{ item.fullName || item.username }}
                                <BBadge v-if="isMe(item)" variant="light" class="ms-1 me-badge">Dig</BBadge>
                            </div>
                            <div class="user-username">@{{ item.username }}</div>
                        </div>
                    </div>
                </template>

                <template #cell(role)="{ item }">
                    <BBadge :variant="roleLabel(item).variant" pill>{{ roleLabel(item).text }}</BBadge>
                </template>

                <template #cell(isActive)="{ value }">
                    <BBadge :variant="value ? 'success' : 'secondary'" pill>{{ value ? 'Aktiv' : 'Deaktiveret' }}</BBadge>
                </template>

                <template #cell(createdAt)="{ value }">{{ formatDate(value) }}</template>

                <template #cell(actions)="{ item }">
                    <BDropdown
                        v-if="item.isActive"
                        variant="link"
                        size="sm"
                        no-caret
                        end
                        toggle-class="action-toggle"
                        :disabled="isMe(item)"
                        :title="isMe(item) ? 'Du kan ikke ændre din egen konto her' : 'Handlinger'"
                    >
                        <template #button-content><i class="bi bi-three-dots"></i></template>
                        <BDropdownItem @click="openDialog('role', item)"><i class="bi bi-shield me-2"></i>Skift rolle</BDropdownItem>
                        <BDropdownItem @click="openDialog('password', item)"><i class="bi bi-key me-2"></i>Nulstil adgangskode</BDropdownItem>
                        <BDropdownDivider />
                        <BDropdownItem variant="danger" @click="openDialog('deactivate', item)"><i class="bi bi-person-x me-2"></i>Deaktivér</BDropdownItem>
                    </BDropdown>
                </template>
            </BTable>
        </div>
    </div>

    <BModal v-model="dialog.open" :title="dialogTitle" centered>
        <form id="user-dialog-form" @submit.prevent="submitDialog">
            <!-- Opret -->
            <BRow v-if="dialog.type === 'create'" class="g-3">
                <BCol :md="6">
                    <BFormGroup label="Brugernavn" :invalid-feedback="dialog.errors.username" :state="fieldState('username')">
                        <BFormInput v-model="createForm.username" autocomplete="off" :state="fieldState('username')" />
                    </BFormGroup>
                </BCol>
                <BCol :md="6">
                    <BFormGroup label="Fulde navn">
                        <BFormInput v-model="createForm.fullName" autocomplete="off" />
                    </BFormGroup>
                </BCol>
                <BCol :md="12">
                    <BFormGroup label="Email" :invalid-feedback="dialog.errors.email" :state="fieldState('email')">
                        <BFormInput v-model="createForm.email" type="email" autocomplete="off" :state="fieldState('email')" />
                    </BFormGroup>
                </BCol>
                <BCol :md="6">
                    <BFormGroup label="Adgangskode" description="Mindst 8 tegn, ét tal og ét stort bogstav" :invalid-feedback="dialog.errors.password" :state="fieldState('password')">
                        <BFormInput v-model="createForm.password" type="password" autocomplete="new-password" :state="fieldState('password')" />
                    </BFormGroup>
                </BCol>
                <BCol :md="6">
                    <BFormGroup label="Rolle">
                        <BFormSelect v-model="createForm.roleId" :options="roleOptions" />
                    </BFormGroup>
                </BCol>
            </BRow>

            <!-- Skift rolle -->
            <template v-else-if="dialog.type === 'role'">
                <p class="dialog-text">Vælg ny rolle for <strong>{{ dialog.user.fullName || dialog.user.username }}</strong>. Brugeren bliver logget ud og skal logge ind igen.</p>
                <BFormSelect v-model="roleForm.roleId" :options="roleOptions" />
            </template>

            <!-- Nulstil adgangskode -->
            <BRow v-else-if="dialog.type === 'password'" class="g-3">
                <BCol :md="12">
                    <p class="dialog-text mb-0">Sæt en ny adgangskode for <strong>{{ dialog.user.fullName || dialog.user.username }}</strong>. Brugeren bliver logget ud.</p>
                </BCol>
                <BCol :md="6">
                    <BFormGroup label="Ny adgangskode" :invalid-feedback="dialog.errors.password" :state="fieldState('password')">
                        <BFormInput v-model="passwordForm.password" type="password" autocomplete="new-password" :state="fieldState('password')" />
                    </BFormGroup>
                </BCol>
                <BCol :md="6">
                    <BFormGroup label="Gentag" :invalid-feedback="dialog.errors.repeat" :state="fieldState('repeat')">
                        <BFormInput v-model="passwordForm.repeat" type="password" autocomplete="new-password" :state="fieldState('repeat')" />
                    </BFormGroup>
                </BCol>
            </BRow>

            <!-- Deaktivér -->
            <p v-else-if="dialog.type === 'deactivate'" class="dialog-text mb-0">
                Er du sikker på, at du vil deaktivere <strong>{{ dialog.user.fullName || dialog.user.username }}</strong>?
                Brugeren bliver logget ud og kan ikke længere logge ind.
            </p>
        </form>

        <template #footer>
            <BButton variant="link" class="text-secondary" @click="dialog.open = false">Annullér</BButton>
            <BButton
                type="submit"
                form="user-dialog-form"
                :variant="dialog.type === 'deactivate' ? 'danger' : undefined"
                :class="{ 'btn-navy': dialog.type !== 'deactivate' }"
                :disabled="dialog.saving"
            >
                <BSpinner v-if="dialog.saving" small class="me-1" />
                {{ { create: 'Opret', role: 'Gem rolle', password: 'Nulstil', deactivate: 'Deaktivér' }[dialog.type] }}
            </BButton>
        </template>
    </BModal>
</template>

<style scoped>
    .tab-header {
        display: flex;
        justify-content: space-between;
        align-items: center;
        margin-bottom: 16px;
    }

    .tab-subtext {
        color: #888;
        font-size: 0.85rem;
    }

    .table-wrapper {
        border: 1px solid rgba(222, 226, 230);
        border-radius: 10px;
        overflow: hidden;
    }

    :deep(.table-head th) {
        background-color: rgba(0, 37, 70);
        color: white;
        font-weight: 600;
        font-size: 0.85rem;
        padding-left: 16px;
    }

    :deep(td) {
        padding-left: 16px;
        font-size: 0.9rem;
        vertical-align: middle;
    }

    :deep(.row-inactive td) {
        color: #9aa3b2;
    }

    .user-cell {
        display: flex;
        align-items: center;
        gap: 10px;
    }

    .user-username {
        color: #888;
        font-size: 0.8rem;
    }

    .me-badge {
        font-weight: 500;
        color: #294fa8;
        background-color: #e8eefc !important;
    }

    :deep(.action-toggle) {
        color: #43546e;
    }

    .dialog-text {
        color: #43546e;
        font-size: 0.95rem;
    }
</style>
