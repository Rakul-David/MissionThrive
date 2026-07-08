# Deployment Guide — ARISE Registration Portal

Deploys the Angular frontend and .NET 10 API to a Contabo VPS with Docker, using
GitHub Actions for CI/CD. Your SQL Server already runs in Docker on the VPS.

## Architecture

```
                ┌──────────────────── VPS (Contabo) ──────────────────────┐
Browser ─443──▶ │  caddy (auto-HTTPS) ─▶ web (nginx)                       │
        ─80───▶ │   (redirects to 443)     ├─ serves the Angular SPA       │
                │                          └─ proxies /api ─▶ api (:8080)  │
                │                                   └─ SQL Server (your     │
                │                                      Docker container)    │
                └──────────────────────────────────────────────────────────┘
```

- **Caddy** terminates TLS and auto-obtains/renews a Let's Encrypt certificate for
  your domain; HTTP is auto-redirected to HTTPS.
- **nginx** serves the SPA **and** proxies `/api`, so the whole site is one origin
  — no CORS issues, and the browser never talks to the API directly.

## Files

| File | Purpose |
|---|---|
| `backend/Dockerfile` | Multi-stage build of the .NET API → `:8080` |
| `frontend/Dockerfile` + `frontend/nginx.conf` | Angular build → nginx SPA + `/api` proxy |
| `docker-compose.yml` (root) | Local build/test (optional bundled SQL via `--profile db`) |
| `deploy/docker-compose.yml` | Production stack the VPS runs (pulls GHCR images) |
| `deploy/.env.example` | Template for the VPS secrets file |
| `.github/workflows/deploy.yml` | Build+push images to GHCR, then SSH-deploy |

## One-time VPS setup

1. **Install Docker + Compose** (if not already):
   ```bash
   curl -fsSL https://get.docker.com | sh
   ```
2. **Open ports 80 and 443** in the Contabo firewall / VPS firewall
   (port 80 is required for the Let's Encrypt certificate challenge; 443 serves HTTPS).
3. **Point your domain at the VPS.** In your DNS provider (e.g. GoDaddy), add an
   **A record** for your chosen host (e.g. `arise`) → `217.216.79.213`. Wait for it
   to resolve (`nslookup arise.yourdomain.com`) before the first deploy, otherwise
   Caddy can't obtain the certificate.

That's it for the VPS — the pipeline creates `~/arise`, writes `.env` from your
GitHub Secrets, and pulls/starts the containers. You do **not** need to pre-create
the database: EF Core's migrator creates `MissionThriveArise` and all tables on
first start (the `sa` login has permission to do so).

## GitHub setup (secrets)

Add these under **Repo → Settings → Secrets and variables → Actions → New repository secret**:

| Secret | Value |
|---|---|
| `VPS_HOST` | VPS IP, e.g. `217.216.79.213` |
| `VPS_USER` | SSH user, e.g. `root` |
| `VPS_SSH_KEY` | A **private** SSH key whose public key is in the VPS `~/.ssh/authorized_keys` |
| `VPS_PORT` | *(optional)* SSH port if not 22 |
| `DB_CONNECTION_STRING` | Full SQL connection string (see below) |
| `REDIRECT_URL` | Post-registration redirect, e.g. `https://missionthrive.org/thank-you` |
| `PUBLIC_ORIGIN` | Public site URL, e.g. `https://arise.yourdomain.com` |
| `SITE_DOMAIN` | The domain Caddy gets the HTTPS cert for, e.g. `arise.yourdomain.com` |

Example `DB_CONNECTION_STRING` (SQL reachable at the VPS IP:1433):
```
Server=217.216.79.213,1433;Database=MissionThriveArise;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True;Encrypt=True;
```

`GITHUB_TOKEN` is provided automatically and is used to push/pull the images from
GitHub Container Registry (GHCR) — no extra registry secret needed.

> Generate a deploy key locally: `ssh-keygen -t ed25519 -f arise_deploy -N ""`,
> add `arise_deploy.pub` to the VPS `authorized_keys`, and paste `arise_deploy`
> (the private half) into `VPS_SSH_KEY`.

## Deploying

- **Automatic:** push to `main` (changes under `backend/`, `frontend/`, `deploy/`).
- **Manual (simple trigger):** GitHub → **Actions → Build and Deploy → Run workflow**.

The pipeline builds both images, pushes `:latest` + `:<sha>` to GHCR, copies the
compose file to `~/arise`, then runs `docker compose pull && up -d` on the VPS.

## First deploy sanity checks

```bash
cd ~/arise
docker compose ps                 # api + web should be "healthy"/"running"
docker compose logs api --tail=50 # look for "Database migrations applied successfully."
curl http://localhost/            # SPA HTML
curl http://localhost/api/register/check-email?email=test@test.com   # {"exists":false}
```

Then browse to `http://<VPS-IP>/` — it redirects to `/register`.

## Local testing (optional)

```bash
# from the repo root, with Docker Desktop running:
docker compose --profile db up --build
# ➜ http://localhost:8080
```

## Adding HTTPS (recommended next step)

Terminate TLS in front of the `web` container — e.g. point a domain at the VPS and
put Caddy or Traefik (with Let's Encrypt) ahead of port 80, or add certs to nginx.
Once HTTPS is live, set `PUBLIC_ORIGIN` in `.env` to the `https://` URL and add the
`443` port mapping in `deploy/docker-compose.yml`.
