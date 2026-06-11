<template>
    <div class="add-container">
        <div class="header-row">
            <h4>Modifica Album</h4>
            <img class="closebutton" @click="emit('close', false)" src="../assets/x-mark-16.png" width="15">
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
        <button class="save-btn" @click="ModifyAlbum()">Salva</button>
    </div>
</template>
<script setup>
import { ref ,onMounted} from 'vue';
import { GetAllArtisti, GetAllGeneri, GetAllBrano } from './ApiCalls';

const emit = defineEmits(['close']);

const props = defineProps({
    album: Object
});

const brano = ref([]);
const genere = ref([]);
const artista = ref([]);
const TitoloAlbum=ref([]);
const DataUscita=ref("");
const Tipo=ref("");
const open = ref(false);
const open2 = ref(false);
const open3 = ref(false);
const AlbumIdArtista=ref([]);
const AlbumIdGenere=ref([]);
const AlbumIdBrano=ref([]);


async function ModifyAlbum() {
    const jwt = localStorage.getItem('jwtToken'); 
    const response = await fetch(`/api/Album/ModifyAlbum/${props.album.id_album}`, {
        method: 'PUT',  
        headers: {
            'Content-Type': 'application/json',
            'Accept': 'application/json',
            'Authorization': `Bearer ${jwt}`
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
        emit('close',false);
    } else {
        console.error('Error: ' + response.status);
    }

 
}
onMounted(async () => {
    TitoloAlbum.value = props.album.titolo;
    DataUscita.value = props.album.data_uscita;
    Tipo.value = props.album.tipo;
    AlbumIdArtista.value = props.album.artista.map(a => a.id_artista);// props.album.artista è un array di oggetti artista, quindi mappiamo per ottenere un array di solo id_artista e lo assegno a AlbumIdArtista
    AlbumIdGenere.value = props.album.genere.map(g => g.id_genere);
    AlbumIdBrano.value = props.album.brano.map(b => b.id_brano);
    artista.value = await GetAllArtisti(false);
    genere.value = await GetAllGeneri(false);
    brano.value = await GetAllBrano(false);
  
})
</script>