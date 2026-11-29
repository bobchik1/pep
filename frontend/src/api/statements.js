import {
  assignStatement as assignMockStatement,
  changeStatementStatus as changeMockStatus,
  createStatement as createMockStatement,
  getAssignees as getMockAssignees,
  getStatements as getMockStatements,
  login as mockLogin,
  logout as mockLogout,
} from './mockStatements.js'
import { locations } from '../ticketsStore.js'

const USE_MOCK = import.meta.env.VITE_USE_MOCK !== 'false'
const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

export async function getStatements() {
  if (USE_MOCK) return unwrapMock(await getMockStatements())
  return request('/api/statements')
}

export async function getLocations() {
  if (USE_MOCK) return locations.value
  return request('/api/locations')
}

export async function createStatement(body, debugOptions = {}) {
  if (USE_MOCK) return unwrapMock(await createMockStatement(body, debugOptions))
  return request('/api/statements', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body),
  })
}

export async function assignStatement(id, assigneeUserId) {
  if (USE_MOCK) return unwrapMock(await assignMockStatement(id, assigneeUserId))
  return request(`/api/statements/${id}/assignee`, {
    method: 'PATCH',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ assigneeUserId }),
  })
}

export async function changeStatementStatus(id, status) {
  if (USE_MOCK) return unwrapMock(await changeMockStatus(id, status))
  return request(`/api/statements/${id}/status`, {
    method: 'PATCH',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ status }),
  })
}

export async function getAssignees() {
  if (USE_MOCK) return getMockAssignees()
  return request('/api/users/assignees')
}

export async function loginUser(credentials) {
  if (USE_MOCK) return unwrapMock(await mockLogin(credentials))
  return request('/api/auth/login', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(credentials),
  })
}

export async function getCurrentUser() {
  if (USE_MOCK) return unwrapMock(await mockLogin(null, { currentUserOnly: true }))
  return request('/api/auth/me')
}

export async function logoutUser() {
  if (USE_MOCK) return mockLogout()
  return request('/api/auth/logout', { method: 'POST' })
}

async function request(path, options = {}) {
  const response = await fetch(`${API_BASE_URL}${path}`, {
    ...options,
    credentials: 'include',
    headers: { Accept: 'application/json', ...options.headers },
  })
  const data = response.status === 204 ? null : await response.json().catch(() => null)
  if (!response.ok) {
    throw new ApiError(response.status, data?.detail ?? 'Сервер не смог обработать запрос.')
  }
  return data
}

function unwrapMock(result) {
  if (!result.ok) throw new ApiError(result.status, result.data?.detail)
  return result.data
}

export class ApiError extends Error {
  constructor(status, message) {
    super(message)
    this.name = 'ApiError'
    this.status = status
  }
}
