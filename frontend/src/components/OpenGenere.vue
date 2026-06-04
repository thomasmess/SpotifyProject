<template>
  <div class="open-genere-card">
        <div class="header-row-genere">
            <h4>🎵  Genere </h4>
            <img class="closebutton" @click="emit('close', false)" src="../assets/x-mark-16.png" width="15">
        </div>
         <div class="button-row">
            <img class="button" @click="ModifyBools = true " src="../assets/edit.png" width="50">
            <img class="button" @click="DeleteGenere()"src="../assets/delete.png" width="50">
        </div>
         <p>Genere: {{ genere.nome_genere }}</p>
  </div>
  <div class="pannelli-container">
        <div v-if="ModifyBools">
            <ModifyGenere :genere ="genere"@close="ModifyBools=false,emit('close', false)"/>
        </div>
  </div>
</template>

<script setup>
import { ref } from 'vue';
import ModifyGenere from './ModifyGenere.vue';
const emit = defineEmits(['close']);
const props = defineProps({
  genere: Object
});
const ModifyBools = ref(false);

async function DeleteGenere() {
    const response = await fetch(`/api/Genere/DeleteGeneri/${props.genere.id_genere}`, {
        method: 'DELETE',
          headers:{
            'Accept': 'application/json'
        },
    });
    if (response.ok) {
        window.emitter.emit('refreshGeneri');
        emit('close', false);
    } else {
        console.error('Errore durante la cancellazione del genere');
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

.open-genere-card{
    width: 300px;
    height: 20%;
    max-width: 100%; 
    flex: 1; 
    border: 1px solid var(--text-dim);
    background: linear-gradient(#1c482b, #000000);
    padding: 20px;
    border-radius: 10px;
    overflow-y: scroll;
    color: white;
    box-sizing: border-box;
}
.open-genere-card::-webkit-scrollbar {

    width: 4px;
    height: 4px;
    background :var(--bg-hoverlite);
    color: white;
}
.open-genere-card::-webkit-scrollbar-thumb {
    background: var(--text-dim);
    border-radius: 20px;
}
.header-row-genere {
    display: flex;
    justify-content: space-between;
    width: 100%;
    align-items: center;
}
</style>