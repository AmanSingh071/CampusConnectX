$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root 'src/CampusConnectX/CampusConnectX.csproj'
Write-Host 'Publishing CampusConnect X for Windows x64...' -ForegroundColor Cyan
& dotnet publish $project -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o (Join-Path $root 'dist/win-x64')
if ($LASTEXITCODE -ne 0) {
    throw "Build failed with exit code $LASTEXITCODE. Review the compiler error above; this is not necessarily an SDK installation problem."
}
Write-Host "Build complete: $root\dist\win-x64\CampusConnectX.exe" -ForegroundColor Green
