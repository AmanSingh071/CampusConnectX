# Run in an elevated PowerShell window.
$ErrorActionPreference = "Stop"
if (-not (Get-Command wireguard.exe -ErrorAction SilentlyContinue)) {
  if (-not (Get-Command winget.exe -ErrorAction SilentlyContinue)) { throw "Install WireGuard from https://www.wireguard.com/install/ and rerun." }
  winget install --id WireGuard.WireGuard -e --accept-package-agreements --accept-source-agreements
}
$conf = Join-Path $PSScriptRoot "campusconnectx-client.conf"
if (-not (Test-Path $conf)) { throw "Put your private gateway-generated profile here: $conf" }
$exe = Join-Path $env:ProgramFiles "WireGuard\wireguard.exe"
if (-not (Test-Path $exe)) { throw "WireGuard executable not found. Reopen PowerShell and retry." }
Start-Process -FilePath $exe -ArgumentList @("/installtunnelservice", "`"$conf`"") -Verb RunAs -Wait
Write-Host "Profile imported. Open WireGuard and activate CampusConnectX." -ForegroundColor Green
