<template>
    <div class="add-container">
        <div class="header-row">
            <h4>Nuovo Brano</h4>
            <img class="closebutton" @click="updateAddBranobool" src="../assets/x-mark-16.png" width="15">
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
        <label>File MP3</label>
        <input type="file" accept=".mp3,.wav,audio/mpeg" @change="gestisciCaricamento">
        <button class="save-btn" @click="AddBrano()">Salva</button>
        
    </div>           
</template>


<script setup>
import { onMounted, ref} from 'vue';
import { GetAllArtisti, GetAllGeneri ,fetchConAuth} from './ApiCalls';

const emit = defineEmits(['update']);
function updateAddBranobool() {
    emit('update',false);
}
const TitoloBrano = ref("");
const Durata = ref("");
const Lingua = ref("");
const TracciaNumero = ref();
const BranoIdArtista = ref("");
const BranoIdGenere = ref("");
const File = ref(null);

const artista = ref([]);
const genere = ref([]);

const gestisciCaricamento = (event) => {
  const target = event.target;
  if (target.files && target.files.length > 0) {
    File.value = target.files[0];
    console.log("File salvato nel ref:", File.value);
    console.log("Nome del file:", File.value.name);
  }
};

async function AddBrano() {
    const jwt = localStorage.getItem('jwtToken'); 
    const formData = new FormData();
    formData.append('titolo_brano', TitoloBrano.value);
    formData.append('durata', Durata.value);
    formData.append('lingua', Lingua.value);
    formData.append('traccia_numero', TracciaNumero.value);
    formData.append('id_artista', BranoIdArtista.value);
    formData.append('id_genere', BranoIdGenere.value);

    if (File.value) {
        formData.append('file', File.value);
    } 
    else throw new Exeption("File audio mancante!");
    
    const response = await fetchConAuth('/api/Brano/AddBrano', {
        method: 'POST',
           headers: {
            'Authorization': `Bearer ${jwt}`
           },
        body: formData 
    });
     if (!response) 
        return;
    if (response.ok) {
        updateAddBranobool();
        window.emitter.emit('refreshBrani');
    } else {
        console.error('Error: ' + response.status);
    }
    TitoloBrano.value = "";
    Durata.value = "";
    Lingua.value = "";
    TracciaNumero.value = "";
    BranoIdArtista.value = "";
    BranoIdGenere.value = "";
}

onMounted(async () => {
    artista.value = await GetAllArtisti(false);
    genere.value = await GetAllGeneri(false);
})
</script>