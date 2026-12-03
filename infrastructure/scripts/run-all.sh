#!/usr/bin/env bash
# Runs the entire local Development stack sequentially in labeled phases:
#   Phase 1: Ensure infrastructure/docker/.env exists
#   Phase 2: Core infrastructure (Docker, wait until healthy)
#   Phase 3: Observability stack (Docker, wait until healthy)
#   Phase 4: Database migrations
#   Phase 5: Build all .NET hosts
#   Phase 6: Start consumers, SignalR and WebApi in parallel
#
# Usage: infrastructure/scripts/run-all.sh [--docker-consumers]
set -euo pipefail

on_error() {
    local exit_code=$?
    local line_no="$1"
    local cmd="$2"
    echo >&2
    echo "[ERROR] run-all.sh failed at line $line_no (exit code: $exit_code)" >&2
    echo "[ERROR] Command: $cmd" >&2
}
trap 'on_error "$LINENO" "$BASH_COMMAND"' ERR

pause_on_exit() {
    if [[ -t 0 ]]; then
        echo
        read -n 1 -s -r -p "Press any key to exit..." || true
        echo
    fi
}
trap pause_on_exit EXIT

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

if [[ ! -f "$SCRIPT_DIR/lib/dotnet-host.sh" ]]; then
    echo "[ERROR] Required library not found: $SCRIPT_DIR/lib/dotnet-host.sh" >&2
    exit 1
fi

# shellcheck source=lib/dotnet-host.sh
source "$SCRIPT_DIR/lib/dotnet-host.sh"

DOCKER_CONSUMERS=false

case "${1:-}" in
    "") ;;
    --docker-consumers) DOCKER_CONSUMERS=true ;;
    -h | --help) info "Usage: $(basename "$0") [--docker-consumers]"; exit 0 ;;
    *) fail "unknown option '$1' (use --help)" ;;
esac

TOTAL_PHASES=6

phase() {
    local number="$1"
    local title="$2"
    echo
    info "Phase $number/$TOTAL_PHASES: $title"
}

phase 1 "Environment configuration (.env)"
ENV_FILE="$DOCKER_DIR/.env"
if [[ -f "$ENV_FILE" ]]; then
    info ".env already exists ($ENV_FILE), skipping generation."
else
    info ".env not found, running generate-env.sh..."
    "$SCRIPT_DIR/generate-env.sh" < /dev/null
fi
load_development_env

phase 2 "Core infrastructure (Docker)"
compose_up docker-compose.infra.yaml infra --wait

phase 3 "Observability stack (Docker)"
compose_up docker-compose.observability.yaml observability --wait

phase 4 "Database migrations"
run_development_migrations || fail "failed to apply migrations"

require_command dotnet

if [[ "$DOCKER_CONSUMERS" == true ]]; then
    phase 5 "Consumers stack (Docker)"
    compose_up docker-compose.consumers.yaml consumers --build

    phase 6 "WebApi host"
    export_development_webapi_settings
    run_development_host "$WEBAPI_PROJECT" ASPNETCORE_ENVIRONMENT https
    exit 0
fi

phase 5 "Building .NET hosts"
PROJECTS=(
    "$MASTERS_CONSUMERS_PROJECT"
    "$REQUESTS_CONSUMERS_PROJECT"
    "$REQUESTS_BACKGROUND_JOBS_PROJECT"
    "$DISPATCH_CONSUMERS_PROJECT"
    "$DISPATCH_BACKGROUND_JOBS_PROJECT"
    "$TRUST_CONSUMERS_PROJECT"
    "$TRUST_BACKGROUND_JOBS_PROJECT"
    "$NOTIFICATION_SIGNALR_PROJECT"
    "$WEBAPI_PROJECT"
)

for project in "${PROJECTS[@]}"; do
    info "Building $(basename "$project" .csproj)..."
    dotnet build "$SRC_DIR/$project" --nologo -v m || fail "failed to build $project"
done

phase 6 "Starting consumers, SignalR and WebApi"
info "Press Ctrl+C to stop all hosts."

pids=()
names=()

stop_hosts() {
    trap - INT TERM EXIT ERR
    for pid in "${pids[@]:-}"; do
        [[ -z "$pid" ]] && continue
        if command -v pkill >/dev/null 2>&1; then
            pkill -P "$pid" 2>/dev/null || true
        fi
        kill "$pid" 2>/dev/null || true
    done
    wait 2>/dev/null || true
    pause_on_exit
}
trap stop_hosts EXIT
trap 'exit 130' INT
trap 'exit 143' TERM

start_host() {
    local name="$1"
    local setup_fn="$2"
    shift 2
    (
        set -o pipefail
        "$setup_fn"
        run_host "$@" 2>&1 | while IFS= read -r line; do
            printf '[%s] %s\n' "$name" "$line"
        done
    ) &
    pids+=("$!")
    names+=("$name")
}

start_host "masters-consumers" export_development_masters_consumers_settings \
    "$MASTERS_CONSUMERS_PROJECT" DOTNET_ENVIRONMENT Development --no-build --no-launch-profile

start_host "requests-consumers" export_development_requests_consumers_settings \
    "$REQUESTS_CONSUMERS_PROJECT" DOTNET_ENVIRONMENT Development --no-build --no-launch-profile

start_host "requests-jobs" export_development_requests_background_jobs_settings \
    "$REQUESTS_BACKGROUND_JOBS_PROJECT" DOTNET_ENVIRONMENT Development --no-build --no-launch-profile

start_host "dispatch-consumers" export_development_dispatch_consumers_settings \
    "$DISPATCH_CONSUMERS_PROJECT" DOTNET_ENVIRONMENT Development --no-build --no-launch-profile

start_host "dispatch-jobs" export_development_dispatch_background_jobs_settings \
    "$DISPATCH_BACKGROUND_JOBS_PROJECT" DOTNET_ENVIRONMENT Development --no-build --no-launch-profile

start_host "trust-consumers" export_development_trust_consumers_settings \
    "$TRUST_CONSUMERS_PROJECT" DOTNET_ENVIRONMENT Development --no-build --no-launch-profile

start_host "trust-jobs" export_development_trust_background_jobs_settings \
    "$TRUST_BACKGROUND_JOBS_PROJECT" DOTNET_ENVIRONMENT Development --no-build --no-launch-profile

start_host "signalr" export_development_notification_signalr_settings \
    "$NOTIFICATION_SIGNALR_PROJECT" ASPNETCORE_ENVIRONMENT Development --no-build \
    --launch-profile NoMoreTears.Modules.Notification.HostSide.SignalR

start_host "webapi" export_development_webapi_settings \
    "$WEBAPI_PROJECT" ASPNETCORE_ENVIRONMENT Development --no-build --launch-profile https

# Portable process monitor (works on Bash 3.2+, macOS, Linux, Windows Git Bash)
while true; do
    for i in "${!pids[@]}"; do
        pid="${pids[$i]}"
        if ! kill -0 "$pid" 2>/dev/null; then
            status=0
            wait "$pid" || status=$?
            echo >&2
            echo "[ERROR] Host '${names[$i]}' exited unexpectedly (exit code: $status). Stopping the others..." >&2
            exit "$status"
        fi
    done
    sleep 1
done