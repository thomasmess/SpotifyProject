<template>
    <div class="add-container">
        <div class="header-row">
            <h4>Nuovo Artista</h4>
            <img class="closebutton" @click="emit('close', false)" src="../assets/x-mark-16.png" width="15">
        </div>
        <label>Nome Artista</label>
        <input type="text" v-model="NomeArtista" placeholder="Nome artista...">
        <label>Data Nascita</label>
        <input type="date" v-model="DataNascita" placeholder="YYYY-MM-DD">
        <label>Nazionalità</label>
        <input type="text" v-model="Nazionalita" placeholder="Es: Italiana">
        <button class="save-btn" @click="ModifyArtista()">Salva</button>
    </div>
</template>

<script setup>  
import { ref , onMounted} from 'vue';
const NomeArtista = ref("");
const DataNascita = ref("");
const Nazionalita = ref("");
const emit = defineEmits(['close']);
const props = defineProps({
    artista: Object
});

async function ModifyArtista() {
    const jwt = localStorage.getItem('jwtToken'); 
    const response = await fetch(`/api/Artista/ModifyArtista/${props.artista.id_artista}`, {
        method: 'PUT',
        headers: {
            'Content-Type': 'application/json',
            'Accept': 'application/json',
            'Authorization': `Bearer ${jwt}`
        },
        body: JSON.stringify({
            nome_artista: NomeArtista.value,
            data_nascita: DataNascita.value,
            nazionalita: Nazionalita.value
        })
    });
       
     if(response.status === 200){
        window.emitter.emit('refreshArtisti');
        emit('close',false);
    } else {
        console.error('Error: ' + response.status);
    }
}
onMounted(async () => {
NomeArtista.value=props.artista.nome_artista;
DataNascita.value=props.artista.data_nascita;
Nazionalita.value=props.artista.nazionalita;

});


</script>

<style scoped>
.add-container{
    width: 300px;
    max-width: 115%; 
    height: 50%;
    max-height: 600px;
    overflow-y: scroll;
    border: 1px solid var(--text-dim);
    background: linear-gradient(#1c482b, #000000);
    padding: 20px;
    border-radius: 10px;
    color: white;
    box-sizing: border-box;
}
</style>