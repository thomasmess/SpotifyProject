<template>
    <div class="add-container">
        <div class="header-row">
            <h4>Modifica Brano</h4>
            <img class="closebutton" @click="emit('close', false)" src="../assets/x-mark-16.png" width="15">
        </div>
        
        <label>Titolo Brano</label>
        <input type="text" v-model="TitoloBrano" placeholder="Titolo brano...">
        <label>Durata</label>
        <input type="text" v-model="Durata" placeholder="Durata in sec...">
        <label>Lingua</label>
        <input type="text" v-model="Lingua" placeholder="Es: Italiana">
        <label>Traccia</label>
        <input type="text" v-model="TracciaNumero" placeholder="Num di traccia...">
        <label>Artista</label>
        <select v-model="BranoIdArtista">
            <option value="" disabled hidden>Scegli artista</option> 
            <option 
                v-for="item in artista" 
                :key="item.id_artista" 
                :value="item.id_artista"
            >
                {{ item.nome_artista }} 
            </option>
        </select>
        <label>Genere</label>
        <select v-model="BranoIdGenere">
            <option value="" disabled hidden>Scegli Genere</option> 
            <option 
                v-for="item in genere" 
                :key="item.id_genere"
                :value="item.id_genere"
            >
                {{ item.nome_genere }} 
            </option>
        </select>
        <button class="save-btn" @click="ModifyBrano()">Salva</button>
        
    </div>  
</template>

<script setup>
import { ref,onMounted, watch } from 'vue';
import { GetAllArtisti, GetAllGeneri } from './ApiCalls';
const emit = defineEmits(['close']);
const props = defineProps({
    brano: Object
});
const TitoloBrano = ref("");
const Durata = ref("");
const Lingua = ref("");
const TracciaNumero = ref();
const BranoIdArtista = ref("");
const BranoIdGenere = ref("");
const artista = ref([]);
const genere = ref([]);

async function ModifyBrano() {
    const jwt = localStorage.getItem('jwtToken'); 
    const response = await fetch(`api/Brano/ModifyBrano/${props.brano.id_brano}`, {
        method: 'PUT',
        headers: {
            'Content-Type': 'application/json',
            'Accept': 'application/json',
            'Authorization': `Bearer ${jwt}`
        },
        body: JSON.stringify({
            titolo_brano: TitoloBrano.value,
            durata: Durata.value,
            lingua: Lingua.value,
            traccia_numero: TracciaNumero.value,
            id_artista: BranoIdArtista.value,
            id_genere: BranoIdGenere.value,
        })
    });
    if (response.ok) {
        window.emitter.emit('refreshBrani');
        emit('close',false);
    } else {
        console.error('Error: ' + response.status);
    }

}


onMounted(async () => {
    TitoloBrano.value= props.brano.titolo_brano;
    Durata.value = props.brano.durata;
    Lingua.value = props.brano.lingua;
    TracciaNumero.value = props.brano.traccia_numero;
    BranoIdArtista.value = props.brano.id_artista;
    BranoIdGenere.value = props.brano.id_genere;
    artista.value = await GetAllArtisti(false);
    genere.value = await GetAllGeneri(false);
})


</script>