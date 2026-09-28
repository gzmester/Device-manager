<script setup>
import { BButton } from 'bootstrap-vue-next';
//Fix hardcoded data
</script>

<template>
    <div class="banner-wrap">
        <div class="titel-subtext">
            <p class="titel">Datainkonsistens fordelt</p>
            <p class="subtext">12 enheder mangler obligatoriske felter</p>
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
            <BButton style="background-color: #1e3a8a; border-color: #1e3a8a;">Gennemgå Enheder</BButton>
        </div>

        
    </div>
</template>

<style scoped>
    .banner-wrap {
        display: flex;
        justify-content: space-between;
        background: white;
        border-radius: 10px;
        padding: 20px;
        box-shadow: 0 1px 3px rgba(0,0,0,0.08);
        height: 100%;
        border-left: 5px solid orange;
    }

    .banner-wrap p {
        margin: 0;
    }

    .titel-subtext {
        
    }

    .titel {
        font-weight: 700;
        margin-bottom: 10px;
    }

    .subtext {
        color: #888;
        margin-top: 0px;
    }

    .serialnumber {
        display: flex;
        align-items: center;
        gap: 8px;
    }

    .serialnumber p {
        margin: 0;
    }

    .serialnumber-title {
        font-weight: 700;
        font-size: 20px;
    }

    .serial-subtext {
        color: #888;
        font-size: 14px;
    }

    .owner {
        display: flex;
        align-items: center;
        gap: 8px;
    }

    .owner p {
        margin: 0;
    }

    .owner-title {
        font-weight: 700;
        font-size: 20px;
    }

    .owner-subtext {
        color: #888;
        font-size: 14px;
    }

    .hostname {
        display: flex;
        align-items: center;
        gap: 8px;
    }

    .hostname p {
        margin: 0;
    }

    .hostname-title {
        font-weight: 700;
        font-size: 20px;
    }

    .hostname-subtext {
        color: #888;
        font-size: 14px;
    }

    .department {
        display: flex;
        align-items: center;
        gap: 8px;
    }

    .department p {
        margin: 0;
    }

    .department-title {
        font-weight: 700;
        font-size: 20px;
    }

    .department-subtext {
        color: #888;
        font-size: 14px;
    }

    .review-button {
        display: flex;
        align-items: center;
        
    }
</style>