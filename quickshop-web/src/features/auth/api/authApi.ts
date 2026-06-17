import api from '@/lib/api/axios'
import type { AuthResponse, User } from '@/types'

export async function login(email: string, password: string) {
  const { data } = await api.post<AuthResponse>('/auth/login', { email, password })
  return data
}

export async function register(payload: {
  email: string
  password: string
  firstName: string
  lastName: string
}) {
  const { data } = await api.post<AuthResponse>('/auth/register', payload)
  return data
}

export async function getCurrentUser() {
  const { data } = await api.get<User>('/auth/me')
  return data
}

export async function logout(refreshToken: string) {
  await api.post('/auth/logout', { refreshToken })
}