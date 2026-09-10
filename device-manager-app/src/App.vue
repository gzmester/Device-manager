<script setup lang="ts">
import { Navbar } from 'bootstrap-vue-next'
import { useAuthStore } from '@/stores/auth'
import { useRouter } from 'vue-router'

const authStore = useAuthStore()
const router = useRouter()

function logout() {
  authStore.clearApiKey()
  router.push('/login')
}
</script>

<template>
  <div id="app">
    <BNavbar variant="dark" type="dark" class="bg-primary">
      <BNavbarBrand href="/">Device Manager</BNavbarBrand>
      <BNavbarNav class="ms-auto">
        <BNavItem v-if="authStore.isAuthenticated" @click="logout">
          Log ud
        </BNavItem>
      </BNavbarNav>
    </BNavbar>

    <BContainer class="mt-4">
      <RouterView />
    </BContainer>
  </div>
</template>

<style>
#app {
  font-family: 'Inter', system-ui, -apple-system, sans-serif;
}
</style>