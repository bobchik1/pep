<script setup>
import { ref } from 'vue'

const login = ref('')
const password = ref('')
const submitted = ref(false)

function submitLogin() {
  submitted.value = true
}
</script>

<template>
  <main class="page-content page-content--narrow login-page">
    <section class="login-card">
      <span class="login-mark" aria-hidden="true">Б</span>
      <p class="eyebrow eyebrow--muted">Для сотрудников стола находок</p>
      <h1>С возвращением</h1>
      <p class="login-intro">Войдите, чтобы работать с заявлениями бюро.</p>
      <form class="login-form" @submit.prevent="submitLogin">
        <label class="field-label" for="login">Логин</label>
        <input id="login" v-model="login" class="text-input" name="login" autocomplete="username" required />
        <label class="field-label" for="password">Пароль</label>
        <input id="password" v-model="password" class="text-input" name="password" type="password" autocomplete="current-password" required />
        <p v-if="submitted" class="demo-message" role="status">Экран входа пока демонстрационный — сервер ещё не подключён.</p>
        <button class="button button--dark button--full" type="submit">Войти <span aria-hidden="true">↗</span></button>
      </form>
      <RouterLink class="back-link" to="/">← Вернуться к заявлениям</RouterLink>
    </section>
  </main>
</template>
