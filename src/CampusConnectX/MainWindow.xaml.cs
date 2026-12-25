using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows;
using CampusConnectX.Models;
using CampusConnectX.Services;
using Microsoft.Win32;

namespace CampusConnectX;

public partial class MainWindow : Window
{
    private readonly NetworkProbe _probe = new();
    private readonly ObservableCollection<ProbeResult> _results = new();
    public MainWindow()
    {
        InitializeComponent();
        ResultsGrid.ItemsSource = _results;
        Loaded += async (_, _) => AdapterStatus.Text = await NetworkProbe.GetNetworkSummaryAsync();
    }

    private async void RunButton_Click(object sender, RoutedEventArgs e)
    {
        RunButton.IsEnabled = false;
        _results.Clear();
        SteamStatus.Text = "TESTING…";
        EpicStatus.Text = "TESTING…";
        ProgressText.Text = "Running DNS, ping, TCP and HTTPS checks…";
        try
        {
            var all = await _probe.RunAllAsync();
            foreach (var item in all) _results.Add(item);
            SetPlatformStatus("Steam", SteamStatus);
            SetPlatformStatus("Epic Games", EpicStatus);
            var passed = all.Count(x => x.Status == "PASS");
            var partial = all.Count(x => x.Status == "PARTIAL" || x.Status == "BLOCKED / NO REPLY");
            var failed = all.Count(x => x.Status == "FAIL" || x.Status == "ERROR");
            ProgressText.Text = $"Completed {all.Count} checks · {passed} passed · {partial} partial / filtered · {failed} failed. ICMP may be blocked independently of game traffic.";
        }
        catch (Exception ex) { ProgressText.Text = "Diagnostic error: " + ex.Message; }
        finally { RunButton.IsEnabled = true; }
    }

    private void SetPlatformStatus(string platform, System.Windows.Controls.TextBlock target)
    {
        var checks = _results.Where(x => x.Platform == platform).ToArray();
        var httpsPassed = checks.Count(x => x.Test == "HTTPS" && x.Status == "PASS");
        var dnsFailed = checks.Count(x => x.Test == "DNS" && x.Status == "FAIL");
        target.Text = httpsPassed > 0 ? $"HTTPS OK ({httpsPassed})" : dnsFailed == checks.Count(x => x.Test == "DNS") ? "DNS FAILURE" : "CONNECTION ISSUE";
    }

    private void ExportButton_Click(object sender, RoutedEventArgs e)
    {
        if (_results.Count == 0) { MessageBox.Show("Run diagnostics first.", "Campus Connect X"); return; }
        var dialog = new SaveFileDialog { Filter = "CSV file (*.csv)|*.csv", FileName = $"CampusConnectX-{DateTime.Now:yyyyMMdd-HHmmss}.csv" };
        if (dialog.ShowDialog() != true) return;
        var sb = new StringBuilder("Platform,Host,Test,Status,ElapsedMs,Detail\r\n");
        foreach (var r in _results)
            sb.AppendLine(string.Join(',', new[] { r.Platform, r.Host, r.Test, r.Status, r.ElapsedMs?.ToString() ?? "", r.Detail }.Select(EscapeCsv)));
        File.WriteAllText(dialog.FileName, sb.ToString(), Encoding.UTF8);
        ProgressText.Text = "Report exported: " + dialog.FileName;
    }

    private static string EscapeCsv(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";
}
