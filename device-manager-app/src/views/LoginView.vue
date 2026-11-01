<script setup>
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { BForm, BFormGroup, BFormInput, BButton, BAlert, BSpinner } from 'bootstrap-vue-next'
import { useAuthStore } from '@/stores/auth'

const authStore = useAuthStore()
const route = useRoute()
const router = useRouter()

const username = ref('')
const password = ref('')
const error = ref(null)
const loading = ref(false)

async function handleLogin() {
  error.value = null
  if (!username.value.trim() || !password.value) {
    error.value = 'Udfyld brugernavn og adgangskode'
    return
  }

  loading.value = true
  try {
    await authStore.login(username.value.trim(), password.value)
    router.push(route.query.redirect || '/')
  } catch (err) {
    error.value = err.response?.data?.error || 'Kunne ikke logge ind'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="login-page">
    <div class="login-card">
      <div class="login-brand">
        <i class="bi bi-display brand-icon"></i>
        <span class="brand-text">Device Manager</span>
      </div>
      <p class="login-subtitle">Log ind med din bruger</p>

      <BForm @submit.prevent="handleLogin">
        <BFormGroup label="Brugernavn" label-for="username-input" class="mb-3">
          <BFormInput id="username-input" v-model="username" autocomplete="username" autofocus />
        </BFormGroup>

        <BFormGroup label="Adgangskode" label-for="password-input">
          <BFormInput id="password-input" v-model="password" type="password" autocomplete="current-password" />
        </BFormGroup>

        <BAlert v-if="error" variant="danger" :model-value="true" class="mt-3 mb-0">
          {{ error }}
        </BAlert>

        <BButton type="submit" class="login-button mt-4 w-100" :disabled="loading">
          <BSpinner v-if="loading" small class="me-2" />
          Log ind
        </BButton>
      </BForm>
    </div>
  </div>
</template>

<style scoped>
  .login-page {
    display: flex;
    justify-content: center;
    align-items: center;
    min-height: 100vh;
    margin: -1.5rem -0.75rem 0;
    background-color: #f4f6fa;
  }

  .login-card {
    width: 100%;
    max-width: 380px;
    background: white;
    border-radius: 10px;
    padding: 32px;
    box-shadow: 0 1px 3px rgba(0,0,0,0.08);
  }

  .login-brand {
    display: flex;
    align-items: center;
    gap: 12px;
  }

  .brand-icon {
    font-size: 1.4rem;
    color: #3657a7;
  }

  .brand-text {
    font-size: 1.05rem;
    font-weight: 700;
    letter-spacing: 1.5px;
    color: #294584;
  }

  .login-subtitle {
    color: #888;
    font-size: 0.9rem;
    margin: 8px 0 24px;
  }

  .login-button {
    background-color: rgb(0, 37, 70);
    border-color: rgb(0, 37, 70);
  }

  .login-button:hover {
    background-color: rgb(0, 25, 50);
    border-color: rgb(0, 25, 50);
  }
</style>
