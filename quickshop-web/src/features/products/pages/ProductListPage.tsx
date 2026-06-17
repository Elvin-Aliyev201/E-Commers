import { useQuery } from '@tanstack/react-query'
import { Link } from 'react-router'
import { getProducts } from '../api/productsApi'
import { formatPrice } from '@/lib/utils'

export function ProductListPage() {
  const { data, isLoading } = useQuery({
    queryKey: ['products'],
    queryFn: () => getProducts(),
  })

  if (isLoading) return <p className="text-gray-500">Loading products...</p>

  return (
    <div>
      <h1 className="mb-8 text-3xl font-bold">All Products</h1>
      <div className="grid gap-6 sm:grid-cols-2 lg:grid-cols-3">
        {data?.items.map((product) => (
          <Link
            key={product.id}
            to={`/products/${product.slug}`}
            className="overflow-hidden rounded-xl border bg-white shadow-sm transition hover:shadow-md"
          >
            <img
              src={product.primaryImageUrl || 'https://picsum.photos/400/300'}
              alt={product.name}
              className="h-52 w-full object-cover"
            />
            <div className="p-4">
              <h3 className="font-semibold">{product.name}</h3>
              <p className="text-sm text-gray-500">{product.categoryName}</p>
              <div className="mt-2 flex items-center justify-between">
                <span className="font-bold text-indigo-600">{formatPrice(product.price)}</span>
                <span className="text-xs text-gray-400">{product.stockQuantity} in stock</span>
              </div>
            </div>
          </Link>
        ))}
      </div>
    </div>
  )
}