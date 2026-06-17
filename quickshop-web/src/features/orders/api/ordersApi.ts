import api from '@/lib/api/axios'
import type { OrderListItem } from '@/types'

export async function getOrders() {
  const { data } = await api.get<OrderListItem[]>('/orders')
  return data
}

export async function createOrder(payload: {
  street: string
  city: string
  postalCode: string
  country: string
}) {
  const { data } = await api.post('/orders', payload)
  return data
}