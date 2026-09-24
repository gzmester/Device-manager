<script setup>
import { BButton } from 'bootstrap-vue-next';
//Fix hardcoded data
</script>

<template>
    <div class="banner-wrap">
        <div class="titel">
            <p>Datainkonsistens fordelt</p>
        </div>
        <div class="subtext">
            <p>12 enheder mangler obligatoriske felter</p>
        </div>
        <div class="serialnumber">
            <p class="serialnumber-title">2</p>
            <p class="serial-subtext">Mangler serienr.</p>
        </div>
        <div class="owner">
            <p class="owner-title">3</p>
            <p class="owner-subtext">Ingen ejer</p>
        </div>
        <div class="hostname">
            <p class="hostname-title">5</p>
            <p class="hostname-subtext">Dublet Hostname</p>
        </div>
        <div class="department">
            <p class="department-title">2</p>
            <p class="department-subtext">Ukendt afdeling</p>
        </div>
        <div class="review-button">
            <BButton>Gennemgå Enheder</BButton>
        </div>

        
    </div>
</template>

<style scoped>
    .banner-wrap {
        background: white;
        border-radius: 10px;
        padding: 20px;
        box-shadow: 0 1px 3px rgba(0,0,0,0.08);
        height: 100%;
    }
</style>