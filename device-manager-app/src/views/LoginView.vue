<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { notify } from '@/composables/useNotify'

const authStore = useAuthStore()
const router = useRouter()

const apiKey = ref('')
const error = ref(null)

async function handleLogin() {
  error.value = null
  if (!apiKey.value.trim()) {
    error.value = 'Indtast en gyldig API-nøgle'
    notify.warning('Indtast en API-nøgle')
    return
  }
  // TODO: Valider API-nøgle mod backend
  // Midlertidigt: gem nøglen og naviger til dashboard
  authStore.setApiKey(apiKey.value.trim(), 1) // roleId 1 = admin
  router.push('/')
}
</script>

<template>
  <BRow class="justify-content-center mt-5">
    <BCol cols="12" md="6" lg="4">
      <BCard header="Device Manager Login" header-tag="h3" class="text-center">
        <BForm @submit.prevent="handleLogin">
          <BFormGroup label="API-nøgle" label-for="api-key-input">
            <BFormInput
              id="api-key-input"
              v-model="apiKey"
              type="password"
              placeholder="tbx_..."
              required
            />
          </BFormGroup>

          <BAlert v-if="error" variant="danger" :model-value="true" class="mt-3">
            {{ error }}
          </BAlert>

          <BButton type="submit" variant="primary" class="mt-3 w-100">
            Log ind
          </BButton>
        </BForm>
      </BCard>
    </BCol>
  </BRow>
</template>