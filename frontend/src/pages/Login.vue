<script setup>
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { loginUser } from '../api/statements.js'
import { setCurrentUser } from '../authStore.js'

const login = ref('')
const password = ref('')
const errorMessage = ref('')
const isSubmitting = ref(false)
const route = useRoute()
const router = useRouter()

async function submitLogin() {
  errorMessage.value = ''
  isSubmitting.value = true
  try {
    const user = await loginUser({ login: login.value.trim(), password: password.value })
    setCurrentUser(user)
    const redirect = typeof route.query.redirect === 'string' && route.query.redirect.startsWith('/') && !route.query.redirect.startsWith('//')
      ? route.query.redirect
      : '/'
    await router.push(redirect)
  } catch (error) {
    errorMessage.value = error?.status === 401 ? 'Проверьте логин и пароль.' : 'Не удалось связаться с сервером. Попробуйте ещё раз.'
  } finally {
    isSubmitting.value = false
  }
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
        <p v-if="errorMessage" class="form-error" role="alert">{{ errorMessage }}</p>
        <button class="button button--dark button--full" type="submit" :disabled="isSubmitting">{{ isSubmitting ? 'Входим…' : 'Войти' }} <span aria-hidden="true">↗</span></button>
      </form>
      <details class="demo-accounts">
        <summary>Учебные аккаунты</summary>
        <p><strong>Пассажир:</strong> passenger / found-pass-2026</p>
        <p><strong>Дежурный приёмной:</strong> dispatcher / found-dispatch-2026</p>
        <p><strong>Исполнитель:</strong> officer / found-officer-2026</p>
      </details>
      <RouterLink class="back-link" to="/">← Вернуться к заявлениям</RouterLink>
    </section>
  </main>
</template>
