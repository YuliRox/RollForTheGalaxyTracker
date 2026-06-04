#!/usr/bin/env bash
#
# deploy-remote.sh — Deploy the RFTG-Tracker Aspire app (frontend + backend) to a
# remote Docker host over SSH. No container registry required.
#
# Strategy (build-local, ship-over-SSH):
#   1. Generate the Docker Compose model with `aspire publish` (no image build).
#   2. Build images LOCALLY for the REMOTE's CPU architecture with
#      `dotnet publish -t:PublishContainer` (cross-build; arm64 or amd64). The
#      remote arch is auto-detected, so images run natively (no QEMU emulation).
#   3. Transfer the images to the remote daemon over an SSH Docker context
#      (`docker save | docker --context <ctx> load`).
#   4. Bring the stack up ON THE REMOTE via `docker compose` through the SSH
#      context, with a fixed project name and a pinned frontend host port.
#
# The app is served over plain HTTP (LAN deployment) — no HTTPS/HSTS.
#
# SSH password prompts: docker-over-ssh opens a connection per CLI call. To avoid
# repeated prompts this script opens ONE multiplexed SSH master connection
# (ControlMaster) up front; every later docker/ssh call to the host reuses it, so
# you authenticate at most once. (Multiplexing needs real OpenSSH — works in WSL,
# Linux and macOS; Windows' bundled ssh.exe does not support it. The robust,
# zero-prompt option on any platform is key-based auth: `ssh-copy-id <user@host>`.)
#
# Prerequisites:
#   Local : docker, aspire, dotnet, ssh on PATH.
#   Remote: Docker Engine + compose plugin; the SSH user can use Docker.
#   SSH   : run `ssh <target>` once first to accept the host key.
#
# Usage:
#   ./deploy-remote.sh <user@host> [options]
#
# Options:
#   --host <target>     SSH target (user@host[:port], host, or ssh alias). Required.
#   --web-port <n>      Host port to publish the frontend on (default 8080).
#   --arch <amd64|arm64>  Target CPU arch (default: auto-detect from the remote).
#   --context <name>    Local Docker context name (default rftg-remote).
#   --project <name>    Compose project name on the remote (default rftg).
#   --output <dir>      Aspire publish output dir (default <repo>/src/publish).
#   --no-dashboard      Don't deploy the Aspire dashboard.
#   --skip-build        Reuse existing images/artifacts (skip publish + build).
#   --no-ssh-mux        Don't open a shared SSH master connection.
#   --down              Tear down the remote stack and exit.
#   -h, --help          Show this help.
#
# Examples:
#   ./deploy-remote.sh deploy@192.168.1.50 --web-port 8080
#   ./deploy-remote.sh deploy@192.168.1.50 --down

set -euo pipefail

# --- Defaults ---------------------------------------------------------------
REMOTE_HOST=""
WEB_PORT=8080
ARCH=""
CONTEXT_NAME="rftg-remote"
PROJECT="rftg"
OUTPUT_DIR=""
NO_DASHBOARD=0
SKIP_BUILD=0
NO_SSH_MUX=0
DOWN=0

usage() { sed -n '2,46p' "$0" | sed 's/^# \{0,1\}//'; }

# --- Arg parsing ------------------------------------------------------------
while [[ $# -gt 0 ]]; do
    case "$1" in
        --host)         REMOTE_HOST="$2"; shift 2 ;;
        --web-port)     WEB_PORT="$2"; shift 2 ;;
        --arch)         ARCH="$2"; shift 2 ;;
        --context)      CONTEXT_NAME="$2"; shift 2 ;;
        --project)      PROJECT="$2"; shift 2 ;;
        --output)       OUTPUT_DIR="$2"; shift 2 ;;
        --no-dashboard) NO_DASHBOARD=1; shift ;;
        --skip-build)   SKIP_BUILD=1; shift ;;
        --no-ssh-mux)   NO_SSH_MUX=1; shift ;;
        --down)         DOWN=1; shift ;;
        -h|--help)      usage; exit 0 ;;
        -*)             echo "Unknown option: $1" >&2; usage; exit 2 ;;
        *)              REMOTE_HOST="$1"; shift ;;
    esac
done

[[ -n "$REMOTE_HOST" ]] || { echo "ERROR: remote host is required." >&2; usage; exit 2; }

# --- Paths ------------------------------------------------------------------
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT="$(dirname "$SCRIPT_DIR")"
SRC_DIR="$REPO_ROOT/src"
[[ -n "$OUTPUT_DIR" ]] || OUTPUT_DIR="$SRC_DIR/publish"

COMPOSE_FILE="$OUTPUT_DIR/docker-compose.yaml"
REMOTE_COMPOSE="$OUTPUT_DIR/docker-compose.remote.yaml"
REMOTE_ENV="$OUTPUT_DIR/.env.remote"

API_IMAGE="apiservice:latest"
WEB_IMAGE="webfrontend:latest"

# SSH target pieces: strip a trailing ":port" (docker accepts it; ssh -p needs it split).
REMOTE_HOSTNAME="${REMOTE_HOST##*@}"; REMOTE_HOSTNAME="${REMOTE_HOSTNAME%%:*}"
SSH_PORT="22"; [[ "${REMOTE_HOST##*@}" == *:* ]] && SSH_PORT="${REMOTE_HOST##*:}"
SSH_TARGET="${REMOTE_HOST%%:*}"   # user@host without the :port

step() { printf '\n==> %s\n' "$1"; }

# --- Preflight: required local tooling --------------------------------------
for tool in docker aspire dotnet ssh; do
    command -v "$tool" >/dev/null 2>&1 || { echo "ERROR: required tool '$tool' not found on PATH." >&2; exit 1; }
done

# --- SSH connection multiplexing (one password prompt for the whole run) ----
# docker-over-ssh spawns a fresh `ssh` per CLI call, so a plain password is asked
# every time. OpenSSH multiplexing fixes this: the first connection becomes a
# master and all later ones (including docker's) reuse it. docker's ssh only opts
# in via ~/.ssh/config, so we add a small managed block for this host, then
# pre-open the master here. Needs real OpenSSH (WSL/Linux/macOS); Windows ssh.exe
# does not support it — there, use key auth (`ssh-copy-id`) for zero prompts.
ensure_ssh_mux_config() {
    local cfg="$HOME/.ssh/config"
    local marker="# rftg-deploy ControlMaster for $REMOTE_HOSTNAME (managed; safe to delete)"
    mkdir -p "$HOME/.ssh/cm" && chmod 700 "$HOME/.ssh" "$HOME/.ssh/cm" 2>/dev/null || true
    if [[ -f "$cfg" ]] && grep -qF "$marker" "$cfg"; then return 0; fi
    {
        printf '\n%s\n' "$marker"
        printf 'Host %s\n' "$REMOTE_HOSTNAME"
        printf '    ControlMaster auto\n'
        printf '    ControlPath ~/.ssh/cm/%%C\n'
        printf '    ControlPersist 300\n'
    } >> "$cfg"
    chmod 600 "$cfg" 2>/dev/null || true
    echo "  (added a ControlMaster block for $REMOTE_HOSTNAME to ~/.ssh/config)"
}
if [[ "$NO_SSH_MUX" -eq 0 ]]; then
    step "Enabling SSH connection reuse (you authenticate at most once)"
    ensure_ssh_mux_config
    trap 'ssh -O exit -p "$SSH_PORT" "$SSH_TARGET" >/dev/null 2>&1 || true' EXIT
    # Pre-open the master (this is the one connection that may prompt for a password).
    ssh -fN -p "$SSH_PORT" "$SSH_TARGET" 2>/dev/null \
        || echo "  NOTE: could not pre-open an SSH master (Windows ssh.exe can't multiplex); you may be prompted per step. Consider key auth." >&2
fi

# --- Ensure the SSH Docker context exists / is current ----------------------
step "Configuring Docker context '$CONTEXT_NAME' -> ssh://$REMOTE_HOST"
if docker context ls --format '{{.Name}}' | grep -qx "$CONTEXT_NAME"; then
    docker context update "$CONTEXT_NAME" --docker "host=ssh://$REMOTE_HOST" >/dev/null
else
    docker context create "$CONTEXT_NAME" --docker "host=ssh://$REMOTE_HOST" >/dev/null
fi

dc() { docker --context "$CONTEXT_NAME" "$@"; }

# --- Reach the remote daemon AND detect its architecture (one SSH call) -----
step "Checking remote Docker daemon and CPU architecture over SSH"
if ! remote_arch_raw="$(dc info --format '{{.Architecture}}' 2>&1)"; then
    echo "$remote_arch_raw" >&2
    cat >&2 <<EOF

Could not reach the Docker daemon on '$REMOTE_HOST' over SSH.
Checklist:
  - 'ssh $REMOTE_HOST' succeeds (key-based auth recommended; run it once to accept the host key).
  - Docker Engine + compose plugin are installed on the remote.
  - The SSH user can use Docker (member of the 'docker' group, or a rootful socket).
EOF
    exit 1
fi

# --- Teardown path ----------------------------------------------------------
if [[ "$DOWN" -eq 1 ]]; then
    step "Tearing down stack '$PROJECT' on $REMOTE_HOSTNAME"
    if [[ -f "$REMOTE_COMPOSE" ]]; then
        dc compose -f "$REMOTE_COMPOSE" --env-file "$REMOTE_ENV" -p "$PROJECT" down
    else
        mapfile -t ids < <(dc ps -aq --filter "label=com.docker.compose.project=$PROJECT")
        [[ ${#ids[@]} -gt 0 ]] && dc rm -f "${ids[@]}" || true
    fi
    echo "Teardown complete."
    exit 0
fi

# --- Resolve target architecture --------------------------------------------
if [[ -z "$ARCH" ]]; then
    case "$remote_arch_raw" in
        aarch64|arm64) ARCH="arm64" ;;
        x86_64|amd64)  ARCH="amd64" ;;
        *) echo "ERROR: unrecognized remote architecture '$remote_arch_raw'. Pass --arch amd64|arm64." >&2; exit 1 ;;
    esac
fi
case "$ARCH" in
    arm64) RID="linux-arm64"; PLATFORM="linux/arm64" ;;
    amd64) RID="linux-x64";   PLATFORM="linux/amd64" ;;
    *) echo "ERROR: --arch must be amd64 or arm64 (got '$ARCH')." >&2; exit 1 ;;
esac
echo "Remote architecture: $remote_arch_raw  ->  building $ARCH images (RID $RID)"

# --- Generate the compose model + build arch-correct images -----------------
if [[ "$SKIP_BUILD" -eq 0 ]]; then
    step "Generating Docker Compose model with Aspire (no image build)"
    ( cd "$SRC_DIR" && aspire publish -o "$OUTPUT_DIR" >/dev/null )

    step "Building $ARCH images locally with 'dotnet publish -t:PublishContainer'"
    dotnet publish "$SRC_DIR/RFTG.ApiService/RFTG.ApiService.csproj" -c Release -t:PublishContainer \
        -p:ContainerRuntimeIdentifier="$RID" -p:ContainerRepository=apiservice  -p:ContainerImageTag=latest
    dotnet publish "$SRC_DIR/RFTG.Web/RFTG.Web.csproj" -c Release -t:PublishContainer \
        -p:ContainerRuntimeIdentifier="$RID" -p:ContainerRepository=webfrontend -p:ContainerImageTag=latest
else
    step "Skipping build (reusing existing artifacts)"
fi

[[ -f "$COMPOSE_FILE" ]] || { echo "ERROR: compose file not found: $COMPOSE_FILE (run without --skip-build first)." >&2; exit 1; }

# --- Produce the remote env file --------------------------------------------
# Containers listen on 8080 (the .NET container default); the compose passes this
# as HTTP_PORTS. WEB_HOST_PORT pins the frontend's published host port.
step "Writing remote env file ($(basename "$REMOTE_ENV"))"
cat > "$REMOTE_ENV" <<EOF
APISERVICE_IMAGE=$API_IMAGE
APISERVICE_PORT=8080
WEBFRONTEND_IMAGE=$WEB_IMAGE
WEBFRONTEND_PORT=8080
WEB_HOST_PORT=$WEB_PORT
EOF

# --- Produce the remote compose file (pin the frontend host port) -----------
# The generated compose publishes the frontend on a RANDOM host port
# (`- "${WEBFRONTEND_PORT}"`). Rewrite that single, unique ports entry to a fixed
# mapping (HTTP_PORTS keeps its key, only the `- ` list item matches).
step "Writing remote compose file (frontend pinned to host port $WEB_PORT)"
sed 's#^\([[:space:]]*\)- "${WEBFRONTEND_PORT}"$#\1- "${WEB_HOST_PORT}:${WEBFRONTEND_PORT}"#' \
    "$COMPOSE_FILE" > "$REMOTE_COMPOSE"

# --- Collect images to transfer (arch-correct) ------------------------------
images=("$API_IMAGE" "$WEB_IMAGE")
if [[ "$NO_DASHBOARD" -eq 0 ]]; then
    dash_image="$(sed -nE 's/.*image:[[:space:]]*"([^"]*aspire-dashboard[^"]*)".*/\1/p' "$COMPOSE_FILE" | head -n1)"
    if [[ -n "$dash_image" ]]; then
        step "Pulling dashboard image for $PLATFORM"
        if docker pull --platform "$PLATFORM" "$dash_image" >/dev/null 2>&1; then
            images+=("$dash_image")
        else
            echo "WARNING: could not pull $dash_image for $PLATFORM; the dashboard will be skipped." >&2
            echo "         (Use --no-dashboard to silence this, or ensure local internet access.)" >&2
        fi
    fi
fi

# --- Transfer images over the SSH context -----------------------------------
step "Transferring images to $REMOTE_HOSTNAME over SSH: ${images[*]}"
docker save "${images[@]}" | dc load

# --- Bring the stack up on the remote ---------------------------------------
# With --no-dashboard, start only the app services so compose doesn't try to pull
# the (un-shipped) dashboard image on the remote. The apps still run; OTLP export
# just no-ops against the absent dashboard.
step "Starting compose project '$PROJECT' on $REMOTE_HOSTNAME"
if [[ "$NO_DASHBOARD" -eq 1 ]]; then
    dc compose -f "$REMOTE_COMPOSE" --env-file "$REMOTE_ENV" -p "$PROJECT" up -d apiservice webfrontend
else
    dc compose -f "$REMOTE_COMPOSE" --env-file "$REMOTE_ENV" -p "$PROJECT" up -d
fi

# --- Status -----------------------------------------------------------------
step "Remote container status"
dc compose -f "$REMOTE_COMPOSE" --env-file "$REMOTE_ENV" -p "$PROJECT" ps || true

printf '\nFrontend (HTTP):  http://%s:%s\n' "$REMOTE_HOSTNAME" "$WEB_PORT"
echo "(Dashboard/API ports, if published, are in the status table above.)"
printf 'Teardown:         ./deploy-remote.sh %s --down\n' "$REMOTE_HOST"
