const pause = (milliseconds = 500) => new Promise((resolve) => window.setTimeout(resolve, milliseconds))

let nextId = 3
let currentUser = null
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
    assigneeUserId: 3,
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

const demoUsers = [
  { login: 'passenger', password: 'found-pass-2026', id: 1, displayName: 'Дамир · пассажир', role: 'Applicant' },
  { login: 'dispatcher', password: 'found-dispatch-2026', id: 2, displayName: 'Дежурный приёмной', role: 'Dispatcher' },
  { login: 'officer', password: 'found-officer-2026', id: 3, displayName: 'Сотрудник стола находок', role: 'DutyOfficer' },
  { login: 'officer2', password: 'found-officer-2-2026', id: 4, displayName: 'Второй сотрудник стола находок', role: 'DutyOfficer' },
]

export async function login(credentials, { currentUserOnly = false } = {}) {
  await pause()
  if (currentUserOnly) return currentUser
    ? { ok: true, status: 200, data: { ...currentUser } }
    : { ok: false, status: 401, data: { detail: 'Сначала войдите в систему.' } }

  const user = demoUsers.find((candidate) => candidate.login === credentials?.login && candidate.password === credentials?.password)
  if (!user) return { ok: false, status: 401, data: { detail: 'Проверьте логин и пароль.' } }
  currentUser = { id: user.id, login: user.login, displayName: user.displayName, role: user.role }
  return { ok: true, status: 200, data: { ...currentUser } }
}

export async function logout() {
  currentUser = null
}

export function getAssignees() {
  return demoUsers.filter((user) => user.role === 'DutyOfficer').map(({ id, displayName }) => ({ id, displayName }))
}

export async function assignStatement(id, assigneeUserId) {
  await pause(250)
  const statement = statements.find((item) => item.id === id)
  if (!statement) return { ok: false, status: 404, data: { detail: 'Заявление не найдено.' } }
  if (statement.status !== 'New') return { ok: false, status: 409, data: { detail: 'Назначать можно только новое заявление.' } }
  statement.assigneeUserId = assigneeUserId
  return { ok: true, status: 200, data: { ...statement } }
}

export async function changeStatementStatus(id, status) {
  await pause(250)
  const statement = statements.find((item) => item.id === id)
  if (!statement) return { ok: false, status: 404, data: { detail: 'Заявление не найдено.' } }
  if (!currentUser || statement.assigneeUserId !== currentUser.id) {
    return { ok: false, status: 403, data: { detail: 'Изменять статус может только назначенный сотрудник.' } }
  }
  if ((status === 'InProgress' && statement.status !== 'New')
    || (status === 'Closed' && statement.status !== 'InProgress')
    || (status === 'Cancelled' && ['Closed', 'Cancelled'].includes(statement.status))) {
    return { ok: false, status: 409, data: { detail: 'Недопустимый переход статуса.' } }
  }
  statement.status = status
  return { ok: true, status: 200, data: { ...statement } }
}

function isValid(body) {
  const titleLength = typeof body?.title === 'string' ? body.title.trim().length : 0
  const descriptionLength = typeof body?.description === 'string' ? body.description.trim().length : 0
  return titleLength >= 5 && titleLength <= 80
    && Number.isInteger(body?.locationId) && body.locationId > 0
    && descriptionLength >= 10 && descriptionLength <= 500
    && ['Found', 'Lost'].includes(body?.kind)
}
