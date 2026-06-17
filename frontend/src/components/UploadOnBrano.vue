<template>
     <div class="upload-container">
        <div class="header-row">
            <h4>Aggiungi Brano</h4>
            <img class="closebutton" @click="emit('close', false)" src="../assets/x-mark-16.png" width="15">
        </div>
        <label>File MP3</label>
        <input type="file" accept=".mp3,.wav,audio/mpeg" @change="gestisciCaricamento">
        <button class="save-btn" @click="UploadOnBrano()">Salva</button>
     </div>
</template>

<script setup>

import { ref,onMounted } from 'vue';
import { fetchConAuth } from './ApiCalls';
const emit = defineEmits(['close']);
const props = defineProps({
    brano: Object
});
const jwt = localStorage.getItem('jwtToken')
const File=ref(null);
const gestisciCaricamento = (event) => {
  const target = event.target;
  if (target.files && target.files.length > 0) {
    File.value = target.files[0];
  }
};
async function UploadOnBrano() {
     const formData = new FormData();
       if (File.value) {
        formData.append('file', File.value);
    } 
    else throw new Exeption("File audio mancante!");
    const response = await fetchConAuth(`api/Brano/UploadOnBrano/${props.brano.id_brano}`,{
        headers:{
            'Authorization': `Bearer ${jwt}`
        },
        method: 'PUT',
        body: formData 
    });
     if (!response) 
        return;
       if (response.ok) {
        emit('close',true);
    } else {
        console.error('Error: ' + response.status);
    }
}
onMounted (async()=>{
    File.value=props.brano.files
});
</script>