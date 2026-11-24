<script setup>
import { ref, computed, onMounted } from 'vue'
import { BButton, BFormInput, BAlert } from 'bootstrap-vue-next'
import PageHeader from '../components/PageHeader.vue'
import AnswerCard from '../components/AiSearchComponents/AnswerCard.vue'
import { aiApi } from '@/api/ai'

const MAX_LENGTH = 300

// Forslag man kan klikke på for at komme i gang
const EXAMPLES = [
    'Hvor mange enheder er aktive?',
    'Hvor mange enheder har status Til_Refurb?',
    'Hvilken afdeling har flest enheder?',
    'Hvor mange enheder har udløbet garanti?'
]

const question = ref('')
const entries = ref([])   // Nyeste øverst
const inputWrapper = ref(null)
const status = ref(null)        // { enabled, model } fra API'et — null mens den hentes
const statusError = ref(null)
let nextId = 1

onMounted(async () => {
    // Klar til at skrive med det samme — preventScroll, ellers ruller siden forbi overskriften
    inputWrapper.value?.querySelector('input')?.focus({ preventScroll: true })

    try {
        status.value = await aiApi.status()
    } catch (err) {
        // 404: API'et har ikke AI-søgningen endnu (fx serveren før deploy) — samme som slået fra
        if (err.response?.status === 404) status.value = { enabled: false }
        else statusError.value = 'Kunne ikke kontakte API\'et.'
    }
})

const enabled = computed(() => status.value?.enabled === true)
const asking = computed(() => entries.value.some(e => e.loading))
const canAsk = computed(() => enabled.value && question.value.trim().length > 0 && !asking.value)

async function ask() {
    if (!canAsk.value) return

    const id = nextId++
    entries.value.unshift({ id, question: question.value.trim(), askedAt: new Date(), loading: true })
    question.value = ''
    // Opdatér via det reaktive objekt i listen, så kortet skifter fra "Tænker…" til svaret
    const entry = entries.value.find(e => e.id === id)

    try {
        const result = await aiApi.ask(entry.question)
        Object.assign(entry, { loading: false, ...result })
    } catch (err) {
        Object.assign(entry, {
            loading: false,
            error: err.response?.data?.errors?.question?.[0]
                || err.response?.data?.error
                || (err.code === 'ECONNABORTED' ? 'AI-modellen var for længe om at svare.' : 'Kunne ikke få et svar.')
        })
    }
}

function useExample(example) {
    question.value = example
    ask()
}
</script>

<template>
    <PageHeader
        title="AI-søgning"
        subtitle="Stil et spørgsmål om enhederne på almindeligt dansk" />

    <div class="content-wrapper">
        <BAlert v-if="statusError" variant="danger" :model-value="true">{{ statusError }}</BAlert>
        <BAlert v-else-if="status && !enabled" variant="info" :model-value="true">
            <strong>AI-søgningen er ikke slået til.</strong>
            Installér <a href="https://ollama.com" target="_blank" rel="noopener">Ollama</a>, hent modellen
            (<code>ollama pull qwen2.5:3b</code>) og sæt <code>AI_ENABLED=true</code> i <code>.env</code>. Genstart derefter API'et.
        </BAlert>

        <!-- Søgefelt -->
        <form class="ask-card" @submit.prevent="ask">
            <div class="ask-row">
                <div ref="inputWrapper" class="ask-input">
                    <i class="bi bi-stars ask-icon"></i>
                    <BFormInput
                        v-model="question"
                        :maxlength="MAX_LENGTH"
                        placeholder="Fx: Hvor mange enheder har status Til_Refurb?"
                        aria-label="Spørgsmål"
                        :disabled="!enabled"
                    />
                </div>
                <BButton type="submit" class="ask-button" :disabled="!canAsk">
                    <i class="bi bi-send me-1"></i> Spørg
                </BButton>
            </div>

            <div class="ask-examples">
                <span class="ask-examples-label">Prøv fx:</span>
                <button
                    v-for="example in EXAMPLES"
                    :key="example"
                    type="button"
                    class="ask-example"
                    :disabled="asking || !enabled"
                    @click="useExample(example)"
                >{{ example }}</button>
            </div>
        </form>

        <!-- Svar -->
        <section class="answers" aria-live="polite">
            <div v-if="!entries.length" class="empty-state">
                <i class="bi bi-chat-square-text"></i>
                <p>Stil et spørgsmål, så kommer svaret her.</p>
                <small>Svarene bygger på data fra databasen, og du kan altid se, hvad de er baseret på.</small>
            </div>

            <AnswerCard v-for="entry in entries" :key="entry.id" :entry="entry" />
        </section>
    </div>
</template>

<style scoped>
    /* Samme baggrund og afstande som de andre sider */
    .content-wrapper {
        background-color: #f4f6fa;
        min-height: 100vh;
        margin-left: -1.5rem;
        margin-right: -1.5rem;
        padding: 20px 1.5rem;
    }

    .ask-card {
        background: white;
        border-radius: 10px;
        padding: 20px;
        box-shadow: 0 1px 3px rgba(0,0,0,0.08);
        margin-bottom: 20px;
    }

    .ask-row {
        display: flex;
        gap: 12px;
    }

    .ask-input {
        flex: 1;
        position: relative;
    }

    .ask-input :deep(input) {
        padding-left: 2.5rem;
        height: 44px;
    }

    .ask-icon {
        position: absolute;
        left: 14px;
        top: 50%;
        transform: translateY(-50%);
        color: #7c5cff;
        pointer-events: none;
    }

    .ask-button {
        background-color: rgb(0, 37, 70);
        border-color: rgb(0, 37, 70);
        padding: 0 20px;
    }

    .ask-button:hover:not(:disabled) {
        background-color: rgb(0, 25, 50);
        border-color: rgb(0, 25, 50);
    }

    .ask-examples {
        display: flex;
        flex-wrap: wrap;
        align-items: center;
        gap: 8px;
        margin-top: 14px;
        font-size: 0.85rem;
    }

    .ask-examples-label {
        color: #888;
    }

    .ask-example {
        border: 1px solid #dfe5ef;
        background: #f8f9fc;
        color: #43546e;
        border-radius: 999px;
        padding: 4px 12px;
        transition: background-color 0.15s ease, border-color 0.15s ease;
    }

    .ask-example:hover:not(:disabled) {
        background: #e8eefc;
        border-color: #c8d4f2;
        color: #294fa8;
    }

    .answers {
        display: flex;
        flex-direction: column;
        gap: 12px;
    }

    .empty-state {
        background: white;
        border-radius: 10px;
        padding: 48px 20px;
        box-shadow: 0 1px 3px rgba(0,0,0,0.08);
        text-align: center;
        color: #888;
    }

    .empty-state i {
        font-size: 2rem;
        color: #7c5cff;
    }

    .empty-state p {
        margin: 8px 0 4px;
        color: #43546e;
    }

    /* Mobil: knappen under feltet */
    @media (max-width: 576px) {
        .ask-row {
            flex-direction: column;
        }

        .ask-button {
            height: 44px;
        }
    }
</style>
