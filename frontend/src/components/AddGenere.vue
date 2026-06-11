<template>
    <div class="add-container">
        <div class="header-row">
            <h4>Nuovo Genere</h4>
            <img class="closebutton" @click="updateAddGenereBool" src="../assets/x-mark-16.png" width="15">
        </div>
        <label>Nome Genere</label>
        <input type="text" v-model="NomeGenere" placeholder="Inserisci nome...">
        <button class="save-btn" @click="AddGenere()">Salva</button>
    </div> 
</template>
<script setup>

import { ref } from 'vue';  
const emit = defineEmits(['update']);
function updateAddGenereBool(){
    emit('update', false);
}
const NomeGenere = ref("");

async function AddGenere() {
    const jwt = localStorage.getItem('jwtToken'); 
    const response = await fetch('/api/Genere/AddGenere', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'Accept': 'application/json',
            'Authorization': `Bearer ${jwt}`
        },
        body: JSON.stringify({
            nome_genere: NomeGenere.value,
        })
    });
    if(response.status === 200 ){
        window.emitter.emit('refreshGeneri');
        updateAddGenereBool();
    } else {
        console.error('Error: ' + response.status);
    }
    NomeGenere.value = "";
}
</script>