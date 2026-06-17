import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { useMutation } from '@tanstack/react-query'
import { useNavigate } from 'react-router'
import { createOrder } from '@/features/orders/api/ordersApi'

const schema = z.object({
  street: z.string().min(1),
  city: z.string().min(1),
  postalCode: z.string().min(1),
  country: z.string().min(1),
})

type FormData = z.infer<typeof schema>

export function CheckoutPage() {
  const navigate = useNavigate()
  const { register, handleSubmit, formState: { errors } } = useForm<FormData>({
    resolver: zodResolver(schema),
    defaultValues: { country: 'United States' },
  })

  const mutation = useMutation({
    mutationFn: (data: FormData) => createOrder(data),
    onSuccess: () => navigate('/orders'),
  })

  return (
    <div className="mx-auto max-w-lg">
      <h1 className="mb-6 text-2xl font-bold">Checkout</h1>
      <form
        onSubmit={handleSubmit((data) => mutation.mutate(data))}
        className="space-y-4 rounded-xl border bg-white p-6 shadow-sm"
      >
        <div>
          <label className="mb-1 block text-sm font-medium">Street Address</label>
          <input {...register('street')} className="w-full rounded-lg border px-3 py-2" />
          {errors.street && <p className="mt-1 text-sm text-red-500">{errors.street.message}</p>}
        </div>
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="mb-1 block text-sm font-medium">City</label>
            <input {...register('city')} className="w-full rounded-lg border px-3 py-2" />
            {errors.city && <p className="mt-1 text-sm text-red-500">{errors.city.message}</p>}
          </div>
          <div>
            <label className="mb-1 block text-sm font-medium">Postal Code</label>
            <input {...register('postalCode')} className="w-full rounded-lg border px-3 py-2" />
            {errors.postalCode && <p className="mt-1 text-sm text-red-500">{errors.postalCode.message}</p>}
          </div>
        </div>
        <div>
          <label className="mb-1 block text-sm font-medium">Country</label>
          <input {...register('country')} className="w-full rounded-lg border px-3 py-2" />
          {errors.country && <p className="mt-1 text-sm text-red-500">{errors.country.message}</p>}
        </div>
        <p className="text-sm text-gray-500">Payment: Mock (auto-confirmed)</p>
        {mutation.isError && <p className="text-sm text-red-500">Checkout failed. Please login and try again.</p>}
        <button
          type="submit"
          disabled={mutation.isPending}
          className="w-full rounded-lg bg-indigo-600 py-3 font-semibold text-white hover:bg-indigo-700"
        >
          {mutation.isPending ? 'Placing Order...' : 'Place Order'}
        </button>
      </form>
    </div>
  )
}