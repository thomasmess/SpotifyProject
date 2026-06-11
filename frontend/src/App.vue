
<template>
  <main>
    <LoginView v-if="!isLoggedIn" @success="EmitSuccesso" />
    <div v-if="isLoggedIn" class="container">
      <SideBar @update="EmitAdd"
        :addArtistbool="addArtistbool"
        :addAlbumbool="addAlbumbool"
        :addBranobool="addBranobool"
        :addGenerebool="addGenerebool"
      />
      <div class="main-content">
        <router-view/>
      </div>
    </div>
  </main>
</template>


<script setup>
import { ref } from 'vue'
import SideBar from '../src/components/SideBar.vue'
import LoginView from './views/LoginView.vue';
const addArtistbool = ref(false);
const addBranobool = ref(false);
const addGenerebool = ref(false);
const addAlbumbool = ref(false);
const isLoggedIn = ref(false);
function EmitAdd(addArtista, addBrano, addGenere, addAlbum){
addArtistbool.value = addArtista; 
addBranobool.value = addBrano; 
addGenerebool.value = addGenere; 
addAlbumbool.value = addAlbum
}
function EmitSuccesso(valore) {
  isLoggedIn.value = valore; 
}
</script>
