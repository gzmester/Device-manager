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
