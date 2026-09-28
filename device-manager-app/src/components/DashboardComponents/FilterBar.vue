<script setup>
import { BDropdown, BDropdownItem } from 'bootstrap-vue-next'

//Fix hardcodede data
</script>

<template>
    <div class="filter-wrap">
        <div class="filter-header">
            <i class="bi bi-filter text-secondary"></i>
            <p class="filter-title">FILTER</p>
        </div>
        <div class="department">
            <p class="department-title">Afdeling</p>
            <BDropdown
                text="Alle Afdelinger"
                variant="outline-secondary"
                size="sm"
                class="department-dropdown me-2"
            >
                <BDropdownItem>Afdeling 1</BDropdownItem>
                <BDropdownItem>Afdeling 2</BDropdownItem>
                <BDropdownItem>Afdeling 3</BDropdownItem>
                <BDropdownItem>Afdeling 4</BDropdownItem>
            </BDropdown>
        </div>
        <div class="type">
            <p class="type-title">Type</p>
            <BDropdown
                text="Alle Typer"
                variant="outline-secondary"
                size="sm"
                class="type-dropdown me-2"
            >
                <BDropdownItem>Type 1</BDropdownItem>
                <BDropdownItem>Type 2</BDropdownItem>
                <BDropdownItem>Type 3</BDropdownItem>
                <BDropdownItem>Type 4</BDropdownItem>
            </BDropdown>
        </div>
        <div class="subtext">
            <p class="filter-subtext">Viser 146 af 146 enheder</p>
        </div>
    </div>
</template>

<style scoped>
    .filter-wrap {
        display: flex;
        justify-content: space-between;
        align-items: center;

        background: white;
        border-radius: 10px;
        padding: 10px 20px;
        box-shadow: 0 1px 3px rgba(0,0,0,0.08);

        min-height: 52px;
        margin: 20px 0;
    }

    .filter-wrap p {
        margin: 0;
    }

    .filter-header {
        display: flex;
        align-items: center;
        gap: 8px;
        font-size: 14px;
    }

    .department {
        display: flex;
        align-items: center;
        gap: 8px;
        color: #888;
        font-size: 14px;
    }

    .type {
        display: flex;
        align-items: center;
        gap: 8px;
        color: #888;
        font-size: 14px;
    }

    .subtext {
        color: #888;
        font-size: 14px;
    }

    .filter-title {
        color: #888;
    }

    .department-dropdown :deep(.btn) {
    --bs-btn-color: #212529;
    --bs-btn-hover-color: #212529;
    }

    .type-dropdown :deep(.btn) {
        --bs-btn-color: #212529;
        --bs-btn-hover-color: #212529;
    }

</style>