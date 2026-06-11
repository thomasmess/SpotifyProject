<template>
    <div class="add-container">
        <div class="header-row">
            <h4>Nuovo Artista</h4>
            <img class="closebutton" @click="updateAddArtistaBool" src="../assets/x-mark-16.png" width="15">
        </div>
        <label>Nome Artista</label>
        <input type="text" v-model="NomeArtista" placeholder="Nome artista...">
        <label>Data Nascita</label>
        <input type="date" v-model="DataNascita" placeholder="YYYY-MM-DD">
        <label>Nazionalità</label>
        <input type="text" v-model="Nazionalita" placeholder="Es: Italiana">
        <button class="save-btn" @click="AddArtista()">Salva</button>
    </div>
</template>

<script setup>  
import { ref } from 'vue';
const NomeArtista = ref("");
const DataNascita = ref("");
const Nazionalita = ref("");
const emits = defineEmits(['update']);
function updateAddArtistaBool() {
    emits('update', false);
}
async function AddArtista() {
    const jwt = localStorage.getItem('jwtToken'); 
    const response = await fetch('/api/Artista/AddArtista', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'Accept': 'application/json',
            'Authorization': `Bearer ${jwt}`
        },
        body: JSON.stringify({
            nome_artista: NomeArtista.value,
            data_nascita: DataNascita.value,
            nazionalita: Nazionalita.value,
        })
    });
    if(response.status === 200){
        window.emitter.emit('refreshArtisti');
        updateAddArtistaBool();
    } else {
        console.error('Error: ' + response.status);
    }
    NomeArtista.value = "";
    DataNascita.value = "";
    Nazionalita.value = "";

}

</script>