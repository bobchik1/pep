import { ref } from 'vue'
import { getCurrentUser, logoutUser } from './api/statements.js'

export const currentUser = ref(null)
let loaded = false

export async function refreshCurrentUser() {
  if (loaded && currentUser.value) return currentUser.value
  try {
    currentUser.value = await getCurrentUser()
    loaded = true
    return currentUser.value
  } catch (error) {
    currentUser.value = null
    loaded = error?.status === 401
    throw error
  }
}

export function setCurrentUser(user) {
  currentUser.value = user
  loaded = true
}

export async function signOut() {
  await logoutUser()
  currentUser.value = null
  loaded = true
}
