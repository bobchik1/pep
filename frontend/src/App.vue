<script setup>
import AppHeader from './components/AppHeader.vue'
</script>

<template>
  <div class="app-shell">
    <AppHeader />
    <router-view />
    <footer class="site-footer">
      <span>Учебный проект · Бюро находок</span>
      <span>Данные пока демонстрационные</span>
    </footer>
  </div>
</template>
