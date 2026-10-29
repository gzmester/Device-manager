// Databasen er ikke renset og har pladsholdere som 1970-01-01 — datoer før dette år regnes som ukendte
const MIN_VALID_YEAR = 2000

/** Nyeste brugertildeling for en enhed (nuværende ejer) */
export function currentAssignment(device)
{
    const sorted = [...(device?.deviceUsers ?? [])].sort((a,b) => new Date(b.assignedDate) - new Date(a.assignedDate))
    return sorted[0]
}

/** Nyeste post i statusloggen (nuværende status) */
export function currentStatusLog(device)
{
    const sorted = [...(device?.deviceStatusLogs ?? [])].sort((a,b) => new Date(b.date) - new Date(a.date) || b.id - a.id)
    return sorted[0]
}

/** Dato i dansk format, fx "12. jan. 2026" — "-" hvis tom */
export function formatDate(value)
{
    if (!value) return '-'
    return new Date(value).toLocaleDateString('da-DK', { day: 'numeric', month: 'short', year: 'numeric' })
}

/** Gyldig dato eller null (tom, ugyldig eller pladsholder før MIN_VALID_YEAR) */
function toDate(value)
{
    if (!value) return null
    const date = new Date(value)
    if (isNaN(date) || date.getFullYear() < MIN_VALID_YEAR) return null
    return date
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
