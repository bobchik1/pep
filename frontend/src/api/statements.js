import { createStatement as createMockStatement, getStatements as getMockStatements } from './mockStatements.js'

const USE_MOCK = import.meta.env.VITE_USE_MOCK !== 'false'
const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

export async function getStatements() {
  if (USE_MOCK) return unwrapMock(await getMockStatements())

  const response = await fetch(`${API_BASE_URL}/api/statements`)
  return readResponse(response)
}

export async function createStatement(body, debugOptions = {}) {
  if (USE_MOCK) return unwrapMock(await createMockStatement(body, debugOptions))

  const response = await fetch(`${API_BASE_URL}/api/statements`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      'X-User-Id': '1',
    },
    body: JSON.stringify(body),
  })
  return readResponse(response)
}

async function readResponse(response) {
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
