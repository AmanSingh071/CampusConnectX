#!/usr/bin/env bash
set -euo pipefail
if [[ "$EUID" -ne 0 ]]; then echo 'Run as root' >&2; exit 1; fi
if [[ -e /etc/wireguard/wg0.conf ]]; then echo 'wg0.conf exists; refusing to overwrite' >&2; exit 1; fi
ENDPOINT="${1:-}"
if [[ -z "$ENDPOINT" ]]; then read -r -p 'Gateway public IPv4/DNS: ' ENDPOINT; fi
[[ -n "$ENDPOINT" ]] || { echo 'Public endpoint required' >&2; exit 1; }
PORT=51820
NET=10.77.0
WAN_IF="$(ip -o -4 route show to default | awk '{print $5; exit}')"
[[ -n "$WAN_IF" ]] || { echo 'Cannot detect WAN interface' >&2; exit 1; }
export DEBIAN_FRONTEND=noninteractive
apt-get update
apt-get install -y wireguard iptables iproute2
install -d -m 700 /etc/wireguard
umask 077
SERVER_PRIVATE="$(wg genkey)"
SERVER_PUBLIC="$(printf '%s' "$SERVER_PRIVATE" | wg pubkey)"
CLIENT_PRIVATE="$(wg genkey)"
CLIENT_PUBLIC="$(printf '%s' "$CLIENT_PRIVATE" | wg pubkey)"
cat > /etc/wireguard/wg0.conf <<EOF
[Interface]
Address = ${NET}.1/24
ListenPort = ${PORT}
PrivateKey = ${SERVER_PRIVATE}
SaveConfig = false
PostUp = iptables -A FORWARD -i %i -j ACCEPT; iptables -A FORWARD -o %i -m conntrack --ctstate RELATED,ESTABLISHED -j ACCEPT; iptables -t nat -A POSTROUTING -o ${WAN_IF} -j MASQUERADE
PostDown = iptables -D FORWARD -i %i -j ACCEPT; iptables -D FORWARD -o %i -m conntrack --ctstate RELATED,ESTABLISHED -j ACCEPT; iptables -t nat -D POSTROUTING -o ${WAN_IF} -j MASQUERADE
[Peer]
PublicKey = ${CLIENT_PUBLIC}
AllowedIPs = ${NET}.2/32
EOF
chmod 600 /etc/wireguard/wg0.conf
cat >/etc/sysctl.d/99-campusconnectx-wireguard.conf <<'EOF'
net.ipv4.ip_forward=1
net.ipv6.conf.all.forwarding=1
EOF
sysctl --system >/dev/null
cat > /root/campusconnectx-client.conf <<EOF
[Interface]
PrivateKey = ${CLIENT_PRIVATE}
Address = ${NET}.2/32
DNS = 1.1.1.1, 1.0.0.1
[Peer]
PublicKey = ${SERVER_PUBLIC}
Endpoint = ${ENDPOINT}:${PORT}
AllowedIPs = 0.0.0.0/0, ::/0
PersistentKeepalive = 25
EOF
chmod 600 /root/campusconnectx-client.conf
systemctl enable --now wg-quick@wg0
echo "Gateway started. Allow inbound UDP ${PORT} in the cloud firewall."
echo 'Private client profile: /root/campusconnectx-client.conf (do not publish).'
cat /root/campusconnectx-client.conf
wg show
