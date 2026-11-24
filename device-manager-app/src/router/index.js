import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

const routes = [
  {
    path: '/login',
    name: 'login',
    component: () => import('@/views/LoginView.vue'),
    meta: { requiresAuth: false }
  },
  {
    path: '/',
    name: 'dashboard',
    component: () => import('@/views/DashboardView.vue'),
    meta: { requiresAuth: true }
  },
  {
    path: '/devices',
    name: 'devices',
    component: () => import('@/views/DevicesView.vue'),
    meta: { requiresAuth: true }
  },
  {
    path: '/devices/:id',
    name: 'device-detail',
    component: () => import('@/views/DeviceDetailView.vue'),
    meta: { requiresAuth: true }
  },
  {
    path: '/scanner',
    name: 'scanner',
    component: () => import('@/views/ScannerView.vue'),
    meta: { requiresAuth: true }
  },
  {
    path: '/apikeys',
    name: 'apikeys',
    component: () => import('@/views/ApiKeysView.vue'),
    meta: { requiresAuth: true, requiresAdmin: true }
  },
  {
    path: '/settings',
    name: 'settings',
    component: () => import('@/views/SettingsView.vue'),
    // "Min profil" er for alle indloggede — admin-fanerne skjules i selve siden
    meta: { requiresAuth: true }
  },
  {
    path: '/loanshark',
    name: 'loanshark',
    component: () => import('@/views/LoanSharkView.vue'),
    meta: { requiresAuth: true }
  },
  {
    path:'/users',
    name: 'users',
    component: () => import('@/views/UsersView.vue'),
    meta: { requiresAuth: true }
  },
  {
    path: '/reports',
    name: 'reports',
    component: () => import('@/views/ReportsView.vue'),
    meta: {requiresAuth: true }
  },
  {
    path: '/ai-search',
    name: 'ai-search',
    component: () => import('@/views/AiSearchView.vue'),
    meta: { requiresAuth: true }
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

// Navigation guard — auth deaktiveret i development
// Sæt VITE_AUTH_ENABLED=true i .env for at aktivere auth
router.beforeEach((to, from, next) => {
  const authEnabled = import.meta.env.VITE_AUTH_ENABLED === 'true'

  if (!authEnabled) {
    // Development: ingen auth, gå direkte til siden
    next()
    return
  }

  const authStore = useAuthStore()

  if (to.meta.requiresAuth && !authStore.isAuthenticated) {
    next({ name: 'login', query: { redirect: to.fullPath } })
  } else if (to.meta.requiresAdmin && !authStore.isAdmin) {
    next({ name: 'dashboard' })
  } else if (to.name === 'login' && authStore.isAuthenticated) {
    next({ name: 'dashboard' })
  } else {
    next()
  }
})

export default router