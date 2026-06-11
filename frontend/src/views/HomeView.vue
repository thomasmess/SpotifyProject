
<template>
  <main>
    <h2>🏠 Home</h2>
    <h1>I Tuoi Preferiti:</h1>
    <VistaPreferiti
    @open="(BranoEmit, Open) => Emitbrano(BranoEmit, Open)"
    @openGenere="(GenereEmit, OpenGenere) => Emitgenere(GenereEmit, OpenGenere)"
    />
    <div class="pannelli-container">
     
        <div v-if="OpenGenereBools">
        <OpenGenere :genere="Genere"@close="OpenGenereBools = false"/>
        </div>
         <div v-if="OpenBools">
       <OpenBrano :brano="Brano"@close="OpenBools = false"/>
        </div>
    </div>
  </main>
</template>

<script setup>
import { ref } from 'vue'
import OpenBrano from '../components/OpenBrano.vue'
import OpenGenere from '../components/OpenGenere.vue'
import VistaPreferiti from '@/components/VistaPreferiti.vue';

const OpenBools = ref(false);
const OpenGenereBools = ref(false);
const props = defineProps({
    addArtistbool: Boolean,
    addBranobool: Boolean,
    addGenerebool: Boolean,
    addAlbumbool: Boolean
});

const Brano = ref([]);
const Genere = ref([]);

function Emitgenere(GenereEmit, OpenGenere) {
  OpenGenereBools.value = OpenGenere;
  Genere.value = GenereEmit;
}
function Emitbrano(BranoEmit, Open) {
  OpenBools.value = Open;
  Brano.value = BranoEmit;
}

</script>

<style scoped>
.main h2{

}
</style>