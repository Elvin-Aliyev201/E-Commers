import { Link } from 'react-router'
import { getAccessToken } from '@/lib/auth/tokenStorage'

export function Header() {
  const isLoggedIn = !!getAccessToken()

  return (
    <header className="border-b bg-white">
      <div className="mx-auto flex max-w-6xl items-center justify-between px-4 py-4">
        <Link to="/" className="text-xl font-bold text-indigo-600">
          QuickShop
        </Link>
        <nav className="flex items-center gap-6 text-sm font-medium">
          <Link to="/products" className="hover:text-indigo-600">
            Products
          </Link>
          <Link to="/cart" className="hover:text-indigo-600">
            Cart
          </Link>
          {isLoggedIn ? (
            <>
              <Link to="/orders" className="hover:text-indigo-600">
                Orders
              </Link>
            </>
          ) : (
            <>
              <Link to="/login" className="hover:text-indigo-600">
                Login
              </Link>
              <Link
                to="/register"
                className="rounded-lg bg-indigo-600 px-4 py-2 text-white hover:bg-indigo-700"
              >
                Register
              </Link>
            </>
          )}
        </nav>
      </div>
    </header>
  )
}