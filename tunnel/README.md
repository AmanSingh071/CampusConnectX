# CampusConnectX — authorized WireGuard tunnel

Self-hosted full-tunnel VPN lab for a Windows laptop and an Ubuntu/Debian gateway you administer.

## Included
- `server/setup-wireguard.sh`: installs a single-client WireGuard gateway.
- `client/install-wireguard.ps1`: installs WireGuard for Windows via winget and imports your private profile.
- `client/diagnose.ps1`: checks DNS and TCP/443 to Steam and Epic endpoints.
- `../web/index.html`: browser diagnostics; cross-origin browser checks have CORS limitations.

## Requirements
- Ubuntu/Debian server outside the restricted network, with public IPv4 and root access.
- Permission to route traffic through the server and use the tunnel on the network.
- Inbound UDP 51820 allowed by the cloud security group and host firewall.
- WireGuard for Windows.

GitHub Pages and serverless functions cannot act as a WireGuard gateway. A real tunnel requires a machine with a routable network interface. Free cloud capacity is provider-dependent and may require a payment method.

## Gateway
On a fresh Ubuntu/Debian server, copy this folder and run:
```bash
sudo bash setup-wireguard.sh YOUR_SERVER_PUBLIC_IP_OR_DNS
```
The script installs WireGuard, generates unique keys, enables forwarding/NAT, starts `wg-quick@wg0`, and writes a client profile to `/root/campusconnectx-client.conf`. Allow inbound UDP 51820 in the cloud firewall. If UFW is active, run `sudo ufw allow 51820/udp`.

## Windows
1. Securely copy `/root/campusconnectx-client.conf` to this folder as `campusconnectx-client.conf`.
2. Open PowerShell as Administrator in this folder.
3. Run:
```powershell
Set-ExecutionPolicy -Scope Process Bypass
.\\install-wireguard.ps1
```
4. Open WireGuard and activate CampusConnectX.
5. Run `./diagnose.ps1` to test Steam/Epic DNS and TCP/443.

## Security
- Never commit the client profile, private keys, QR codes, or server credentials.
- The client profile contains a private key; transfer securely and delete temporary copies.
- The installer refuses to overwrite an existing `wg0.conf`; use a fresh gateway.
- Full-tunnel mode routes IPv4 through the gateway. IPv6 is intentionally not redirected until the gateway has working IPv6 forwarding/routing, avoiding an IPv6 black hole. Disconnect to restore normal routing.
- Use only on networks and gateways where you have authorization.

## Troubleshooting
- Server: `sudo wg show` for handshake and transfer counters.
- No handshake: check UDP 51820 in cloud and host firewalls and confirm endpoint.
- Handshake but no browsing: check forwarding/NAT and `journalctl -u wg-quick@wg0`.
- DNS issues: check DNS reachability through the gateway.
- Services still unavailable: test their reachability from the gateway itself.

This repository provides deployable configuration, not a hosted VPN endpoint. It is not active until you provision the external gateway and import its client profile.
