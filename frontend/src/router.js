import { createRouter, createWebHistory } from 'vue-router'
import TicketList from './pages/TicketList.vue'
import TicketNew from './pages/TicketNew.vue'
import Login from './pages/Login.vue'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', name: 'home', component: TicketList },
    { path: '/new', name: 'new-statement', component: TicketNew },
    { path: '/login', name: 'login', component: Login },
  ],
})

export default router
