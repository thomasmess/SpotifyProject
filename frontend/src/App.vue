
<template>

  <main>
    <div class="container">
      <SideBar @update="EmitAdd"
      :addArtistbool="addArtistbool"
      :addAlbumbool="addAlbumbool"
      :addBranobool="addBranobool"
      :addGenerebool="addGenerebool"/>
      <div class="main-content">
        <router-view/>
      </div>
   </div>
  </main>
</template>


<script setup>
import { ref } from 'vue'
import SideBar from '../src/components/SideBar.vue'
const addArtistbool = ref(false);
const addBranobool = ref(false);
const addGenerebool = ref(false);
const addAlbumbool = ref(false);

function EmitAdd(addArtista, addBrano, addGenere, addAlbum){
addArtistbool.value = addArtista; 
addBranobool.value = addBrano; 
addGenerebool.value = addGenere; 
addAlbumbool.value = addAlbum
}
</script>
