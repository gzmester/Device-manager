// Databasen er ikke renset og har pladsholdere som 1970-01-01 — datoer før dette år regnes som ukendte
const MIN_VALID_YEAR = 2000

// Kategorinavne for telefoner. Skrives med små bogstaver, da navnet sammenlignes i lowercase
export const PHONE_CATEGORIES = ['android phone', 'iphone', 'phone', 'telefon']

/** Nyeste brugertildeling for en enhed (nuværende ejer) */
export function currentAssignment(device)
{
    const sorted = [...(device?.deviceUsers ?? [])].sort((a,b) => new Date(b.assignedDate) - new Date(a.assignedDate) || b.id - a.id)
    return sorted[0]
}

/** Statusloggen med nyeste post først */
function statusLogsNewestFirst(device)
{
    return [...(device?.deviceStatusLogs ?? [])].sort((a,b) => new Date(b.date) - new Date(a.date) || b.id - a.id)
}

/** Nyeste post i statusloggen (nuværende status) */
export function currentStatusLog(device)
{
    return statusLogsNewestFirst(device)[0]
}

/**
 * Hvornår enheden fik sin nuværende status — null hvis datoen ikke er kendt.
 * Samme status kan logges flere gange i træk, så vi går tilbage til den første af dem.
 */
export function currentStatusSince(device)
{
    const logs = statusLogsNewestFirst(device)
    if (logs.length === 0) return null

    const status = logs[0].status?.name
    let first = logs[0]
    for (const log of logs) {
        if (log.status?.name !== status) break
        first = log
    }
    return toDate(first.date)
}

/** Dato i dansk format, fx "12. jan. 2026" — "-" hvis tom */
export function formatDate(value)
{
    if (!value) return '-'
    return new Date(value).toLocaleDateString('da-DK', { day: 'numeric', month: 'short', year: 'numeric' })
}

/** Gyldig dato eller null (tom, ugyldig eller pladsholder før MIN_VALID_YEAR) */
export function toDate(value)
{
    if (!value) return null
    const date = new Date(value)
    if (isNaN(date) || date.getFullYear() < MIN_VALID_YEAR) return null
    return date
}

/** Datoen som kalenderdag uden klokkeslæt, så tidspunkt på dagen ikke påvirker sammenligninger */
export function startOfDay(date)
{
    return new Date(date.getFullYear(), date.getMonth(), date.getDate())
}

/** Hele kalenderdage siden datoen — null hvis den er tom, pladsholder eller i fremtiden */
export function daysSince(value)
{
    const date = toDate(value)
    if (!date) return null
    // Math.round fordi et døgn kan være 23 eller 25 timer ved sommertid
    const days = Math.round((startOfDay(new Date()) - startOfDay(date)) / 86400000)
    return days < 0 ? null : days
}

/** Antal dage som læsbar tid, fx "47 dage", "8 mdr." eller "6,2 år" */
export function formatDuration(days)
{
    if (days === 0) return 'Under 1 dag'
    if (days === 1) return '1 dag'
    if (days < 60) return `${days} dage`
    if (days < 730) return `${Math.round(days / 30.44)} mdr.`
    return `${(days / 365.25).toLocaleString('da-DK', { maximumFractionDigits: 1 })} år`
}

/**
 * Samlet tidslinje: statusskift og ejerskift — nyeste først.
 * Hændelser uden gyldig dato lægges efter i oprindelig rækkefølge,
 * og oprettelsen står altid nederst som enhedens start.
 */
export function buildTimeline(device)
{
    // Ingen enhed endnu (fx mens data hentes) — tom tidslinje
    if (!device) return []

    // Saml alle hændelser i én liste
    const events = [
        // Hver post i statusloggen bliver til en statushændelse
        ...(device.deviceStatusLogs ?? []).map(log => ({
            // Unik nøgle (til v-for), hændelsestype, gyldig dato eller null, og statusnavnet
            key: `status-${log.id}`, type: 'status', date: toDate(log.date), status: log.status?.name
        })),
        // Hver brugertildeling bliver til en ejerskiftehændelse
        ...(device.deviceUsers ?? []).map(user => ({
            // Unik nøgle (til v-for), hændelsestype, gyldig tildelingsdato eller null, og brugerens auid
            key: `owner-${user.id}`, type: 'owner', date: toDate(user.assignedDate), auid: user.auid
        }))
    ]

    // Hændelser med gyldig dato, sorteret med nyeste først
    const dated = events.filter(e => e.date).sort((a,b) => b.date - a.date)
    // Hændelser uden gyldig dato beholder deres oprindelige rækkefølge
    const undated = events.filter(e => !e.date)
    // Oprettelsen af enheden som fast sluthændelse
    const created = { key: 'created', type: 'created', date: toDate(device.createdDate) }
    // Daterede først, så udaterede, og oprettelsen altid nederst
    return [...dated, ...undated, created]
}
