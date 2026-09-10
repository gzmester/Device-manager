<script setup>
import { useAuthStore } from '@/stores/auth'

const authStore = useAuthStore()

// TODO: Hent dashboard-statistik fra API
// const stats = ref({ totalDevices: 0, activeDevices: 0, inactiveDevices: 0 })
</script>

<template>
  <div>
    <h1>Dashboard</h1>
    <p class="text-muted">Velkommen til Device Manager</p>

    <BRow class="mt-4">
      <BCol cols="12" md="4">
        <BCard class="text-center mb-3">
          <h2>—</h2>
          <p>Enheder totalt</p>
          <BButton variant="primary" to="/devices">Se enheder</BButton>
        </BCard>
      </BCol>

      <BCol cols="12" md="4">
        <BCard class="text-center mb-3">
          <h2>—</h2>
          <p>Aktive enheder</p>
        </BCard>
      </BCol>

      <BCol cols="12" md="4">
        <BCard class="text-center mb-3">
          <h2>—</h2>
          <p>Inaktive enheder</p>
        </BCard>
      </BCol>
    </BRow>

    <BRow class="mt-3">
      <BCol cols="12" md="6">
        <BCard header="Hurtig søgning">
          <BFormInput placeholder="Søg på hostname, serienummer, AUID..." size="lg" />
          <BButton variant="outline-primary" class="mt-2" to="/scanner">
            📷 Scan QR/Serienummer
          </BButton>
        </BCard>
      </BCol>
    </BRow>
  </div>
</template>