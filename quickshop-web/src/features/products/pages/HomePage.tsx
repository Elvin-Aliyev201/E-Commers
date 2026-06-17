import { useQuery } from '@tanstack/react-query'
import { Link } from 'react-router'
import { getProducts } from '../api/productsApi'
import { formatPrice } from '@/lib/utils'

export function HomePage() {
  const { data, isLoading } = useQuery({
    queryKey: ['products', 'featured'],
    queryFn: () => getProducts({ pageSize: 4 }),
  })

  return (
    <div>
      <section className="mb-12 rounded-2xl bg-indigo-600 px-8 py-16 text-white">
        <h1 className="mb-4 text-4xl font-bold">Welcome to QuickShop</h1>
        <p className="mb-6 max-w-xl text-indigo-100">
          Discover quality products at great prices. Fast checkout, secure orders.
        </p>
        <Link
          to="/products"
          className="inline-block rounded-lg bg-white px-6 py-3 font-semibold text-indigo-600 hover:bg-indigo-50"
        >
          Browse Products
        </Link>
      </section>

      <h2 className="mb-6 text-2xl font-bold">Featured Products</h2>
      {isLoading ? (
        <p className="text-gray-500">Loading...</p>
      ) : (
        <div className="grid gap-6 sm:grid-cols-2 lg:grid-cols-4">
          {data?.items.map((product) => (
            <Link
              key={product.id}
              to={`/products/${product.slug}`}
              className="overflow-hidden rounded-xl border bg-white shadow-sm transition hover:shadow-md"
            >
              <img
                src={product.primaryImageUrl || 'https://picsum.photos/400/300'}
                alt={product.name}
                className="h-48 w-full object-cover"
              />
              <div className="p-4">
                <h3 className="font-semibold">{product.name}</h3>
                <p className="text-sm text-gray-500">{product.categoryName}</p>
                <p className="mt-2 font-bold text-indigo-600">{formatPrice(product.price)}</p>
              </div>
            </Link>
          ))}
        </div>
      )}
    </div>
  )
}