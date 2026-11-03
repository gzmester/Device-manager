<script setup>
import { ref } from 'vue'
import { useAuthStore } from '@/stores/auth'
import { useRoute, useRouter } from 'vue-router'
import SideBar from './components/SideBar.vue'
import { BContainer } from 'bootstrap-vue-next'

const authStore = useAuthStore()
const route = useRoute()
const router = useRouter()

const menuOpen = ref(false)

// Luk menuen når man navigerer (mobil-UX)
function closeMenu() {
  menuOpen.value = false
}

async function logout() {
  await authStore.logout({ silent: true })
  menuOpen.value = false
  router.push('/login')
}
</script>

<template>
  <div id="app" class="app-shell" :class="{ 'menu-open': menuOpen }">
    <!-- Mobil-topbar — kun synlig på små skærme, ikke på login -->
    <header v-if="route.name !== 'login'" class="mobile-topbar">
      <button class="topbar-btn" type="button" @click="menuOpen = true" aria-label="Åbn menu">
        <i class="bi bi-list"></i>
      </button>
      <span class="topbar-title">Device Manager</span>
      <button class="topbar-btn" type="button" @click="logout" aria-label="Log ud">
        <i class="bi bi-box-arrow-right"></i>
      </button>
    </header>

    <div class="app-body d-flex">
      <!-- Sidebar — fast på desktop, drawer på mobil -->
      <SideBar v-if="route.name !== 'login'" :menu-open="menuOpen" @close="closeMenu" />

      <!-- Klikbart overlay bag drawer på mobil -->
      <div
        v-if="menuOpen && route.name !== 'login'"
        class="drawer-overlay"
        @click="closeMenu"
      />

      <BContainer fluid class="app-content mt-4">
        <RouterView />
      </BContainer>
    </div>

    <!-- Toast notifications -->
    <Toast />
  </div>
</template>

<style>
#app {
  font-family: 'Public Sans', system-ui, -apple-system, sans-serif;
}
</style>

<style scoped>
.app-shell {
  min-height: 100vh;
}

/* ── Mobil-topbar (skjules på desktop) ── */
.mobile-topbar {
  display: none;
}

/* ── Drawer-overlay (mobil) ── */
.drawer-overlay {
  position: fixed;
  inset: 0;
  background: rgba(0, 0, 0, 0.45);
  z-index: 1030;
}

/* ── Mobil-layout ── */
@media (max-width: 991.98px) {
  .app-shell.menu-open {
    overflow: hidden;
  }

  .mobile-topbar {
    position: sticky;
    top: 0;
    z-index: 1040;
    display: flex;
    align-items: center;
    justify-content: space-between;
    height: 56px;
    padding: 0 8px;
    background: #ffffff;
    border-bottom: 1px solid #e9edf3;
  }

  .topbar-title {
    font-size: 1rem;
    font-weight: 700;
    letter-spacing: 1px;
    color: #294584;
  }

  .topbar-btn {
    width: 42px;
    height: 42px;
    border: none;
    background: transparent;
    border-radius: 8px;
    font-size: 1.4rem;
    color: #43546e;
    display: inline-flex;
    align-items: center;
    justify-content: center;
  }

  .topbar-btn:active {
    background: #f5f7fc;
  }

  .app-content {
    padding: 0 12px;
    width: 100%;
  }
}
</style>