using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace NutriTrack
{
    internal sealed class ReportExport
    {
        private sealed record Section(string Name, string[] Headers, List<object[]> Rows);
        private readonly List<Section> sections = new List<Section>();
        private readonly string user;
        private readonly DateTime from, to, generated;
        private readonly decimal goal;
        private readonly (DateTime Date, double Value)[] daily;
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        internal ReportExport(DataSet data, string userName, DateTime start, DateTime end, DateTime created,
            CancellationToken cancellationToken = default, IProgress<ReportProgress> progress = null)
        {
            cancellationToken.ThrowIfCancellationRequested();
            string[] detailNames = { "DailyCalories", "MealTypeDistribution", "MealDetails", "WeightDetails", "WaterDaily" };
            var snapshotWork = new ExportWork(detailNames.Sum(name => data.Tables[name].Rows.Count) + 1,
                cancellationToken, progress);
            user = userName ?? "NutriTrack user"; from = start; to = end; generated = created;
            DataRow s = data.Tables["Summary"].Rows[0];
            DataRow w = data.Tables["WeightSummary"].Rows[0];
            DataRow water = data.Tables["WaterSummary"].Rows[0];
            goal = Convert.ToDecimal(s["CalorieGoal"]);
            daily = ReportTrend.Read(data.Tables["DailyCalories"]);
            int logged = Convert.ToInt32(s["LoggedDays"]), met = Convert.ToInt32(s["GoalDays"]);
            int waterDays = Convert.ToInt32(water["WaterDays"]);
            int weightEntries = Convert.ToInt32(w["WeightEntries"]);
            decimal totalWater = Convert.ToDecimal(water["TotalWaterMl"]);
            var categories = data.Tables["MealTypeDistribution"];
            object avg = logged > 0 ? s["AverageDailyCalories"] : "Not recorded";
            object change = weightEntries >= 2 && !w.IsNull("StartWeight") && !w.IsNull("CurrentWeight")
                ? Convert.ToDecimal(w["CurrentWeight"]) - Convert.ToDecimal(w["StartWeight"]) : "Not enough records";
            sections.Add(new Section("Summary", new[] { "Metric", "Value" }, new List<object[]>
            {
                new object[] {"User", user}, new object[] {"From", from}, new object[] {"To", to},
                new object[] {"Generated", generated.ToString("yyyy-MM-dd HH:mm:ss")},
                new object[] {"Calorie goal (kcal)", goal}, new object[] {"Meals logged", s["MealsLogged"]},
                new object[] {"Logged meal days", logged}, new object[] {"Calendar days", (to - from).Days + 1},
                new object[] {"Total calories (kcal)", s["TotalCalories"]},
                new object[] {"Average calories per logged day (kcal)", avg},
                new object[] {"Days at or below current goal", met},
                new object[] {"Goal days (%) of logged days", logged > 0 ? (object)Math.Round(100m * met / logged, 2) : "Not recorded"},
                new object[] {"Highest daily calories (kcal)", logged > 0 ? s["MaximumDailyCalories"] : "Not recorded"},
                new object[] {"Total protein (g)", s["TotalProteinG"]}, new object[] {"Total carbs (g)", s["TotalCarbsG"]},
                new object[] {"Total fat (g)", s["TotalFatG"]},
                new object[] {"Most logged meal type", categories.Rows.Count > 0 ? categories.Rows[0]["TypeName"] : "Not recorded"},
                new object[] {"Weight entries", weightEntries}, new object[] {"Starting weight (kg)", w["StartWeight"]},
                new object[] {"Latest weight (kg)", w["CurrentWeight"]}, new object[] {"Weight change (kg)", change},
                new object[] {"Water logged (mL)", totalWater}, new object[] {"Water logging days", waterDays},
                new object[] {"Average water per logged day (mL)", waterDays > 0 ? (object)Math.Round(totalWater/waterDays, 2) : "Not recorded"}
            }));
            snapshotWork.Step("Prepared report summary");
            Add(snapshotWork, "Daily Calories", data.Tables["DailyCalories"], new[]{"MealDate","TotalCalories"}, new[]{"Date","Calories (kcal)"});
            Add(snapshotWork, "Meal Categories", categories, new[]{"TypeName","MealCount","TotalCalories"}, new[]{"Meal type","Meals","Calories (kcal)"});
            Add(snapshotWork, "Meals", data.Tables["MealDetails"], new[]{"MealDate","MealTime","TypeName","FoodName","Calories","ProteinG","CarbsG","FatG"}, new[]{"Date","Time","Type","Food name","Calories","Protein (g)","Carbs (g)","Fat (g)"});
            Add(snapshotWork, "Weight Records", data.Tables["WeightDetails"], new[]{"RecordDate","WeightKg"}, new[]{"Date","Weight (kg)"});
            Add(snapshotWork, "Daily Water", data.Tables["WaterDaily"], new[]{"LogDate","TotalWaterMl","Entries"}, new[]{"Date","Water (mL)","Entries"});
        }
        private void Add(ExportWork work, string name, DataTable table, string[] fields, string[] headers)
        {
            // Copy scalar values into a private snapshot before any export starts.
            // No UI-owned DataTable or mutable session collection escapes into the worker.
            var rows = new List<object[]>(table.Rows.Count);
            foreach (DataRow source in table.Rows)
            {
                work.Check();
                var row = new object[fields.Length];
                for (int column = 0; column < fields.Length; column++) row[column] = source[fields[column]];
                rows.Add(row);
                work.Step("Preparing " + name);
            }
            sections.Add(new Section(name, headers, rows));
        }
        private static bool Numeric(object v) => v is byte or short or int or long or float or double or decimal;
        private static string Text(object v) => v == null || v == DBNull.Value ? "" : v switch
        {
            DateTime date => date.ToString("yyyy-MM-dd", Inv),
            TimeSpan time => time.ToString(@"hh\:mm", Inv),
            decimal number => number.ToString("0.##", Inv),
            _ => Convert.ToString(v, Inv) ?? ""
        };
        private static string CleanXml(string s)
        {
            // Keep Unicode, including valid surrogate pairs; remove invalid XML controls.
            var result = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (char.IsHighSurrogate(c) && i + 1 < s.Length && char.IsLowSurrogate(s[i+1]))
                { result.Append(c).Append(s[++i]); }
                else if (XmlConvert.IsXmlChar(c)) result.Append(c);
            }
            return result.ToString();
        }
        /// <summary>
        /// Formatting, image drawing, compression and local file writes run on a worker.
        /// Every data-row loop observes cancellation; Progress&lt;T&gt; returns updates to the UI.
        /// </summary>
        internal Task SaveAsync(string path, int format, CancellationToken cancellationToken,
            IProgress<ReportProgress> progress = null) =>
            Task.Run(() => Save(path, format, cancellationToken, progress), cancellationToken);

        internal void Save(string path, int format, CancellationToken cancellationToken = default,
            IProgress<ReportProgress> progress = null)
        {
            cancellationToken.ThrowIfCancellationRequested();
            int rowCount = sections.Sum(section => section.Rows.Count);
            int totalSteps = format switch
            {
                1 => rowCount + sections.Count + 4,
                2 => rowCount + sections.Count + 3,
                3 => rowCount + sections.Count + 4,
                4 => sections.Single(section => section.Name == "Meals").Rows.Count + 3,
                5 => 3,
                _ => throw new ArgumentOutOfRangeException(nameof(format))
            };
            var work = new ExportWork(totalSteps, cancellationToken, progress);
            string destination = Path.GetFullPath(path);
            // A sibling temporary file keeps an existing destination intact on cancel/error.
            string temp = Path.Combine(Path.GetDirectoryName(destination), Guid.NewGuid().ToString("N") + ".tmp");
            Exception operationError = null;
            try
            {
                work.Step("Preparing export");
                switch (format)
                {
                    case 1: SavePdf(temp, work); break;
                    case 2: SaveExcel(temp, work); break;
                    case 3: SaveHtml(temp, work); break;
                    case 4: SaveCsv(temp, work); break;
                    case 5:
                        work.Check();
                        using (Bitmap image = ChartImage())
                        {
                            work.Check();
                            image.Save(temp, ImageFormat.Png);
                        }
                        work.Step("Encoded calories chart");
                        break;
                }
                work.Check();
                File.Move(temp, destination, true);
                work.Complete("Completed: " + Path.GetFileName(destination));
            }
            catch (Exception ex)
            {
                operationError = ex;
                throw;
            }
            finally
            {
                if (File.Exists(temp))
                {
                    try { File.Delete(temp); }
                    catch (Exception cleanupError) when (operationError != null)
                    {
                        throw new AggregateException("The report operation ended, but its temporary file could not be removed.",
                            operationError, cleanupError);
                    }
                }
            }
        }

        // Each unit is a real row or completed formatting/file step. Notifications are
        // limited to percentage changes so large reports do not flood the UI message queue.
        private sealed class ExportWork
        {
            private readonly int total;
            private readonly CancellationToken token;
            private readonly IProgress<ReportProgress> progress;
            private int completed;
            private int lastPercent = -1;

            internal ExportWork(int total, CancellationToken token, IProgress<ReportProgress> progress)
            {
                this.total = Math.Max(1, total);
                this.token = token;
                this.progress = progress;
            }
            internal void Check() => token.ThrowIfCancellationRequested();
            internal void Step(string message)
            {
                Check();
                completed++;
                int percentage = (int)Math.Min(100L, 100L * completed / total);
                if (percentage == lastPercent) return;
                lastPercent = percentage;
                progress?.Report(new ReportProgress(percentage,
                    $"{message} — {percentage}% ({Math.Min(completed, total):N0}/{total:N0} steps)"));
            }
            internal void Complete(string message)
            {
                // The destination has been committed. A late cancellation cannot undo it.
                completed = total;
                lastPercent = 100;
                progress?.Report(new ReportProgress(100, message));
            }
            internal void Activity(string message)
            {
                Check();
                progress?.Report(new ReportProgress(Math.Max(0, lastPercent), message));
            }
        }

        // XML serialization/compression can itself be lengthy after building worksheet
        // rows. Check cancellation for each output block as well as each row.
        private sealed class CancellationWriteStream : Stream
        {
            private readonly Stream inner;
            private readonly ExportWork work;
            internal CancellationWriteStream(Stream inner, ExportWork work) { this.inner = inner; this.work = work; }
            public override bool CanRead => false;
            public override bool CanSeek => false;
            public override bool CanWrite => true;
            public override long Length => throw new NotSupportedException();
            public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
            public override void Flush() { work.Check(); inner.Flush(); }
            public override void Write(byte[] buffer, int offset, int count) { work.Check(); inner.Write(buffer, offset, count); }
            public override void Write(ReadOnlySpan<byte> buffer) { work.Check(); inner.Write(buffer); }
            public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
            public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
            public override void SetLength(long value) => throw new NotSupportedException();
            protected override void Dispose(bool disposing) { if (disposing) inner.Dispose(); base.Dispose(disposing); }
        }

        private Bitmap ChartImage()
        {
            var image = new Bitmap(1200, 380);
            using Graphics g = Graphics.FromImage(image);
            g.Clear(Color.White);
            ReportTrend.Draw(g, new RectangleF(5, 5, 1190, 370), from, to, daily, goal);
            return image;
        }
        private static string Csv(object value)
        {
            string text = Text(value);
            // Excel must treat user-entered food/name strings as text, not formulas.
            if (!Numeric(value) && text.Length > 0 && ("=+-@".Contains(text.TrimStart().FirstOrDefault()) || char.IsControl(text[0])))
                text = "'" + text;
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }
        private void SaveCsv(string path, ExportWork work)
        {
            using var writer = new StreamWriter(path, false, new UTF8Encoding(true));
            // Keep the meal-detail CSV as a flat, importable table; summary is available in PDF/Excel/HTML.
            Section meals = sections.Single(s => s.Name == "Meals");
            writer.WriteLine(string.Join(",", new[]{"User","From","To"}.Concat(meals.Headers).Select(Csv)));
            work.Step("Wrote meal-detail header");
            foreach (object[] row in meals.Rows)
            {
                work.Check();
                writer.WriteLine(string.Join(",", new object[]{user,from,to}.Concat(row).Select(Csv)));
                work.Step("Writing meal details");
            }
        }
        private static string H(object v) => WebUtility.HtmlEncode(Text(v));
        private void SaveHtml(string path, ExportWork work)
        {
            using var writer = new StreamWriter(path, false, new UTF8Encoding(false));
            writer.WriteLine("<!doctype html><html lang='en'><meta charset='utf-8'><meta name='viewport' content='width=device-width, initial-scale=1'><title>NutriTrack Report</title><style>body{font:15px Segoe UI,Arial,sans-serif;color:#20372b;max-width:1100px;margin:32px auto;padding:0 24px}header{background:#2e5e3e;color:white;padding:24px;border-radius:10px}h1,h2{margin:0 0 12px}section{margin:24px 0}table{border-collapse:collapse;width:100%;table-layout:auto}th,td{padding:9px;border-bottom:1px solid #d9e4d9;text-align:left;overflow-wrap:anywhere}th{background:#eaf2e7}tbody tr:nth-child(even){background:#f7faf6}img{max-width:100%;height:auto}p.note{color:#52655a}@media print{body{max-width:none;margin:0;padding:0}thead{display:table-header-group}tr{break-inside:avoid}h2{break-after:avoid}img{break-inside:avoid}header{color:#20372b;background:white} }</style><body>");
            writer.WriteLine($"<header><h1>NutriTrack | Health Summary</h1><div>{H(user)} &middot; {H(from)} to {H(to)}</div><small>Generated {H(generated.ToString("yyyy-MM-dd HH:mm:ss"))}</small></header>");
            work.Check();
            using (Bitmap image = ChartImage()) using (var stream = new MemoryStream())
            {
                image.Save(stream, ImageFormat.Png);
                writer.WriteLine("<section><h2>Calories trend</h2><img alt='Daily calories and current goal; exact values in Daily Calories table' src='data:image/png;base64," + Convert.ToBase64String(stream.ToArray()) + "'><p class='note'>Unlogged days are missing, not zero. The dashed line is the current calorie goal. Averages and goal percentages use logged days only.</p></section>");
            }
            work.Step("Encoded report chart");
            foreach (var s in sections)
            {
                work.Check();
                writer.WriteLine($"<section><h2>{H(s.Name)}</h2><table><thead><tr>{string.Concat(s.Headers.Select(h => "<th scope='col'>" + H(h) + "</th>"))}</tr></thead><tbody>");
                if (s.Rows.Count == 0) writer.WriteLine($"<tr><td colspan='{s.Headers.Length}'>No records in this period.</td></tr>");
                foreach (var row in s.Rows)
                {
                    work.Check();
                    writer.WriteLine("<tr>" + string.Concat(row.Select(v => "<td>" + H(v) + "</td>")) + "</tr>");
                    work.Step("Writing " + s.Name);
                }
                writer.WriteLine("</tbody></table></section>");
                work.Step("Completed " + s.Name);
            }
            writer.WriteLine("</body></html>");
            work.Step("Completed HTML document");
        }
        private void SaveExcel(string path, ExportWork work)
        {
            // Native OOXML workbook, using built-in ZIP/XML only; no Office installation required.
            XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
            XNamespace rel = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
            XNamespace pkg = "http://schemas.openxmlformats.org/package/2006/relationships";
            XNamespace ct = "http://schemas.openxmlformats.org/package/2006/content-types";
            using var archive = ZipFile.Open(path, ZipArchiveMode.Create);
            void Put(string name, XElement element)
            {
                work.Check();
                using var output = new CancellationWriteStream(archive.CreateEntry(name).Open(), work);
                using var xml = XmlWriter.Create(output, new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = false });
                element.Save(xml);
            }
            var types = new XElement(ct+"Types", new XElement(ct+"Default", new XAttribute("Extension","rels"), new XAttribute("ContentType","application/vnd.openxmlformats-package.relationships+xml")), new XElement(ct+"Default", new XAttribute("Extension","xml"), new XAttribute("ContentType","application/xml")), new XElement(ct+"Override", new XAttribute("PartName","/xl/workbook.xml"), new XAttribute("ContentType","application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml")), new XElement(ct+"Override", new XAttribute("PartName","/xl/styles.xml"), new XAttribute("ContentType","application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml")));
            var sheets = new XElement(ns+"sheets");
            var relationships = new XElement(pkg+"Relationships");
            XElement Relationship(string id, string type, string target) => new XElement(pkg+"Relationship",new XAttribute("Id",id),new XAttribute("Type",rel.NamespaceName+"/"+type),new XAttribute("Target",target));
            Put("_rels/.rels",new XElement(pkg+"Relationships",Relationship("rId1","officeDocument","xl/workbook.xml")));
            for (int i=0;i<sections.Count;i++)
            {
                work.Check();
                Section section=sections[i]; int n=i+1; string file=$"sheet{n}.xml";
                sheets.Add(new XElement(ns+"sheet",new XAttribute("name",section.Name),new XAttribute("sheetId",n),new XAttribute(rel+"id","rId"+n)));
                relationships.Add(Relationship("rId"+n,"worksheet","worksheets/"+file));
                types.Add(new XElement(ct+"Override",new XAttribute("PartName","/xl/worksheets/"+file),new XAttribute("ContentType","application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml")));
                var rows = new XElement(ns+"sheetData");
                XElement MakeRow(int index, object[] values, bool header)
                {
                    var row = new XElement(ns+"row",new XAttribute("r",index));
                    for(int c=0;c<values.Length;c++)
                    {
                        object value=values[c]; string address=((char)('A'+c)).ToString()+index;
                        var cell=new XElement(ns+"c",new XAttribute("r",address));
                        if(header) cell.Add(new XAttribute("s",1));
                        if(Numeric(value)) cell.Add(new XElement(ns+"v",Text(value)));
                        else {cell.Add(new XAttribute("t","inlineStr"));cell.Add(new XElement(ns+"is",new XElement(ns+"t",new XAttribute(XNamespace.Xml+"space","preserve"),CleanXml(Text(value)))));}
                        row.Add(cell);
                    }
                    return row;
                }
                rows.Add(MakeRow(1,section.Headers,true));
                for(int r=0;r<section.Rows.Count;r++)
                {
                    work.Check();
                    rows.Add(MakeRow(r+2,section.Rows[r],false));
                    work.Step("Formatting " + section.Name);
                }
                var cols=new XElement(ns+"cols");
                for(int c=0;c<section.Headers.Length;c++) cols.Add(new XElement(ns+"col",new XAttribute("min",c+1),new XAttribute("max",c+1),new XAttribute("width",section.Name=="Summary"?(c==0?46:32):section.Headers[c]=="Food name"?40:Math.Max(16,section.Headers[c].Length+3)),new XAttribute("customWidth",1)));
                var view=new XElement(ns+"sheetViews",new XElement(ns+"sheetView",new XAttribute("workbookViewId",0),new XElement(ns+"pane",new XAttribute("ySplit",1),new XAttribute("topLeftCell","A2"),new XAttribute("activePane","bottomLeft"),new XAttribute("state","frozen"))));
                var worksheet=new XElement(ns+"worksheet",view,cols,rows);
                if(section.Name!="Summary"&&section.Rows.Count>0) worksheet.Add(new XElement(ns+"autoFilter",new XAttribute("ref",$"A1:{(char)('A'+section.Headers.Length-1)}{section.Rows.Count+1}")));
                work.Activity("Compressing worksheet: " + section.Name);
                Put("xl/worksheets/"+file,worksheet);
                work.Step("Completed worksheet: " + section.Name);
            }
            relationships.Add(Relationship("rIdStyles","styles","styles.xml"));
            Put("[Content_Types].xml",types);
            Put("xl/_rels/workbook.xml.rels",relationships);
            Put("xl/workbook.xml",new XElement(ns+"workbook",new XAttribute(XNamespace.Xmlns+"r",rel),new XElement(ns+"bookViews",new XElement(ns+"workbookView")),sheets));
            Put("xl/styles.xml",XElement.Parse(@"<styleSheet xmlns='http://schemas.openxmlformats.org/spreadsheetml/2006/main'><fonts count='2'><font><sz val='11'/><name val='Calibri'/></font><font><b/><color rgb='FFFFFFFF'/><sz val='11'/><name val='Calibri'/></font></fonts><fills count='3'><fill><patternFill patternType='none'/></fill><fill><patternFill patternType='gray125'/></fill><fill><patternFill patternType='solid'><fgColor rgb='FF2E5E3E'/><bgColor indexed='64'/></patternFill></fill></fills><borders count='1'><border><left/><right/><top/><bottom/><diagonal/></border></borders><cellStyleXfs count='1'><xf numFmtId='0' fontId='0' fillId='0' borderId='0'/></cellStyleXfs><cellXfs count='2'><xf numFmtId='0' fontId='0' fillId='0' borderId='0' xfId='0'/><xf numFmtId='0' fontId='1' fillId='2' borderId='0' xfId='0' applyFont='1' applyFill='1'/></cellXfs><cellStyles count='1'><cellStyle name='Normal' xfId='0' builtinId='0'/></cellStyles></styleSheet>"));
            work.Step("Completed workbook metadata");
        }
        private void SavePdf(string path, ExportWork work)
        {
            // Render paginated A4 pages with Windows GDI+ and embed each JPEG in a standard PDF.
            // This avoids external PDF libraries and preserves Unicode visually. Text is rasterized.
            const int W=1240,Ht=1754, margin=70;
            var pages=new List<byte[]>();
            Bitmap page=null; Graphics g=null; int y=0;
            using var title=new Font("Segoe UI",25,FontStyle.Bold,GraphicsUnit.Pixel);
            using var subtitle=new Font("Segoe UI",20,FontStyle.Bold,GraphicsUnit.Pixel);
            using var body=new Font("Segoe UI",18,FontStyle.Regular,GraphicsUnit.Pixel);
            using var small=new Font("Segoe UI",18,FontStyle.Regular,GraphicsUnit.Pixel);
            using var ink=new SolidBrush(Color.FromArgb(33,55,43));
            using var green=new SolidBrush(Color.FromArgb(46,94,62));
            using var pale=new SolidBrush(Color.FromArgb(236,243,232));
            using var white=new SolidBrush(Color.White);
            using var line=new Pen(Color.FromArgb(218,230,218));
            void Finish()
            {
                if(page==null) return;
                work.Check();
                g.DrawLine(line,margin,Ht-63,W-margin,Ht-63);
                g.DrawString($"NutriTrack | {from:yyyy-MM-dd} to {to:yyyy-MM-dd} | Page {pages.Count+1}",small,ink,margin,Ht-53);
                g.Dispose();g=null;
                using var buffer=new MemoryStream();page.Save(buffer,ImageFormat.Jpeg);pages.Add(buffer.ToArray());page.Dispose();page=null;
            }
            void NewPage()
            {
                work.Check();
                Finish();page=new Bitmap(W,Ht);g=Graphics.FromImage(page);g.Clear(Color.White);
                g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                g.FillRectangle(green,margin,margin,W-2*margin,90);
                g.DrawString("NutriTrack | Health Summary",title,white,margin+22,margin+12);
                g.DrawString($"{from:yyyy-MM-dd} to {to:yyyy-MM-dd}",body,white,margin+22,margin+53);
                y=margin+110;
            }
            try
            {
                NewPage();g.DrawString("User: "+user,body,ink,new RectangleF(margin,y,W-2*margin,55));y+=58;
                g.DrawString("Calories trend",subtitle,ink,margin,y);y+=35;
                ReportTrend.Draw(g,new RectangleF(margin,y,W-2*margin,330),from,to,daily,goal);y+=340;
                g.DrawString("Unlogged days are missing, not zero. Averages and goal rates use logged days.",small,ink,margin,y);y+=40;
                work.Step("Rendered report chart");
                foreach(var section in sections)
                {
                    work.Check();
                    // Start detail sections on fresh pages; repeat headers on overflow.
                    if(section.Name!="Summary") NewPage();
                    float[] widths=section.Name=="Summary"?new[]{640f,460f}:section.Name=="Meals"?new[]{125f,75f,120f,300f,120f,120f,120f,120f}:Enumerable.Repeat(1100f/section.Headers.Length,section.Headers.Length).ToArray();
                    // Normalize fixed widths to printable width.
                    float total=widths.Sum();for(int c=0;c<widths.Length;c++) widths[c]*=(W-2*margin)/total;
                    void Heading(bool continuation)
                    {
                        g.DrawString(section.Name+(continuation?" (continued)":""),subtitle,ink,margin,y);y+=36;
                        g.FillRectangle(green,margin,y,W-2*margin,38);float x=margin;
                        for(int c=0;c<widths.Length;c++){g.DrawString(section.Headers[c],small,white,new RectangleF(x+6,y+8,widths[c]-12,30));x+=widths[c];}y+=38;
                    }
                    Heading(false);
                    if(section.Rows.Count==0){g.DrawString("No records in this period.",body,ink,margin,y+8);y+=42;}
                    for(int i=0;i<section.Rows.Count;i++)
                    {
                        work.Check();
                        var row=section.Rows[i]; float rowHeight=36;
                        for(int c=0;c<widths.Length;c++) rowHeight=Math.Max(rowHeight,g.MeasureString(Text(row[c]),small,(int)widths[c]-12).Height+12);
                        int h=(int)Math.Ceiling(rowHeight);
                        if(y+h>Ht-85){NewPage();Heading(true);}
                        if(i%2==0)g.FillRectangle(pale,margin,y,W-2*margin,h);
                        float x=margin;for(int c=0;c<widths.Length;c++){g.DrawString(Text(row[c]),small,ink,new RectangleF(x+6,y+6,widths[c]-12,h-8));x+=widths[c];}
                        g.DrawLine(line,margin,y+h,W-margin,y+h);y+=h;
                        work.Step("Rendering " + section.Name);
                    }
                    work.Step("Rendered section: " + section.Name);
                }
                Finish();
            }
            finally {g?.Dispose();page?.Dispose();}
            WriteImagePdf(path,pages,W,Ht,work);
            work.Step("Completed PDF document");
        }
        private static void WriteImagePdf(string path,List<byte[]> pages,int width,int height,ExportWork work)
        {
            using var stream=File.Create(path);
            var offsets=new List<long>{0};
            void Write(string s){byte[] b=Encoding.ASCII.GetBytes(s);stream.Write(b,0,b.Length);}
            void Begin(int id){if(id!=offsets.Count)throw new InvalidOperationException("PDF object order");offsets.Add(stream.Position);Write($"{id} 0 obj\n");}
            void End()=>Write("\nendobj\n");
            Write("%PDF-1.4\n");
            Begin(1);Write("<< /Type /Catalog /Pages 2 0 R >>");End();
            Begin(2);Write($"<< /Type /Pages /Count {pages.Count} /Kids [ {string.Join(" ",Enumerable.Range(0,pages.Count).Select(i=>$"{3+i*3} 0 R"))} ] >>");End();
            for(int i=0;i<pages.Count;i++)
            {
                work.Activity($"Writing PDF page {i + 1}/{pages.Count}");
                int p=3+i*3, image=p+1, content=p+2;
                Begin(p);Write($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /XObject << /Im0 {image} 0 R >> >> /Contents {content} 0 R >>");End();
                Begin(image);Write($"<< /Type /XObject /Subtype /Image /Width {width} /Height {height} /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length {pages[i].Length} >>\nstream\n");stream.Write(pages[i],0,pages[i].Length);Write("\nendstream");End();
                string draw="q\n595 0 0 842 0 0 cm\n/Im0 Do\nQ\n";
                Begin(content);Write($"<< /Length {Encoding.ASCII.GetByteCount(draw)} >>\nstream\n{draw}endstream");End();
            }
            long xref=stream.Position;Write($"xref\n0 {offsets.Count}\n0000000000 65535 f \n");
            foreach(long offset in offsets.Skip(1))Write(offset.ToString("D10",Inv)+" 00000 n \n");
            Write($"trailer\n<< /Size {offsets.Count} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF\n");
        }
    }
}
