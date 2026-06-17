
<template>
    <div class="sidebar">
        <div class="header-row-sidebar">
            <img src="../assets/logo.png">
             <router-link :to="`/Library`"class="btn-menu" @click="() => { 
            }">📚 La tua libreria</router-link>
            <router-link :to="`/`"class="btn-menu" @click="() => { 
            }">🏠 Home</router-link>
             <button class="btncreate" @click="updateBools(false, false, false, false, true)"> ＋ Crea</button>
        </div>
            <button class="btnLogout" @click="Logout()">Logout</button>
        <div class="createmenu" v-if="createmenubool">
            <img class="closebutton" @click="() => {createmenubool = false}" src="../assets/x-mark-16.png" width="15">
            <button class="btn-createmenu" @click="updateBools(false, false, false, true, false)">+ Nuovo Album</button>
            <button class="btn-createmenu" @click="updateBools(true, false, false, false, false)">+ Nuovo Artista</button>
            <button class="btn-createmenu" @click="updateBools(false, true, false, false, false)">+ Nuovo Brano </button>
            <button class="btn-createmenu" @click="updateBools(false, false, true, false, false)">+ Nuovo Genere </button>
        </div> 
       <div class="createmenu2"v-if="!createmenubool">
        <AddBrano v-if="addBranobool" @update="updateBools(false, false, false, false, false)"/>
        <AddGenere v-if="addGenerebool" @update="updateBools(false, false, false, false, false)"/>
        <AddAlbum v-if="addAlbumbool" @update="updateBools(false, false, false, false, false)"/>
        <AddArtista v-if="addArtistbool" @update="updateBools(false, false, false, false, false)"/>
        </div>
    </div>
</template>

<script setup>
import AddBrano from './AddBrano.vue';
import AddGenere from './AddGenere.vue';
import AddAlbum from './AddAlbum.vue';
import AddArtista from './AddArtista.vue';
import { useRouter } from 'vue-router'
const router = useRouter();
import { ref } from 'vue';
const jwt = localStorage.getItem('jwtToken');
const refreshToken = localStorage.getItem('refreshToken');
const props = defineProps({
    addArtistbool: Boolean,
    addBranobool: Boolean,
    addGenerebool: Boolean,
    addAlbumbool: Boolean
});

const createmenubool = ref(false);
const emit = defineEmits(['update','success']);
const updateBools = (addArtist, addBrano, addGenere, addAlbum, createMenu) => {
    createmenubool.value = createMenu;
    emit('update', addArtist, addBrano, addGenere, addAlbum);
};

async function Logout() {
    localStorage.removeItem('jwtToken');
    localStorage.removeItem('refreshToken');
    window.emitter.emit('success',false);
    router.push('/Login');
}


</script>