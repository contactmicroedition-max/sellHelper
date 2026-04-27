# SellHelper — Social Commerce Manager

Mobile-first social commerce management platform for small business creators selling on
Facebook, Instagram, and TikTok. Sellers can:

- Track sales and customer interactions
- Convert comments and DMs into orders
- Monitor engagement and feedback
- Launch and manage paid promotions
- Manage inventory with low-stock alerts
- Subscribe to a paid plan to unlock the platform

This repo contains two coordinated projects.

## Backend — `backend/`

ASP.NET Core 8 API following **Onion Architecture**.

```
SellHelper.Domain          # Entities + repository interfaces (no deps)
SellHelper.Application     # Use cases (services), DTOs, application interfaces
SellHelper.Infrastructure  # EF Core (Postgres), JWT, Stripe stub, Meta/TikTok stubs
SellHelper.Api             # Controllers, JWT auth, exception middleware, Swagger
```

Dependencies flow inward only: `Api → Infrastructure → Application → Domain`.

Subscription enforcement is centralized in `RequireActiveSubscriptionAttribute` (returns
**402 Payment Required** when expired/cancelled). Auth is JWT-bearer with role `Seller`.

Out of the box, the API runs on an in-memory EF database for fast iteration. Set
`ConnectionStrings:Postgres` to switch to PostgreSQL.

See [`backend/README.md`](backend/README.md) for run instructions.

## Mobile — `mobile/`

Native Android app written in **Java**, organized in **MVC**.

```
model/        # Plain data classes mirroring backend DTOs
view/         # Activities + XML layouts grouped by feature
controller/   # Talks to the API, exposes Callback<T>
network/      # Retrofit + OkHttp + SessionStore + AuthInterceptor
```

Screens: Login, Register, Dashboard, Products, Orders, Comments, Analytics, Subscription.

See [`mobile/README.md`](mobile/README.md) for build instructions.

## Integrations

- **Meta Graph API** — Facebook + Instagram comment fetch / reply / DM, plus paid promotions.
- **TikTok API** — comment fetch / reply / DM, plus Marketing API ads.
- **Stripe** — subscription checkout, webhook activation, cancellation.

All three ship as **stub implementations** behind interfaces (`ISocialPlatformClient`,
`IAdsProvider`, `IPaymentGateway`) so the system runs end-to-end without external
credentials. Swap the stubs for real SDK calls when you're ready.

## Subscription system

- Every new account gets a **14-day trial** automatically.
- Seller hits `POST /api/subscriptions/checkout` with a plan code (`BASIC`, `PRO`,
  `BUSINESS`) and the server returns a Stripe Checkout URL.
- Stripe webhook calls `SubscriptionService.ApplyWebhookActivationAsync` to flip the
  subscription to `Active` and extend `CurrentPeriodEndUtc`.
- All premium controllers are guarded by `[RequireActiveSubscription]`.

## Future enhancements (already shaped by the codebase)

- `ICommentIntentClassifier` is currently keyword-based; swap in an ML/LLM-backed implementation.
- Multi-user team access requires adding a `TeamMember` entity + ownership checks
  parameterized on team rather than user.
- WebSockets for real-time comment/order pushes can plug into the Application layer
  via a new `INotificationPublisher` interface.
