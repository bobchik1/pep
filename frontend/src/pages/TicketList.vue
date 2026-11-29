<script setup>
import { computed, onMounted, ref } from 'vue'
import TicketTable from '../components/TicketTable.vue'
import { assignStatement, changeStatementStatus, getAssignees, getStatements } from '../api/statements.js'
import { currentUser } from '../authStore.js'
import { items, setStatements } from '../ticketsStore.js'

const activeFilter = ref('Все')
const screen = ref('loading')
const errorMessage = ref('')
const assignees = ref([])
const actionError = ref('')
const filters = ['Все', 'Найдено', 'Потеряно']
const filteredItems = computed(() => {
  if (activeFilter.value === 'Найдено') return items.value.filter((item) => item.kind === 'Found')
  if (activeFilter.value === 'Потеряно') return items.value.filter((item) => item.kind === 'Lost')
  return items.value
})

async function loadStatements() {
  screen.value = 'loading'
  errorMessage.value = ''
  try {
    const [statementList, staff] = await Promise.all([
      getStatements(),
      currentUser.value?.role === 'Dispatcher' ? getAssignees() : Promise.resolve([]),
    ])
    assignees.value = staff
    setStatements(statementList)
    screen.value = items.value.length === 0 ? 'empty' : 'data'
  } catch {
    screen.value = 'error'
    errorMessage.value = 'Не удалось загрузить заявления. Проверьте подключение и попробуйте ещё раз.'
  }
}

async function assign(id, assigneeUserId) {
  actionError.value = ''
  try {
    await assignStatement(id, assigneeUserId)
    await loadStatements()
  } catch (error) {
    actionError.value = error.message
  }
}

async function changeStatus(id, status) {
  actionError.value = ''
  try {
    await changeStatementStatus(id, status)
    await loadStatements()
  } catch (error) {
    actionError.value = error.message
  }
}

onMounted(loadStatements)
</script>

<template>
  <main class="page-content">
    <section class="welcome-panel">
      <div class="welcome-copy">
        <p class="eyebrow"><span class="live-dot"></span> Стол находок · Казанское метро</p>
        <h1>Вещи находят дорогу домой.</h1>
        <p class="welcome-description">Забыли что-то в вагоне или нашли чужую вещь на станции? Оставьте заявление — дежурный поможет разобраться.</p>
        <RouterLink v-if="currentUser?.role === 'Applicant'" class="button button--light" to="/new">Сообщить о вещи <span aria-hidden="true">↗</span></RouterLink>
      </div>
      <div class="welcome-art" aria-hidden="true">
        <div class="art-sun"></div>
        <div class="art-hill art-hill--back"></div>
        <div class="art-hill art-hill--front"></div>
        <div class="art-card art-card--one">ключи <span>↗</span></div>
        <div class="art-card art-card--two">зонт <span>⌕</span></div>
        <div class="art-pin">✳</div>
      </div>
    </section>

    <section class="list-section" aria-labelledby="list-title">
      <div class="section-heading">
        <div>
          <p class="eyebrow eyebrow--muted">Сейчас в бюро</p>
          <h2 id="list-title">Последние заявления <span class="count-badge">{{ items.length }}</span></h2>
        </div>
        <div class="filter-group" aria-label="Фильтр по типу заявления">
          <button
            v-for="filter in filters"
            :key="filter"
            class="filter-button"
            :class="{ 'filter-button--active': activeFilter === filter }"
            type="button"
            @click="activeFilter = filter"
          >{{ filter }}</button>
        </div>
      </div>
      <p v-if="screen === 'loading'" class="state-message" role="status">Загружаем заявления…</p>
      <p v-else-if="screen === 'empty'" class="state-message" role="status">Заявлений пока нет. Можно добавить первое.</p>
      <div v-else-if="screen === 'error'" class="state-message state-message--error" role="alert">
        <p>{{ errorMessage }}</p>
        <button class="button button--dark" type="button" @click="loadStatements">Попробовать ещё раз</button>
      </div>
      <p v-if="actionError" class="form-error" role="alert">{{ actionError }}</p>
      <TicketTable
        v-if="screen === 'data'"
        :items="filteredItems"
        :user="currentUser"
        :assignees="assignees"
        @assign="assign"
        @change-status="changeStatus"
      />
      <p class="list-note"><span class="note-icon">i</span> Пожалуйста, не указывайте в описании пароли и другие личные данные.</p>
    </section>
  </main>
</template>
