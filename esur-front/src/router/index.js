import { createRouter, createWebHistory } from 'vue-router'
import PublicacionesList from '@/views/PublicacionesList.vue'
import PublicacionForm from '@/views/PublicacionForm.vue'

const routes = [
  { path: '/', redirect: '/publicaciones' },
  { path: '/publicaciones', name: 'publicaciones', component: PublicacionesList },
  { path: '/publicaciones/nueva', name: 'publicaciones-nueva', component: PublicacionForm },
  { path: '/publicaciones/:id(\\d+)', name: 'publicaciones-editar', component: PublicacionForm, props: true },
]

export default createRouter({ history: createWebHistory(), routes })
