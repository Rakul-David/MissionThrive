# Mission THRIVE — ARISE Registration Portal

Full-stack registration portal for the ARISE program: Angular 21 + Angular Material frontend, .NET 10 Web API backend (Clean Architecture), SQL Server database.

## Folder structure

```
MissionThrive/
├── backend/
│   └── src/
│       ├── MissionThrive.Arise.Domain/          # Entities (Registration, RegistrationEngagement)
│       ├── MissionThrive.Arise.Application/     # DTOs, service interfaces/impl, AutoMapper profiles, FluentValidation validators
│       ├── MissionThrive.Arise.Infrastructure/  # EF Core DbContext, entity configurations, repositories, migrations
│       └── MissionThrive.Arise.Api/             # Controllers, Program.cs, appsettings.json
├── frontend/
│   └── src/app/register/
│       ├── models/                              # DTOs + option constants shared by the form and validators
│       ├── validators/                          # Sync + async Reactive Forms validators
│       ├── services/register.service.ts         # HttpClient calls to the API
│       ├── success-dialog/                      # Material dialog shown after successful submission
│       ├── register.component.ts/html/scss       # Hero section + registration form
├── database/
│   ├── 01_CreateDatabase.sql
│   └── 02_CreateTables.sql
└── .gitignore
```

## Backend setup

1. Update the connection string in `backend/src/MissionThrive.Arise.Api/appsettings.json` (`ConnectionStrings:DefaultConnection`) to point at your SQL Server instance.
2. Create the database, either:
   - Run the scripts in `database/` in order (`01_CreateDatabase.sql`, `02_CreateTables.sql`; run `03_AddReferralPersonMobile.sql` only on databases created before the referral-mobile column was added — it is idempotent), **or**
   - Apply the EF Core migrations: `dotnet ef database update --project backend/src/MissionThrive.Arise.Infrastructure --startup-project backend/src/MissionThrive.Arise.Api`
3. Set `RedirectUrl` in `appsettings.json` to the page participants should land on after clicking OK on the success dialog (returned to the frontend in the registration API response — never hardcoded client-side).
4. Run the API: `dotnet run --project backend/src/MissionThrive.Arise.Api`.

CORS allowed origins are configured under `Cors:AllowedOrigins` in `appsettings.json` (defaults to the Angular dev server on `localhost:4200`).

## Frontend setup

1. `cd frontend && npm install`
2. Update `src/environments/environment.ts` (`apiBaseUrl`) if the API isn't running on `https://localhost:7041/api`.
3. `npm start` (serves on `http://localhost:4200`, default route `/register`).

Production builds should point `src/environments/environment.production.ts` at the deployed API's `/api` base URL (fetched automatically via the `production` file replacement configured in `angular.json`).

## API endpoints

| Method | Route | Purpose |
|---|---|---|
| POST | `/api/register` | Registers a participant. Returns `redirectUrl` from server config for the success-dialog redirect. |
| GET | `/api/register/check-email?email=` | `{ exists: boolean }` — used for async uniqueness validation while typing. |
| GET | `/api/register/check-mobile?mobile=` | `{ exists: boolean }` — used for async uniqueness validation while typing. |

## Branding assets

The Mission THRIVE dark-theme logos were background-keyed to transparent PNGs and live in `frontend/public/`:

- `mission-thrive-horizontal.png` — used in the hero header.
- `mission-thrive-primary.png` / `mission-thrive-emblem.png` — stacked lockup and standalone tree emblem for future use.
- `favicon.ico`, `favicon-16x16.png`, `favicon-32x32.png`, `apple-touch-icon.png`, `icon-192.png`, `icon-512.png` — generated from the tree emblem on a navy rounded base (so it stays legible on light browser tabs). Wired up in `src/index.html`.

## Notes

- **AutoMapper licensing**: the Application layer uses AutoMapper 16.x, which requires a paid commercial license for organizations above Lucky Penny Software's free-tier revenue threshold. Non-profit/ministry use should confirm eligibility at luckypennysoftware.com, or swap in a free alternative (e.g. Mapster, or hand-written mapping) if licensing is a concern.
- **Microsoft.OpenApi NU1903 warning**: a transitive dependency of the .NET 10 preview `Microsoft.AspNetCore.OpenApi` package currently resolves to a version with a known advisory. Overriding it to a patched major version breaks the OpenAPI source generator in this SDK preview, so the warning is left in place pending an upstream patch — it only affects the dev-time OpenAPI document generation, not runtime request handling.
