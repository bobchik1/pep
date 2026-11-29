<script setup>
import { onMounted } from 'vue'
import { useRouter, RouterLink } from 'vue-router'
import { currentUser, refreshCurrentUser, signOut } from '../authStore.js'

const router = useRouter()
onMounted(() => refreshCurrentUser().catch(() => {}))

async function logout() {
  await signOut()
  await router.push('/login')
}
</script>

<template>
  <header class="topbar">
    <RouterLink class="brand" to="/" aria-label="Бюро находок — на главную">
      <span class="brand-mark" aria-hidden="true">Б</span>
      <span class="brand-copy">
        <strong>Бюро находок</strong>
        <small>метро Казани</small>
      </span>
    </RouterLink>

    <nav class="main-nav" aria-label="Основная навигация">
      <RouterLink to="/" exact-active-class="is-active">Заявления</RouterLink>
      <RouterLink v-if="currentUser?.role === 'Applicant'" to="/new" active-class="is-active">Сообщить о вещи</RouterLink>
    </nav>

    <div class="account-area">
      <span v-if="currentUser" class="account-name">{{ currentUser.displayName }}</span>
      <button v-if="currentUser" class="account-link account-button" type="button" @click="logout">Выйти</button>
      <RouterLink v-else class="account-link" to="/login">
        <span class="account-dot" aria-hidden="true"></span>
        Войти
      </RouterLink>
    </div>
  </header>
</template>
