<script setup>
import { reactive } from 'vue'
import { locations } from '../ticketsStore.js'

defineProps({
  items: { type: Array, required: true },
  user: { type: Object, default: null },
  assignees: { type: Array, default: () => [] },
})
const emit = defineEmits(['assign', 'change-status'])
const selectedAssignee = reactive({})

const kindLabels = { Found: 'Найдена', Lost: 'Потеряна' }
const statusLabels = {
  New: 'Новое',
  InProgress: 'В работе',
  Closed: 'Закрыто',
  Cancelled: 'Отменено',
}

function locationName(locationId) {
  return locations.value.find((location) => location.id === locationId)?.name ?? `Место ${locationId}`
}
</script>

<template>
  <div class="table-wrap">
    <table class="statement-table">
      <thead>
        <tr>
          <th scope="col">Заявление</th>
          <th scope="col">Тип</th>
          <th scope="col">Место</th>
          <th scope="col">Статус</th>
          <th scope="col">Действие</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="item in items" :key="item.id">
          <td>
            <div class="item-cell">
              <span class="item-icon" :class="`item-icon--${item.kind.toLowerCase()}`" aria-hidden="true">
                {{ item.kind === 'Found' ? '↗' : '⌕' }}
              </span>
              <span>
                <strong>{{ item.title }}</strong>
                <small>ID {{ item.id }} · {{ item.number }}</small>
                <details class="description-details">
                  <summary>Описание</summary>
                  <p>{{ item.description }}</p>
                </details>
              </span>
            </div>
          </td>
          <td><span class="kind-label">{{ kindLabels[item.kind] }}</span></td>
          <td class="location-cell">{{ locationName(item.locationId) }}</td>
          <td><span class="status-pill" :class="`status-pill--${item.status.toLowerCase()}`">{{ statusLabels[item.status] }}</span></td>
          <td class="statement-actions">
            <template v-if="user?.role === 'Dispatcher' && item.status === 'New'">
              <select v-model.number="selectedAssignee[item.id]" class="action-select" :aria-label="`Исполнитель для ${item.number}`">
                <option :value="undefined" disabled>Выберите сотрудника</option>
                <option v-for="staff in assignees" :key="staff.id" :value="staff.id">{{ staff.displayName }}</option>
              </select>
              <button class="row-action" type="button" :disabled="!selectedAssignee[item.id]" @click="emit('assign', item.id, selectedAssignee[item.id])">Назначить</button>
            </template>
            <template v-else-if="user?.role === 'DutyOfficer' && item.assigneeUserId === user.id">
              <button v-if="item.status === 'New'" class="row-action" type="button" @click="emit('change-status', item.id, 'InProgress')">Взять в работу</button>
              <button v-else-if="item.status === 'InProgress'" class="row-action" type="button" @click="emit('change-status', item.id, 'Closed')">Закрыть</button>
            </template>
            <span v-else-if="item.assigneeUserId" class="assigned-note">Назначено сотруднику №{{ item.assigneeUserId }}</span>
            <span v-else class="assigned-note">Пока не назначено</span>
          </td>
        </tr>
      </tbody>
    </table>
    <p v-if="items.length === 0" class="empty-state">Пока заявлений нет. Можно добавить первое.</p>
  </div>
</template>
