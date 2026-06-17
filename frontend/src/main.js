import './assets/main.css'
import { createApp } from 'vue'
import { TokenValido } from '@/components/ApiCalls';
import App from './App.vue'
import router from './router'
import mitt from 'mitt';
import PrimeVue from 'primevue/config';
const app = createApp(App)
const emitter = mitt();
window.emitter = emitter;
app.use(router)
await TokenValido();
app.use(PrimeVue);
app.mount('#app');