<template>
  <div class="add-container">
        <div class="header-row">
            <h4>Modifica Genere</h4>
            <img class="closebutton" @click="emit('close', true)" src="../assets/x-mark-16.png" width="15">
        </div>
        <label>Nome Genere</label>
        <input type="text" v-model="NomeGenere" placeholder="Inserisci nome genere...">
        <button class="save-btn" @click="ModifyGenere()">Salva</button>
    </div> 

</template>

<script setup>
import { ref ,onMounted} from 'vue';
const emit = defineEmits(['close']);
const props = defineProps({
  genere: Object
});
const NomeGenere = ref(props.genere.nome_genere);
async function ModifyGenere() {
    const jwt = localStorage.getItem('jwtToken'); 
    const response = await fetch(`/api/Genere/ModifyGenere/${props.genere.id_genere}`, {
        method: 'PUT',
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
        emit('close', false);
    } else {        
        console.error('Error: ' + response.status);
    }
}
onMounted(() => {
    NomeGenere.value = props.genere.nome_genere;
});
</script>
<style scoped>
.add-container {
    width: 300px;
    max-width: 115%; 
    height: 25%;
    max-height: 600px;
    border: 1px solid var(--text-dim);
    background: linear-gradient(#1c482b, #000000);
    padding: 20px;
    top:0px;
    left:0px;
    z-index: 100;
    border-radius: 10px;
    color: white;
   
}
</style>