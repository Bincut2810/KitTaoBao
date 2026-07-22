# KitTaoBao — Paying Customer Verification Report

**Date:** 2026-07-22  
**Environment:** Docker Compose (`kittaobao-web` + Postgres 16) on `http://127.0.0.1:8080`  
**Method:** Executed restore/build/publish, Docker build/start, EF migrations, and live HTTP flows via `scripts/verify-production.ps1`

---

## PASS / FAIL

| Check | Result | Evidence |
|-------|--------|----------|
| dotnet restore / build / publish | **PASS** | Release: 0 errors, 0 warnings |
| Docker build | **PASS** | Multi-stage image builds; base-image `app` user |
| Docker container startup | **PASS** | Container healthy; listening on `:8080` |
| EF Core migrations | **PASS** | `20260722134653_InitialCreate` applied |
| Database connectivity | **PASS** | `/health/ready` → HTTP 200 |
| Health endpoint | **PASS** | `/health` → HTTP 200 |
| Home page | **PASS** | `/` → HTTP 200 (~26KB) |
| Admin login | **PASS** | `admin@kittaobao.com` + `Admin__Password` |
| Product CRUD | **PASS** | Create / Update / Soft-delete verified |
| Cart add | **PASS** | `POST /cart?handler=Add` → `itemCount` |
| Checkout flow | **PASS** | cart → checkout → payment |
| Order creation | **PASS** | e.g. `OrderNumber=20260722000001` |
| VietQR generation | **PASS** | Payment page embeds `img.vietqr.io` |
| VietQR image fetch | **PASS** | Live PNG ~71KB from VietQR CDN |
| Order tracking | **PASS** | `/track` returns order for phone match |
| Cloudinary connectivity | **FAIL** | No `CLOUDINARY_*` credentials in environment |

**Score: 15 / 16 PASS — 1 FAIL (Cloudinary credentials not provided)**

---

## Bugs found and fixed during verification

1. **Dockerfile** — `groupadd app` failed (group already exists in `aspnet:9.0`). Now uses base image user.
2. **Neon SSL vs local Docker** — Production helper forced `SSL Mode=Require`, breaking compose Postgres. Now: `Require` for `neon.tech`, else `Prefer`; compose uses `SSL Mode=Disable`.
3. **AllowedHosts** — Rejected `127.0.0.1` (Docker HEALTHCHECK + local verify). Added `localhost;127.0.0.1`; compose uses `AllowedHosts=*`.
4. **Cookie SecurePolicy** — Tied to Production env → antiforgery 500 on plain HTTP. Now tied to `App:ForceHttps`.
5. **Razor Pages `page` conflict** — `asp-route-page` / `RedirectToPage(... page=N)` overwrote page path → Delete 500. Renamed query param to `p`.
6. **Cart AJAX URL** — `site.js` called `/Cart/Index?handler=Add` (404). Fixed to `/cart?handler=Add`.
7. **Order create + EF retry** — Explicit transaction + `EnableRetryOnFailure` → 500 on checkout. Removed redundant transaction; single `SaveChangesAsync` is atomic.

---

## Cloudinary FAIL — required action

Live Cloudinary API ping cannot pass without secrets.

Set on Render (and in local `.env` to re-verify):

```text
CLOUDINARY_CLOUD_NAME=...
CLOUDINARY_API_KEY=...
CLOUDINARY_API_SECRET=...
```

Then:

```powershell
# update .env, recreate web, re-run
docker compose up -d --force-recreate web
powershell -File .\scripts\verify-production.ps1
```

Until then: site boots; product create without images works; payment screenshot / product image upload will fail with a clear config error.

---

## Deploy gate

| Gate | Status |
|------|--------|
| Build / Publish | Ready |
| Docker / Render image | Ready |
| Neon-compatible Postgres | Ready |
| Core customer + admin flows | Ready |
| Cloudinary secrets | **Blocked — provide credentials** |

**Verdict:** Application is production-ready except Cloudinary credentials must be supplied before go-live image uploads / payment screenshots.
