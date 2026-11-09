import { computed } from 'vue'
import { useAuthStore } from '@/stores/auth'

/**
 * Hvad den indloggede bruger må — spejler rolle-kravene i API'et (AuthPolicies.cs).
 * Bruges kun til at låse knapper visuelt; den rigtige kontrol sker i API'et.
 */
export function usePermissions() {
  const authStore = useAuthStore()

  return {
    // Opret/ret enheder, skift status, kommentar — manager og admin
    canEditDevices: computed(() => authStore.isManager),
    // Slet enheder, lookup-data, sync — kun admin
    canAdminister: computed(() => authStore.isAdmin)
  }
}

/** Tooltip på låste knapper/felter */
export const LOCKED_MANAGER = 'Kræver rollen manager eller admin'
export const LOCKED_ADMIN = 'Kræver rollen admin'
