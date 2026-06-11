<template>
    <div class="add-container">
        <div class="header-row">
            <h4>Nuovo Album</h4>
            <img class="closebutton" @click="updateAddAlbumBool" src="../assets/x-mark-16.png" width="15">
        </div>
        <label>Titolo Album</label>
        <input type="text" v-model="TitoloAlbum" placeholder="Titolo album...">
        <label>Data Uscita</label>
        <input type="date" v-model="DataUscita" placeholder="YYYY-MM-DD">
        <label>Tipo</label>
        <input type="text" v-model="Tipo" placeholder="Es: Eppie">
        <label>Artista</label>
        <div class="dropdown-checkbox">
            <button @click="open = !open, open2 = false, open3 = false" class="dropdown-btn">Seleziona Artisti ⬇ </button>
                <div v-if="open" class="dropdown-menu">
                    <div v-for="item in artista" :key="item.id_artista" class="dropdown-item">
                        <input type="checkbox":id= "'artista-' + item.id_artista":value="item.id_artista"v-model="AlbumIdArtista">
                            <label :for="'artista-' + item.id_artista">
                                {{ item.nome_artista }}
                            </label>
                    </div>
                </div>
        </div>
        <label>Genere</label>
        <div class="dropdown-checkbox">
                <button @click="open2 = !open2, open = false,open3 = false" class="dropdown-btn">Seleziona Generi ⬇
                </button>
                    <div v-if="open2" class="dropdown-menu">
                        <div v-for="item in genere" :key="item.id_genere"class="dropdown-item">
                            <input type="checkbox":id="'genere-' + item.id_genere":value="item.id_genere"v-model="AlbumIdGenere">
                                <label :for="'genere-' + item.id_genere">
                                    {{ item.nome_genere }}
                                </label>
                        </div>
                    </div>
                </div>
        <label>Brano</label>
                <div class="dropdown-checkbox">
                    <button @click="open3 = !open3, open = false , open2 = false" class="dropdown-btn">Seleziona Brani ⬇
                    </button>
                        <div v-if="open3" class="dropdown-menu">
                            <div v-for="item in brano" :key="item.id_brano"class="dropdown-item">
                                <input type="checkbox":id="'brano' + item.id_brano":value="item.id_brano"v-model="AlbumIdBrano">
                                    <label :for="'brano' + item.id_brano">
                                    {{ item.titolo_brano }}
                                    </label>
                            </div>
                        </div>
                </div>
        <button class="save-btn" @click="AddAlbum()">Salva</button>
    </div>
</template>
<script setup>
import { ref ,onMounted} from 'vue';
import { GetAllArtisti, GetAllGeneri, GetAllBrano, GetAllAlbum } from './ApiCalls';

const emit = defineEmits(['update']);
function updateAddAlbumBool(){
    emit('update', false);
}
const brano = ref([]);
const genere = ref([]);
const artista = ref([]);
const album = ref([]);
const TitoloAlbum=ref([]);
const DataUscita=ref("");
const Tipo=ref("");
const open = ref(false);
const open2 = ref(false);
const open3 = ref(false);
const AlbumIdArtista=ref([]);
const AlbumIdGenere=ref([]);
const AlbumIdBrano=ref([]);

async function AddAlbum() {
    const jwt = localStorage.getItem('jwtToken'); 
    const response = await fetch('/api/Album/AddAlbum', {
        method: 'POST',
        headers: {
            'Authorization': `Bearer ${jwt}`,
            'Content-Type': 'application/json',
            'Accept': 'application/json'
        },
        body: JSON.stringify({
            titolo: TitoloAlbum.value,
            data_uscita: DataUscita.value,
            tipo: Tipo.value,
            ids_artisti:AlbumIdArtista.value,
            ids_genere:AlbumIdGenere.value,
            ids_brani:AlbumIdBrano.value
        })
    });

    if(response.status === 200){
        window.emitter.emit('refreshAlbum');
        updateAddAlbumBool();
    } else {
        console.error('Error: ' + response.status);
    }

  
}
onMounted(async () => {
    TitoloAlbum.value = "";
    DataUscita.value = "";
    Tipo.value = "";
    AlbumIdArtista.value=[];
    AlbumIdGenere.value=[];
    AlbumIdBrano.value=[];
    artista.value = await GetAllArtisti(false);
    genere.value = await GetAllGeneri(false);
    brano.value = await GetAllBrano(false);
    
})
</script> 