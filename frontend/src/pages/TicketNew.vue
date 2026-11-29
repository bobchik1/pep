<script setup>
import { onMounted, reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import { createStatement, getLocations } from '../api/statements.js'
import { locations, setLocations } from '../ticketsStore.js'

const router = useRouter()
const isDevelopment = import.meta.env.DEV
const isMockMode = import.meta.env.VITE_USE_MOCK !== 'false'
const isSubmitting = ref(false)
const fieldErrors = reactive({ title: '', locationId: '', description: '' })
const formError = ref('')
const force400 = ref(false)
const force500 = ref(false)
const form = reactive({ kind: 'Found', title: '', locationId: 0, description: '' })
const locationLoadError = ref('')

onMounted(async () => {
  try {
    setLocations(await getLocations())
  } catch {
    locationLoadError.value = 'Не удалось загрузить список станций. Обновите страницу и попробуйте снова.'
  }
})

function validateForm() {
  fieldErrors.title = ''
  fieldErrors.locationId = ''
  fieldErrors.description = ''

  const titleLength = form.title.trim().length
  const descriptionLength = form.description.trim().length
  if (titleLength < 5 || titleLength > 80) fieldErrors.title = 'Введите от 5 до 80 символов.'
  if (!Number.isInteger(form.locationId) || form.locationId <= 0) fieldErrors.locationId = 'Выберите станцию или место.'
  if (descriptionLength < 10 || descriptionLength > 500) fieldErrors.description = 'Введите от 10 до 500 символов.'

  return !fieldErrors.title && !fieldErrors.locationId && !fieldErrors.description
}

function errorText(error) {
  if (error?.status === 400) return 'Проверьте поля заявления.'
  if (error?.status === 500) return 'Сервер не смог обработать запрос. Попробуйте позже.'
  return 'Нет связи с сервером. Проверьте подключение и попробуйте ещё раз.'
}

async function submitForm() {
  if (isSubmitting.value) return
  formError.value = ''
  if (!force400.value && !validateForm()) return

  isSubmitting.value = true
  try {
    await createStatement({
      kind: form.kind,
      title: form.title.trim(),
      locationId: form.locationId,
      description: form.description.trim(),
    }, { force400: force400.value, force500: force500.value })
    form.title = ''
    form.locationId = 0
    form.description = ''
    await router.push('/')
  } catch (error) {
    formError.value = errorText(error)
  } finally {
    isSubmitting.value = false
  }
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

    <form class="statement-form" novalidate @submit.prevent="submitForm">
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
      <input id="title" v-model="form.title" class="text-input" :aria-invalid="Boolean(fieldErrors.title)" aria-describedby="title-help title-error" name="title" type="text" minlength="5" maxlength="80" placeholder="Например, синий зонт" required autofocus />
      <small id="title-help" class="field-hint">От 5 до 80 символов</small>
      <small v-if="fieldErrors.title" id="title-error" class="field-error" role="alert">{{ fieldErrors.title }}</small>

      <p v-if="locationLoadError" class="form-error" role="alert">{{ locationLoadError }}</p>
      <label class="field-label" for="locationId">На какой станции или в каком месте?</label>
      <select id="locationId" v-model.number="form.locationId" class="text-input" :aria-invalid="Boolean(fieldErrors.locationId)" aria-describedby="location-error" name="locationId" required>
        <option disabled value="">Выберите станцию или место</option>
        <option v-for="location in locations" :key="location.id" :value="String(location.id)">{{ location.name }}</option>
      </select>
      <small v-if="fieldErrors.locationId" id="location-error" class="field-error" role="alert">{{ fieldErrors.locationId }}</small>

      <label class="field-label" for="description">Что ещё стоит знать?</label>
      <textarea id="description" v-model="form.description" class="text-input text-area" :aria-invalid="Boolean(fieldErrors.description)" aria-describedby="description-help description-error" name="description" minlength="10" maxlength="500" placeholder="Цвет, приметы или где вы видели вещь" required></textarea>
      <small id="description-help" class="field-hint">От 10 до 500 символов</small>
      <small v-if="fieldErrors.description" id="description-error" class="field-error" role="alert">{{ fieldErrors.description }}</small>
      <p v-if="formError" class="form-error" role="alert">{{ formError }}</p>
      <details v-if="isDevelopment && isMockMode" class="debug-tools">
        <summary>Инструменты для проверки ошибок</summary>
        <label><input v-model="force400" type="checkbox" /> Имитировать ответ 400</label>
        <label><input v-model="force500" type="checkbox" /> Имитировать ответ 500</label>
      </details>
      <div class="form-bottom">
        <p class="privacy-note"><span aria-hidden="true">✳</span> Телефон и другие личные данные здесь не нужны.</p>
        <button class="button button--dark" type="submit" :disabled="isSubmitting">{{ isSubmitting ? 'Создаём…' : 'Отправить заявление' }} <span aria-hidden="true">↗</span></button>
      </div>
    </form>
  </main>
</template>
