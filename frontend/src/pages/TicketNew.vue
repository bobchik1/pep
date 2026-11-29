<script setup>
import { reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import { addStatement, locations } from '../ticketsStore.js'

const router = useRouter()
const submitted = ref(false)
const form = reactive({ kind: 'Found', title: '', locationId: '', description: '' })

function submitForm() {
  addStatement({
    kind: form.kind,
    title: form.title.trim(),
    locationId: Number(form.locationId),
    description: form.description.trim(),
  })
  submitted.value = true
  window.setTimeout(() => router.push('/'), 1100)
}
</script>

<template>
  <main class="page-content page-content--narrow">
    <div class="breadcrumbs"><RouterLink to="/">Заявления</RouterLink><span>/</span><span>Новое заявление</span></div>
    <section class="form-heading">
      <p class="eyebrow eyebrow--muted">Мы поможем разобраться</p>
      <h1>Расскажите о вещи</h1>
      <p>Станция и пара деталей помогут сотрудникам метро быстрее разобраться.</p>
    </section>

    <form class="statement-form" @submit.prevent="submitForm">
      <fieldset class="kind-fieldset">
        <legend>Что произошло?</legend>
        <label class="choice-card" :class="{ 'choice-card--selected': form.kind === 'Found' }">
          <input v-model="form.kind" type="radio" name="kind" value="Found" />
          <span class="choice-icon choice-icon--found" aria-hidden="true">↗</span>
          <span><strong>Я нашёл вещь</strong><small>Хочу передать её владельцу</small></span>
        </label>
        <label class="choice-card" :class="{ 'choice-card--selected': form.kind === 'Lost' }">
          <input v-model="form.kind" type="radio" name="kind" value="Lost" />
          <span class="choice-icon choice-icon--lost" aria-hidden="true">⌕</span>
          <span><strong>Я потерял вещь</strong><small>Надеюсь её найти</small></span>
        </label>
      </fieldset>

      <label class="field-label" for="title">Как называется вещь?</label>
      <input id="title" v-model="form.title" class="text-input" name="title" type="text" minlength="5" maxlength="80" placeholder="Например, синий зонт" required autofocus />

      <label class="field-label" for="locationId">На какой станции или в каком месте?</label>
      <select id="locationId" v-model="form.locationId" class="text-input" name="locationId" required>
        <option disabled value="">Выберите станцию или место</option>
        <option v-for="location in locations" :key="location.id" :value="String(location.id)">{{ location.name }}</option>
      </select>

      <label class="field-label" for="description">Что ещё стоит знать?</label>
      <textarea id="description" v-model="form.description" class="text-input text-area" name="description" minlength="10" maxlength="500" placeholder="Цвет, приметы или где вы видели вещь" required></textarea>
      <div class="form-bottom">
        <p class="privacy-note"><span aria-hidden="true">✳</span> Телефон и другие личные данные здесь не нужны.</p>
        <button class="button button--dark" type="submit" :disabled="submitted">{{ submitted ? 'Заявление добавлено ✓' : 'Отправить заявление' }} <span aria-hidden="true">↗</span></button>
      </div>
    </form>
  </main>
</template>
