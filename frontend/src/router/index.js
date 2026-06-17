import { createRouter, createWebHistory } from 'vue-router'
import { jwtDecode } from "jwt-decode"
import ArtistaView from '../views/ArtistaView.vue'
import AlbumView from '@/views/AlbumView.vue'
import LibraryView from '../views/LibraryView.vue'
import HomeView from '@/views/HomeView.vue'
import LoginView from '@/views/LoginView.vue'

const routes = [
     { 
    path: '/Login', 
    name: 'login',
    component: LoginView,
    props:true,
  },
    { 
    path: '/Library', 
    name: 'library',
    component: LibraryView ,
    props:true,
  },
  { 
    path: '/artista/:id', 
    name: 'artista',
    component: ArtistaView,
    props: true,
  },
  {
    path: '/', 
    name: 'home',
    component: HomeView,
    props:true,
  },
  {
    path:'/album/:id',
    name:'album',
    component:AlbumView,
    props:true,
  }

] 


const router = createRouter({
  history: createWebHistory(), 
  routes 
})

router.beforeEach(async to => {
    if (to.name === 'login') 
      return true;

    const jwt = localStorage.getItem('jwtToken');
    if (!jwt) 
      return { name: 'login' };
  
    const decoded = jwtDecode(jwt);
    const scaduto = new Date(decoded.exp * 1000) < new Date();
    if (!scaduto) 
      return true;

    console.warn("Token scaduto, provo il refresh...");
    const refreshToken = localStorage.getItem('refreshToken');
    if (!refreshToken) 
      return { name: 'login' };
    
    const response = await fetch('/api/Utente/Refresh', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'Accept': 'application/json'
        },
        body: JSON.stringify(refreshToken)
    });

    if (response.ok) {
        const data = await response.json();
        localStorage.setItem('jwtToken', data.accessToken);
        localStorage.setItem('refreshToken', data.refreshToken);
        return true;
    } else {
        localStorage.removeItem('jwtToken');
        localStorage.removeItem('refreshToken');
        return { name: 'login' };
    }
})

export default router