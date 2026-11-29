<script setup>
import { RouterLink } from 'vue-router'
</script>

<template>
  <header class="topbar">
    <RouterLink class="brand" to="/" aria-label="Бюро находок — на главную">
      <span class="brand-mark" aria-hidden="true">Б</span>
      <span class="brand-copy">
        <strong>Бюро находок</strong>
        <small>учебный корпус</small>
      </span>
    </RouterLink>

    <nav class="main-nav" aria-label="Основная навигация">
      <RouterLink to="/" exact-active-class="is-active">Заявления</RouterLink>
      <RouterLink to="/new" active-class="is-active">Сообщить о вещи</RouterLink>
    </nav>

    <RouterLink class="account-link" to="/login">
      <span class="account-dot" aria-hidden="true"></span>
      Войти
    </RouterLink>
  </header>
</template>
