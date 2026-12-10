using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.IO.Compression;
using System.Xml.Linq;
using NutriTrack;

// Deterministic, invented test records only. These do not seed or modify the user's SQL database.
string output = Path.Combine(Path.GetTempPath(), "NutriTrack-report-tests-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(output);
int passed = 0;
int skipped = 0;
void Check(bool condition, string description)
{
    if (!condition) throw new InvalidOperationException("FAIL: " + description);
    passed++;
    Console.WriteLine("PASS: " + description);
}
async Task ExpectCancelled(Func<Task> action)
{
    try { await action(); }
    catch (OperationCanceledException) { return; }
    throw new InvalidOperationException("Expected cooperative cancellation.");
}

try
{
    using DataSet data = Fixture(20_000);
    var from = new DateTime(2026, 1, 1);
    var export = new ReportExport(data, "=Test User يوسف", from, from.AddDays(6), from);
    var updates = new List<ReportProgress>();
    string csv = Path.Combine(output, "meals.csv");
    await export.SaveAsync(csv, 4, CancellationToken.None, new ImmediateProgress(updates.Add));
    string[] lines = await File.ReadAllLinesAsync(csv);
    Check(lines.Length == 20_001, "CSV contains the header and every meal record.");
    Check(lines[1].Contains("'@SUM(1,2)") && lines[1].Contains("'="), "CSV prevents user-entered formulas from being interpreted as spreadsheet formulas.");
    Check(lines[2].Contains("rice, \"\"special\"\" يوسف"), "CSV preserves quoted commas, quotation marks and UTF-8 names.");
    Check(updates.Last().Percent == 100 && updates.Zip(updates.Skip(1)).All(pair => pair.First.Percent <= pair.Second.Percent),
        "Export progress is monotonic and reaches 100 after committing the output.");

    string existing = Path.Combine(output, "keep-existing.csv");
    await File.WriteAllTextAsync(existing, "existing report must survive");
    using (var cancellation = new CancellationTokenSource())
    {
        bool requested = false;
        await ExpectCancelled(() => export.SaveAsync(existing, 4, cancellation.Token,
            new ImmediateProgress(update =>
            {
                if (!requested && update.Percent >= 20)
                {
                    requested = true;
                    cancellation.Cancel();
                }
            })));
        Check(requested && await File.ReadAllTextAsync(existing) == "existing report must survive",
            "Cancelling a running CSV export preserves an existing destination.");
        Check(!Directory.EnumerateFiles(output, "*.tmp").Any(), "Cancellation removes partially written temporary files.");
    }
    await export.SaveAsync(existing, 4, CancellationToken.None);
    Check(new FileInfo(existing).Length > 100, "The same report can be exported successfully after cancellation.");

    string neverCreated = Path.Combine(output, "pre-cancelled.csv");
    using (var cancellation = new CancellationTokenSource())
    {
        cancellation.Cancel();
        await ExpectCancelled(() => export.SaveAsync(neverCreated, 4, cancellation.Token));
        Check(!File.Exists(neverCreated), "An operation cancelled before starting creates no destination.");
    }

    string workbook = Path.Combine(output, "nutrition.xlsx");
    await Task.WhenAll(export.SaveAsync(workbook, 2, CancellationToken.None),
        export.SaveAsync(Path.Combine(output, "parallel.csv"), 4, CancellationToken.None));
    using (ZipArchive zip = ZipFile.OpenRead(workbook))
    {
        Check(zip.Entries.Count(entry => entry.FullName.StartsWith("xl/worksheets/sheet")) == 6,
            "XLSX contains all six report worksheets while another export runs independently.");
        using var input = zip.GetEntry("xl/worksheets/sheet4.xml").Open();
        XDocument sheet = XDocument.Load(input);
        XNamespace spreadsheet = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        Check(sheet.Descendants(spreadsheet + "row").Count() == 20_001,
            "XLSX includes every meal row and its header.");
        Check(!sheet.Descendants(spreadsheet + "f").Any() &&
              sheet.Descendants(spreadsheet + "t").Any(cell => cell.Value == "@SUM(1,2)"),
            "XLSX stores formula-like food names as literal text.");
    }

    string cancelledWorkbook = Path.Combine(output, "cancelled.xlsx");
    await File.WriteAllTextAsync(cancelledWorkbook, "previous workbook");
    using (var cancellation = new CancellationTokenSource())
    {
        bool requested = false;
        await ExpectCancelled(() => export.SaveAsync(cancelledWorkbook, 2, cancellation.Token,
            new ImmediateProgress(update =>
            {
                if (!requested && update.Message == "Compressing worksheet: Meals")
                {
                    requested = true;
                    cancellation.Cancel();
                }
            })));
        Check(requested && await File.ReadAllTextAsync(cancelledWorkbook) == "previous workbook",
            "Cancellation during XLSX serialization preserves the previous destination.");
        Check(!Directory.EnumerateFiles(output, "*.tmp").Any(), "Cancelled ZIP/XML output is disposed and removed.");
    }

    using (var cancellation = new CancellationTokenSource())
    {
        bool cancelled = false;
        try
        {
            _ = new ReportExport(data, "Test", from, from.AddDays(6), from, cancellation.Token,
                new ImmediateProgress(update => { if (update.Percent >= 10) cancellation.Cancel(); }));
        }
        catch (OperationCanceledException) { cancelled = true; }
        Check(cancelled, "Preparing a large immutable report snapshot supports cooperative cancellation.");
    }

    string missingDirectory = Path.Combine(output, "does-not-exist", "out.csv");
    bool failedSafely = false;
    try { await export.SaveAsync(missingDirectory, 4, CancellationToken.None); }
    catch (DirectoryNotFoundException) { failedSafely = true; }
    Check(failedSafely && !File.Exists(missingDirectory), "File errors propagate to the caller without leaving a completed-looking destination.");

    string committed = Path.Combine(output, "committed.csv");
    using (var cancellation = new CancellationTokenSource())
    {
        await export.SaveAsync(committed, 4, cancellation.Token,
            new ImmediateProgress(update => { if (update.Percent == 100) cancellation.Cancel(); }));
        Check(File.Exists(committed), "A cancellation arriving after the final file commit does not falsely report that the saved file was cancelled.");
    }
    // These checks execute the actual Windows GDI paths. They are explicitly skipped on
    // Linux/macOS rather than substituting mocks or claiming that visual exports passed.
    if (OperatingSystem.IsWindows())
    {
        using DataSet visualData = Fixture(8);
        var visualExport = new ReportExport(visualData, "<Visual & Test> يوسف", from, from.AddDays(6), from);
        string pdfPath = Path.Combine(output, "visual-report.pdf");
        string htmlPath = Path.Combine(output, "visual-report.html");
        string pngPath = Path.Combine(output, "visual-report.png");
        await visualExport.SaveAsync(pdfPath, 1, CancellationToken.None);
        await visualExport.SaveAsync(htmlPath, 3, CancellationToken.None);
        await visualExport.SaveAsync(pngPath, 5, CancellationToken.None);

        byte[] pdfBytes = await File.ReadAllBytesAsync(pdfPath);
        string pdfText = Encoding.Latin1.GetString(pdfBytes);
        Check(pdfBytes.Length > 1000 && pdfText.StartsWith("%PDF-1.4\n") && pdfText.EndsWith("%%EOF\n"),
            "Windows PDF rendering writes a complete PDF header, body and trailer.");
        Match pageCount = Regex.Match(pdfText, @"/Type /Pages /Count (\d+)");
        Check(pageCount.Success && int.Parse(pageCount.Groups[1].Value) >= 6 &&
              pdfText.Contains("/Subtype /Image") && pdfText.Contains("/Filter /DCTDecode"),
            "Windows PDF contains the six report sections and rendered page images.");

        string html = await File.ReadAllTextAsync(htmlPath);
        Check(html.Contains("&lt;Visual &amp; Test&gt;") && !html.Contains("<Visual & Test>") &&
              html.Contains("<h2>Meals</h2>") && html.Contains("Fixture meal 7") && html.Contains("Calories trend"),
            "Windows HTML includes report data and safely encoded user text.");
        Match inlineChart = Regex.Match(html, @"data:image/png;base64,([^']+)");
        bool inlineChartValid = false;
        if (inlineChart.Success)
        {
            using var chartStream = new MemoryStream(Convert.FromBase64String(inlineChart.Groups[1].Value));
            using Image chart = Image.FromStream(chartStream);
            inlineChartValid = chart.Width == 1200 && chart.Height == 380;
        }
        Check(inlineChartValid, "Windows HTML embeds a readable 1200 by 380 PNG chart.");

        byte[] pngBytes = await File.ReadAllBytesAsync(pngPath);
        using (Image png = Image.FromFile(pngPath))
            Check(pngBytes.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }) &&
                  png.Width == 1200 && png.Height == 380,
                "Windows PNG export has a valid PNG signature and the expected chart dimensions.");

        string cancelledPdf = Path.Combine(output, "cancelled-visual.pdf");
        await File.WriteAllTextAsync(cancelledPdf, "previous visual report");
        using (var cancellation = new CancellationTokenSource())
        {
            bool requested = false;
            await ExpectCancelled(() => visualExport.SaveAsync(cancelledPdf, 1, cancellation.Token,
                new ImmediateProgress(update =>
                {
                    if (!requested && update.Percent >= 25)
                    {
                        requested = true;
                        cancellation.Cancel();
                    }
                })));
            Check(requested && await File.ReadAllTextAsync(cancelledPdf) == "previous visual report",
                "Cancelling actual Windows PDF rendering preserves the previous destination.");
            Check(!Directory.EnumerateFiles(output, "*.tmp").Any(),
                "Cancelled Windows PDF rendering leaves no temporary export files.");
        }
    }
    else
    {
        skipped = 7;
        Console.WriteLine("SKIP: 7 Windows GDI checks (PDF, HTML, PNG and PDF cancellation); this OS cannot execute Windows GDI rendering.");
    }
    Console.WriteLine($"REPORT TESTS PASSED: {passed}; SKIPPED: {skipped}");
}
finally
{
    Directory.Delete(output, true);
}

static DataSet Fixture(int count)
{
    var data = new DataSet("Fixture");
    DataTable Add(string name, params (string Name, Type Type)[] fields)
    {
        var table = new DataTable(name);
        foreach (var field in fields) table.Columns.Add(field.Name, field.Type);
        data.Tables.Add(table);
        return table;
    }
    Add("Summary", ("MealsLogged", typeof(int)), ("TotalCalories", typeof(decimal)),
        ("AverageDailyCalories", typeof(decimal)), ("GoalDays", typeof(int)), ("LoggedDays", typeof(int)),
        ("CalorieGoal", typeof(int)), ("MaximumDailyCalories", typeof(decimal)), ("TotalProteinG", typeof(decimal)),
        ("TotalCarbsG", typeof(decimal)), ("TotalFatG", typeof(decimal)))
        .Rows.Add(count, count * 200m, count * 200m, 0, 1, 2000, count * 200m, count * 10m, count * 20m, count * 5m);
    Add("DailyCalories", ("MealDate", typeof(DateTime)), ("TotalCalories", typeof(decimal)))
        .Rows.Add(new DateTime(2026, 1, 1), count * 200m);
    Add("MealTypeDistribution", ("TypeName", typeof(string)), ("MealCount", typeof(int)), ("TotalCalories", typeof(decimal)))
        .Rows.Add("Breakfast", count, count * 200m);
    Add("WeightSummary", ("StartWeight", typeof(decimal)), ("CurrentWeight", typeof(decimal)), ("WeightEntries", typeof(int)))
        .Rows.Add(70m, 69.5m, 2);
    Add("WaterSummary", ("TotalWaterMl", typeof(long)), ("WaterEntries", typeof(int)), ("WaterDays", typeof(int)))
        .Rows.Add(2000L, 4, 1);
    DataTable meals = Add("MealDetails", ("MealDate", typeof(DateTime)), ("MealTime", typeof(TimeSpan)),
        ("TypeName", typeof(string)), ("FoodName", typeof(string)), ("Calories", typeof(decimal)),
        ("ProteinG", typeof(decimal)), ("CarbsG", typeof(decimal)), ("FatG", typeof(decimal)));
    for (int row = 0; row < count; row++)
        meals.Rows.Add(new DateTime(2026, 1, 1), TimeSpan.FromHours(8), "Breakfast",
            row == 0 ? "@SUM(1,2)" : row == 1 ? "rice, \"special\" يوسف" : "Fixture meal " + row,
            200m, 10m, 20m, 5m);
    Add("WeightDetails", ("RecordDate", typeof(DateTime)), ("WeightKg", typeof(decimal)))
        .Rows.Add(new DateTime(2026, 1, 1), 70m);
    Add("WaterDaily", ("LogDate", typeof(DateTime)), ("TotalWaterMl", typeof(long)), ("Entries", typeof(int)))
        .Rows.Add(new DateTime(2026, 1, 1), 2000L, 4);
    return data;
}

sealed class ImmediateProgress(Action<ReportProgress> update) : IProgress<ReportProgress>
{
    public void Report(ReportProgress value) => update(value);
}
