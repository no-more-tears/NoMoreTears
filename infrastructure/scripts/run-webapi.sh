#!/usr/bin/env bash
# Runs the WebApi host in Development with the 'https' launch profile.
# Usage: infrastructure/scripts/run-webapi.sh [-- app args]
set -euo pipefail

on_error() {
    local exit_code=$?
    local line_no="$1"
    local cmd="$2"
    echo >&2
    echo "[ERROR] run-webapi.sh failed at line $line_no (exit code: $exit_code)" >&2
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
    -h | --help) info "Usage: $(basename "$0") [-- app args]"; exit 0 ;;
    --) shift ;;
    "") ;;
    *) fail "unknown option '$1' (use --help)" ;;
esac

load_development_env
export_development_webapi_settings
run_development_host "$WEBAPI_PROJECT" ASPNETCORE_ENVIRONMENT https "$@"