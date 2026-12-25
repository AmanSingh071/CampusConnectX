namespace CampusConnectX.Models;
public sealed record ProbeResult(string Platform, string Host, string Test, string Status, string Detail, long? ElapsedMs = null);
