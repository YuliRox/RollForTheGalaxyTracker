# Remote deployment over SSH

`deploy-remote.sh` deploys the RFTG-Tracker Aspire app (frontend + backend) to a
remote Docker host over SSH — no container registry required.

Run it from Git Bash, WSL, or any Linux/macOS shell. (On Windows, Git Bash or WSL.)

## How it works

1. **Generate the compose model** — `aspire publish` writes `docker-compose.yaml`
   under `src/publish/` (no image build).
2. **Build images locally, for the remote's CPU architecture** — the script
   auto-detects the remote arch (`docker info`) and cross-builds each project with
   `dotnet publish -t:PublishContainer` (`linux-arm64` or `linux-x64`), tagged
   `apiservice:latest` / `webfrontend:latest`. Building locally for the target arch
   means the images run **natively** on the remote — no QEMU emulation, and none of
   the "platform does not match" errors you get from shipping amd64 images to an
   ARM box. (Building over a remote SSH context is undocumented and fails opaquely.)
3. **Transfer over SSH** — images are streamed to the remote daemon with
   `docker save | docker --context rftg-remote load` through an SSH Docker context.
4. **Run on the remote** — `docker compose` (driven through the SSH context)
   starts the stack with a fixed project name (`rftg`) and a pinned host port for
   the frontend, so the URL is stable.

The app is served over **plain HTTP** (LAN deployment): HTTPS redirection and HSTS
are disabled in the container, so browsers are never pushed toward a non-existent
HTTPS endpoint. (To re-enable for an HTTPS-fronted deployment, set the
`EnableHttpsRedirection` config value to `true` for `RFTG.Web`.)

## Prerequisites

**Local machine:**
- `docker`, `aspire`, and `dotnet` on `PATH`.
- An `ssh` client (used by Docker's `ssh://` transport).

**Remote host (Linux):**
- Docker Engine + the Compose plugin (`docker compose`).
- The SSH user can talk to the Docker daemon (member of the `docker` group, or a
  rootful setup).

**SSH:**
- Run `ssh <user@host>` once first to accept the host key.
- See **SSH password prompts** below if you're not using key auth.

## SSH password prompts

docker-over-ssh opens a new SSH connection for every CLI call, so with password
auth you'd be prompted several times per deploy. Two ways to fix it:

- **Best — key auth (zero prompts, every platform):** copy your key to the remote
  once and you'll never be prompted again:
  ```bash
  ssh-copy-id <user@host>      # one password prompt, then passwordless forever
  ```
- **Connection multiplexing (one prompt):** the script does this automatically. It
  adds a small managed `ControlMaster` block for the host to `~/.ssh/config` and
  pre-opens a single shared connection that every later docker/ssh call reuses, so
  you authenticate at most once. Disable with `--no-ssh-mux`. **Requires real
  OpenSSH** (WSL, Linux, macOS) — **Windows' bundled `ssh.exe` does not support
  multiplexing**, so on plain Git Bash use key auth instead (or run from WSL).

## Usage

```bash
# Deploy. Frontend will be published on the remote at http://<host>:8080
./deploy-remote.sh deploy@192.168.1.50

# Pick a different host port for the frontend
./deploy-remote.sh deploy@192.168.1.50 --web-port 9000

# Redeploy reusing already-built images/artifacts (skips the local build)
./deploy-remote.sh deploy@192.168.1.50 --skip-build

# Tear the remote stack down
./deploy-remote.sh deploy@192.168.1.50 --down
```

Options: `--web-port <n>` (frontend host port, default `8080`), `--arch <amd64|arm64>`
(default: auto-detected from the remote), `--context <name>` (Docker context,
default `rftg-remote`), `--project <name>` (compose project, default `rftg`),
`--output <dir>`, `--no-dashboard`, `--skip-build`, `--no-ssh-mux`, `--down`.
Run `./deploy-remote.sh --help` for the full list.

## Things to know

- **Architecture.** The script builds for the remote's CPU arch (auto-detected;
  override with `--arch`). The dashboard image is pulled for the same platform, so
  everything runs natively on an ARM (e.g. Raspberry Pi / ARM VM) or x86 host.
- **Firewall.** Open the chosen `--web-port` on the remote so you can reach the
  frontend. The API has no published port (internal only); the dashboard is
  published on a random host port — see the status table the script prints.
- **Aspire dashboard.** Included by default and shipped for the target arch, so the
  remote needs no internet access. It **is exposed** on the remote. `--no-dashboard`
  skips shipping its image (the remote would then have to pull it itself). To drop
  it entirely, set `.WithDashboard(enabled: false)` on `AddDockerComposeEnvironment("rftg")`
  in `src/RFTG.AppHost/AppHost.cs` and redeploy.
- **Frontend ↔ backend.** The AppHost has no `web.WithReference(apiService)` yet,
  so the two containers are not wired together. The frontend uses in-memory state;
  the backend runs standalone until API persistence is added.
- **Transfer cost.** `docker save | load` ships full image tarballs each run
  (~250 MB each, base layers shared on first load). For frequent redeploys to the
  same host, a container registry (`docker compose pull`) is more bandwidth-efficient.

## Optional: one-command `aspire deploy` over SSH

If your toolchain cooperates, you can let `aspire deploy` build **and** run directly
against the remote daemon, skipping the explicit transfer step:

```bash
DOCKER_HOST="ssh://deploy@192.168.1.50" aspire deploy -o ./publish   # run from src/
```

This relies on the .NET SDK's container build honoring a remote SSH context, which
is **not documented** and can silently load images to the wrong daemon or fail over
SSH. After running, verify the images actually landed on the remote:

```bash
docker --context rftg-remote images   # must list apiservice / webfrontend
```

If they're missing, use `deploy-remote.sh` (build-local + transfer) instead — it's
the verified path.
