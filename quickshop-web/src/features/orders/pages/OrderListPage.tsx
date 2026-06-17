import { useQuery } from '@tanstack/react-query'
import { getOrders } from '../api/ordersApi'
import { formatPrice } from '@/lib/utils'

export function OrderListPage() {
  const { data: orders, isLoading, isError } = useQuery({
    queryKey: ['orders'],
    queryFn: getOrders,
  })

  if (isLoading) return <p className="text-gray-500">Loading orders...</p>
  if (isError) return <p className="text-red-500">Please login to view your orders.</p>

  return (
    <div>
      <h1 className="mb-8 text-2xl font-bold">Your Orders</h1>
      {!orders?.length ? (
        <p className="text-gray-500">No orders yet.</p>
      ) : (
        <div className="space-y-4">
          {orders.map((order) => (
            <div key={order.id} className="rounded-xl border bg-white p-6 shadow-sm">
              <div className="flex items-center justify-between">
                <div>
                  <p className="font-semibold">{order.orderNumber}</p>
                  <p className="text-sm text-gray-500">
                    {new Date(order.createdAt).toLocaleDateString()}
                  </p>
                </div>
                <div className="text-right">
                  <p className="font-bold text-indigo-600">{formatPrice(order.totalAmount)}</p>
                  <p className="text-sm text-gray-500">{order.status}</p>
                </div>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  )
}