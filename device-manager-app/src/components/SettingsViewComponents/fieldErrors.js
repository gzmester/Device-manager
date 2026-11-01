/**
 * Læs feltfejl fra API'ets ValidationException-svar.
 * API'et svarer { error, errors: { email: ["Ugyldig email."] } } — her bliver det
 * til { email: "Ugyldig email." } så formularen kan vise fejlen ved feltet.
 */
export function readFieldErrors(err) {
  const errors = err.response?.data?.errors
  if (!errors) return {}
  return Object.fromEntries(Object.entries(errors).map(([key, messages]) => [key, messages[0]]))
}

/** Samme adgangskoderegler som API'et — giver besked før vi sender noget. */
export function passwordProblem(password) {
  if (!password || password.length < 8) return 'Mindst 8 tegn'
  if (!/\d/.test(password) || !/[A-ZÆØÅ]/.test(password)) return 'Mindst ét tal og ét stort bogstav'
  return null
}

/** Rollenavne på dansk + badge-farve. */
export const ROLE_LABELS = {
  admin: { text: 'Admin', variant: 'primary' },
  manager: { text: 'Manager', variant: 'info' },
  viewer: { text: 'Viewer', variant: 'secondary' }
}
