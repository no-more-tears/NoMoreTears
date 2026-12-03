#!/usr/bin/env bash
# Runs every asynchronous host at once: the Masters, Requests, Dispatch and Trust consumers, the Requests,
# Dispatch and Trust background jobs and the Notification SignalR host.
# Usage: infrastructure/scripts/run-consumers.sh [--docker]
set -euo pipefail

on_error() {
    local exit_code=$?
    local line_no="$1"
    local cmd="$2"
    echo >&2
    echo "[ERROR] run-consumers.sh failed at line $line_no (exit code: $exit_code)" >&2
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

case "${1:-}" in
    -h | --help) info "Usage: $(basename "$0") [--docker]"; exit 0 ;;
    --docker) compose_up docker-compose.consumers.yaml consumers --build; exit 0 ;;
    "") ;;
    *) fail "unknown option '$1' (use --help)" ;;
esac

load_development_env
require_command dotnet

for project in \
    "$MASTERS_CONSUMERS_PROJECT" \
    "$REQUESTS_CONSUMERS_PROJECT" \
    "$REQUESTS_BACKGROUND_JOBS_PROJECT" \
    "$DISPATCH_CONSUMERS_PROJECT" \
    "$DISPATCH_BACKGROUND_JOBS_PROJECT" \
    "$TRUST_CONSUMERS_PROJECT" \
    "$TRUST_BACKGROUND_JOBS_PROJECT" \
    "$NOTIFICATION_SIGNALR_PROJECT"
do
    info "Building $(basename "$project" .csproj)..."
    dotnet build "$SRC_DIR/$project" --nologo -v m || fail "failed to build $project"
done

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