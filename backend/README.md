# SellHelper Backend

ASP.NET Core 8 backend following **Onion Architecture**.

## Project layout

```
src/
├── SellHelper.Domain          # Entities, value objects, enums, repository interfaces (no deps)
├── SellHelper.Application     # Use cases (services), DTOs, application interfaces
├── SellHelper.Infrastructure  # EF Core, JWT, password hashing, Stripe + Meta + TikTok integrations
└── SellHelper.Api             # ASP.NET Core controllers, middleware, Program.cs (composition root)
```

Dependency direction (inward only):
`Api → Infrastructure → Application → Domain`

## Run locally

```bash
cd backend
dotnet restore
dotnet run --project src/SellHelper.Api
```

The API starts at `http://localhost:5000` (Swagger at `/swagger`).
With no `ConnectionStrings:Postgres`, it boots with an in-memory EF database for fast iteration.

## Use a real Postgres

Set the connection string and run EF migrations:

```bash
export ConnectionStrings__Postgres="Host=localhost;Database=sellhelper;Username=app;Password=secret"
dotnet ef migrations add Initial -p src/SellHelper.Infrastructure -s src/SellHelper.Api
dotnet ef database update -p src/SellHelper.Infrastructure -s src/SellHelper.Api
```

## Auth flow

1. `POST /api/auth/register` → creates user + 14-day trial subscription, returns JWT.
2. `POST /api/auth/login` → returns JWT.
3. Send `Authorization: Bearer <token>` for all `/api/*` calls.

Endpoints decorated with `[RequireActiveSubscription]` return **402 Payment Required** when the user's subscription is expired or cancelled.

## Endpoints

| Group         | Path                                | Notes                                  |
|---------------|-------------------------------------|----------------------------------------|
| Auth          | `POST /api/auth/{register,login}`   | Public                                 |
| Subscriptions | `GET/POST /api/subscriptions/...`   | JWT only                               |
| Products      | `/api/products`                     | JWT + active sub                       |
| Orders        | `/api/orders` (+ confirm/ship/...)  | JWT + active sub                       |
| Comments      | `/api/comments` (sync, reply, dm)   | JWT + active sub                       |
| Ads           | `/api/ads` (launch, refresh, pause) | JWT + active sub                       |
| Analytics     | `/api/analytics/*`                  | JWT + active sub                       |
| Health        | `GET /api/health`                   | Public                                 |

## Integrations

`Meta` (Facebook + Instagram) and `TikTok` clients implement `ISocialPlatformClient` and
`IAdsProvider`. The repo ships **stub implementations** so the system runs end-to-end
without external credentials. Replace them with real Graph API / TikTok Marketing API
calls when ready.

`StripePaymentGateway` is a stub returning fake checkout URLs; swap in the official
`Stripe.net` SDK and configure `Stripe:ApiKey` + `Stripe:WebhookSecret` in
`appsettings.json` when wiring up real payments.
