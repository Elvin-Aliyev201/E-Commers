import api from '@/lib/api/axios'
import type { PaginatedResponse, ProductDetail, ProductListItem } from '@/types'

export async function getProducts(params?: {
  pageNumber?: number
  pageSize?: number
  categoryId?: string
  search?: string
}) {
  const { data } = await api.get<PaginatedResponse<ProductListItem>>('/products', { params })
  return data
}

export async function getProductBySlug(slug: string) {
  const { data } = await api.get<ProductDetail>(`/products/${slug}`)
  return data
}