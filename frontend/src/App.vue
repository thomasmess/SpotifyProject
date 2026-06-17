<template>
  <main>
    <div v-if="isLoggedIn" class="container">
      <SideBar 
        @update="EmitAdd"
        :addArtistbool="addArtistbool"
        :addAlbumbool="addAlbumbool"
        :addBranobool="addBranobool"
        :addGenerebool="addGenerebool"
      />
      <div class="main-content">
        <router-view/>
      </div>
    </div>
    <router-view v-else/> 
  </main>
</template>


<script setup>

import { ref, onMounted, watch } from 'vue'
import { useRoute } from 'vue-router'
import SideBar from '../src/components/SideBar.vue'
const route = useRoute();
const addArtistbool = ref(false);
const addBranobool = ref(false);
const addGenerebool = ref(false);
const addAlbumbool = ref(false);
const isLoggedIn = ref(!!localStorage.getItem('jwtToken'));
watch(route, () => {
    isLoggedIn.value = !!localStorage.getItem('jwtToken');
});
function EmitAdd(addArtista, addBrano, addGenere, addAlbum) {
    addArtistbool.value = addArtista;
    addBranobool.value = addBrano;
    addGenerebool.value = addGenere;
    addAlbumbool.value = addAlbum;
}
onMounted(() => {
    window.emitter.on('success', (valore) => {
        isLoggedIn.value = valore;
    });
});
</script>
