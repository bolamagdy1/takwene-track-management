# Takwene — Track Management

A .NET 10 Web API plus an Angular 21 single-page app for managing artists, their tracks, and distribution of those tracks to DSPs (Spotify, Apple Music, YouTube Music, Anghami).

```
backend/    .NET 10 Web API (Clean Architecture) + unit & integration tests
frontend/   Angular 21 SPA (track list + track detail)
```

---

## 1. Prerequisites

| Tool | Version | Check with |
|---|---|---|
| .NET SDK | 10.0.x | `dotnet --version` |
| Node.js | 20.19+, 22.12+ or 24+ | `node -v` |
| npm | 10+ | `npm -v` |
| SQL Server | 2019+ (Developer/Express), LocalDB, or Docker | see step 3 |
| Git | any | `git --version` |

---

## 2. Get the code

```bash
git clone https://github.com/bolamagdy1/takwene-track-management.git
cd takwene-track-management
```

---

## 3. Set up the database (SQL Server)

The API reads the connection string `ConnectionStrings:Default` from `backend/src/Takwene.Api/appsettings.json`. By default it points to the **local default SQL Server instance with Windows authentication**:

```
Server=localhost;Database=TakweneDb;Trusted_Connection=True;TrustServerCertificate=True
```

You don't need to create the database yourself. Migrations create `TakweneDb` and fill it with seed data in step 5.

**If your SQL Server is somewhere else**, override the connection string with user-secrets. Don't edit the committed file. Run from the repo root:

```bash
# SQL Server Express
dotnet user-secrets set "ConnectionStrings:Default" "Server=.\SQLEXPRESS;Database=TakweneDb;Trusted_Connection=True;TrustServerCertificate=True" --project backend/src/Takwene.Api

# LocalDB
dotnet user-secrets set "ConnectionStrings:Default" "Server=(localdb)\MSSQLLocalDB;Database=TakweneDb;Trusted_Connection=True" --project backend/src/Takwene.Api
```

<details>
<summary><b>No SQL Server installed? Run it in Docker</b></summary>

```bash
docker run -d --name takwene-sql -e ACCEPT_EULA=Y -e "MSSQL_SA_PASSWORD=<YourStrong!Passw0rd>" -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest

dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost,1433;Database=TakweneDb;User Id=sa;Password=<YourStrong!Passw0rd>;TrustServerCertificate=True" --project backend/src/Takwene.Api
```
</details>

> `TrustServerCertificate=True` is only for local development, where SQL Server uses a self-signed certificate. In production, use a trusted certificate and `Encrypt=True`.

---

## 4. Build

### Backend

```bash
cd backend
dotnet tool restore          # installs the pinned dotnet-ef (10.0.15) from dotnet-tools.json
dotnet restore Takwene.slnx
dotnet build Takwene.slnx
```

Expected: `Build succeeded` with `0 Error(s)`.

### Frontend

```bash
cd frontend
npm install
npm run build                # optional: production build into frontend/dist/
```

Expected: `Application bundle generation complete.`

---

## 5. Create the database (migrations)

From `backend/`:

```bash
dotnet ef database update --project src/Takwene.Infrastructure --startup-project src/Takwene.Api
```

Expected: `Applying migration '..._InitialCreate'` and then `Done.`

This creates `TakweneDb` with the 4 tables, their unique indexes, and the seed data:
- 5 fictional artists (EG, LB, AE, MA)
- 10 tracks across Arabic Pop, Indie, Khaleeji, Rai, Hip-Hop and Mahraganat, covering every status
- 4 DSPs: Spotify, Apple Music, YouTube Music, Anghami
- 16 distribution records with a mix of `pending`, `live` and `rejected`

> In Development the API also applies pending migrations on startup (`Database:MigrateOnStartup: true`), so you can skip this step. The schema always comes from the checked-in migrations; the app never calls `EnsureCreated()`.

Other migration commands, also run from `backend/`:

```bash
# Add a migration after changing the model
dotnet ef migrations add <Name> --project src/Takwene.Infrastructure --startup-project src/Takwene.Api --output-dir Persistence/Migrations

# Drop the database and start again
dotnet ef database drop -f --project src/Takwene.Infrastructure --startup-project src/Takwene.Api
dotnet ef database update --project src/Takwene.Infrastructure --startup-project src/Takwene.Api
```

---

## 6. Run

You need two terminals.

**Terminal 1: API** (http://localhost:5015)

```bash
cd backend
dotnet run --project src/Takwene.Api --launch-profile http
```

Wait for `Now listening on: http://localhost:5015`. Swagger UI is at **http://localhost:5015/swagger**.

**Terminal 2: Front-end** (http://localhost:4200)

```bash
cd frontend
npm start
```

Open **http://localhost:4200**. The Angular dev server forwards `/api/*` to the API (`frontend/proxy.conf.json`), so start the API first.

---

## 7. Test

### 7.1 Automated tests

From `backend/`:

```bash
dotnet test Takwene.slnx
```

Expected output:

```
Passed!  - Failed: 0, Passed: 27 ... Takwene.UnitTests.dll
Passed!  - Failed: 0, Passed: 14 ... Takwene.IntegrationTests.dll
```

| Suite | What it covers |
|---|---|
| **Unit** (`tests/Takwene.UnitTests`) | Track status state machine, distribution rules (duplicates, already distributed), ISRC format and normalisation, request validators |
| **Integration** (`tests/Takwene.IntegrationTests`) | The real API through `WebApplicationFactory` against a temporary SQL Server database: public and protected endpoints, 401 without a token, filters (case-insensitive genre, status), 400/404/409 problem details, and the full create → distribute → publish flow |

The integration tests create a throwaway database named `TakweneTests_<guid>` and drop it when they finish. By default they use `localhost` with Windows authentication. To use another server, set `TAKWENE_TEST_SQLSERVER` to a connection string **without** a database name:

```bash
# bash
export TAKWENE_TEST_SQLSERVER="Server=localhost,1433;User Id=sa;Password=<pwd>;TrustServerCertificate=True"
# PowerShell
$env:TAKWENE_TEST_SQLSERVER = "Server=localhost,1433;User Id=sa;Password=<pwd>;TrustServerCertificate=True"
```

### 7.2 Manual test: web app

With both the API and the front-end running, open http://localhost:4200:

| # | Do this | Expected |
|---|---|---|
| 1 | Open the page | **Tracks** table with 10 tracks: title, artist, genre, release date, status badge |
| 2 | Set the **Status** filter to `draft` | 3 tracks; the URL shows `?status=draft` and survives a page refresh |
| 3 | Click **Leil El Qahera** | Detail page: artist, ISRC, genre, release date, and a **DSP distribution** table (Anghami, Apple Music, Spotify, all `live`) |
| 4 | Sign in (top right): `admin` / `Takwene#Demo2026` | Header shows **Signed in**; an **Actions** section appears |
| 5 | Open a draft track (e.g. **Bassita**), tick 2 DSPs, click **Distribute** | Status changes to `submitted`; the 2 DSPs appear as `pending` |
| 6 | Click **Mark as distributed** | Status becomes `distributed`; the status buttons disappear (distributed can't be changed) |
| 7 | Sign out and open a track | Actions are hidden and only the "sign in" hint is shown |

### 7.3 Manual test: API (Swagger)

1. Open http://localhost:5015/swagger.
2. Run `POST /api/auth/token` with `{ "username": "admin", "password": "Takwene#Demo2026" }` and copy the `accessToken`.
3. Click **Authorize** and paste the token.
4. Try the endpoints. The checks in 7.4 are a good list.

### 7.4 Manual test: API (command line)

**bash / curl**

```bash
B=http://localhost:5015

# Public reads
curl "$B/api/tracks?status=submitted"
curl "$B/api/tracks?genre=khaleeji"
curl "$B/api/tracks/1"

# Get a token
TOKEN=$(curl -s -X POST $B/api/auth/token -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"Takwene#Demo2026"}' | sed 's/.*"accessToken":"\([^"]*\)".*/\1/')

# Protected writes
curl -X POST $B/api/tracks -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" \
  -d '{"title":"New Song","artistId":1,"isrc":"EG-A01-26-00100","releaseDate":"2026-06-01","genre":"Arabic Pop"}'
curl -X POST $B/api/tracks/4/distribute -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" \
  -d '{"dspIds":[1,2]}'
curl -X PATCH $B/api/tracks/4/status -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" \
  -d '{"status":"distributed"}'
```

**PowerShell**

```powershell
$B = "http://localhost:5015"
Invoke-RestMethod "$B/api/tracks?status=submitted"
$token = (Invoke-RestMethod -Method Post "$B/api/auth/token" -ContentType "application/json" `
  -Body '{"username":"admin","password":"Takwene#Demo2026"}').accessToken
$h = @{ Authorization = "Bearer $token" }
Invoke-RestMethod -Method Post "$B/api/tracks/4/distribute" -Headers $h -ContentType "application/json" -Body '{"dspIds":[1,2]}'
Invoke-RestMethod -Method Patch "$B/api/tracks/4/status" -Headers $h -ContentType "application/json" -Body '{"status":"distributed"}'
```

**Checks you should see** (the IDs refer to the seed data):

| Request | Expected |
|---|---|
| `GET /api/tracks?status=live` | **400**: `status` must be one of draft, submitted, distributed |
| `GET /api/tracks/999` | **404** problem details |
| `PATCH /api/tracks/1/status` without a token | **401** |
| `GET /api/artists` without a token | **401** (artist emails are personal data) |
| `POST /api/tracks` with `"isrc":"bad"` and `"title":""` | **400** with `errors.isrc` and `errors.title` |
| `POST /api/tracks` with ISRC `EGA012400001` (already used) | **409** |
| `POST /api/tracks/1/distribute` with `{"dspIds":[1]}` | **409**: track already distributed |
| `POST /api/tracks/2/distribute` with `{"dspIds":[77]}` | **404**: DSP 77 not found |
| `PATCH /api/tracks/1/status` with `{"status":"draft"}` | **409**: can't go from distributed to draft |
| 6 wrong logins within a minute | the 6th returns **429** |

> To reset the data after manual testing, drop the database and apply the migrations again (step 5).

---

## Authentication (JWT)

| Endpoint | Auth |
|---|---|
| `GET /api/tracks`, `GET /api/tracks/{id}`, `GET /api/dsps` | Public |
| `POST /api/tracks`, `POST /api/tracks/{id}/distribute`, `PATCH /api/tracks/{id}/status` | **JWT** |
| `GET /api/artists`, `POST /api/artists` | **JWT** (the list exposes artist emails) |
| `POST /api/auth/token` | Public, limited to 5 requests per minute per IP |

Authorization is secure by default: a fallback policy requires a valid token, and public endpoints opt out explicitly with `[AllowAnonymous]`.

**Demo user** (configured only in `appsettings.Development.json`, stored as a PBKDF2 hash): `admin` / `Takwene#Demo2026`

**Signing key.** The JWT key is not committed.
- **Development:** if `Jwt:Key` is not set, the API generates a random key on each start and logs a warning. Tokens stop working after a restart. To keep a stable key, set one:
  ```bash
  dotnet user-secrets set "Jwt:Key" "<at least 32 random characters>" --project backend/src/Takwene.Api
  ```
- **Any other environment:** startup fails unless `Jwt:Key` is provided, for example through the environment variable `Jwt__Key`.

**Adding a user.** Generate a password hash, then add an entry under `Auth:Users` with `Username`, `PasswordHash` and `Role`:

```bash
dotnet run --project backend/src/Takwene.Api -- hash-password "<password>"
```

---

## API overview

| Method | Route | Notes |
|---|---|---|
| POST | `/api/artists` | `{ name, email, country }`. `country` is an ISO-2 code; a duplicate email returns 409 |
| GET | `/api/artists` | |
| POST | `/api/tracks` | `{ title, artistId, isrc, releaseDate, genre }`. The ISRC is validated and normalised (`EG-A01-24-00001` becomes `EGA012400001`) and must be unique |
| GET | `/api/tracks` | `?artistId=&genre=&status=&page=&pageSize=`. Genre matching is case-insensitive; an invalid status returns 400 |
| GET | `/api/tracks/{id}` | Includes each DSP distribution and its status |
| GET | `/api/dsps` | List of DSPs |
| POST | `/api/tracks/{id}/distribute` | `{ dspIds: [1,2] }`. Creates `pending` rows and moves a `draft` track to `submitted`. Re-submitting to the same DSP returns 409 |
| PATCH | `/api/tracks/{id}/status` | `{ status }`. Allowed: `draft → submitted → distributed`, plus `submitted → draft`. Anything else returns 409 |

Errors use RFC 7807 problem details:
- `400` with per-field `errors` for validation failures
- `404` when a resource doesn't exist
- `409` for conflicts or business-rule violations
- `500` with no internal details (the exception is logged on the server)

---

## Architecture

```
Takwene.Domain          Entities, enums, business rules (status state machine, distribution rules). No dependencies.
Takwene.Application     DTOs, FluentValidation validators, services, IApplicationDbContext / IAuthService ports.
Takwene.Infrastructure  EF Core (SQL Server), configurations, migrations + seed, JWT + PBKDF2 auth.
Takwene.Api             Controllers, auth/CORS/rate limiting, exception → ProblemDetails mapping, Swagger.
```

Dependencies point inward: Api → Infrastructure → Application → Domain.

---

## Troubleshooting

| Problem | Fix |
|---|---|
| `A network-related or instance-specific error occurred` | SQL Server isn't running or isn't at `localhost`. Start the service, or override the connection string (step 3) |
| `Login failed for user` | Your Windows user has no SQL Server login. Use SQL authentication through user-secrets, or grant the login access |
| Build error `file is locked by: "Takwene.Api"` | An API instance is still running. Stop it with Ctrl+C, or `Stop-Process -Name Takwene.Api` in PowerShell |
| Web app shows "Cannot reach the API" | Start the API first (step 6, terminal 1) |
| A token stops working after restarting the API | Expected when no `Jwt:Key` is set (a random dev key is used). Sign in again, or set a key |
| `dotnet ef` not found | Run `dotnet tool restore` in `backend/` |
