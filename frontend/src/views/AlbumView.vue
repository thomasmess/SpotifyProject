<template>
  <div class="album-header">
      <div class="album-info">
          <p class="album-label">ALBUM</p>
          <h1>💽{{ album.titolo}}</h1>
           <img class="button" @click="DeleteAlbum()"src="../assets/delete.png" width="50">
           <img class="button" @click="ModifyAlbumBools = !ModifyAlbumBools "src="../assets/edit.png" width="50">
              <div class="section-container">
                <h3 class="section-title">Brani: </h3>
                <div class="tracks-list">
                  <div class="track-item" v-for="item in brani" :key="item.id_brano">
                      <h4 @click="OpenBools=true, branoSelected = item">🎧{{ item.titolo_brano }}</h4>
                  </div> 
                </div>
              </div>
              <div class="section-container">
                  <h3 class="section-title">Artisti: </h3>
                    <div class="artist-container">
                        <router-link :to="`/artista/${item.id_artista}`" class="artist-item" v-for="item in artista" :key="item.id_artista">
                              <div class="artist-card">🗣️</div>
                            <h4>{{ item.nome_artista }}</h4>
                        </router-link>
                  </div>
              </div>
               <div class="section-container">
                <h3 class="section-title">Generi: </h3>
                <div class="tracks-list">
                  <div class="track-item" v-for="item in genere" :key="item.id_genere">
                      <h4 @click="OpenGenereBools=true, genereSelected = item">-{{ item.nome_genere }}</h4>
                  </div> 
                </div>
              </div>
              <div class ="pannello-container-album "v-if="ModifyAlbumBools">
                <ModifyAlbum :album ="album" @close="ModifyAlbumBools=false"/>
              </div>
      </div>
  </div>
   <div class="pannelli-container">
        <div v-if="OpenGenereBools">
        <OpenGenere :genere="genereSelected"@close="OpenGenereBools = false"/>
        </div>
         <div v-if="OpenBools">
       <OpenBrano :brano="branoSelected"@close="OpenBools = false"/>
        </div>
    </div>
</template>

<script setup>
import ModifyAlbum from '../components/ModifyAlbum.vue'
import OpenBrano from '@/components/OpenBrano.vue';
import OpenGenere from '@/components/OpenGenere.vue';
import { onUnmounted, onMounted, ref } from 'vue';
const OpenBools= ref(false);
const OpenGenereBools= ref(false);
const ModifyAlbumBools = ref(false);
const album = ref({});// un singolo album, quindi un singolo oggetto , non una lista
const brani=ref([]);// una lista di brani dell'album quindi un array contenente una lista di elementi  --- la differenza tra [ ] e {} 
const genereSelected=ref([]);
const branoSelected=ref([]);
const artista=ref([]);
const genere=ref([]);
const props=defineProps(['id']);
const jwt = localStorage.getItem('jwtToken')
async function DeleteAlbum() {
    const response = await fetch(`/api/Album/DeleteAlbum/${props.id}`,{
        method: 'DELETE',
        headers:{
            'Accept': 'application/json'
        },
    });
       if (!response.ok) {
        console.error('Error: ' + response.status);
    }

}
async function GetAlbumById(){
    const response = await fetch(`/api/Album/GetAlbumByID/${props.id}`, {
        method: 'GET',
        headers: {
            'Accept': 'application/json',
            'Authorization': `Bearer ${jwt}`
        }
      });
      if(response.status === 200){
            album.value = await response.json();
      }else{
          console.error('Error: ' + response.status);
          return [];
      }
}
async function GetBranoByIdAlbum() {
      const response = await fetch(`/api/Brano/GetBranoByIdAlbum/${props.id}`, {
        method: 'GET',
        headers: {
            'Accept': 'application/json',
            'Authorization': `Bearer ${jwt}`
        }
      });
      if(response.status === 200){
            brani.value = await response.json();
      }else{
          console.error('Error: ' + response.status);
          return [];
      }
}
async function GetArtistiByIdAlbum() {
      const response = await fetch(`/api/Artista/GetArtistiByIdAlbum/${props.id}`, {
        method: 'GET',
        headers: {
            'Accept': 'application/json',
            'Authorization': `Bearer ${jwt}`
        }
      });
      if(response.status === 200 ){
            artista.value = await response.json();
           
      }else{
          console.error('Error: ' + response.status);
          return [];
      }
}
async function GetGenereByIdAlbum() {
      const response = await fetch(`/api/Genere/GetGenereByIdAlbum/${props.id}`, {
        method: 'GET',
        headers: {
            'Accept': 'application/json',
            'Authorization': `Bearer ${jwt}`
        }
      });
      if(response.status === 200 ){
            genere.value = await response.json(); 
      }else{
          console.error('Error: ' + response.status);
          return [];
      }
}
//Quando il componente viene montato nel DOM, quindi quando si accede alla pagina , con un v-if o in altri casi dove il componente viene chiamato
onMounted(() => {
    GetArtistiByIdAlbum();
    GetBranoByIdAlbum();
    GetGenereByIdAlbum();
    GetAlbumById();
    window.emitter.on('refreshAlbum',()=>{
    GetArtistiByIdAlbum();
    GetBranoByIdAlbum();
    GetGenereByIdAlbum();
    GetAlbumById();
   });
  
});
// Quando il componente viene eliminato dal DOM ovvero quando si cambia pagina ad es , oppure con un v-if ecc...
onUnmounted(()=>{
    window.emitter.off('refreshAlbum');
})
</script>

<style scoped>

.album-header {
  display: flex;
  align-items: center;
  gap: 25px;
  padding: 30px;
  border-radius: 18px;
  background: linear-gradient(
    var(--spotify-green),
    var(--bg-hover)
  );
  margin-bottom: 30px;
}
.album-label{
    font-size: 12px;
  margin-bottom: 10px;
}
.album-info h1 {
  font-size: 50px;
  margin-bottom: 15px;
}
.section-container {
  display: flex;
  flex-direction: column;
  gap: 2px;
}

.section-title {
  font-size: 40px;
  font-weight: 700;
  margin: 0;
  color: var(--text-main);
}
.tracks-list {
  display: flex;
  flex-direction: column;
  gap: 6px;
}
.track-item {
  display: flex;
  align-items: center;
  gap: 1px;
  background-color: var(--bg-surface);
  padding: 1px 1px;
  border-radius: 6px;
  cursor: pointer;
}

.track-item:hover {
  background-color: var(--bg-surface-hover);
  transform: translateX(4px);
}
.artist-container {
  display: flex;
  flex-direction: row;
}
.artist-container h4 {
  text-decoration: none;
  color: white;
}
.artist-item {
  background-color: var(--bg-surface);
  padding: 4px;
  border-radius: 8px;
}
.artist-card {
  aspect-ratio: 1 / 1;
    width: 150px;
  background-color: #282828;
  border-radius: 6px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 50px;
  margin-bottom: 2px;
}
.artist-card:hover {
  transition: (1.1ms);
  transform:scale(1.03);
}
.button {
    width: 60px; 
   background-color: var(--spotify-green-lite);
    padding: 10px; 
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
.pannello-container-album {
    position: absolute;
    right: 650px;
    top: 175px;
    bottom: 0px;
    margin-top: 8px;
    display: flex; 
    gap: 16px;
    max-width: 90%; 
    z-index: 10; 
}
</style>