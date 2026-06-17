# QuickShop

**QuickShop** is a full-stack e-commerce platform with a modern React storefront and an ASP.NET Core API built on Clean Architecture. Browse products, manage a session-based or authenticated cart, complete checkout, and track orders — with admin tooling for catalog management.

---

## Features

### Storefront (React)
- Product catalog with search, category filtering, and pagination
- Product detail pages with images and pricing
- Guest cart via browser session (`X-Session-Id`) or authenticated user cart
- Checkout flow with shipping address capture
- Order history for signed-in customers
- JWT-based authentication with access and refresh tokens

### Backend API
- RESTful API with CQRS handlers via MediatR
- FluentValidation on all commands
- JWT authentication with refresh token rotation and revocation
- Redis caching layer
- Role-based authorization (`Customer`, `Admin`)
- Structured logging with Serilog
- Global exception handling with ProblemDetails responses
- OpenAPI documentation in development

### Admin
- Create products and categories (Admin role required)
- Seeded catalog and default admin account on first run

---

## Tech Stack

| Layer | Technology |
|-------|------------|
| API | ASP.NET Core 10, OpenAPI, Serilog |
| Application | MediatR, FluentValidation, CQRS |
| Domain | Pure C# entities and domain logic |
| Infrastructure | EF Core 10, PostgreSQL, Redis, JWT |
| Frontend | React 19, TypeScript, Vite 8, TanStack Query |
| Styling | Tailwind CSS 4 |
| Forms | React Hook Form + Zod |
| DevOps | Docker Compose |

---

## Architecture

QuickShop follows **Clean Architecture** with strict layer separation:

```
Api → Application → Domain ← Infrastructure
```

```
QuickShop/
├── src/
│   ├── QuickShop.Api/              # Controllers, middleware, entry point
│   ├── QuickShop.Application/      # Commands, queries, handlers, DTOs
│   ├── QuickShop.Domain/           # Entities, enums, domain exceptions
│   └── QuickShop.Infrastructure/   # EF Core, JWT, Redis, persistence
├── tests/
│   ├── QuickShop.Domain.UnitTests/
│   └── QuickShop.Application.UnitTests/
├── quickshop-web/                  # React SPA
│   └── src/
│       ├── app/                    # Router, providers
│       ├── features/               # auth, products, cart, checkout, orders
│       ├── components/             # Layout and shared UI
│       └── lib/                    # API client, auth, utilities
└── docker-compose.yml              # PostgreSQL, Redis, API
```

### Request Flow

1. Controller receives HTTP request and dispatches a Command or Query
2. MediatR routes to the appropriate handler
3. FluentValidation runs via pipeline behavior (commands)
4. Handler uses domain entities and `IApplicationDbContext`
5. Handler returns a DTO — never a raw entity

### Domain Model

| Entity | Purpose |
|--------|---------|
| `User` | Customer or admin accounts |
| `Product` / `ProductImage` | Catalog items with stock management |
| `Category` | Product grouping |
| `Cart` / `CartItem` | Session or user-bound shopping cart |
| `Order` / `OrderItem` | Placed orders with line items |
| `Address` | Shipping addresses |
| `RefreshToken` | JWT refresh token storage |

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js 20+](https://nodejs.org/) (for the frontend)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (recommended)

---

## Quick Start (Docker)

The fastest way to run the full backend stack:

```bash
git clone <repository-url>
cd QuickShop
docker compose up --build
```

This starts:

| Service | URL / Port |
|---------|------------|
| API | http://localhost:5000 |
| PostgreSQL | localhost:5433 |
| Redis | localhost:6380 |

Then start the frontend:

```bash
cd quickshop-web
cp .env.example .env
npm install
npm run dev
```

Open http://localhost:5173 — Vite proxies `/api` requests to the backend.

---

## Local Development (without Docker API)

### 1. Start infrastructure

```bash
docker compose up postgres redis -d
```

### 2. Configure environment

Copy `.env.example` to configure connection strings, or use the defaults in `src/QuickShop.Api/appsettings.json`:

| Setting | Default (local) |
|---------|-----------------|
| PostgreSQL | `localhost:5433` |
| Redis | `localhost:6380` |
| API | `http://localhost:5000` |

For the frontend:

```bash
cd quickshop-web
cp .env.example .env
```

### 3. Run the API

```bash
dotnet run --project src/QuickShop.Api
```

Migrations and seed data run automatically on startup.

### 4. Run the frontend

```bash
cd quickshop-web
npm install
npm run dev
```

---

## Default Accounts & Seed Data

On first launch, the database is migrated and seeded with:

**Admin account**

| Field | Value |
|-------|-------|
| Email | `admin@quickshop.com` |
| Password | `Admin123!` |

**Sample catalog**

- Categories: Electronics, Clothing, Home
- Products: Wireless Headphones, Smart Watch, Classic T-Shirt, Desk Lamp

> Change default credentials before deploying to production.

---

## API Endpoints

### Authentication

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| `POST` | `/api/auth/register` | — | Create account |
| `POST` | `/api/auth/login` | — | Sign in, receive tokens |
| `POST` | `/api/auth/refresh` | — | Refresh access token |
| `POST` | `/api/auth/logout` | — | Revoke refresh token |
| `GET` | `/api/auth/me` | JWT | Current user profile |

### Products

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| `GET` | `/api/products` | — | List products (paginated, filterable) |
| `GET` | `/api/products/{slug}` | — | Product details |
| `POST` | `/api/products` | Admin | Create product |

### Categories

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| `GET` | `/api/categories` | — | List categories |
| `POST` | `/api/categories` | Admin | Create category |

### Cart

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| `GET` | `/api/cart` | Session / JWT | Get cart |
| `POST` | `/api/cart/items` | Session / JWT | Add item to cart |

> Guest carts use the `X-Session-Id` header (auto-generated in the browser).

### Orders

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| `GET` | `/api/orders` | JWT | User order history |
| `POST` | `/api/orders` | JWT | Place order from cart |

---

## Frontend Routes

| Route | Page |
|-------|------|
| `/` | Home (featured products) |
| `/products` | Product catalog |
| `/products/:slug` | Product detail |
| `/cart` | Shopping cart |
| `/checkout` | Checkout |
| `/orders` | Order history |
| `/login` | Sign in |
| `/register` | Create account |

---

## Testing

```bash
dotnet build
dotnet test
```

Unit tests cover domain logic (e.g. stock reduction rules) and application handlers.

---

## Configuration

Key settings (use environment variables or User Secrets in production):

```env
ConnectionStrings__DefaultConnection=Host=localhost;Port=5433;Database=quickshop;...
ConnectionStrings__Redis=localhost:6380
Jwt__Secret=<min-32-char-secret>
Jwt__Issuer=QuickShop
Jwt__Audience=QuickShop
Cors__Origins__0=http://localhost:5173
VITE_API_URL=http://localhost:5000/api
```

> **Security:** Never commit real JWT secrets or database passwords. Use `.env` files locally and secure secret management in production.

---

## Database Migrations

Migrations are applied automatically on startup. To add a new migration manually:

```bash
dotnet ef migrations add <MigrationName> \
  --project src/QuickShop.Infrastructure \
  --startup-project src/QuickShop.Api
```

---

## Production Build

**API**

```bash
dotnet publish src/QuickShop.Api -c Release -o ./publish
```

**Frontend**

```bash
cd quickshop-web
npm run build
```

The `dist/` folder contains static assets ready to serve behind a reverse proxy or CDN.

---

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/your-feature`)
3. Follow Clean Architecture and CQRS conventions (see `AGENTS.md`)
4. Run `dotnet build` and `dotnet test` before committing
5. Use conventional commits: `feat(products): add filter by category`
6. Open a Pull Request

---

## License

This project does not include a license file. Contact the repository owner for usage terms.