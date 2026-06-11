<template>

    <div class="open-card">
        <div class="header-row">
            <h4>🎵  Brano </h4>
            <img class="closebutton" @click="emit('close', false)" src="../assets/x-mark-16.png" width="15">
        </div>
        <div class="button-row">
             <img class="button" @click ="DownloadBrano()" src="../assets/download.png" width="50">
             <img class="button" @click="ModifyBools = true " src="../assets/edit.png" width="50">
             <img class="button" @click="DeleteBrano()"src="../assets/delete.png" width="50">
             <img class="button" @click="UploadBools = true" src="../assets/music.png" width="50">
             <img class="button" @click="PlayBrano()" src="../assets/play.png" width="50">
        </div>
            <h2>Titolo: {{ brano.titolo_brano }}</h2>
            <p>Durata: {{ brano.durata }} sec</p>   
            <p>Lingua: {{ brano.lingua }}</p>
            <p>Numero traccia: {{ brano.traccia_numero }}</p>
            <p>Genere: {{ brano.genere.nome_genere }}</p>
            <p>Artista: {{ brano.artista.nome_artista }}</p>
            <h2 v-if="PlayErrorbool === true || DownloadErrorBools === true ">‼️Carica file MP3!‼️</h2>
            <audio v-if="audioUrl" controls :src="audioUrl"></audio>
    </div>
    <div class="pannelli-container">
        <div v-if="ModifyBools">
            <ModifyBrano :brano ="brano"@close="ModifyBools=false,emit('close', false)"/>
        </div>
        <div v-if="UploadBools">
            <UploadOnBrano :brano ="brano"@close="UploadBools=false"/>
        </div>
    </div>
  
</template>

<script setup>
import{ref,watch}from 'vue'
import ModifyBrano from '../components/ModifyBrano.vue'
import UploadOnBrano from '../components/UploadOnBrano.vue'
const audioUrl = ref('');
const ModifyBools = ref(false);
const UploadBools = ref(false);
const PlayErrorbool = ref(false);
const DownloadErrorBools = ref(false);
const emit = defineEmits(['close']);
const jwt = localStorage.getItem('jwtToken'); 

const props = defineProps({
    brano: Object,
});

watch(() => props.brano.id_brano, () => {
    ModifyBools.value = false;
    UploadBools.value = false;
    DownloadErrorBools.value = false;
    PlayErrorbool.value = false;
    audioUrl.value = '';
});

async function PlayBrano() {
    const response = await fetch(`/api/Brano/GetFileByIdBrano/${props.brano.id_brano}`, {
        method: 'GET',
        headers: {
            'Accept': 'application/json',
            'Authorization': `Bearer ${jwt}`
        },
    });

    if (!response.ok) {
        console.error('Error: ' + response.status);
        PlayErrorbool.value=true;
        return;
    }
    else{
    const file = await response.blob();
    audioUrl.value = URL.createObjectURL(file);
    }
    
}
async function DownloadBrano() {
    const response = await fetch(`/api/Brano/GetFileByIdBrano/${props.brano.id_brano}`, {
        method: 'GET',
        headers: {
            'Accept': 'application/json',
            'Authorization': `Bearer ${jwt}`
        }
    });
    if (!response.ok) {
        console.error('Error: ' + response.status);
        DownloadErrorBools.value=true;
        return;
    }
    const file = await response.blob();
    const url = URL.createObjectURL(file);
    const a = document.createElement("a");
    a.href = url;
    a.download = `${props.brano.titolo_brano}.mp3`; 
    document.body.appendChild(a);
    a.click();
    a.remove();
    URL.revokeObjectURL(url);

}
async function DeleteBrano() {
    const response = await fetch(`api/Brano/DeleteBrano/${props.brano.id_brano}`,{
        method: 'DELETE',
        headers:{
            'Accept': 'application/json',
            'Authorization': `Bearer ${jwt}`
        },
    });
       if (response.ok) {
        window.emitter.emit('refreshBrani');
        emit('close',false);
    } else {
        console.error('Error: ' + response.status);
    }
}
</script>

<style scoped>
.button {
    width: 40px; 
    padding: 10px; 
    background-color: var(--spotify-green);
    border-radius: 20px; 
    border: none; 
    font-weight: bold; 
    cursor: pointer; 
    color: var(--text-dim);  
}
.button:hover{
    transform: scale(1.08);
    transition: 0.2s;
    background-color: var(--spotify-green-hover);
}
.button-row {
    display: flex;
    justify-content: center;
    gap: 10px;
    margin-bottom: 15px;
}
</style>
