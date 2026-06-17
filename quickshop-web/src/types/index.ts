export interface User {
  id: string
  email: string
  firstName: string
  lastName: string
  role: string
}

export interface AuthResponse {
  accessToken: string
  refreshToken: string
  expiresAt: string
  user: User
}

export interface Category {
  id: string
  name: string
  slug: string
  description?: string
}

export interface ProductListItem {
  id: string
  name: string
  slug: string
  price: number
  stockQuantity: number
  categoryName: string
  primaryImageUrl?: string
}

export interface ProductDetail {
  id: string
  name: string
  slug: string
  description?: string
  price: number
  stockQuantity: number
  categoryId: string
  categoryName: string
  images: { id: string; url: string; isPrimary: boolean; sortOrder: number }[]
}

export interface PaginatedResponse<T> {
  items: T[]
  pageNumber: number
  pageSize: number
  totalCount: number
  totalPages: number
  hasPrevious: boolean
  hasNext: boolean
}

export interface CartItem {
  id: string
  productId: string
  productName: string
  productImageUrl?: string
  quantity: number
  unitPrice: number
  lineTotal: number
}

export interface Cart {
  id: string
  items: CartItem[]
  totalAmount: number
}

export interface OrderListItem {
  id: string
  orderNumber: string
  status: string
  paymentStatus: string
  totalAmount: number
  createdAt: string
}