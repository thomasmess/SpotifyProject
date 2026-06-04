import { createRouter, createWebHistory } from 'vue-router'

import ArtistaView from '../views/ArtistaView.vue'
import AlbumView from '@/views/AlbumView.vue'
import LibraryView from '../views/LibraryView.vue'
import HomeView from '@/views/HomeView.vue'

const routes = [
  { 
    path: '/Library', 
    name: 'library',
    component: LibraryView 
  },
  { 
    path: '/artista/:id', 
    name: 'artista',
    component: ArtistaView,
    props: true

  },
  {
    path: '/', 
    name: 'home',
    component: HomeView
  },
  {
    path:'/album/:id',
    name:'album',
    component:AlbumView,
    props:true
  }

] 


const router = createRouter({
  history: createWebHistory(), 
  routes 
})

export default router