import { useQuery } from '@tanstack/react-query'
import { Link } from 'react-router'
import { getCart } from '../api/cartApi'
import { formatPrice } from '@/lib/utils'
import { getOrCreateSessionId } from '@/lib/auth/tokenStorage'

export function CartPage() {
  getOrCreateSessionId()

  const { data: cart, isLoading } = useQuery({
    queryKey: ['cart'],
    queryFn: getCart,
  })

  if (isLoading) return <p className="text-gray-500">Loading cart...</p>

  if (!cart?.items.length) {
    return (
      <div className="text-center">
        <h1 className="mb-4 text-2xl font-bold">Your Cart</h1>
        <p className="mb-6 text-gray-500">Your cart is empty.</p>
        <Link to="/products" className="text-indigo-600 hover:underline">
          Continue Shopping
        </Link>
      </div>
    )
  }

  return (
    <div>
      <h1 className="mb-8 text-2xl font-bold">Your Cart</h1>
      <div className="space-y-4">
        {cart.items.map((item) => (
          <div key={item.id} className="flex items-center gap-4 rounded-xl border bg-white p-4">
            <img
              src={item.productImageUrl || 'https://picsum.photos/80/80'}
              alt={item.productName}
              className="h-20 w-20 rounded-lg object-cover"
            />
            <div className="flex-1">
              <h3 className="font-semibold">{item.productName}</h3>
              <p className="text-sm text-gray-500">Qty: {item.quantity}</p>
            </div>
            <p className="font-bold">{formatPrice(item.lineTotal)}</p>
          </div>
        ))}
      </div>
      <div className="mt-8 flex items-center justify-between rounded-xl border bg-white p-6">
        <span className="text-lg font-semibold">Total</span>
        <span className="text-2xl font-bold text-indigo-600">{formatPrice(cart.totalAmount)}</span>
      </div>
      <div className="mt-6 text-right">
        <Link
          to="/checkout"
          className="inline-block rounded-lg bg-indigo-600 px-8 py-3 font-semibold text-white hover:bg-indigo-700"
        >
          Proceed to Checkout
        </Link>
      </div>
    </div>
  )
}