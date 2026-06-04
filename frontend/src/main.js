import './assets/main.css'

import { createApp } from 'vue'
import App from './App.vue'
import router from './router'
import mitt from 'mitt';
const app = createApp(App)
const emitter = mitt();
window.emitter = emitter;
app.use(router) 

app.mount('#app')
