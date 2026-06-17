import api from '@/lib/api/axios'
import type { Cart } from '@/types'

export async function getCart() {
  const { data } = await api.get<Cart>('/cart')
  return data
}

export async function addToCart(productId: string, quantity: number) {
  const { data } = await api.post<Cart>('/cart/items', { productId, quantity })
  return data
}