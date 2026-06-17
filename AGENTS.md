# QuickShop — Agent Guidelines

Grok Build must follow **Clean Architecture**, **CQRS**, **MediatR**, **SOLID**, and **strict layering** in this project.

## Stack

| Layer | Technology |
|-------|------------|
| API | ASP.NET Core Web API, Swagger, Serilog |
| Application | MediatR, FluentValidation, CQRS |
| Domain | Pure C# entities, no dependencies |
| Infrastructure | EF Core, PostgreSQL, Redis, JWT |
| Frontend | React 19, TypeScript, Vite, TanStack Query, shadcn/ui |

## Layering Rules (MANDATORY)

### Dependency direction
```
Api → Application → Domain ← Infrastructure
```

### Prohibitions
- **NO** EF Core, MediatR, ASP.NET, or Redis references in **Domain**
- **NO** direct `DbContext` usage in **Application** — use `IApplicationDbContext`
- **NO** business logic in **Controllers** — only `IMediator.Send()` / `Publish()`
- **NO** dependency from Infrastructure to Api
- **NO** returning entities directly from API — use DTOs only

### Request pattern
1. Controller creates Command/Query
2. MediatR dispatches to Handler
3. Handler uses domain entities + `IApplicationDbContext`
4. Handler returns DTO
5. FluentValidation runs via `ValidationBehavior`

## CQRS + MediatR Conventions

- **Command:** write operations (`CreateProductCommand`)
- **Query:** read operations (`GetProductsQuery`)
- Each Command/Query in its own folder with handler and validator (commands)
- Handlers implement `IRequestHandler<TRequest, TResponse>`
- Cross-cutting via `IPipelineBehavior` (Validation, Logging)

## SOLID Application

| Principle | Application |
|-----------|-------------|
| **S** | One handler per operation; one validator per command |
| **O** | New feature = new command/query without modifying existing code |
| **L** | Interface implementations are interchangeable |
| **I** | Small interfaces: `ITokenService`, `ICacheService` |
| **D** | Handlers depend on interfaces, not concrete classes |

## Backend File Placement

| What | Where |
|------|-------|
| Entity, Enum | `QuickShop.Domain/` |
| Command, Query, Handler, Validator | `QuickShop.Application/{Feature}/` |
| EF Config, Migration | `QuickShop.Infrastructure/Persistence/` |
| JWT, Redis | `QuickShop.Infrastructure/` |
| Controller | `QuickShop.Api/Controllers/` — max 10-15 lines |

## Frontend Rules

- Feature-based structure: `src/features/{feature}/`
- API calls only in `features/{feature}/api/` or `hooks/`
- TanStack Query wrappers for `useQuery` / `useMutation`
- Form validation: Zod schema + React Hook Form
- **NO** direct `axios` calls in components
- Shared UI in `components/ui/` (shadcn) — no business logic

## Security

- Never commit JWT secrets or connection strings
- Admin endpoints: `[Authorize(Roles = "Admin")]`
- User data accessible only by owner or admin
- Refresh token rotation; reject revoked tokens

## Code Standards

- **Language:** Code, commits, API paths — English
- **UI text:** English for MVP; i18n (AZ/EN) in Phase 2
- **Naming:** PascalCase (C#), camelCase (TypeScript)
- **Async:** Use `.ConfigureAwait(false)` in backend
- **Errors:** ProblemDetails on API; typed error handling on frontend

## Testing

- Domain logic → unit tests
- Handlers → unit tests with mocked `IApplicationDbContext`
- After changes: `dotnet build`, `dotnet test`

## Docker

- `docker-compose up` → PostgreSQL + Redis + API
- Frontend: `npm run dev` in `quickshop-web/` (Vite proxy → API)

## Commit Format

`feat:`, `fix:`, `refactor:`, `chore:` with scope: `feat(products): add create product command`

## Implementation Priority

1. Solution scaffold + Docker Compose
2. Domain entities + enums
3. Infrastructure (EF, JWT, Redis)
4. Auth commands/queries
5. Products + Categories
6. Cart + Orders
7. Admin endpoints
8. React scaffold + auth flow
9. Catalog + cart + checkout UI
10. Admin panel UI

## Prohibitions

- Scope expansion without plan approval
- Unnecessary NuGet/npm packages
- Layer-violating shortcut code
- README/AGENTS.md changes unless explicitly requested