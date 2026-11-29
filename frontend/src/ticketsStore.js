import { ref } from 'vue'

export const locations = [
  { id: 1, name: 'Станция «Кремлёвская» · платформа' },
  { id: 2, name: 'Станция «Площадь Тукая» · вестибюль' },
  { id: 3, name: 'Станция «Суконная слобода» · вагон' },
]

export const items = ref([])

export function setStatements(statements) {
  items.value = statements
}

export function addStatement(statement) {
  items.value.unshift(statement)
}
