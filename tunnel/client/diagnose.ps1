# Read-only connectivity checks.
$targets = @("store.steampowered.com","steamcommunity.com","help.steampowered.com","store.epicgames.com","www.epicgames.com")
Write-Host "`nCampusConnectX connectivity diagnostics`n"
foreach ($hostName in $targets) {
  $dns = $false; $tcp = $false
  try { Resolve-DnsName $hostName -ErrorAction Stop | Out-Null; $dns = $true } catch {}
  try { $tcp = Test-NetConnection $hostName -Port 443 -InformationLevel Quiet -WarningAction SilentlyContinue } catch {}
  [pscustomobject]@{ Host=$hostName; DNS=$(if($dns){"PASS"}else{"FAIL"}); TCP443=$(if($tcp){"PASS"}else{"FAIL"}) }
}
