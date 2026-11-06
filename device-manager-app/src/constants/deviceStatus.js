/**
 * Enhedsstatus — de 7 værdier der findes i itreg.tbl_status.
 * `value` skal matche databasen (og DeviceStatus-enum'en i API'et) præcist.
 */
export const DEVICE_STATUSES = [
  { value: 'Aktiv', text: 'Aktiv', variant: 'success' },
  { value: 'Til_Refurb', text: 'Til Refurb', variant: 'warning' },
  { value: 'Afhentet_af_Refurb', text: 'Afhentet af Refurb', variant: 'info' },
  { value: 'Userinaktiv', text: 'User Inaktiv', variant: 'secondary' },
  { value: 'Brugt_lager', text: 'Brugt Lager', variant: 'dark' },
  { value: 'Reservedele', text: 'Reservedele', variant: 'primary' },
  { value: 'Tyveri', text: 'Tyveri', variant: 'danger' }
]

export const VARIANT_COLORS = {
  success: '#198754',
  warning: '#ffc107',
  info: '#0dcaf0',
  secondary: '#6c757d',
  dark: '#212529',
  danger: '#dc3545',
  primary: '#0d6efd'
}

const byValue = Object.fromEntries(DEVICE_STATUSES.map(s => [s.value, s]))

/** Bootstrap-variant til en status, fx "Til_Refurb" → "warning". */
export function statusVariant(status) {
  return byValue[status]?.variant || 'secondary'
}

/** Pæn visning af en status, fx "Til_Refurb" → "Til Refurb". */
export function statusLabel(status) {
  return byValue[status]?.text || status || '—'
}
