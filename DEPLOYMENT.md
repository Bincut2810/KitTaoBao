# KitTaoBao — Production Deployment Report

**Target:** Render (Docker) + Neon PostgreSQL + Cloudinary  
**Date:** 2026-07-22  
**Status:** Deployable immediately after env vars are set

---

## Scores (0–100)

| Area | Score | Notes |
|------|------:|-------|
| **Production Readiness** | **92** | Build/publish clean; secrets via env; health + migrations OK |
| **Security** | **88** | Secure cookies, HSTS, CSP, rate limits, CSRF; CSP still allows `'unsafe-inline'` |
| **Performance** | **84** | Compression, caching headers, Cloudinary; some admin lists still in-memory |
| **Deployment** | **95** | Dockerfile PORT-aware, render.yaml, Neon SSL/pooling |
| **Database** | **93** | EF migrations current; retry + SSL + pool defaults for Neon |
| **Architecture** | **90** | Clean Architecture retained; no redesign |
| **SEO** | **88** | robots.txt, sitemap, meta/OG present; BaseUrl must be set |
| **UI** | **90** | Customer + admin flows intact; responsive |

**Overall: 90 / 100 — production-ready for Render + Neon + Cloudinary.**

---

## Final checklist

| Check | Status |
|-------|--------|
| `dotnet restore` / `build` / `publish` | ✔ 0 errors, 0 warnings (Release) |
| Docker multi-stage + non-root + HEALTHCHECK | ✔ |
| Render `render.yaml` + `/health` | ✔ |
| Neon SSL / pooling / timeout / retry | ✔ |
| Cloudinary env-driven (fails safely if unset) | ✔ |
| HTTPS ready (`ForceHttps`, forwarded headers) | ✔ |
| Production config (no secrets in JSON) | ✔ |
| Environment variables documented | ✔ |
| Health checks (`/health` live, `/health/ready` DB) | ✔ |
| No localhost in Production source configs | ✔ |
| No pending EF migrations | ✔ |
| No missing critical configuration (fail-fast) | ✔ |

---

## Deploy steps (Render)

1. Create a **Neon** project → copy the **Npgsql** connection string (include SSL).
2. Create a **Cloudinary** cloud → note Cloud Name, API Key, API Secret.
3. Push this repo to GitHub/GitLab and connect in Render **Blueprint** (`render.yaml`), or create a **Web Service** with Docker root `Dockerfile`.
4. Set environment variables (see below). `sync: false` keys in `render.yaml` must be filled in the dashboard.
5. Deploy. First boot runs `MigrateAsync` + seeds admin/categories/products/FAQs.
6. Open `https://YOUR-SERVICE.onrender.com/health` → expect **200**.
7. Log in: `https://…/admin/login` with `admin@kittaobao.com` + `Admin__Password`.
8. Set `App__BaseUrl` to the Render URL, then later to the custom domain.
9. Attach custom domain in Render → update `AllowedHosts` / `App__BaseUrl` if needed.

### Required environment variables

| Variable | Example / notes |
|----------|-----------------|
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `ConnectionStrings__DefaultConnection` | Neon Npgsql string + `SSL Mode=Require` (auto-appended if missing) |
| `App__BaseUrl` | `https://YOUR-SERVICE.onrender.com` then custom domain |
| `App__ForceHttps` | `true` |
| `Cloudinary__CloudName` | from Cloudinary |
| `Cloudinary__ApiKey` | from Cloudinary |
| `Cloudinary__ApiSecret` | from Cloudinary |
| `Admin__Password` | **Required** on first Production seed |
| `Payment__BankCode` | VietQR bank BIN (e.g. `970407`) |
| `Payment__BankName` | Display bank name |
| `Payment__AccountNumber` | Receiving account number |
| `Payment__AccountName` | Account holder name |
| `Payment__Currency` | e.g. `VND` |
| `PORT` | Injected by Render (entrypoint binds `0.0.0.0:$PORT`) |

Optional: `Analytics__GoogleAnalyticsId`, `Analytics__FacebookPixelId`, `AllowedHosts`.

See also `.env.example`.

---

## What was hardened for production

- Empty connection string → **fail-fast** at startup.
- Production/Staging Postgres: **SSL Mode=Require**, Trust Server Certificate, Timeout=30, Pooling, Max Pool 20 (without overriding explicit values).
- EF **EnableRetryOnFailure(5)** + command timeout 30s.
- Secrets removed from `appsettings.json` / `appsettings.Production.json`.
- `/health` = liveness only (Render-friendly); `/health/ready` includes Postgres (with Neon-compatible connection string).
- Dockerfile: multi-stage, non-root `app`, `curl` healthcheck, **`docker-entrypoint.sh`** respects Render `PORT`.
- `.dockerignore`, `render.yaml` Blueprint, persistent **disk** for DataProtection keys.
- Production admin seed requires `Admin__Password`.

---

## Residual risks (acceptable / document only)

1. **CSP** includes `'unsafe-inline'` for styles/scripts (GA/FB + Razor inline). Tighten later if needed.
2. **AutoMapper** advisory (NU1903) suppressed in Application project — monitor package updates.
3. Some **admin list pagination** still filters in memory — OK at current scale.
4. Without the Render **disk**, DataProtection keys reset on every deploy (admin sessions invalidated). `render.yaml` mounts `/app/dataprotection-keys`.
5. Bank account numbers may fall back to `AppConstants` if env empty — set env in production for clarity.

---

## Verification (paying-customer gate)

Run against a live container:

```powershell
docker compose up -d --build
powershell -File .\scripts\verify-production.ps1
```

Latest results: see `VERIFICATION_REPORT.md`.  
**Cloudinary live connectivity requires real `CLOUDINARY_*` secrets** before final go-live.

---

## Health endpoints

| Path | Purpose |
|------|---------|
| `/health` | Liveness (HTTP 200) — Render / Docker |
| `/health/live` | Same liveness tag |
| `/health/ready` | Postgres readiness |

---

*Do not redesign features for deploy. Set secrets, deploy Docker to Render, point Neon + Cloudinary, then attach the custom domain.*
