# SellHelper Mobile (Android · Java)

Native Android app written in Java, organized in **MVC**.

## Layout

```
app/src/main/java/com/sellhelper/app/
├── model/        # Plain data classes mirroring backend DTOs
├── view/         # Activities + XML layouts grouped by feature
│   ├── auth/
│   ├── dashboard/
│   ├── products/
│   ├── orders/
│   ├── comments/
│   ├── analytics/
│   └── subscription/
├── controller/   # Talks to the API, transforms results, exposes Callback<T>
├── network/      # Retrofit, OkHttp auth interceptor, SessionStore
└── util/
```

## Open in Android Studio

1. `File → Open` and select the `mobile/` directory.
2. Sync Gradle.
3. The default `API_BASE_URL` is `http://10.0.2.2:5000/`, which maps to your laptop's `localhost` from the Android emulator. Edit `app/build.gradle` (or override per buildType) to point at a deployed backend.
4. Run the app on an emulator with API 24+.

## Auth flow

1. **Register** → backend creates user + 14-day trial → token saved in `SessionStore`.
2. **Login** → token saved in `SessionStore`.
3. `AuthInterceptor` automatically attaches `Authorization: Bearer <token>` to every request.
4. If the trial expires, premium endpoints return **402** and the app prompts the user to subscribe.

## Screens

| Activity                | Purpose                                           |
|-------------------------|---------------------------------------------------|
| `LoginActivity`         | Email + password login                            |
| `RegisterActivity`      | Sign-up form                                      |
| `DashboardActivity`     | KPI cards + nav to feature screens                |
| `ProductListActivity`   | List products, FAB to add                         |
| `ProductFormActivity`   | Create/edit a product                             |
| `OrderListActivity`     | Browse orders                                     |
| `CommentListActivity`   | Browse synced comments + intent classification    |
| `AnalyticsActivity`     | Detailed KPI view                                 |
| `SubscriptionActivity`  | Subscription status + upgrade/cancel buttons      |
