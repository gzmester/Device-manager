<script setup>
import { computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { BButton } from 'bootstrap-vue-next'
import { useAuthStore } from '@/stores/auth'
import PageHeader from '../components/PageHeader.vue'
import ProfileTab from '../components/SettingsViewComponents/ProfileTab.vue'
import UsersAdminTab from '../components/SettingsViewComponents/UsersAdminTab.vue'
import '../components/SettingsViewComponents/settings.css'

const authStore = useAuthStore()
const route = useRoute()
const router = useRouter()

// "Min profil" er for alle indloggede; "Brugere" kun for admin
const tabs = computed(() => [
  { key: 'profile', label: 'Min profil', icon: 'bi-person' },
  ...(authStore.isAdmin ? [{ key: 'users', label: 'Brugere', icon: 'bi-people' }] : [])
])

// Valgt fane gemmes i URL'en (?tab=users), så den overlever genindlæsning
const activeTab = computed({
  get: () => (tabs.value.some(t => t.key === route.query.tab) ? route.query.tab : 'profile'),
  set: (tab) => router.replace({ query: tab === 'profile' ? {} : { tab } })
})
</script>

<template>
  <PageHeader
    title="Indstillinger"
    :subtitle="authStore.isAdmin ? 'Din profil og brugere' : 'Din profil'" />

  <div class="content-wrapper">
    <!-- Ikke logget ind (fx når VITE_AUTH_ENABLED=false) -->
    <div v-if="!authStore.isAuthenticated" class="settings-card login-prompt">
      <i class="bi bi-person-lock login-prompt-icon"></i>
      <h5 class="fw-bold mt-3">Du er ikke logget ind</h5>
      <p class="text-secondary">Log ind for at se din profil og — som administrator — styre brugere.</p>
      <BButton class="btn-navy" :to="{ name: 'login', query: { redirect: '/settings' } }">Log ind</BButton>
    </div>

    <template v-else>
      <nav class="settings-tabs" role="tablist">
        <button
          v-for="tab in tabs"
          :key="tab.key"
          type="button"
          role="tab"
          :aria-selected="activeTab === tab.key"
          :class="['settings-tab', { active: activeTab === tab.key }]"
          @click="activeTab = tab.key"
        >
          <i :class="['bi', tab.icon]"></i>
          {{ tab.label }}
        </button>
      </nav>

      <ProfileTab v-if="activeTab === 'profile'" />
      <UsersAdminTab v-else-if="activeTab === 'users'" />
    </template>
  </div>
</template>

<style scoped>
  .content-wrapper {
    background-color: #f4f6fa;
    min-height: 100vh;
    margin-left: -1.5rem;
    margin-right: -1.5rem;
    padding: 20px 1.5rem;
  }

  .settings-tabs {
    display: inline-flex;
    gap: 4px;
    padding: 4px;
    margin-bottom: 20px;
    background: white;
    border-radius: 10px;
    box-shadow: 0 1px 3px rgba(0,0,0,0.08);
  }

  .settings-tab {
    display: flex;
    align-items: center;
    gap: 8px;
    padding: 8px 16px;
    border: 0;
    border-radius: 8px;
    background: transparent;
    color: #43546e;
    font-size: 0.9rem;
    font-weight: 500;
    transition: background-color 0.15s ease, color 0.15s ease;
  }

  .settings-tab:hover {
    background-color: #f5f7fc;
    color: #294fa8;
  }

  .settings-tab.active {
    background-color: #e8eefc;
    color: #294fa8;
    font-weight: 600;
  }

  .login-prompt {
    max-width: 460px;
    margin: 40px auto;
    text-align: center;
    padding: 40px 32px;
  }

  .login-prompt-icon {
    font-size: 2.5rem;
    color: #7184b7;
  }
</style>
