<script setup>
import { locations } from '../ticketsStore.js'

defineProps({
  items: { type: Array, required: true },
})

const kindLabels = { Found: 'Найдена', Lost: 'Потеряна' }
const statusLabels = {
  New: 'Новое',
  InProgress: 'В работе',
  Closed: 'Закрыто',
  Cancelled: 'Отменено',
}

function locationName(locationId) {
  return locations.find((location) => location.id === locationId)?.name ?? `Место ${locationId}`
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
          <th scope="col"><span class="sr-only">Открыть</span></th>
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
                <small>{{ item.number }}</small>
              </span>
            </div>
          </td>
          <td><span class="kind-label">{{ kindLabels[item.kind] }}</span></td>
          <td class="location-cell">{{ locationName(item.locationId) }}</td>
          <td><span class="status-pill" :class="`status-pill--${item.status.toLowerCase()}`">{{ statusLabels[item.status] }}</span></td>
          <td><button class="row-action" type="button" :aria-label="`Подробнее: ${item.title}`">↗</button></td>
        </tr>
      </tbody>
    </table>
    <p v-if="items.length === 0" class="empty-state">Пока заявлений нет. Можно добавить первое.</p>
  </div>
</template>
