import { PHONE_CATEGORIES, currentAssignment, currentStatusLog, daysSince, startOfDay, toDate } from './devices.js'

// Severity er samme navne som Bootstrap-varianter, så de kan bruges direkte på badges og alerts
const RED = 'danger'
const YELLOW = 'warning'

const INACTIVE_DAYS = 90

// Alle sammenlignes i lowercase uden mellemrum i enderne
const PLACEHOLDERS = ['n/a', 'na', 'none', 'null', 'unknown', 'ukendt', '-', '–', '123456789']
const INVALID_OS = ['disabled', 'macmdm', '2610-331']
const GENERIC_CATEGORIES = ['computer', 'telefon', 'android']
const OUT_OF_SERVICE_STATUSES = ['tyveri', 'reservedele', 'skrotkassen']

// Faste regelnavne til filtre — selve flaggets label kan indeholde fx antal dage
export const FLAG_RULE_NAMES = {
    serial: 'Serienummer',
    hostname: 'Hostname',
    os: 'OS',
    received: 'Modtaget dato',
    imei: 'Telefon uden IMEI',
    assignedInactive: 'Tildelt, men ikke aktiv',
    model: 'Modelnavn',
    warranty: 'Garantidato',
    noLogon: 'Ikke logget på i 3 mdr.',
    itDepartment: 'IT-afdeling',
    noOwner: 'Ingen ejer',
    statusDate: 'Statuslog uden dato',
    assignmentDate: 'Tildeling uden dato',
    noCategory: 'Ingen kategori',
    genericCategory: 'Generel kategori',
    invalidImei: 'Ugyldigt IMEI'
}

function normalize(value)
{
    return String(value ?? '').trim().toLowerCase()
}

/** Tom værdi, kun mellemrum eller en pladsholder som "N/A", "0" og "0000" */
export function isMissing(value)
{
    const text = normalize(value)
    return text === '' || /^0+$/.test(text) || PLACEHOLDERS.includes(text)
}

/** Tekst til visning — "–" hvis værdien mangler (tom, kun mellemrum eller pladsholder) */
export function displayText(value)
{
    return isMissing(value) ? '–' : String(value).trim()
}

function isFuture(date)
{
    return startOfDay(date) > startOfDay(new Date())
}

// Røde flag: enhedens identitet og grunddata er forkert
function redFlags(device)
{
    const flags = []
    const add = (key, label) => flags.push({ key, severity: RED, label })
    const category = normalize(device.category?.name)

    if (isMissing(device.serialNumber)) add('serial', 'Serienummer mangler eller er en pladsholder')
    if (isMissing(device.hostname)) add('hostname', 'Hostname mangler eller er en pladsholder')

    const osName = device.os?.name
    if (isMissing(osName) || INVALID_OS.includes(normalize(osName))) add('os', 'OS mangler eller er ikke et styresystem')

    const received = toDate(device.bssDate)
    if (!received) add('received', 'Modtaget dato mangler')
    else if (isFuture(received)) add('received', 'Modtaget dato ligger i fremtiden')

    if (PHONE_CATEGORIES.includes(category) && isMissing(device.imei)) add('imei', 'Telefon uden IMEI')

    return flags
}

// Gule flag: data er ufuldstændige, men enheden kan stadig identificeres
function yellowFlags(device)
{
    const flags = []
    const add = (key, label) => flags.push({ key, severity: YELLOW, label })
    const category = normalize(device.category?.name)

    if (isMissing(device.modelName)) add('model', 'Modelnavn mangler')
    if (!toDate(device.warranty)) add('warranty', 'Garantidato mangler')
    if (!device.itDepartmentId) add('itDepartment', 'Ingen IT-afdeling angivet')
    if ((device.deviceUsers ?? []).some(u => !toDate(u.assignedDate))) add('assignmentDate', 'Tildeling mangler dato')

    if (isMissing(category)) add('noCategory', 'Ingen kategori')
    else if (GENERIC_CATEGORIES.includes(category)) add('genericCategory', 'Kategorien er for generel')

    if (!isMissing(device.imei) && !/^[0-9]{15}$/.test(normalize(device.imei))) add('invalidImei', 'IMEI er ikke 15 cifre')

    return flags
}

// Flag der kræver enhedens status — søgelisten sender ikke statuslogs med
function statusFlags(device)
{
    const flags = []
    const statusLog = currentStatusLog(device)
    // Uden status kan ingen af reglerne afgøres
    if (!statusLog) return flags

    const assignment = currentAssignment(device)
    const hasOwner = !isMissing(assignment?.auid)
    const isActive = normalize(statusLog.status?.name) === 'aktiv'

    if (!isActive && hasOwner) {
        const assigned = toDate(assignment.assignedDate)
        const statusChanged = toDate(statusLog.date)
        // Tildelinger har ingen slutdato, så en tildeling før statusskiftet er bare historik
        if (assigned && statusChanged && startOfDay(assigned) > startOfDay(statusChanged)) {
            flags.push({ key: 'assignedInactive', severity: RED, label: 'Tildelt en bruger, men status er ikke aktiv' })
        }
    }

    if (isActive) {
        const days = daysSince(device.deviceLogon)
        if (days === null) flags.push({ key: 'noLogon', severity: YELLOW, label: 'Aktiv, men intet logon registreret' })
        else if (days > INACTIVE_DAYS) flags.push({ key: 'noLogon', severity: YELLOW, label: `Aktiv, men ikke logget på i ${days} dage` })

        if (!hasOwner) flags.push({ key: 'noOwner', severity: YELLOW, label: 'Ingen ejer' })
    }

    if ((device.deviceStatusLogs ?? []).some(l => !toDate(l.date))) {
        flags.push({ key: 'statusDate', severity: YELLOW, label: 'Statuslog mangler dato' })
    }

    return flags
}

/**
 * Alle advarsler for en enhed — røde først.
 * statusKnown: false springer reglerne om status over, når enheden kommer fra søgelisten.
 */
export function flagsForDevice(device, { statusKnown = true } = {})
{
    if (!device) return []

    const flags = [...redFlags(device), ...yellowFlags(device)]
    if (statusKnown) flags.push(...statusFlags(device))

    // Enheder ude af drift skal ikke rettes til, så de får kun røde flag
    const outOfService = OUT_OF_SERVICE_STATUSES.includes(normalize(currentStatusLog(device)?.status?.name))
    const relevant = outOfService ? flags.filter(f => f.severity === RED) : flags

    return relevant.sort((a, b) => (a.severity === RED ? 0 : 1) - (b.severity === RED ? 0 : 1))
}
