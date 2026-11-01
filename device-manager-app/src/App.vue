<script setup>
import { useAuthStore } from '@/stores/auth'
import { useRoute, useRouter } from 'vue-router'
import SideBar from './components/SideBar.vue'
import { BContainer } from 'bootstrap-vue-next'

const authStore = useAuthStore()
const route = useRoute()
const router = useRouter()

async function logout() {
  await authStore.logout()
  router.push('/login')
}
</script>

<template>
  <div id="app" class="d-flex">
    <!--Sidebar-->
    <SideBar v-if="route.name !== 'login'" />

    <!-- <BNavbar variant="dark" type="dark" class="bg-primary">
      <BNavbarBrand href="/">Device Manager</BNavbarBrand>
      <BNavbarNav class="ms-auto">
        <BNavItem v-if="authStore.isAuthenticated" @click="logout">
          Log ud
        </BNavItem>
      </BNavbarNav>
    </BNavbar> -->

    <BContainer fluid class="mt-4">
      <RouterView />
    </BContainer>

    <!-- Toast notifications -->
    <Toast />
  </div>
</template>

<style>
#app {
  font-family: 'Public Sans', system-ui, -apple-system, sans-serif;
}
</style>