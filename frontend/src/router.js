import { createRouter, createWebHistory } from 'vue-router'
import TicketList from './pages/TicketList.vue'
import TicketNew from './pages/TicketNew.vue'
import Login from './pages/Login.vue'
import { refreshCurrentUser } from './authStore.js'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', name: 'home', component: TicketList },
    { path: '/new', name: 'new-statement', component: TicketNew },
    { path: '/login', name: 'login', component: Login },
  ],
})

export default router

router.beforeEach(async (to) => {
  if (to.name === 'login') return true
  try {
    const user = await refreshCurrentUser()
    if (to.name === 'new-statement' && user.role !== 'Applicant') return { name: 'home' }
    return true
  } catch (error) {
    if (error?.status === 401) return { name: 'login', query: { redirect: to.fullPath } }
    return true
  }
})
