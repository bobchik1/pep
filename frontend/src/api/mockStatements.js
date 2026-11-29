const pause = (milliseconds = 500) => new Promise((resolve) => window.setTimeout(resolve, milliseconds))

let nextId = 3
let statements = [
  {
    id: 2,
    number: 'FN-2026-0002',
    kind: 'Lost',
    title: 'Чёрный кошелёк',
    locationId: 3,
    description: 'Потерян в вагоне по пути к станции «Суконная слобода».',
    status: 'InProgress',
    createdByUserId: 1,
    assigneeUserId: 2,
  },
  {
    id: 1,
    number: 'FN-2026-0001',
    kind: 'Found',
    title: 'Синий зонт',
    locationId: 2,
    description: 'Оставили на платформе после поездки в сторону «Кремлёвской».',
    status: 'New',
    createdByUserId: 1,
    assigneeUserId: null,
  },
]

export async function getStatements() {
  await pause()
  return { ok: true, status: 200, data: statements.map((statement) => ({ ...statement })) }
}

export async function createStatement(body, { force400 = false, force500 = false } = {}) {
  await pause()
  if (force500) return { ok: false, status: 500, data: { detail: 'Учебная ошибка сервера' } }
  if (force400 || !isValid(body)) {
    return { ok: false, status: 400, data: { detail: 'Проверьте поля заявления.' } }
  }

  const id = nextId++
  const year = new Date().getFullYear()
  const statement = {
    ...body,
    id,
    number: `FN-${year}-${String(id).padStart(4, '0')}`,
    status: 'New',
    createdByUserId: 1,
    assigneeUserId: null,
  }
  statements = [statement, ...statements]
  return { ok: true, status: 201, data: { ...statement } }
}

function isValid(body) {
  const titleLength = typeof body?.title === 'string' ? body.title.trim().length : 0
  const descriptionLength = typeof body?.description === 'string' ? body.description.trim().length : 0
  return titleLength >= 5 && titleLength <= 80
    && Number.isInteger(body?.locationId) && body.locationId > 0
    && descriptionLength >= 10 && descriptionLength <= 500
    && ['Found', 'Lost'].includes(body?.kind)
}
