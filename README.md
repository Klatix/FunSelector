# FunSelector 🎡

A tiny self-hosted decision app. Create as many roulette pages as you like
(food, movies, games…), fill each wheel with options, hit **Wybierz!**, and
let fate decide. Items can be temporarily disabled without deleting them, and
the app name shown in the header is configurable on the options page.

- **Stack:** .NET 10 · Blazor (Interactive Server) · PostgreSQL · EF Core
- **Runs on:** Raspberry Pi (arm64) via Docker / Portainer
- **Auth:** none — intended for a private home LAN only

## Local development

Requirements: .NET 10 SDK, Docker Desktop.

```bash
# 1. Start the dev database
docker compose -f docker-compose.dev.yml up -d

# 2. Run the app
dotnet run --project FunSelector
```

The app applies EF Core migrations automatically on startup and seeds a
starter page ("Jedzenie") on first run.

## Building the Raspberry Pi image

On a Windows/x64 PC with Docker Desktop running:

```bash
docker buildx build --platform linux/arm64 -t funselector:latest --output type=docker,dest=funselector.tar .
```

The Dockerfile cross-compiles (build stage runs natively on your PC, output
targets arm64), so no emulation is needed and builds are fast.

## Deploying with Portainer

### Automated (recommended)

One-time setup: in Portainer go to *My account* → *Access tokens* →
*Add access token*, copy the `ptr_…` token and persist it:

```powershell
setx PORTAINER_API_KEY "ptr_..."
```

Then every deploy (build → upload image → redeploy stack → prune old images)
is a single command from the repo root (new terminal after `setx`):

```powershell
.\deploy.ps1
```

The script creates the `funselector` stack on first run and updates it on
subsequent runs. Database data survives updates — it lives in the `pgdata`
volume. Use `-SkipBuild` to redeploy the already-built `funselector.tar`.

### Manual (fallback)

1. **Import the image:** Portainer → *Images* → *Import* → upload `funselector.tar`.
2. **Create the stack:** Portainer → *Stacks* → *Add stack* → name it
   `funselector` → paste the contents of `docker-compose.yml` → *Deploy*.
   The `postgres:17-alpine` image is pulled from Docker Hub automatically;
   the app image is the one you imported (`pull_policy: never`).
3. Open **http://192.168.0.200:8080** from any device on your wifi.

To update manually: rebuild the tar, re-import it (replaces
`funselector:latest`), then *Update the stack* → *Re-deploy*.
