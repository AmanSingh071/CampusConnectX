# CampusConnect X — Gaming Connectivity Diagnostics

A free, local-first Windows 10/11 x64 desktop utility for diagnosing Steam and Epic Games connectivity. It uses only built-in .NET and Windows networking APIs. No API keys, cloud backend, account, paid subscription, telemetry, or third-party runtime dependency is required.

## Included in this build

- Steam and Epic Games endpoint profiles.
- DNS lookup checks for each configured endpoint.
- Three ICMP echo attempts per endpoint, with reply count, average latency and packet-loss estimate. Some networks block ICMP; a failed ping alone does not prove the service is unreachable.
- Outbound TCP connectivity checks to port 443.
- HTTPS/TLS checks with returned HTTP status codes.
- Active adapter details: interface type, IPv4 address, default gateway and DNS servers.
- CSV export of all diagnostic results.
- Runs as a normal Windows user; no administrator privileges are required.

## Important limitations

This app diagnoses connectivity; it does not bypass institutional firewalls, disguise traffic, or defeat network access controls. It does not modify Windows Firewall, proxy, DNS, routes, hosts file, or install drivers/services. A successful HTTPS check does not guarantee Steam/Epic sign-in, downloads, voice, matchmaking, or multiplayer will work. If a college network blocks required services upstream, only the network administrator can authorize an allowlist or supported proxy/VPN configuration. A VPN may also be restricted by the network's acceptable-use policy.

## Build a standalone EXE on Windows

The build host used to prepare this source does not have the .NET SDK, so a compiled and tested EXE is not included. To create the self-contained Windows x64 executable:

1. Install the free .NET 10 SDK for Windows x64: https://dotnet.microsoft.com/download/dotnet/10.0
2. Extract this ZIP.
3. Double-click `BUILD-EXE.bat` in the extracted `CampusConnectX` folder. It checks for the SDK and builds the app.

Alternatively, open PowerShell in the folder and run:

```powershell
Set-ExecutionPolicy -Scope Process Bypass
.\scripts\publish-win-x64.ps1
```

The output will be `dist\win-x64\CampusConnectX.exe`. The target computer does not need Python or a separately installed .NET runtime.

## Project layout

- `src/CampusConnectX/` — WPF application source
- `scripts/publish-win-x64.ps1` — self-contained single-file publishing script
- `BUILD-EXE.bat` — one-double-click build launcher

## References

- Steam network connectivity troubleshooting: https://help.steampowered.com/en/faqs/view/669A-2F68-D1D1-A5EC
- Steam required ports: https://help.steampowered.com/en/faqs/view/2EA8-4D75-DA21-31EB
- Epic restricted-network allowlist guidance: https://www.epicgames.com/help/c-36624475/a15422130
- Epic proxy guidance for academic/enterprise networks: https://www.epicgames.com/help/c-34254770/c-37371353/a21635083
- .NET single-file deployment: https://learn.microsoft.com/en-us/dotnet/core/deploying/single-file/

## License

MIT License for this original project. Steam and Epic Games are trademarks of their respective owners.
