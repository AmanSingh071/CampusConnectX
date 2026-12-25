# CampusConnect X — Gaming Connectivity Diagnostics

A free, local-first Windows 10/11 x64 desktop utility for diagnosing Steam and Epic Games connectivity. Built with C# / WPF on .NET 10. It uses Windows and .NET networking APIs; no API keys, cloud backend, account, paid subscription, telemetry, Python, or third-party runtime dependency is required.

## Included

- Steam and Epic Games endpoint profiles.
- DNS lookup checks for configured endpoints.
- Three ICMP echo attempts per endpoint, with reply count, average latency and packet-loss estimate. Some networks block ICMP; a failed ping alone does not prove a service is unreachable.
- Outbound TCP connectivity checks to port 443.
- HTTPS/TLS checks with HTTP status codes.
- Active adapter details: interface type, IPv4 address, default gateway and DNS servers.
- CSV export of diagnostic results.
- Normal-user execution; no administrator privileges required.

## Download the Windows build

Open the repository's **Actions** tab, select the latest successful **Windows x64 build**, and download the `CampusConnectX-win-x64` artifact. Extract the artifact ZIP and run `CampusConnectX.exe`.

The workflow builds a self-contained Windows x64 executable. The first CI build runs after a push to `main`; until that workflow succeeds, there is no verified executable to download.

## Build locally

1. Install the free .NET 10 SDK for Windows x64: https://dotnet.microsoft.com/download/dotnet/10.0
2. Clone or download this repository.
3. Run `BUILD-EXE.bat` from the repository root.

Or use PowerShell:

```powershell
.\scripts\publish-win-x64.ps1
```

The output is `dist\win-x64\CampusConnectX.exe`. The target PC does not need Python or a separately installed .NET runtime.

## Diagnostic interpretation

- **DNS PASS**: the hostname resolved to one or more IP addresses.
- **PING PASS / PARTIAL / BLOCKED**: ICMP replies were received, partially received, or not received. ICMP filtering is common and is not conclusive by itself.
- **TCP/443 PASS**: a TCP connection to the host on port 443 was established.
- **HTTPS PASS**: the TLS connection and HTTP request completed and an HTTP status was returned. A 403, 404, or 405 still proves that an HTTPS server responded; it does not mean the game service is usable.

A successful endpoint test does not guarantee Steam/Epic sign-in, downloads, voice, matchmaking, or multiplayer. Tests are sequential and are intended as a quick diagnostic snapshot, not a continuous monitor.

## Safety and limitations

This app diagnoses connectivity; it does not bypass institutional firewalls, disguise traffic, or defeat network access controls. It does not modify Windows Firewall, proxy, DNS, routes, hosts file, or install drivers/services. If a college network blocks required services upstream, only the network administrator can authorize an allowlist or supported proxy/VPN configuration. Follow the network's acceptable-use policy.

## Project layout

- `src/CampusConnectX/` — WPF application source
- `scripts/publish-win-x64.ps1` — self-contained single-file publishing script
- `BUILD-EXE.bat` — one-double-click build launcher
- `.github/workflows/windows-build.yml` — Windows CI build and artifact upload

## References

- Steam connectivity troubleshooting: https://help.steampowered.com/en/faqs/view/669A-2F68-D1D1-A5EC
- Steam required ports: https://help.steampowered.com/en/faqs/view/2EA8-4D75-DA21-31EB
- Epic restricted-network allowlist guidance: https://www.epicgames.com/help/c-36624475/a15422130
- .NET single-file deployment: https://learn.microsoft.com/en-us/dotnet/core/deploying/single-file/

## License

MIT License. Steam and Epic Games are trademarks of their respective owners.
