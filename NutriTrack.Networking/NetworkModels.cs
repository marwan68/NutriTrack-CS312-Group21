namespace NutriTrack.Networking;

/// <summary>A snapshot of an actual saved NutriTrack report; no credentials are transmitted.</summary>
public sealed record NutritionSummary(
    string DisplayName,
    DateTime PeriodStart,
    DateTime PeriodEnd,
    int MealsLogged,
    int LoggedDays,
    decimal TotalCalories,
    decimal AverageDailyCalories,
    decimal CalorieGoal,
    decimal TotalWaterMl)
{
    public void Validate()
    {
        NetworkValidation.DisplayName(DisplayName);
        if (PeriodStart.Date > PeriodEnd.Date)
            throw new ArgumentException("The report start date must be on or before its end date.");
        double days = (PeriodEnd.Date - PeriodStart.Date).TotalDays + 1;
        if (days > 36600)
            throw new ArgumentException("The report period is too large.");
        if (MealsLogged < 0 || LoggedDays < 0 || LoggedDays > days || LoggedDays > MealsLogged)
            throw new ArgumentException("The report meal and logged-day counts are invalid.");
        if (TotalCalories < 0 || AverageDailyCalories < 0 || TotalWaterMl < 0 || CalorieGoal <= 0)
            throw new ArgumentException("Report totals cannot be negative, and the calorie goal must be positive.");
        if (LoggedDays == 0 && (MealsLogged != 0 || TotalCalories != 0 || AverageDailyCalories != 0))
            throw new ArgumentException("A report with no logged meal days must have zero meal totals.");
        if (MealsLogged > 0 && LoggedDays == 0)
            throw new ArgumentException("A report containing meals must have at least one logged day.");
    }
}

public sealed record ClientInfo(Guid Id, string DisplayName, string RemoteEndpoint, DateTimeOffset ConnectedAt);

public sealed record ShareRecipient(Guid Id, string DisplayName)
{
    public override string ToString() => $"{DisplayName} ({Id.ToString("N")[..8]})";
}

public sealed record ReceivedNutritionSummary(Guid ClientId, NutritionSummary Summary, DateTimeOffset ReceivedAt);

public enum MessageKind
{
    Hello,
    Welcome,
    Summary,
    SummaryAccepted,
    Feedback,
    Notice,
    Error,
    RequestUsers,
    UserList,
    PrivateText,
    PrivateSummary,
    PrivateAccepted
}

/// <summary>One application message. TCP framing is handled separately by MessageFraming.</summary>
public sealed record NetworkMessage
{
    public int Version { get; init; } = 1;
    public MessageKind Kind { get; init; }
    public Guid RequestId { get; init; } = Guid.NewGuid();
    public Guid ClientId { get; init; }
    public Guid RecipientId { get; init; }
    public string SenderName { get; init; } = string.Empty;
    public ShareRecipient[]? Users { get; init; }
    public string Text { get; init; } = string.Empty;
    public NutritionSummary? Summary { get; init; }
    public DateTimeOffset SentAt { get; init; } = DateTimeOffset.UtcNow;
}

internal static class NetworkValidation
{
    internal static string DisplayName(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Trim().Length > 80 || value.Any(char.IsControl))
            throw new ArgumentException("Enter a display name with 1–80 characters and no control characters.");
        return value.Trim();
    }

    internal static string MessageText(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > 4096)
            throw new ArgumentException("Enter a message with 1–4096 characters.");
        return value.Trim();
    }

    internal static void Port(int value, bool allowAutomaticPort = false)
    {
        if (value < (allowAutomaticPort ? 0 : 1) || value > 65535)
            throw new ArgumentOutOfRangeException(nameof(value), "The port must be between 1 and 65535.");
    }
}
