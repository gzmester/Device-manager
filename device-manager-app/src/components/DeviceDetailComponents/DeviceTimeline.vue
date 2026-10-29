<script setup>
import { computed } from 'vue'
import { BCard, BBadge } from 'bootstrap-vue-next'
import { buildTimeline, formatDate } from '@/utils/devices'
import StatusBadge from '../StatusBadge.vue'

const props = defineProps({
    device: {type: Object, required: true}
})

const events = computed(() => buildTimeline(props.device))
</script>

<template>
    <BCard header="Tidslinje" class="mb-3">
        <ul class="timeline">
            <li v-for="event in events" :key="event.key" class="timeline-item">
                <div class="timeline-date">{{ event.date ? formatDate(event.date) : 'Ukendt dato' }}</div>

                <div v-if="event.type === 'created'">Enhed oprettet</div>

                <div v-else-if="event.type === 'status'">
                    Status ændret til
                    <StatusBadge v-if="event.status" :status="event.status" />
                    <BBadge v-else variant="secondary">Ukendt status</BBadge>
                </div>

                <div v-else-if="event.type === 'owner'">
                    Tildelt til {{ event.auid || 'Ukendt bruger' }}
                </div>
            </li>
        </ul>
    </BCard>
</template>

<style scoped>
    .timeline {
        list-style: none;
        margin: 0;
        padding: 0;
    }

    .timeline-item {
        position: relative;
        padding-left: 20px;
        padding-bottom: 16px;
        border-left: 2px solid rgba(222, 226, 230);
        margin-left: 5px;
    }

    .timeline-item:last-child {
        padding-bottom: 0;
        border-left-color: transparent;
    }

    .timeline-item::before {
        content: '';
        position: absolute;
        left: -7px;
        top: 4px;
        width: 12px;
        height: 12px;
        border-radius: 50%;
        background-color: rgba(0, 37, 70);
    }

    .timeline-date {
        font-size: 0.8rem;
        color: grey;
    }
</style>
