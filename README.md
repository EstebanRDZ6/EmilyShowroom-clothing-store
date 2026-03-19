# EmilyShowroom-clothing-store

EmilyShowroom-clothing-store is a full-stack e-commerce and CRM solution built with ASP.NET Core Web API and Flutter.

## Architecture

### Backend
- `EmilyShowroom.Domain`: business entities, enums and aggregate relationships.
- `EmilyShowroom.Application`: DTOs, service contracts, validation, mapping and business services.
- `EmilyShowroom.Infrastructure`: EF Core, PostgreSQL integration, repositories, Unit of Work, JWT and seed data.
- `EmilyShowroom.API`: REST controllers, middleware, authentication, authorization, Swagger and Serilog.
- Production hardening: persisted refresh tokens, rotation and revoke flow, route-level authorization policies and health checks.

### Frontend
- `core`: app configuration, HTTP client, storage and theme.
- `app`: router, localization and Material 3 bootstrap.
- `features`: auth, catalog, cart, contact, admin dashboard and CRM.
- State management uses Riverpod.
- The UI is responsive and works for web, Android and iOS.
- Access and refresh tokens are stored with `flutter_secure_storage`; non-sensitive session metadata stays in shared preferences.

## Security model
- Business logic lives in the backend only.
- Flutter consumes REST APIs and never accesses the database directly.
- JWT authentication is required for cart, orders, admin and CRM operations.
- Admin modules are protected with role-based authorization.
- Refresh tokens are stored server-side, rotated on refresh and can be revoked on logout.
- Customer-scoped resources such as cart access are protected with resource-aware policies.

## Main backend features
- JWT authentication and role-based authorization.
- Refresh token rotation and revoke endpoints.
- Fine-grained authorization policies for admin-only and owner-scoped resources.
- Products CRUD.
- Orders management with status transitions.
- Customer management and contact messages.
- CRM pipeline with stage updates.
- Analytics dashboard with KPIs and top products.
- PostgreSQL persistence with EF Core migrations.
- Seed data for admin, customer, products, orders and opportunities.
- `/health` endpoint for container and platform health checks.

## Main frontend features
- Modern home page with hero, categories, featured products and company info.
- Product catalog and detail pages.
- Auth flow for admin/customer demo users.
- Shopping cart with quantity management and simulated checkout.
- Contact page with API submission.
- Admin dashboard with KPIs, charts, product CRUD and order status updates.
- CRM board with pipeline columns and stage management.
- Dynamic localization in Spanish and English.
- Material Design 3 with automatic light/dark mode.

## Folder structure

```text
backend/
  EmilyShowroom.API/
  EmilyShowroom.Application/
  EmilyShowroom.Domain/
  EmilyShowroom.Infrastructure/
frontend/
  emily_showroom_flutter/
```

## Key endpoints
- `POST /api/Auth/login`
- `POST /api/Auth/register`
- `POST /api/Auth/refresh`
- `POST /api/Auth/revoke`
- `GET /api/Products`
- `GET /api/Products/featured`
- `POST /api/Products`
- `GET /api/Orders`
- `PATCH /api/Orders/{id}/status`
- `GET /api/Customers`
- `POST /api/Contact`
- `GET /api/Analytics/dashboard`
- `GET /api/Crm/dashboard`
- `PATCH /api/Crm/opportunities/{id}/stage`
- `GET /api/customers/{customerId}/cart`
- `POST /api/customers/{customerId}/cart/checkout`
- `GET /health`

## Demo credentials
- Admin: `admin@emilyshowroom.com` / `Admin123!`
- Customer: `lucia@client.com` / `Client123!`

## Database and migrations
- Connection string is configured in `backend/EmilyShowroom.API/appsettings.json`.
- Initial migration has been generated under `backend/EmilyShowroom.Infrastructure/Persistence/Migrations`.
- Hardening migration for refresh tokens is also generated under `backend/EmilyShowroom.Infrastructure/Persistence/Migrations`.
- Default database: `EmilyShowroomDb` on PostgreSQL localhost.

## Docker Compose

`docker-compose.yml` provisions:
- PostgreSQL 16 with a persistent volume.
- The ASP.NET Core API connected to PostgreSQL.
- The Flutter web frontend served by Nginx.
- Reverse proxy from the frontend container to `/api` on the backend.
- Health checks for all services.

Example run:

```powershell
copy .env.example .env
docker compose up --build
```

Compose endpoints:
- Frontend: `http://localhost:8080`
- API direct access: `http://localhost:8081`
- Health: `http://localhost:8081/health`

The frontend image is built with `API_BASE_URL=/api`, so browser requests stay same-origin through Nginx and do not require separate CORS handling in the web client.

## CI/CD

GitHub Actions workflows included:
- `.github/workflows/ci.yml`: backend restore/build plus Flutter analyze/test on pushes and pull requests.
- `.github/workflows/cd.yml`: builds and publishes both the API container and the Flutter web container to GHCR on tags or manual dispatch.

Production deployment files:
- `docker-compose.production.yml`: runs the published API and web images plus PostgreSQL.
- `.env.production.example`: template for production runtime secrets and image tags.

## Run backend

```powershell
cd backend/EmilyShowroom.API
dotnet run
```

## Run frontend

```powershell
cd frontend/emily_showroom_flutter
flutter run -d chrome
```

Environment-aware frontend examples:

```powershell
flutter run -d chrome --dart-define=APP_ENV=dev
flutter run -d chrome --dart-define=APP_ENV=staging --dart-define=API_BASE_URL=https://staging-api.emilyshowroom.com/api
flutter build web --release --dart-define=APP_ENV=prod --dart-define=API_BASE_URL=https://api.emilyshowroom.com/api
```

## Notes
- Update `AppConfig.apiBaseUrl` if the backend host changes.
- Configure production secrets for JWT and PostgreSQL before deployment.
- For production, replace `.env` defaults and avoid committing real JWT secrets.
- Local Docker startup requires Docker Desktop running on Windows; `.env` is already created from `.env.example` in this workspace.

## Production secrets

Runtime secrets should stay out of images and out of the repository. For production, copy `.env.production.example` to a private `.env.production` on the target host and provide real values for:
- `POSTGRES_PASSWORD`
- `JWT_KEY`
- `JWT_ISSUER`
- `JWT_AUDIENCE`
- `FRONTEND_ORIGIN`
- `API_IMAGE`
- `WEB_IMAGE`

Example production deployment:

```powershell
docker compose --env-file .env.production -f docker-compose.production.yml pull
docker compose --env-file .env.production -f docker-compose.production.yml up -d
```
