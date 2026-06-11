<template>
    <div class="artist-header">
        <div class="artist-info">
            <p class="artist-label">ARTISTA</p>
            <h1>🎤{{ artista.nome_artista }}</h1>
           <img class="button" @click="DeleteArtista()"src="../assets/delete.png" width="50">
           <img class="button" @click="ModifyArtistBools = !ModifyArtistBools "src="../assets/edit.png" width="50">
            <div class="section-container">
              <h3 class="section-title">Brani Popolari</h3>
                <div class="tracks-list">
                  <div class="track-item" v-for="item in brani" :key="item.id_brano">
                      <h4 @click="OpenBools=true, branoSelected = item">🎧{{ item.titolo_brano }}</h4>
                  </div> 
              </div>
            </div>
            <div class="section-container">
              <h3 class="section-title">Album</h3>
              <div class="albums-container">
                  <router-link :to="`/album/${item.id_album}`"class="album-item" v-for="item in album" :key="item.id_album">
                  <div class="album-card">💽</div>
                  <h4>{{ item.titolo }}</h4>
                  </router-link>  
              </div>
            </div>
        </div>
          <div class ="pannello-container-artista "v-if="ModifyArtistBools">
            <ModifyArtista :artista ="artista" @close="ModifyArtistBools=false"/>
          </div>
    </div>
      <div class="pannelli-container">
         <div v-if="OpenBools">
       <OpenBrano :brano="branoSelected"@close="OpenBools = false"/>
        </div>
    </div>
 
</template>

<script setup>
import OpenBrano from '@/components/OpenBrano.vue';
import ModifyArtista from '@/components/ModifyArtista.vue';
import { onUnmounted, onMounted, ref } from 'vue';
const OpenBools= ref(false);
const ModifyArtistBools=ref(false);
const artista = ref({});
const brani = ref([]);
const branoSelected = ref([]);
const album = ref([]);
const props=defineProps(['id']);
const jwt = localStorage.getItem('jwtToken')
async function GetArtistaById(){
    const response = await fetch(`/api/Artista/GetArtistiByID/${props.id}`, {
        method: 'GET',
        headers: {
            'Content-Type': 'application/json',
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
async function GetBranoByIdArtista() {
      const response = await fetch(`/api/Brano/GetBranoByIdArtista/${props.id}`, {
        method: 'GET',
        headers: {
            'Content-Type': 'application/json',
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
async function GetAlbumByIdArtista() {
        const response = await fetch(`/api/Album/GetAlbumByIdArtista/${props.id}`, {
        method: 'GET',
        headers: {
            'Accept': 'application/json',
            'Authorization': `Bearer ${jwt}`
        }
      });
      if(response.status === 200 ){
            album.value = await response.json();
      }else{
          console.error('Error: ' + response.status);
          return [];
      }
}
async function DeleteArtista() {

    const response = await fetch(`/api/Artista/DeleteArtista/${props.id}`, {
        method: 'DELETE',
        headers: {
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${jwt}`
        }
      });
      if(!response.ok){
         console.error('Error: ' + response.status);
      }
  
}

onMounted(() => {
    GetArtistaById();
    GetBranoByIdArtista();
    GetAlbumByIdArtista();
    window.emitter.on('refreshArtisti', () => {
    GetBranoByIdArtista();
    GetAlbumByIdArtista();
    GetArtistaById();
    });
});
onUnmounted(() => {
    window.emitter.off('refreshArtisti');
});
</script>

<style scoped>
.artist-header {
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
.artist-label {
  font-size: 12px;
  margin-bottom: 10px;
}

.artist-info h1 {
  font-size: 64px;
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

.albums-container {
  display: flex;
  flex-direction: row;
}
.albums-container h4 {
  text-decoration: none;
  color: white;
}
.album-item {
  background-color: var(--bg-surface);
  padding: 4px;
  border-radius: 8px;
}
.album-card {
  aspect-ratio: 1 / 1;
  width: 150px;
  background-color: #282828;
  border-radius: 6px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 60px;
  margin-bottom: 2px;
}
.album-card:hover {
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
.pannello-container-artista {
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