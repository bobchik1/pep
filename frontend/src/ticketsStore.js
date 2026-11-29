import { ref } from 'vue'

export const locations = [
  { id: 1, name: 'Главный корпус · вестибюль' },
  { id: 2, name: 'Главный корпус · библиотека' },
  { id: 3, name: 'Главный корпус · аудитория 214' },
]

export const items = ref([
  {
    id: 1,
    number: 'FN-2026-0001',
    kind: 'Found',
    title: 'Синий зонт',
    locationId: 2,
    description: 'Зонт оставили у входа в библиотеку.',
    status: 'New',
  },
  {
    id: 2,
    number: 'FN-2026-0002',
    kind: 'Lost',
    title: 'Чёрный кошелёк',
    locationId: 3,
    description: 'Потерян после второй пары в аудитории.',
    status: 'InProgress',
  },
])

export function addStatement(statement) {
  const nextId = Math.max(0, ...items.value.map((item) => item.id)) + 1
  const year = new Date().getFullYear()
  items.value.unshift({
    ...statement,
    id: nextId,
    number: `FN-${year}-${String(nextId).padStart(4, '0')}`,
    status: 'New',
  })
}
