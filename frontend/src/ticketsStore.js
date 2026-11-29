import { ref } from 'vue'

export const locations = [
  { id: 1, name: 'Станция «Кремлёвская» · платформа' },
  { id: 2, name: 'Станция «Площадь Тукая» · вестибюль' },
  { id: 3, name: 'Станция «Суконная слобода» · вагон' },
]

export const items = ref([
  {
    id: 1,
    number: 'FN-2026-0001',
    kind: 'Found',
    title: 'Синий зонт',
    locationId: 2,
    description: 'Оставили на платформе после поездки в сторону Кремлёвской.',
    status: 'New',
  },
  {
    id: 2,
    number: 'FN-2026-0002',
    kind: 'Lost',
    title: 'Чёрный кошелёк',
    locationId: 3,
    description: 'Потерян в вагоне по пути к станции «Суконная слобода».',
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
