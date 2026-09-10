import { useToast } from 'vue-toastification'

/**
 * Composable for toast-notifikationer.
 * Brug: const toast = useToast() i setup(), eller import { toast } fra denne fil.
 *
 * Eksempler:
 *   toast.success('Enhed oprettet!')
 *   toast.error('Kunne ikke hente enheder')
 *   toast.info('Synkroniserer med Intune...')
 *   toast.warning('API-nøgle udløber snart')
 */
export const toast = useToast()

/**
 * Hjælpefunktioner der kan bruges direkte i views uden at kalde useToast(). viser en fin lille notifikation når der sker noget.
 * Brug: import { notify } from '@/composables/useNotify'
 */
export const notify = {
  success: (message) => toast.success(message),
  error: (message) => toast.error(message),
  info: (message) => toast.info(message),
  warning: (message) => toast.warning(message)
}