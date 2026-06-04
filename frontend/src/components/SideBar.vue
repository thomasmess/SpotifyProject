
<template>
    <div class="sidebar">
        <img src="../assets/logo.png">
        <button class="btncreate" @click="updateBools(false, false, false, false, true)"> ＋ Crea</button>
        <router-link :to="`/Library`"class="btn-menu" @click="() => { 
            }">📚 La tua libreria</router-link>
        <router-link :to="`/`"class="btn-menu" @click="() => { 
            }">🏠 Home</router-link>
         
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
import { ref } from 'vue';

const props = defineProps({
    addArtistbool: Boolean,
    addBranobool: Boolean,
    addGenerebool: Boolean,
    addAlbumbool: Boolean
});

const createmenubool = ref(false);
const emit = defineEmits(['update']);
const updateBools = (addArtist, addBrano, addGenere, addAlbum, createMenu) => {
    createmenubool.value = createMenu;
    emit('update', addArtist, addBrano, addGenere, addAlbum);
};




</script>