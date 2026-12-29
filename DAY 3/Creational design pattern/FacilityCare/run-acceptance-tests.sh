#!/usr/bin/env bash
set -o pipefail
cd "$(dirname "$0")" || exit 1
mkdir -p Evidence
if ! command -v dotnet >/dev/null 2>&1; then
    echo "The .NET 10 SDK is required. Install it before running acceptance tests." >&2
    exit 127
fi
dotnet run -- --acceptance-tests 2>&1 | tee Evidence/acceptance-test-results.txt
status=${PIPESTATUS[0]}
echo "Acceptance test exit code: $status"
echo "Evidence: Evidence/acceptance-test-results.txt"
exit "$status"
