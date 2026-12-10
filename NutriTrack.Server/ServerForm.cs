using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using NutriTrack.Networking;

namespace NutriTrack.Server;

/// <summary>
/// The nutrition review desk. Networking callbacks can come from worker threads;
/// all control access is marshalled by PostToUi. No socket waits run on the UI thread.
/// </summary>
public sealed class ServerForm : Form
{
    private readonly NutritionServer _server = new();
    private readonly CancellationTokenSource _lifetime = new();
    private readonly TextBox _address = new() { Text = "127.0.0.1", Width = 145 };
    private readonly NumericUpDown _port = new() { Minimum = 1, Maximum = 65535, Value = 5050, Width = 90 };
    private readonly Button _start = MakeButton("Start server");
    private readonly Button _stop = MakeButton("Stop server");
    private readonly Label _status = new() { AutoSize = true, Text = "Stopped", Padding = new Padding(0, 6, 0, 6) };
    private readonly Label _count = new() { AutoSize = true, Text = "Connected clients: 0", Padding = new Padding(0, 6, 0, 6) };
    private readonly DataGridView _clients = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
        AllowUserToDeleteRows = false, AllowUserToResizeRows = false, AutoGenerateColumns = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
        RowHeadersVisible = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.None
    };
    private readonly TextBox _summary = new()
    {
        Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical,
        BackColor = Color.White, Text = "Select a connected client to see their latest submitted nutrition summary."
    };
    private readonly TextBox _feedback = new() { Dock = DockStyle.Fill, MaxLength = 2000 };
    private readonly Button _send = MakeButton("Send to selected client");
    private readonly Button _broadcast = MakeButton("Broadcast notice");
    private readonly RichTextBox _history = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, BackColor = Color.White,
        BorderStyle = BorderStyle.FixedSingle, DetectUrls = false
    };
    // Access to these presentation-only snapshots is confined to the UI thread.
    private readonly Dictionary<Guid, ReceivedNutritionSummary> _summaries = new();
    private Task _activeOperation = Task.CompletedTask;
    private Task _stopTask = Task.CompletedTask;
    private CancellationTokenSource? _operationCancellation;
    private bool _busy;
    private bool _stopping;
    private volatile bool _closing;
    private bool _allowClose;

    public ServerForm()
    {
        Text = "NutriTrack — Nutrition Review Server";
        ClientSize = new Size(1120, 760);
        MinimumSize = new Size(920, 680);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(244, 248, 243);
        ForeColor = Color.FromArgb(32, 57, 43);
        BuildLayout();
        WireEvents();
        UpdateControls();
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 1, RowCount = 7 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 165));
        root.Controls.Add(new Label
        {
            Text = "Nutrition review desk", Font = new Font(Font.FontFamily, 19, FontStyle.Bold),
            AutoSize = true, Padding = new Padding(0, 0, 0, 10)
        }, 0, 0);
        var connection = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
        connection.Controls.AddRange(new Control[]
        {
            Caption("Listen address"), _address, Caption("Port"), _port, _start, _stop
        });
        root.Controls.Add(connection, 0, 1);
        var statuses = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
        statuses.Controls.AddRange(new Control[] { _status, _count });
        root.Controls.Add(statuses, 0, 2);

        _clients.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Client", DataPropertyName = nameof(ClientInfo.DisplayName), AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 55 });
        _clients.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Endpoint", DataPropertyName = nameof(ClientInfo.RemoteEndpoint), AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 65 });
        _clients.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Connected", DataPropertyName = nameof(ClientInfo.ConnectedAt), Width = 100,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "HH:mm:ss" }
        });
        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        body.Controls.Add(Group("Active connections", _clients), 0, 0);
        body.Controls.Add(Group("Latest submitted summary", _summary), 1, 0);
        root.Controls.Add(body, 0, 3);

        var reply = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2, AutoSize = true, Padding = new Padding(0, 8, 0, 0) };
        reply.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        reply.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        reply.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        var caption = Caption("Review feedback / notice (up to 2,000 characters)");
        reply.Controls.Add(caption, 0, 0);
        reply.SetColumnSpan(caption, 3);
        reply.Controls.Add(_feedback, 0, 1);
        reply.Controls.Add(_send, 1, 1);
        reply.Controls.Add(_broadcast, 2, 1);
        root.Controls.Add(reply, 0, 4);
        root.Controls.Add(new Label
        {
            AutoSize = true, Dock = DockStyle.Fill, Padding = new Padding(0, 7, 0, 7),
            Text = "Use a test account for classroom demonstrations. Submitted summaries are kept in this server session only."
        }, 0, 5);
        root.Controls.Add(Group("Network activity", _history), 0, 6);
        Controls.Add(root);
    }

    private void WireEvents()
    {
        _server.Log += message => PostToUi(() => AppendLog(message));
        _server.RunningChanged += running => PostToUi(() =>
        {
            _status.Text = running ? $"Listening on {_address.Text}:{_server.Port}" : "Stopped";
            UpdateControls();
        });
        _server.ClientsChanged += _ => PostToUi(() => ApplyClients(_server.GetClients()));
        _server.SummaryReceived += received => PostToUi(() =>
        {
            _summaries[received.ClientId] = received;
            if (SelectedClientId() == received.ClientId) ShowSelectedSummary();
            AppendLog($"Nutrition summary received from {received.Summary.DisplayName}: {received.Summary.MealsLogged} meals.");
        });

        _start.Click += async (_, _) => await BeginOperationAsync(async token =>
        {
            if (!IPAddress.TryParse(_address.Text.Trim(), out IPAddress? address))
                throw new ArgumentException("Enter a valid listen IP address, such as 127.0.0.1 for this computer or 0.0.0.0 for a classroom LAN.");
            await _server.StartAsync(address, (int)_port.Value, token);
            _status.Text = $"Listening on {address}:{_server.Port}";
        });
        _stop.Click += async (_, _) =>
        {
            _stopTask = StopServerAsync();
            await _stopTask;
        };
        _send.Click += async (_, _) => await BeginOperationAsync(async token =>
        {
            Guid id = SelectedClientId() ?? throw new InvalidOperationException("Select a connected client first.");
            string text = ValidatedFeedback();
            await _server.SendFeedbackAsync(id, text, token);
            AppendLog($"Feedback sent: {text}");
            _feedback.Clear();
        });
        _broadcast.Click += async (_, _) => await BeginOperationAsync(async token =>
        {
            string text = ValidatedFeedback();
            await _server.BroadcastAsync(text, token);
            AppendLog($"Broadcast finished; check the per-client results above. Notice: {text}");
            _feedback.Clear();
        });
        _clients.SelectionChanged += (_, _) => { ShowSelectedSummary(); UpdateControls(); };
        _feedback.TextChanged += (_, _) => UpdateControls();
        FormClosing += ClosingAsync;
    }

    private async Task BeginOperationAsync(Func<CancellationToken, Task> operation)
    {
        if (_busy || _closing || _stopping) return;
        _busy = true;
        _operationCancellation = CancellationTokenSource.CreateLinkedTokenSource(_lifetime.Token);
        UpdateControls();
        _activeOperation = RunOperationAsync(operation, _operationCancellation.Token);
        await _activeOperation;
    }

    private async Task RunOperationAsync(Func<CancellationToken, Task> operation, CancellationToken token)
    {
        try { await operation(token); }
        catch (OperationCanceledException) { if (!_closing) AppendLog("Operation cancelled."); }
        catch (SocketException ex) { ShowError("Network error", ex.Message); }
        catch (IOException ex) { ShowError("Connection interrupted", ex.Message); }
        catch (Exception ex) { ShowError("Operation failed", ex.Message); }
        finally
        {
            _operationCancellation?.Dispose();
            _operationCancellation = null;
            _busy = false;
            if (!_closing) UpdateControls();
        }
    }

    private async Task StopServerAsync()
    {
        if (_stopping || _closing) return;
        _stopping = true;
        _operationCancellation?.Cancel();
        UpdateControls();
        try
        {
            await _activeOperation;
            await _server.StopAsync();
            if (!_closing)
            {
                _status.Text = "Stopped — start again when ready";
                _summaries.Clear();
                ApplyClients(Array.Empty<ClientInfo>());
            }
        }
        catch (Exception ex) { ShowError("Stop failed", ex.Message); }
        finally { _stopping = false; if (!_closing) UpdateControls(); }
    }

    private void ApplyClients(IReadOnlyList<ClientInfo> clients)
    {
        Guid? selected = SelectedClientId();
        _clients.DataSource = clients.ToList();
        foreach (DataGridViewRow row in _clients.Rows)
            if (row.DataBoundItem is ClientInfo client && client.Id == selected) row.Selected = true;
        _count.Text = $"Connected clients: {clients.Count}";
        // Only active-client summaries remain visible. This also bounds storage.
        var active = clients.Select(c => c.Id).ToHashSet();
        foreach (Guid id in _summaries.Keys.Where(id => !active.Contains(id)).ToArray()) _summaries.Remove(id);
        ShowSelectedSummary();
        UpdateControls();
    }

    private Guid? SelectedClientId() => _clients.SelectedRows.Count > 0 &&
        _clients.SelectedRows[0].DataBoundItem is ClientInfo client ? client.Id : null;

    private void ShowSelectedSummary()
    {
        Guid? id = SelectedClientId();
        if (id == null || !_summaries.TryGetValue(id.Value, out ReceivedNutritionSummary? received))
        {
            _summary.Text = id == null ? "Select a connected client." : "This client has not submitted a nutrition summary yet.";
            return;
        }
        NutritionSummary s = received.Summary;
        _summary.Text = $"Client: {s.DisplayName}\r\n" +
            $"Period: {s.PeriodStart:d} to {s.PeriodEnd:d}\r\n" +
            $"Received: {received.ReceivedAt.ToLocalTime():g}\r\n\r\n" +
            $"Meals logged: {s.MealsLogged:N0}\r\n" +
            $"Days with meal records: {s.LoggedDays:N0}\r\n" +
            $"Total calories: {s.TotalCalories:N0} kcal\r\n" +
            $"Average per logged day: {s.AverageDailyCalories:N0} kcal\r\n" +
            $"Saved daily calorie goal: {s.CalorieGoal:N0} kcal\r\n" +
            $"Total water logged: {s.TotalWaterMl:N0} mL\r\n\r\n" +
            "Review the saved totals and send feedback using the field below. Days without meal records are excluded from the daily average.";
    }

    private string ValidatedFeedback()
    {
        string text = _feedback.Text.Trim();
        if (text.Length == 0) throw new ArgumentException("Enter feedback or a notice before sending.");
        if (text.Length > 2000) throw new ArgumentException("Use at most 2,000 characters.");
        return text;
    }

    private void UpdateControls()
    {
        bool available = !_closing && !_stopping;
        bool running = _server.IsRunning;
        _address.Enabled = _port.Enabled = available && !_busy && !running;
        _start.Enabled = available && !_busy && !running;
        _stop.Enabled = available && running;
        _feedback.Enabled = available && running && !_busy;
        bool hasText = !string.IsNullOrWhiteSpace(_feedback.Text);
        _send.Enabled = available && running && !_busy && hasText && SelectedClientId() != null;
        _broadcast.Enabled = available && running && !_busy && hasText && _clients.Rows.Count > 0;
    }

    private void ShowError(string title, string message)
    {
        Trace.TraceError($"{title}: {message}");
        if (_closing) return;
        AppendLog($"{title}: {message}");
        MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void AppendLog(string message)
    {
        if (_history.TextLength > 80_000)
        {
            _history.Select(0, 20_000);
            _history.SelectedText = string.Empty;
        }
        _history.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\n");
        _history.SelectionStart = _history.TextLength;
        _history.ScrollToCaret();
    }

    private void PostToUi(Action update)
    {
        if (_closing || IsDisposed || Disposing || !IsHandleCreated) return;
        if (InvokeRequired)
        {
            try { BeginInvoke(new Action(() => { if (!_closing && !IsDisposed && !Disposing) update(); })); }
            catch (InvalidOperationException ex)
            {
                // The window may have been disposed between the guard and BeginInvoke.
                Trace.TraceInformation($"Server UI update skipped during shutdown: {ex.Message}");
            }
        }
        else update();
    }

    private async void ClosingAsync(object? sender, FormClosingEventArgs e)
    {
        if (_allowClose) return;
        e.Cancel = true;
        if (_closing) return;
        _closing = true;
        UpdateControls();
        _lifetime.Cancel();
        _operationCancellation?.Cancel();
        try
        {
            await _activeOperation;
            await _stopTask;
            await _server.DisposeAsync();
        }
        catch (Exception ex)
        {
            Trace.TraceError($"Server shutdown error: {ex}");
            MessageBox.Show(this, "Server shutdown reported an error:\n" + ex.Message,
                "Shutdown", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            _lifetime.Dispose();
            _allowClose = true;
            Close();
        }
    }

    private static Label Caption(string text) => new() { Text = text, AutoSize = true, Margin = new Padding(3, 6, 8, 3) };
    private static Button MakeButton(string text) => new() { Text = text, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(8, 3, 8, 3) };
    private static GroupBox Group(string title, Control content)
    {
        var box = new GroupBox { Text = title, Dock = DockStyle.Fill, Padding = new Padding(9), Margin = new Padding(3, 6, 3, 3) };
        box.Controls.Add(content);
        return box;
    }
}
