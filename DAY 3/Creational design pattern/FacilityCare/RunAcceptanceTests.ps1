# Run from any location; the script starts a fresh application process.
Push-Location $PSScriptRoot
try {
    New-Item -ItemType Directory -Force Evidence | Out-Null
    if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
        Write-Error "The .NET 10 SDK is required. Install it before running acceptance tests."
        exit 127
    }

    dotnet run -- --acceptance-tests 2>&1 |
        Tee-Object -FilePath Evidence/acceptance-test-results.txt
    $testExitCode = $LASTEXITCODE
    Write-Host "Acceptance test exit code: $testExitCode"
    Write-Host "Evidence: Evidence/acceptance-test-results.txt"
    exit $testExitCode
}
finally {
    Pop-Location
}
