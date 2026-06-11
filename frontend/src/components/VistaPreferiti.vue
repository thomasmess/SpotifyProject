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
            <h4>{{ item.titolo_brano }}</h4>
              <img @click="TogglePreferitoBrano(item)":class="item.preferito ? 'likeOnbutton' : 'likebutton'"src="../assets/like.png" width="20px">
        </div> 
    </div>    
     <h3>🎸Genere</h3>
        <div class="card-list">
            <div class="card-item" v-for="item in genere" :key="item.id_genere"@click="emit('openGenere', item, true)">
                <h4>{{ item.nome_genere }}</h4>
                <img @click="TogglePreferitoGenere(item)":class="item.preferito ? 'likeOnbutton' : 'likebutton'"src="../assets/like.png" width="20px">
            </div>
        </div>           
</template>

<script setup>
import { onUnmounted, onMounted, ref } from 'vue';
const emit = defineEmits(['open','openGenere']);
const jwt = localStorage.getItem('jwtToken');
const genere=ref([]);
const album=ref([]);
const artista=ref([]);
const brano =ref([]);
async function GetGeneriPreferiti() {
        const response = await fetch(`/api/Genere/GetGeneriPreferiti`, {
            method: 'GET',
            headers: {
                'Authorization': `Bearer ${jwt}`,
                'Accept': 'application/json'
            }
        });
        if(response.status === 200){
            genere.value = await response.json();
        } else {
            console.error('Error: ' + response.status);
            return [];
        }
}
async function GetBraniPreferiti() {
        const response = await fetch(`/api/Brano/GetBraniPreferiti`, {
            method: 'GET',
            headers: {
                'Authorization': `Bearer ${jwt}`,
                'Accept': 'application/json'
            }
        });
        if(response.status === 200){
            brano.value = await response.json();
        } else {
            console.error('Error: ' + response.status);
            return [];
        }
}
async function GetAlbumPreferiti() {
        const response = await fetch(`/api/Album/GetAlbumPreferiti`, {
            method: 'GET',
            headers: {
                'Authorization': `Bearer ${jwt}`,
                'Accept': 'application/json'
            }
        });
        if(response.status === 200){
            album.value = await response.json();
        } else {
            console.error('Error: ' + response.status);
            return [];
        }
}
async function GetArtistiPreferiti() {
        const response = await fetch(`/api/Artista/GetArtistiPreferiti`, {
            method: 'GET',
            headers: {
                'Authorization': `Bearer ${jwt}`,
                'Accept': 'application/json'
            }
        });
        if(response.status === 200){
            artista.value = await response.json();
        } else {
            console.error('Error: ' + response.status);
            return [];
        }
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
    }  else item.preferito = !item.preferito;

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
    }  else item.preferito = !item.preferito;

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
    }  else item.preferito = !item.preferito;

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
    }  else item.preferito = !item.preferito;
}
onMounted(() => {
    GetGeneriPreferiti();
     GetArtistiPreferiti();
      GetAlbumPreferiti();
       GetBraniPreferiti();
});
</script>