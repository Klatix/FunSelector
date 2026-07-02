# Nataniel Hub 🍕

A tiny self-hosted web app for choosing what to eat. Add food options to a roulette wheel, hit **Choose**, and let fate decide dinner.

- **Stack:** .NET 10 · Blazor (Interactive Server) · PostgreSQL · EF Core
- **Runs on:** Raspberry Pi (arm64) via Docker / Portainer
- **Auth:** none — intended for a private home LAN only

## Local development

Requirements: .NET 10 SDK, Docker Desktop.

```bash
# 1. Start the dev database
docker compose -f docker-compose.dev.yml up -d

# 2. Run the app
dotnet run --project NatanielHub
```

The app applies EF Core migrations automatically on startup and seeds a few
starter items on first run.

## Building the Raspberry Pi image

On a Windows/x64 PC with Docker Desktop running:

```bash
docker buildx build --platform linux/arm64 -t natanielhub:latest .
docker save -o natanielhub.tar natanielhub:latest
```

The Dockerfile cross-compiles (build stage runs natively on your PC, output
targets arm64), so no emulation is needed and builds are fast.

## Deploying with Portainer

1. **Import the image:** Portainer → *Images* → *Import* → upload `natanielhub.tar`.
2. **Create the stack:** Portainer → *Stacks* → *Add stack* → name it
   `nataniel-hub` → paste the contents of `docker-compose.yml` → *Deploy*.
   The `postgres:17-alpine` image is pulled from Docker Hub automatically;
   the app image is the one you imported (`pull_policy: never`).
3. Open **http://192.168.0.200:8080** from any device on your wifi.

### Updating to a new version

Rebuild + re-save the tar, import it again in Portainer (it replaces
`natanielhub:latest`), then in the stack hit *Update the stack* →
*Re-deploy*. Database data survives updates — it lives in the `pgdata`
volume.
