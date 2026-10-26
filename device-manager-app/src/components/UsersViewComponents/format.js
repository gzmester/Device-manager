/**
 * Formatér en dato fra API'et som fx "14. okt. 2026" — eller "—" hvis den mangler.
 * AD/Intune bruger 1601-01-01 som "aldrig logget på", så meget gamle datoer vises også som "—".
 */
export function formatDate(value) {
  const date = value ? new Date(value) : null
  if (!date || date.getFullYear() < 1970) return '—'
  return date.toLocaleDateString('da-DK', { day: 'numeric', month: 'short', year: 'numeric' })
}

/** Bootstrap-ikon ud fra enhedskategori. */
export function categoryIcon(category) {
  const c = (category || '').toLowerCase()
  if (c === 'windows') return 'bi-windows'
  if (c === 'mac') return 'bi-apple'
  if (c.includes('tablet') || c === 'ipad') return 'bi-tablet'
  if (c.includes('phone')) return 'bi-phone'
  if (c === 'android') return 'bi-android2'
  return 'bi-pc-display'
}
