using System.Diagnostics;
using System.Net;
using System.IO;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Net.Http;
using CampusConnectX.Models;

namespace CampusConnectX.Services;

public sealed class NetworkProbe
{
    private static readonly HttpClient Http = new(new HttpClientHandler { AllowAutoRedirect = true }) { Timeout = TimeSpan.FromSeconds(7) };
    private static readonly (string Platform, string Host)[] Targets =
    {
        ("Steam", "store.steampowered.com"),
        ("Steam", "api.steampowered.com"),
        ("Steam", "help.steampowered.com"),
        ("Epic Games", "www.epicgames.com"),
        ("Epic Games", "account-public-service-prod03.ol.epicgames.com"),
        ("Epic Games", "launcher-public-service-prod06.ol.epicgames.com"),
        ("Epic Games", "launcher-website-prod07.ol.epicgames.com")
    };

    public async Task<List<ProbeResult>> RunAllAsync(CancellationToken cancellationToken = default)
    {
        var results = new List<ProbeResult>();
        foreach (var (platform, host) in Targets)
        {
            cancellationToken.ThrowIfCancellationRequested();
            results.Add(await CheckDnsAsync(platform, host, cancellationToken));
            results.Add(await CheckPingAsync(platform, host, cancellationToken));
            results.Add(await CheckTcpAsync(platform, host, 443, cancellationToken));
            results.Add(await CheckHttpsAsync(platform, host, cancellationToken));
        }
        return results;
    }

    private static async Task<ProbeResult> CheckDnsAsync(string platform, string host, CancellationToken ct)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            var addresses = await Dns.GetHostAddressesAsync(host, ct);
            sw.Stop();
            return new(platform, host, "DNS", addresses.Length > 0 ? "PASS" : "FAIL", addresses.Length > 0 ? string.Join(", ", addresses.Take(2).Select(x => x.ToString())) : "No addresses returned", sw.ElapsedMilliseconds);
        }
        catch (Exception ex) when (ex is SocketException or OperationCanceledException or ArgumentException)
        {
            sw.Stop();
            return new(platform, host, "DNS", "FAIL", ex.Message, sw.ElapsedMilliseconds);
        }
    }

    private static async Task<ProbeResult> CheckPingAsync(string platform, string host, CancellationToken ct)
    {
        var sw = Stopwatch.StartNew();
        var samples = new List<long>();
        var failures = 0;
        try
        {
            using var ping = new Ping();
            for (var i = 0; i < 3; i++)
            {
                ct.ThrowIfCancellationRequested();
                try
                {
                    var reply = await ping.SendPingAsync(host, 1400);
                    if (reply.Status == IPStatus.Success) samples.Add(reply.RoundtripTime);
                    else failures++;
                }
                catch (PingException) { failures++; }
            }
            sw.Stop();
            var loss = (int)Math.Round(failures / 3d * 100);
            var avg = samples.Count == 0 ? (long?)null : (long)Math.Round(samples.Average());
            var status = samples.Count == 0 ? "BLOCKED / NO REPLY" : loss == 0 ? "PASS" : "PARTIAL";
            var detail = $"{samples.Count}/3 replies · {loss}% packet loss" + (avg.HasValue ? $" · average {avg} ms" : " · ICMP may be filtered");
            return new(platform, host, "PING", status, detail, sw.ElapsedMilliseconds);
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            sw.Stop();
            return new(platform, host, "PING", "ERROR", ex.Message, sw.ElapsedMilliseconds);
        }
    }

    private static async Task<ProbeResult> CheckTcpAsync(string platform, string host, int port, CancellationToken ct)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            using var client = new TcpClient();
            await client.ConnectAsync(host, port, ct);
            sw.Stop();
            return new(platform, host, "TCP/443", "PASS", "TCP connection established", sw.ElapsedMilliseconds);
        }
        catch (Exception ex) when (ex is SocketException or OperationCanceledException or IOException)
        {
            sw.Stop();
            return new(platform, host, "TCP/443", "FAIL", ex.Message, sw.ElapsedMilliseconds);
        }
    }

    private static async Task<ProbeResult> CheckHttpsAsync(string platform, string host, CancellationToken ct)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Head, $"https://{host}/");
            using var response = await Http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
            sw.Stop();
            return new(platform, host, "HTTPS", "PASS", $"TLS + HTTP response: {(int)response.StatusCode} {response.StatusCode}", sw.ElapsedMilliseconds);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or IOException)
        {
            sw.Stop();
            return new(platform, host, "HTTPS", "FAIL", ex.Message, sw.ElapsedMilliseconds);
        }
    }

    public static async Task<string> GetNetworkSummaryAsync()
    {
        return await Task.Run(() =>
        {
            var lines = new List<string>();
            foreach (var adapter in NetworkInterface.GetAllNetworkInterfaces()
                .Where(n => n.OperationalStatus == OperationalStatus.Up && n.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                .Where(n => n.GetIPProperties().UnicastAddresses.Any(a => a.Address.AddressFamily == AddressFamily.InterNetwork)))
            {
                var props = adapter.GetIPProperties();
                var ipv4 = props.UnicastAddresses.FirstOrDefault(a => a.Address.AddressFamily == AddressFamily.InterNetwork)?.Address.ToString() ?? "No IPv4";
                var gateway = props.GatewayAddresses.FirstOrDefault(g => g.Address.AddressFamily == AddressFamily.InterNetwork)?.Address.ToString() ?? "No gateway";
                var dns = string.Join(", ", props.DnsAddresses.Where(a => a.AddressFamily == AddressFamily.InterNetwork).Select(a => a.ToString()).Take(2));
                lines.Add($"{adapter.Name} · {adapter.NetworkInterfaceType}\nIPv4: {ipv4} · Gateway: {gateway} · DNS: {(string.IsNullOrWhiteSpace(dns) ? "Not reported" : dns)}");
            }
            return lines.Count == 0 ? "No active network adapter detected." : string.Join("\n\n", lines);
        });
    }
}
