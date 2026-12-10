#nullable enable
using System.Data;
using System.Diagnostics;
using System.Net.Sockets;
using Microsoft.Data.SqlClient;
using NutriTrack.Networking;

namespace NutriTrack;

/// <summary>
/// Shares a preview of the signed-in user's actual SQL report with the review desk.
/// The form captures session identity on the UI thread; no worker reads the mutable
/// TrackingData cache. Only immutable totals cross the TCP connection.
/// </summary>
public sealed class NutritionConnectForm : Form
{
    private readonly NutritionClient _client = new();
    private readonly CancellationTokenSource _lifetime = new();
    private readonly int _userId;
    private readonly TextBox _address = new() { Text = "127.0.0.1", Width = 155, MaxLength = 253 };
    private readonly NumericUpDown _port = new() { Minimum = 1, Maximum = 65535, Value = 5050, Width = 85 };
    private readonly TextBox _alias = new() { Width = 170, MaxLength = 64 };
    private readonly Button _connect = MakeButton("Connect");
    private readonly Button _disconnect = MakeButton("Disconnect");
    private readonly Label _connectionStatus = new() { AutoSize = true, Text = "Disconnected", Padding = new Padding(0, 6, 0, 6) };
    private readonly ComboBox _period = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
    private readonly Button _load = MakeButton("Load saved summary");
    private readonly Button _send = MakeButton("Send summary for review");
    private readonly ComboBox _recipient = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 235 };
    private readonly Button _refreshUsers = MakeButton("Refresh users");
    private readonly Button _shareSummary = MakeButton("Send summary to user");
    private readonly TextBox _privateText = new() { Width = 390, MaxLength = 2000, PlaceholderText = "Type a private message..." };
    private readonly Button _sendPrivate = MakeButton("Send message");
    private readonly Button _cancel = MakeButton("Cancel operation");
    private readonly Label _operationStatus = new() { AutoSize = true, Text = "Ready — load your saved summary to preview it.", Dock = DockStyle.Fill };
    private readonly ProgressBar _progress = new() { Dock = DockStyle.Fill, Maximum = 100, Height = 16, Visible = false };
    private readonly TextBox _preview = new()
    {
        Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical,
        BackColor = Color.White, Text = "No summary loaded. Select a period and click Load saved summary."
    };
    private readonly RichTextBox _messages = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, BackColor = Color.White,
        DetectUrls = false, BorderStyle = BorderStyle.FixedSingle
    };
    private NutritionSummary? _summary;
    private CancellationTokenSource? _operationCancellation;
    private Task _activeOperation = Task.CompletedTask;
    private Task _disconnectTask = Task.CompletedTask;
    private bool _busy;
    private bool _disconnecting;
    private volatile bool _closing;
    private bool _allowClose;
    private long _operationVersion;

    public NutritionConnectForm()
    {
        _userId = TrackingData.CurrentUserID;
        _alias.Text = string.IsNullOrWhiteSpace(TrackingData.CurrentUserName)
            ? "NutriTrack user" : TrackingData.CurrentUserName.Length > 64
                ? TrackingData.CurrentUserName[..64] : TrackingData.CurrentUserName;
        Text = "NutriTrack — Nutrition Connect";
        ClientSize = new Size(1080, 700);
        MinimumSize = new Size(940, 640);
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(244, 248, 243);
        ForeColor = Color.FromArgb(32, 57, 43);
        _period.Items.AddRange(new object[] { "Last 7 days", "Last 30 days", "Last 90 days" });
        _period.SelectedIndex = 1;
        BuildLayout();
        WireEvents();
        UpdateControls();
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 1, RowCount = 10 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.Controls.Add(new Label
        {
            Text = "Nutrition Connect", AutoSize = true, Font = new Font(Font.FontFamily, 19, FontStyle.Bold),
            Padding = new Padding(0, 0, 0, 10)
        }, 0, 0);
        var connection = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
        connection.Controls.AddRange(new Control[]
        {
            Caption("Server"), _address, Caption("Port"), _port, Caption("Display name"), _alias, _connect, _disconnect
        });
        root.Controls.Add(connection, 0, 1);
        root.Controls.Add(_connectionStatus, 0, 2);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
        actions.Controls.AddRange(new Control[] { Caption("Report period"), _period, _load, _send, _cancel });
        root.Controls.Add(actions, 0, 3);
        _operationStatus.Padding = new Padding(0, 8, 0, 6);
        root.Controls.Add(_operationStatus, 0, 4);
        root.Controls.Add(_progress, 0, 5);
        var sharing = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
        sharing.Controls.AddRange(new Control[] { Caption("Send to user"), _recipient, _refreshUsers, _shareSummary });
        root.Controls.Add(sharing, 0, 6);
        var chat = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
        chat.Controls.AddRange(new Control[] { Caption("Private message"), _privateText, _sendPrivate });
        root.Controls.Add(chat, 0, 7);
        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 47));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 53));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        body.Controls.Add(Group("Summary preview — saved database records", _preview), 0, 0);
        body.Controls.Add(Group("Private messages, shared summaries and server replies", _messages), 1, 0);
        root.Controls.Add(body, 0, 8);
        root.Controls.Add(new Label
        {
            AutoSize = true, Dock = DockStyle.Fill, Padding = new Padding(0, 9, 0, 0),
            Text = "Summary sharing sends only the displayed totals and display name. Private messages send the text you type. " +
                "Use test data: this classroom TCP connection is not encrypted or authenticated."
        }, 0, 9);
        Controls.Add(root);
    }

    private void WireEvents()
    {
        _client.Log += message => PostToUi(() => AppendMessage(message));
        _client.ConnectionChanged += _ => PostToUi(() =>
        {
            // Read the current state: older callbacks may be queued while the
            // connection is rapidly stopping/reconnecting.
            _connectionStatus.Text = _client.IsConnected
                ? $"Connected to {_address.Text.Trim()}:{(int)_port.Value}"
                : "Disconnected — you can connect again";
            if (!_client.IsConnected) _recipient.Items.Clear();
            UpdateControls();
        });
        _client.MessageReceived += message => PostToUi(() => ReceiveMessage(message));
        _connect.Click += async (_, _) => await BeginOperationAsync("Connecting...", async token =>
        {
            EnsureCurrentUser();
            _recipient.Items.Clear();
            string host = _address.Text.Trim();
            if (host.Length == 0) throw new ArgumentException("Enter the server address, such as 127.0.0.1.");
            string alias = ValidatedAlias();
            await _client.ConnectAsync(host, (int)_port.Value, alias, token);
            if (!_client.IsConnected)
                throw new IOException("The server closed the connection during setup. You can connect again.");
            _connectionStatus.Text = $"Connected to {host}:{(int)_port.Value}";
            _operationStatus.Text = "Connected — load a summary or select another user.";
            await _client.RequestUsersAsync(token);
        });
        _disconnect.Click += async (_, _) =>
        {
            _disconnectTask = DisconnectAsync();
            await _disconnectTask;
        };
        _load.Click += async (_, _) => await LoadSummaryAsync();
        _send.Click += async (_, _) => await BeginOperationAsync("Sending nutrition summary...", async token =>
        {
            EnsureCurrentUser();
            NutritionSummary snapshot = _summary ?? throw new InvalidOperationException("Load a saved summary first.");
            if (!_client.IsConnected) throw new InvalidOperationException("Connect to the server before sending.");
            await _client.SendSummaryAsync(snapshot, token);
            if (_operationStatus.Text == "Sending nutrition summary...")
                _operationStatus.Text = "Summary transmitted. Server acknowledgements and feedback appear in the history.";
        });
        _recipient.SelectedIndexChanged += (_, _) => UpdateControls();
        _privateText.TextChanged += (_, _) => UpdateControls();
        _refreshUsers.Click += async (_, _) => await BeginOperationAsync("Refreshing users...", async token =>
        {
            EnsureCurrentUser();
            await _client.RequestUsersAsync(token);
            if (_operationStatus.Text == "Refreshing users...") _operationStatus.Text = "User list requested.";
        });
        _shareSummary.Click += async (_, _) => await BeginOperationAsync("Sharing nutrition summary...", async token =>
        {
            EnsureCurrentUser();
            var recipient = SelectedRecipient();
            var summary = _summary ?? throw new InvalidOperationException("Load a saved summary first.");
            await _client.SendPrivateSummaryAsync(recipient.Id, summary, token);
            if (_operationStatus.Text == "Sharing nutrition summary...") _operationStatus.Text = "Summary sent to server for forwarding.";
        });
        _sendPrivate.Click += async (_, _) => await BeginOperationAsync("Sending private message...", async token =>
        {
            EnsureCurrentUser();
            var recipient = SelectedRecipient();
            string text = _privateText.Text.Trim();
            await _client.SendPrivateTextAsync(recipient.Id, text, token);
            AppendMessage($"To {recipient.DisplayName} (submitted): {text}");
            _privateText.Clear();
            if (_operationStatus.Text == "Sending private message...") _operationStatus.Text = "Message sent to server for forwarding.";
        });
        _cancel.Click += (_, _) =>
        {
            _operationCancellation?.Cancel();
            _cancel.Enabled = false;
            _operationStatus.Text = "Cancelling...";
        };
        _period.SelectedIndexChanged += (_, _) => InvalidateSummary();
        _alias.TextChanged += (_, _) => InvalidateSummary();
        FormClosing += ClosingAsync;
    }

    private async Task LoadSummaryAsync()
    {
        // These values are captured on the UI thread before any await.
        int days = _period.SelectedIndex == 0 ? 7 : _period.SelectedIndex == 2 ? 90 : 30;
        DateTime end = DateTime.Today;
        string alias = _alias.Text.Trim();
        long version = _operationVersion + 1;
        var progress = new Progress<ReportProgress>(item =>
        {
            if (_closing || !_busy || version != _operationVersion) return;
            _operationStatus.Text = item.Message;
            if (item.Percent is int percent)
            {
                _progress.Style = ProgressBarStyle.Continuous;
                _progress.Value = Math.Clamp(percent, 0, 100);
            }
            else _progress.Style = ProgressBarStyle.Marquee;
        });
        await BeginOperationAsync("Loading saved nutrition records...", async token =>
        {
            EnsureCurrentUser();
            ValidatedAlias();
            using DataSet report = await NutriTrackRepository.GetReportDataAsync(_userId, days, end, token, progress);
            token.ThrowIfCancellationRequested();
            EnsureCurrentUser();
            DataRow totals = report.Tables["Summary"]!.Rows[0];
            DataRow water = report.Tables["WaterSummary"]!.Rows[0];
            _summary = new NutritionSummary(alias, end.AddDays(1 - days), end,
                Convert.ToInt32(totals["MealsLogged"]), Convert.ToInt32(totals["LoggedDays"]),
                Convert.ToDecimal(totals["TotalCalories"]), Convert.ToDecimal(totals["AverageDailyCalories"]),
                Convert.ToDecimal(totals["CalorieGoal"]), Convert.ToDecimal(water["TotalWaterMl"]));
            ShowSummary(_summary);
            _operationStatus.Text = "Summary loaded — review the totals, then send when connected.";
        });
    }

    private void ShowSummary(NutritionSummary summary)
    {
        _preview.Text = FormatSummary(summary) + "\r\n\r\n" +
            "The average uses days with meal records. These are saved totals, not an estimate of unlogged meals. " +
            "Load again after changing your records.";
    }

    private static string FormatSummary(NutritionSummary summary) => $"Display name: {summary.DisplayName}\r\n" +
            $"Period: {summary.PeriodStart:d} to {summary.PeriodEnd:d}\r\n\r\n" +
            $"Meals logged: {summary.MealsLogged:N0}\r\n" +
            $"Days with meal records: {summary.LoggedDays:N0}\r\n" +
            $"Total calories: {summary.TotalCalories:N0} kcal\r\n" +
            $"Average per logged day: {summary.AverageDailyCalories:N0} kcal\r\n" +
            $"Saved daily calorie goal: {summary.CalorieGoal:N0} kcal\r\n" +
            $"Total water logged: {summary.TotalWaterMl:N0} mL";

    private void ReceiveMessage(NetworkMessage message)
    {
        if (message.Kind == MessageKind.UserList)
        {
            if (!_client.IsConnected || message.ClientId != _client.ClientId) return;
            Guid? previous = (_recipient.SelectedItem as ShareRecipient)?.Id;
            _recipient.Items.Clear();
            foreach (ShareRecipient user in message.Users ?? Array.Empty<ShareRecipient>()) _recipient.Items.Add(user);
            // Do not silently switch the recipient if the previous connection disappeared.
            for (int i = 0; i < _recipient.Items.Count; i++)
                if (_recipient.Items[i] is ShareRecipient item && item.Id == previous)
                {
                    _recipient.SelectedIndex = i;
                    break;
                }
            _operationStatus.Text = _recipient.Items.Count == 0
                ? "No other users connected. Refresh after another user connects."
                : $"{_recipient.Items.Count} other user(s) available — choose a recipient.";
            UpdateControls();
            return;
        }
        if (message.Kind is MessageKind.PrivateText or MessageKind.PrivateSummary)
        {
            if (!_client.IsConnected || message.RecipientId != _client.ClientId) return;
            if (message.Kind == MessageKind.PrivateSummary && message.Summary is not null)
                AppendMessage($"Shared summary from {message.SenderName}:\n{FormatSummary(message.Summary)}");
            else if (message.Kind == MessageKind.PrivateText)
                AppendMessage($"Private message from {message.SenderName}: {message.Text}");
            _operationStatus.Text = $"New private data from {message.SenderName}.";
            return;
        }
        string label = message.Kind switch
        {
            MessageKind.Welcome => "Server welcome",
            MessageKind.SummaryAccepted => "Summary accepted",
            MessageKind.Feedback => "Review feedback",
            MessageKind.Notice => "Server notice",
            MessageKind.Error => "Server error",
            MessageKind.PrivateAccepted => "Private send confirmation",
            _ => "Server message"
        };
        AppendMessage($"{label}: {message.Text}");
        if (message.Kind == MessageKind.SummaryAccepted)
            _operationStatus.Text = "Server acknowledged the summary. You can send another summary on this connection.";
        else if (message.Kind == MessageKind.PrivateAccepted)
            _operationStatus.Text = message.Text;
        else if (message.Kind == MessageKind.Feedback)
            _operationStatus.Text = "New review feedback received.";
        else if (message.Kind == MessageKind.Error)
            _operationStatus.Text = "The server reported an error; see the response history.";
    }

    private async Task BeginOperationAsync(string status, Func<CancellationToken, Task> operation)
    {
        if (_busy || _closing || _disconnecting) return;
        _busy = true;
        _operationVersion++;
        _operationCancellation = CancellationTokenSource.CreateLinkedTokenSource(_lifetime.Token);
        _operationStatus.Text = status;
        _progress.Visible = true;
        _progress.Style = ProgressBarStyle.Marquee;
        UpdateControls();
        _activeOperation = RunOperationAsync(operation, _operationCancellation.Token);
        await _activeOperation;
    }

    private async Task RunOperationAsync(Func<CancellationToken, Task> operation, CancellationToken token)
    {
        try { await operation(token); }
        catch (OperationCanceledException)
        {
            if (!_closing) _operationStatus.Text = "Cancelled — you can start the operation again.";
        }
        catch (SqlException ex) { ShowError("Database error", DatabaseErrors.Describe(ex)); }
        catch (SocketException ex) { ShowError("Connection failed", ex.Message); }
        catch (IOException ex) { ShowError("Network error", ex.Message); }
        catch (Exception ex) { ShowError("Operation failed", ex.Message); }
        finally
        {
            _operationCancellation?.Dispose();
            _operationCancellation = null;
            _busy = false;
            if (!_closing)
            {
                _progress.Visible = false;
                UpdateControls();
            }
        }
    }

    private async Task DisconnectAsync()
    {
        if (_disconnecting || _closing) return;
        _disconnecting = true;
        _operationCancellation?.Cancel();
        UpdateControls();
        try
        {
            await _activeOperation;
            await _client.DisconnectAsync();
            if (!_closing)
            {
                _connectionStatus.Text = "Disconnected — you can connect again";
                _operationStatus.Text = "Disconnected safely.";
            }
        }
        catch (Exception ex) { ShowError("Disconnect failed", ex.Message); }
        finally { _disconnecting = false; if (!_closing) UpdateControls(); }
    }

    private void InvalidateSummary()
    {
        _summary = null;
        _preview.Text = "Load saved summary to preview records for the selected period and display name.";
        UpdateControls();
    }

    private void EnsureCurrentUser()
    {
        if (_userId <= 0 || TrackingData.CurrentUserID != _userId)
            throw new InvalidOperationException("Your signed-in session has changed. Close Nutrition Connect and open it again after logging in.");
    }

    private string ValidatedAlias()
    {
        string alias = _alias.Text.Trim();
        if (alias.Length == 0 || alias.Length > 64)
            throw new ArgumentException("Enter a display name containing 1 to 64 characters.");
        return alias;
    }

    private ShareRecipient SelectedRecipient() => _recipient.SelectedItem as ShareRecipient
        ?? throw new InvalidOperationException("Refresh users and select a recipient first.");

    private void UpdateControls()
    {
        bool available = !_closing && !_disconnecting;
        bool connected = _client.IsConnected;
        _address.Enabled = _port.Enabled = _alias.Enabled = available && !_busy && !connected;
        _connect.Enabled = available && !_busy && !connected;
        _disconnect.Enabled = available && (connected || _busy);
        _period.Enabled = available && !_busy;
        _load.Enabled = available && !_busy;
        _send.Enabled = available && !_busy && connected && _summary != null;
        bool canShare = available && !_busy && connected;
        _refreshUsers.Enabled = _recipient.Enabled = _privateText.Enabled = canShare;
        _shareSummary.Enabled = canShare && _recipient.SelectedItem is ShareRecipient && _summary != null;
        _sendPrivate.Enabled = canShare && _recipient.SelectedItem is ShareRecipient && !string.IsNullOrWhiteSpace(_privateText.Text);
        _cancel.Enabled = available && _busy && !(_operationCancellation?.IsCancellationRequested ?? true);
    }

    private void ShowError(string title, string message)
    {
        Trace.TraceError($"{title}: {message}");
        if (_closing) return;
        _operationStatus.Text = $"Failed — {message}";
        AppendMessage($"{title}: {message}");
        MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void AppendMessage(string message)
    {
        if (_messages.TextLength > 80_000)
        {
            _messages.Select(0, 20_000);
            _messages.SelectedText = string.Empty;
        }
        _messages.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\n");
        _messages.SelectionStart = _messages.TextLength;
        _messages.ScrollToCaret();
    }

    private void PostToUi(Action update)
    {
        if (_closing || IsDisposed || Disposing || !IsHandleCreated) return;
        if (InvokeRequired)
        {
            try { BeginInvoke(new Action(() => { if (!_closing && !IsDisposed && !Disposing) update(); })); }
            catch (InvalidOperationException ex)
            {
                // Closing can destroy the handle immediately after the check.
                Trace.TraceInformation($"Client UI update skipped during shutdown: {ex.Message}");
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
            await _disconnectTask;
            await _client.DisposeAsync();
        }
        catch (Exception ex)
        {
            Trace.TraceError($"Client shutdown error: {ex}");
            MessageBox.Show(this, "Connection shutdown reported an error:\n" + ex.Message,
                "Shutdown", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            _lifetime.Dispose();
            _allowClose = true;
            Close();
        }
    }

    private static Label Caption(string text) => new() { Text = text, AutoSize = true, Margin = new Padding(3, 6, 7, 3) };
    private static Button MakeButton(string text) => new() { Text = text, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(8, 3, 8, 3) };
    private static GroupBox Group(string title, Control content)
    {
        var box = new GroupBox { Text = title, Dock = DockStyle.Fill, Padding = new Padding(9), Margin = new Padding(3, 6, 3, 3) };
        box.Controls.Add(content);
        return box;
    }
}
