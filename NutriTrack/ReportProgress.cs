namespace NutriTrack
{
    // A null percentage means work is active but its total size is not yet known.
    // Numeric percentages count real completed rows or processing steps.
    internal sealed record ReportProgress(int? Percent, string Message);
}
