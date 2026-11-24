<script setup>
import { BSpinner } from 'bootstrap-vue-next'

/**
 * Ét spørgsmål med AI'ens svar.
 * entry: { question, answer, toolsUsed: [{ name, args }], notes, model, durationMs, error, loading, askedAt }
 */
defineProps({
    entry: { type: Object, required: true }
})

const formatTime = (date) => date.toLocaleTimeString('da-DK', { hour: '2-digit', minute: '2-digit' })

// { days: 30, status: 'Aktiv' } → "days=30, status=Aktiv"
const formatArgs = (args = {}) => Object.entries(args).map(([k, v]) => `${k}=${v}`).join(', ')
</script>

<template>
    <article class="answer-card">
        <div class="answer-question">
            <i class="bi bi-person-circle"></i>
            <span>{{ entry.question }}</span>
            <time class="answer-time">{{ formatTime(entry.askedAt) }}</time>
        </div>

        <div v-if="entry.loading" class="answer-body text-secondary">
            <BSpinner small class="me-2" /> Tænker…
        </div>

        <div v-else-if="entry.error" class="answer-body answer-error">
            <i class="bi bi-exclamation-triangle me-2"></i>{{ entry.error }}
        </div>

        <template v-else>
            <div class="answer-body">
                <i class="bi bi-stars answer-icon"></i>
                <p>{{ entry.answer }}</p>
            </div>

            <!-- Forbehold kommer ordret fra koden, ikke fra AI'en -->
            <ul v-if="entry.notes?.length" class="answer-notes">
                <li v-for="(note, i) in entry.notes" :key="i">
                    <i class="bi bi-info-circle me-1"></i>{{ note }}
                </li>
            </ul>

            <!-- Viser hvad svaret bygger på, så det kan efterprøves -->
            <div class="answer-tools">
                <template v-if="entry.toolsUsed?.length">
                    <span class="answer-tools-label">Baseret på:</span>
                    <code v-for="(tool, i) in entry.toolsUsed" :key="i" class="answer-tool">
                        {{ tool.name }}({{ formatArgs(tool.args) }})
                    </code>
                </template>
                <span v-if="entry.model" class="answer-meta">
                    {{ entry.model }} · {{ (entry.durationMs / 1000).toFixed(1) }} sek.
                </span>
            </div>
        </template>
    </article>
</template>

<style scoped>
    .answer-card {
        background: white;
        border-radius: 10px;
        padding: 16px 20px;
        box-shadow: 0 1px 3px rgba(0,0,0,0.08);
    }

    .answer-question {
        display: flex;
        align-items: center;
        gap: 8px;
        font-weight: 600;
        color: #294584;
    }

    .answer-time {
        margin-left: auto;
        font-weight: 400;
        font-size: 0.8rem;
        color: #888;
    }

    .answer-body {
        display: flex;
        gap: 10px;
        margin-top: 12px;
        padding-top: 12px;
        border-top: 1px solid #e9edf3;
    }

    .answer-body p {
        margin: 0;
        white-space: pre-line;
    }

    .answer-icon {
        color: #7c5cff;
    }

    .answer-error {
        color: #b42318;
    }

    .answer-notes {
        list-style: none;
        margin: 10px 0 0 26px;
        padding: 0;
        font-size: 0.85rem;
        color: #8a6d1f;
    }

    .answer-tools {
        display: flex;
        flex-wrap: wrap;
        align-items: center;
        gap: 6px;
        margin-top: 12px;
        font-size: 0.8rem;
    }

    .answer-tools-label {
        color: #888;
    }

    .answer-meta {
        margin-left: auto;
        color: #aaa;
    }

    .answer-tool {
        background: #f4f6fa;
        color: #43546e;
        border-radius: 6px;
        padding: 2px 8px;
    }
</style>
