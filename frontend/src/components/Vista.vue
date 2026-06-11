<template>
  
    <h3>💽 Album</h3>
    <div class="card-list">
        <div class="card-item" v-for="item in album" :key="item.id_album">
         <router-link :to="`/album/${item.id_album}`">
            <h4>{{ item.titolo }}</h4> 
        </router-link>  
        <img @click="TogglePreferitoAlbum(item)":class="item.preferito ? 'likeOnbutton' : 'likebutton'"src="../assets/like.png" width="20px">
        </div> 
    </div>
    <h3>👤 Artisti</h3>
        <div class="card-list">
            <div class="card-item" v-for ="item in artista":key ="item.id_artista">
            <router-link :to="`/artista/${item.id_artista}`">
                <h4>{{ item.nome_artista }}</h4>
            </router-link>
             <img @click="TogglePreferitoArtista(item)":class="item.preferito ? 'likeOnbutton' : 'likebutton'"src="../assets/like.png" width="20px">
            </div>
        </div>  
    <h3>🎶 Brani</h3>
    <div class="card-list">
        <div class="card-item" v-for="item in brano" :key="item.id_brano" @click="emit('open', item, true)">
            <h4 >{{ item.titolo_brano }}</h4>
              <img @click.stop="TogglePreferitoBrano(item)":class="item.preferito ? 'likeOnbutton' : 'likebutton'"src="../assets/like.png" width="20px">
        </div> 
    </div>    
     <h3>🎸Genere</h3>
        <div class="card-list">
            <div class="card-item" v-for="item in genere" :key="item.id_genere"@click="emit('openGenere', item, true)">
                <h4>{{ item.nome_genere }}</h4>
                <img @click.stop="TogglePreferitoGenere(item)":class="item.preferito ? 'likeOnbutton' : 'likebutton'"src="../assets/like.png" width="20px">
            </div>
        </div>           
</template>


<script setup>
import { onUnmounted, onMounted, ref } from 'vue';
import{GetAllArtisti,GetAllAlbum,GetAllBrano,GetAllGeneri} from './ApiCalls';
const emit = defineEmits(['open','openGenere']);

const jwt = localStorage.getItem('jwtToken');
//Artista
const artista = ref([]);
async function fetchArtisti() {
    const data = await GetAllArtisti();
    artista.value = data;
}  
//Album
const album = ref([]);
async function fetchAlbum() {
    const data = await GetAllAlbum();
    album.value = data;
}
//Brano
const brano = ref([]);
async function fetchBrano() {
    const data = await GetAllBrano();
    brano.value = data;
}
//Genere
const genere = ref([]);
async function fetchGeneri() {
    const data = await GetAllGeneri();
    genere.value = data;
}
async function TogglePreferitoBrano(item) {

    const response = await fetch(`api/Brano/TogglePreferitoBrano/${item.id_brano}`, {
    method: 'PUT',
       headers: {
            'Authorization': `Bearer ${jwt}`,
            'Content-Type': 'application/json',
            'Accept': 'application/json'
        },
    });
   if (!response.ok) {
        console.error("Errore toggle preferito");
    } 
    else item.preferito = !item.preferito;

}
async function TogglePreferitoAlbum(item) {

    const response = await fetch(`api/Album/TogglePreferitoAlbum/${item.id_album}`, {
         method: 'PUT',
         headers: {
            'Authorization': `Bearer ${jwt}`,
            'Content-Type': 'application/json',
            'Accept': 'application/json'
        },
    });
 if (!response.ok) {
        console.error("Errore toggle preferito");
    } 
     else item.preferito = !item.preferito;

}
async function TogglePreferitoArtista(item) {

    const response = await fetch(`api/Artista/TogglePreferitoArtista/${item.id_artista}`, {
         method: 'PUT',
         headers: {
            'Authorization': `Bearer ${jwt}`,
            'Content-Type': 'application/json',
            'Accept': 'application/json'
        },
      
    });
    if (!response.ok) {
        console.error("Errore toggle preferito");
    } 
    else item.preferito = !item.preferito;
}
async function TogglePreferitoGenere(item) {

    const response = await fetch(`api/Genere/TogglePreferitoGenere/${item.id_genere}`, {
         method: 'PUT',
         headers: {
            'Authorization': `Bearer ${jwt}`,
            'Content-Type': 'application/json',
            'Accept': 'application/json'
        },
    });
   if (!response.ok) {
        console.error("Errore toggle preferito");
    } 
     else item.preferito = !item.preferito;
}

onMounted(() => {
        fetchGeneri();
        fetchBrano();
        fetchAlbum();
        fetchArtisti();
        window.emitter.on('refreshGeneri', () => {
        fetchGeneri();
         });
        window.emitter.on('refreshBrani', () => {
        fetchBrano();
        });
        window.emitter.on('refreshAlbum', () => {
        fetchAlbum();
        });
        window.emitter.on('refreshArtisti', () => {
        fetchArtisti();
        });
});
onUnmounted(() => {
    window.emitter.off('refreshGeneri');
    window.emitter.off('refreshBrani');
    window.emitter.off('refreshAlbum');
    window.emitter.off('refreshArtisti');
});

</script>