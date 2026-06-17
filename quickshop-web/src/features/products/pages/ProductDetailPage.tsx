import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { useParams } from 'react-router'
import { getProductBySlug } from '../api/productsApi'
import { addToCart } from '@/features/cart/api/cartApi'
import { formatPrice } from '@/lib/utils'
import { getOrCreateSessionId } from '@/lib/auth/tokenStorage'

export function ProductDetailPage() {
  const { slug } = useParams<{ slug: string }>()
  const queryClient = useQueryClient()

  const { data: product, isLoading } = useQuery({
    queryKey: ['product', slug],
    queryFn: () => getProductBySlug(slug!),
    enabled: !!slug,
  })

  const addMutation = useMutation({
    mutationFn: () => addToCart(product!.id, 1),
    onSuccess: () => {
      getOrCreateSessionId()
      queryClient.invalidateQueries({ queryKey: ['cart'] })
      alert('Added to cart!')
    },
  })

  if (isLoading) return <p className="text-gray-500">Loading...</p>
  if (!product) return <p>Product not found.</p>

  const image = product.images.find((i) => i.isPrimary)?.url || product.images[0]?.url

  return (
    <div className="grid gap-8 lg:grid-cols-2">
      <img
        src={image || 'https://picsum.photos/600/600'}
        alt={product.name}
        className="rounded-xl border object-cover"
      />
      <div>
        <p className="text-sm text-gray-500">{product.categoryName}</p>
        <h1 className="mb-4 text-3xl font-bold">{product.name}</h1>
        <p className="mb-6 text-2xl font-bold text-indigo-600">{formatPrice(product.price)}</p>
        <p className="mb-6 text-gray-600">{product.description}</p>
        <p className="mb-6 text-sm text-gray-500">{product.stockQuantity} items in stock</p>
        <button
          onClick={() => addMutation.mutate()}
          disabled={product.stockQuantity === 0 || addMutation.isPending}
          className="rounded-lg bg-indigo-600 px-8 py-3 font-semibold text-white hover:bg-indigo-700 disabled:opacity-50"
        >
          Add to Cart
        </button>
      </div>
    </div>
  )
}