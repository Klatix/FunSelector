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

1. **Import the image:** Portainer → *Images* → *Import* → upload `funselector.tar`.
2. **Create the stack:** Portainer → *Stacks* → *Add stack* → name it
   `funselector` → paste the contents of `docker-compose.yml` → *Deploy*.
   The `postgres:17-alpine` image is pulled from Docker Hub automatically;
   the app image is the one you imported (`pull_policy: never`).
3. Open **http://192.168.0.200:8080** from any device on your wifi.

### Updating to a new version

Rebuild + re-save the tar, import it again in Portainer (it replaces
`funselector:latest`), then in the stack hit *Update the stack* →
*Re-deploy*. Database data survives updates — it lives in the `pgdata`
volume.
