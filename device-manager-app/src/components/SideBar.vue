<script setup>
defineProps({
  /** Mobil: drawer er åben (slide-in) eller lukket */
  menuOpen: {
    type: Boolean,
    default: false
  }
})

const emit = defineEmits(['close'])

const navItems = [
    { to: '/', icon: 'bi-grid-1x2-fill', label: 'Dashboard' },
    { to: '/devices', icon: 'bi-laptop', label: 'Devices' },
    { to: '/loanshark', icon: 'bi bi-book', label: 'LoanShark' },
    { to: '/reports', icon: 'bi bi-flag', label: 'Reports' },
    { to: '/ai-search', icon: 'bi-stars', label: 'AI Search' },
    { to: '/users', icon: 'bi bi-people', label: 'Users' },
    { to: '/settings', icon: 'bi-gear', label: 'Settings' }
]
</script>

<template>
    <aside class="app-sidebar d-flex flex-column" :class="{ 'drawer-open': menuOpen }">
        <!-- Titel og Icon -->
         <div class="sidebar-titel d-flex align-items-center gap-3">
            <i class="bi bi-display brand-icon"></i>
            <span class="brand-text">Device Manager</span>
            <!-- Mobil: luk drawer -->
            <button class="drawer-close d-lg-none ms-auto" type="button" @click="emit('close')" aria-label="Luk menu">
                <i class="bi bi-x-lg"></i>
            </button>
         </div>

        <!-- Navigation -->
         <nav class="flex-grow-1 sidebar-nav">
            <ul class="nav flex-column gap-1">
                <li class="nav-item" v-for="item in navItems" :key="item.to">
                    <RouterLink
                        :to="item.to"
                        class="nav-link d-flex align-items-center gap-3"
                        active-class="active-link"
                        @click="emit('close')"
                >
                    <i :class="['bi', item.icon]"></i>
                    <span>{{ item.label }}</span>
                </RouterLink>
                </li>
            </ul>
         </nav>

    </aside>
</template>

<style scoped>

.app-sidebar {
    width: 230px;
    min-width: 230px;
    height: 100vh;

    position: sticky;
    top: 0;

    background-color: #ffffff;
    border-right: 1px solid #e9edf3 
}

/* Titel */

.sidebar-titel {
    height: 66px;
    padding: 0 18px;

    border-bottom: 1px solid #e9edf3;
}

.brand-icon {
    font-size: 1.25rem;
    color: #3657a7;
}

.brand-text {
    font-size: 0.95rem;
    font-weight: 700;
    letter-spacing: 1.5px;
    color: #294584;
}

/* Navigation */

.sidebar-nav {
    padding: 18px 8px;
}

.nav-item {
    padding-top: 0;
}

.nav-link {
    display: flex;
    align-items: center;

    min-height: 40px;
    padding: 0.65rem 0.8rem;

    color: #43546e !important;
    font-size: 0.9rem;
    font-weight: 500;

    transition: background-color 0.15s ease,
                color 0.15s ease;
}

/* Ikoner */

.nav-link i {
    font-size: 1rem;
    width: 18px;
    text-align: center;
}

/* Hover */

.nav-link:hover {
    background-color: #f5f7fc;
    color: #294fa8 !important;
}

/* Aktiv side */

.active-link {
    background-color: #e8eefc !important;
    color: #294fa8 !important;
    font-weight: 600;
}

/* ── Drawer-luk-knap (kun mobil) ── */
.drawer-close {
    display: none;
}

/* ── Mobil: sidebar bliver til slide-in drawer ── */
@media (max-width: 991.98px) {
    .app-sidebar {
        position: fixed;
        top: 0;
        left: 0;
        bottom: 0;
        z-index: 1050;

        width: min(280px, 82vw);
        min-width: 0;
        height: 100vh;

        transform: translateX(-100%);
        transition: transform 0.25s ease;

        box-shadow: 0 0 24px rgba(0, 0, 0, 0.18);
    }

    .app-sidebar.drawer-open {
        transform: translateX(0);
    }

    .drawer-close {
        display: inline-flex;
        align-items: center;
        justify-content: center;

        width: 38px;
        height: 38px;
        border: none;
        border-radius: 8px;
        background: transparent;

        font-size: 1.2rem;
        color: #43546e;
    }

    .drawer-close:active {
        background: #f5f7fc;
    }
}

</style>