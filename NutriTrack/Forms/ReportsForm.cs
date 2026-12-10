using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NutriTrack
{
    public partial class ReportsForm : Form
    {
        private ReportExport currentExport;
        private DateTime reportDate;

        private CancellationTokenSource operationCancellation;
        private Task activeOperation = Task.CompletedTask;

        private bool closeRequested;
        private bool allowClose;

        private readonly ProgressBar operationProgress = new ProgressBar();
        private readonly Label operationStatus = new Label();
        private readonly Button cancelOperation = new Button();
        private readonly Button reloadReport = new Button();

        public ReportsForm()
        {
            InitializeComponent();
            AddOperationControls();
            FormClosing += ReportsForm_FormClosing;
        }

        private void AddOperationControls()
        {
            ClientSize = new Size(
                ClientSize.Width,
                ClientSize.Height + 52
            );

            var footer = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 58,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(22, 10, 22, 12),
                BackColor = Color.FromArgb(245, 248, 242)
            };

            footer.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100)
            );

            footer.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 150)
            );

            footer.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 88)
            );

            footer.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 88)
            );

            operationStatus.Text = "Ready";
            operationStatus.Dock = DockStyle.Fill;
            operationStatus.AutoEllipsis = true;
            operationStatus.TextAlign = ContentAlignment.MiddleLeft;

            operationProgress.Dock = DockStyle.Fill;
            operationProgress.Margin = new Padding(6, 7, 6, 7);
            operationProgress.Minimum = 0;
            operationProgress.Maximum = 100;

            cancelOperation.Text = "Cancel";
            cancelOperation.Dock = DockStyle.Fill;
            cancelOperation.Enabled = false;

            cancelOperation.Click += (_, _) =>
            {
                if (operationCancellation == null)
                    return;

                cancelOperation.Enabled = false;
                operationStatus.Text = "Cancelling safely...";
                operationCancellation.Cancel();
            };

            reloadReport.Text = "Reload";
            reloadReport.Dock = DockStyle.Fill;

            reloadReport.Click += async (_, _) =>
            {
                await BeginRefreshAsync();
            };

            footer.Controls.Add(operationStatus, 0, 0);
            footer.Controls.Add(operationProgress, 1, 0);
            footer.Controls.Add(cancelOperation, 2, 0);
            footer.Controls.Add(reloadReport, 3, 0);

            pnlContent.Controls.Add(footer);
            footer.BringToFront();
        }

        private async void btnNavDashboard_Click(
            object sender,
            EventArgs e)
        {
            await NavigateAsync(() => new DashboardForm());
        }

        private async void btnNavLogMeal_Click(
            object sender,
            EventArgs e)
        {
            await NavigateAsync(() => new LogMealForm());
        }

        private async void btnNavManageMeals_Click(
            object sender,
            EventArgs e)
        {
            await NavigateAsync(() => new ManageMealsForm());
        }

        private async void btnNavWeight_Click(
            object sender,
            EventArgs e)
        {
            await NavigateAsync(() => new WeightForm());
        }

        private async void btnNavAnalytics_Click(
            object sender,
            EventArgs e)
        {
            await NavigateAsync(() => new AnalyticsForm());
        }

        private void btnNavReports_Click(
            object sender,
            EventArgs e)
        {
        }

        private async void btnNavProfile_Click(
            object sender,
            EventArgs e)
        {
            await NavigateAsync(() => new ProfileForm());
        }

        private async void btnNavLogout_Click(
            object sender,
            EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
                await NavigateAsync(() => new LoginForm(), true);
        }

        private async Task NavigateAsync(
            Func<Form> createForm,
            bool logout = false)
        {
            if (closeRequested)
                return;

            closeRequested = true;
            pnlSidebar.Enabled = false;

            operationCancellation?.Cancel();

            await activeOperation;

            if (logout)
                TrackingData.ClearSession();

            allowClose = true;
            Navigator.Go(this, createForm());
        }

        private async void ReportsForm_FormClosing(
            object sender,
            FormClosingEventArgs e)
        {
            if (allowClose || operationCancellation == null)
                return;

            e.Cancel = true;

            if (closeRequested)
                return;

            closeRequested = true;
            pnlSidebar.Enabled = false;

            operationCancellation.Cancel();

            operationStatus.Text =
                "Stopping the report operation before closing...";

            await activeOperation;

            allowClose = true;
            Close();
        }

        private async void ReportsForm_Load(
            object sender,
            EventArgs e)
        {
            UiHelper.ApplyRoundedCorners(this);

            lblRepAvgCaloriesTitle.Text = "Avg. Logged-Day kcal";
            lblTrendTitle.Text = "Calories Trend (logged days)";
            lblRepGoalDaysTitle.Text = "Goal Days (Logged)";
            lblHeaderSubtitle.Text =
                "Actual saved records • logged days only";

            cmbPeriod.SelectedIndex = 1;

            cmbPeriod.SelectedIndexChanged += async (_, _) =>
            {
                await BeginRefreshAsync();
            };

            await BeginRefreshAsync();
        }

        private Task BeginRefreshAsync()
        {
            if (operationCancellation != null || closeRequested)
                return Task.CompletedTask;

            activeOperation = RefreshReportAsync();

            return activeOperation;
        }

        private IProgress<ReportProgress> StartOperation(
            CancellationTokenSource cancellation)
        {
            operationCancellation = cancellation;

            cmbPeriod.Enabled = false;
            reloadReport.Enabled = false;
            btnExportReport.Enabled = false;
            cancelOperation.Enabled = true;

            operationProgress.Value = 0;
            operationProgress.Style = ProgressBarStyle.Marquee;
            operationStatus.Text = "Processing...";

            // Progress<T> is created on the UI thread.
            // Its callback safely updates Windows Forms controls.
            return new Progress<ReportProgress>(update =>
            {
                if (IsDisposed ||
                    Disposing ||
                    closeRequested ||
                    !ReferenceEquals(
                        operationCancellation,
                        cancellation) ||
                    cancellation.IsCancellationRequested)
                {
                    return;
                }

                operationStatus.Text = update.Message;

                operationProgress.Style = update.Percent.HasValue
                    ? ProgressBarStyle.Continuous
                    : ProgressBarStyle.Marquee;

                if (update.Percent.HasValue)
                {
                    operationProgress.Value = Math.Clamp(
                        update.Percent.Value,
                        0,
                        100
                    );
                }
            });
        }

        private void FinishOperation(
            CancellationTokenSource cancellation,
            string message,
            bool completed)
        {
            if (!ReferenceEquals(
                operationCancellation,
                cancellation))
            {
                return;
            }

            operationCancellation = null;
            cancellation.Dispose();

            if (IsDisposed || Disposing)
                return;

            operationProgress.Style = ProgressBarStyle.Continuous;
            operationProgress.Value = completed ? 100 : 0;

            operationStatus.Text = message;
            cancelOperation.Enabled = false;

            cmbPeriod.Enabled = !closeRequested;
            reloadReport.Enabled = !closeRequested;

            btnExportReport.Enabled =
                !closeRequested && currentExport != null;
        }

        private async Task RefreshReportAsync()
        {
            // Capture session values before starting asynchronous work.
            int userId = TrackingData.CurrentUserID;
            string userName = TrackingData.CurrentUserName;

            int days = cmbPeriod.SelectedIndex == 0
                ? 7
                : cmbPeriod.SelectedIndex == 2
                    ? 90
                    : 30;

            DateTime end = DateTime.Today;
            DateTime start = end.AddDays(1 - days);
            DateTime generated = DateTime.Now;

            var cancellation = new CancellationTokenSource();

            IProgress<ReportProgress> progress =
                StartOperation(cancellation);

            string status =
                "Failed to load the report. Use Reload to try again.";

            bool completed = false;

            ClearReport("Loading saved report data...");

            try
            {
#if DEBUG
                // Temporary classroom test window.
                // Cancellation immediately interrupts this asynchronous wait.
                operationStatus.Text =
                    "Debug test: click Cancel within 5 seconds...";

                await Task.Delay(
                    TimeSpan.FromSeconds(5),
                    cancellation.Token
                );
#endif

                cancellation.Token.ThrowIfCancellationRequested();

                operationStatus.Text =
                    "Loading saved database records...";

                using DataSet report =
                    await NutriTrackRepository.GetReportDataAsync(
                        userId,
                        days,
                        end,
                        cancellation.Token,
                        progress
                    );

                // Prepare the export snapshot on a thread-pool worker.
                ReportExport snapshot = await Task.Run(
                    () => new ReportExport(
                        report,
                        userName,
                        start,
                        end,
                        generated,
                        cancellation.Token,
                        progress
                    ),
                    cancellation.Token
                );

                cancellation.Token.ThrowIfCancellationRequested();

                if (closeRequested)
                    return;

                ApplyReport(report, start, end);

                currentExport = snapshot;
                reportDate = end;

                completed = true;

                status =
                    "Completed: saved report is ready to export.";
            }
            catch (OperationCanceledException)
                when (cancellation.IsCancellationRequested)
            {
                status =
                    "Cancelled. Select Reload to start again.";

                if (!closeRequested)
                    ClearReport("Report loading was cancelled.");
            }
            catch (SqlException ex)
            {
                if (!closeRequested)
                {
                    ClearReport(
                        "Report data could not be loaded."
                    );

                    MessageBox.Show(
                        "Unable to load the report:\n" +
                        DatabaseErrors.Describe(ex),
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                if (!closeRequested)
                {
                    ClearReport(
                        "Report data could not be loaded."
                    );

                    MessageBox.Show(
                        "Unable to load the report:\n" +
                        DatabaseErrors.DescribeUnexpected(ex),
                        "Report Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            finally
            {
                FinishOperation(
                    cancellation,
                    status,
                    completed
                );
            }
        }

        private void ApplyReport(
            DataSet report,
            DateTime start,
            DateTime end)
        {
            DataRow summary =
                report.Tables["Summary"].Rows[0];

            int mealsLogged =
                Convert.ToInt32(summary["MealsLogged"]);

            decimal totalCalories =
                Convert.ToDecimal(summary["TotalCalories"]);

            decimal averageDailyCalories =
                Convert.ToDecimal(
                    summary["AverageDailyCalories"]
                );

            int goalDays =
                Convert.ToInt32(summary["GoalDays"]);

            int loggedDays =
                Convert.ToInt32(summary["LoggedDays"]);

            lblRepAvgCaloriesValue.Text = loggedDays == 0
                ? "—"
                : $"{averageDailyCalories:N0} kcal";

            lblRepMealsLoggedValue.Text =
                $"{mealsLogged} meals";

            decimal goalRate = loggedDays == 0
                ? 0m
                : 100m * goalDays / loggedDays;

            lblRepGoalDaysValue.Text = loggedDays == 0
                ? "—"
                : $"{goalDays} / {loggedDays} ({goalRate:0}%)";

            DataRow weightSummary =
                report.Tables["WeightSummary"].Rows[0];

            bool insufficientWeightData =
                Convert.ToInt32(
                    weightSummary["WeightEntries"]
                ) < 2 ||
                weightSummary.IsNull("StartWeight") ||
                weightSummary.IsNull("CurrentWeight");

            if (insufficientWeightData)
            {
                lblRepWeightChangeValue.Text = "—";
            }
            else
            {
                decimal startWeight =
                    Convert.ToDecimal(
                        weightSummary["StartWeight"]
                    );

                decimal currentWeight =
                    Convert.ToDecimal(
                        weightSummary["CurrentWeight"]
                    );

                lblRepWeightChangeValue.Text =
                    $"{currentWeight - startWeight:+0.0;-0.0;0.0} kg";
            }

            DataTable categories =
                report.Tables["MealTypeDistribution"];

            if (categories.Rows.Count == 0)
            {
                lblHighlight1.Text =
                    "•  No meals were logged in this period.";
            }
            else
            {
                DataRow topCategory = categories.Rows[0];

                lblHighlight1.Text =
                    $"•  Most logged category: " +
                    $"{topCategory["TypeName"]} " +
                    $"({topCategory["MealCount"]} meals).";
            }

            DataRow water =
                report.Tables["WaterSummary"].Rows[0];

            int waterDays =
                Convert.ToInt32(water["WaterDays"]);

            decimal totalWaterMl =
                Convert.ToDecimal(water["TotalWaterMl"]);

            decimal averageWaterMl = waterDays == 0
                ? 0m
                : totalWaterMl / waterDays;

            string averageWaterText = waterDays == 0
                ? "—"
                : averageWaterMl.ToString("N0") + " mL/day";

            lblHighlight2.Text = loggedDays == 0
                ? $"•  No meal days recorded. " +
                  $"Water logged: {totalWaterMl:N0} mL."
                : $"•  {totalCalories:N0} kcal total; " +
                  $"{averageDailyCalories:N0} kcal/day; " +
                  $"water avg: {averageWaterText}.";

            picCaloriesTrend.ConfigureReportTrend(
                start,
                end,
                report.Tables["DailyCalories"],
                Convert.ToDecimal(summary["CalorieGoal"])
            );
        }

        private void ClearReport(string message)
        {
            lblRepAvgCaloriesValue.Text = "—";
            lblRepWeightChangeValue.Text = "—";
            lblRepMealsLoggedValue.Text = "—";
            lblRepGoalDaysValue.Text = "—";

            lblHighlight1.Text = "•  " + message;
            lblHighlight2.Text = string.Empty;

            currentExport = null;
            btnExportReport.Enabled = false;

            picCaloriesTrend.ConfigureData(
                "calories",
                30,
                null,
                "MealDate",
                "TotalCalories"
            );
        }

        private async void btnExportReport_Click(
            object sender,
            EventArgs e)
        {
            if (currentExport == null ||
                operationCancellation != null ||
                closeRequested)
            {
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Export NutriTrack Report",
                Filter =
                    "PDF Report (*.pdf)|*.pdf|" +
                    "Excel Workbook (*.xlsx)|*.xlsx|" +
                    "HTML Printable Report (*.html)|*.html|" +
                    "CSV Meal Details (*.csv)|*.csv|" +
                    "Calories Chart Image (*.png)|*.png",
                FilterIndex = 1,
                AddExtension = true,
                OverwritePrompt = true,
                FileName =
                    "NutriTrack_Report_" +
                    reportDate.ToString("yyyyMMdd")
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            string[] extensions =
            {
                ".pdf",
                ".xlsx",
                ".html",
                ".csv",
                ".png"
            };

            if (!string.Equals(
                Path.GetExtension(dialog.FileName),
                extensions[dialog.FilterIndex - 1],
                StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "Please use the file extension matching " +
                    "the selected export format.",
                    "Export Report",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            activeOperation = ExportReportAsync(
                currentExport,
                dialog.FileName,
                dialog.FilterIndex
            );

            await activeOperation;
        }

        private async Task ExportReportAsync(
            ReportExport snapshot,
            string fileName,
            int format)
        {
            var cancellation =
                new CancellationTokenSource();

            IProgress<ReportProgress> progress =
                StartOperation(cancellation);

            string status =
                "Failed to export. " +
                "The previous destination file was preserved.";

            bool completed = false;

            try
            {
                await snapshot.SaveAsync(
                    fileName,
                    format,
                    cancellation.Token,
                    progress
                );

                completed = true;

                status =
                    "Completed: " +
                    Path.GetFileName(fileName);

                if (!closeRequested)
                {
                    MessageBox.Show(
                        "Report exported successfully.\n" +
                        fileName,
                        "Export Report",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (OperationCanceledException)
                when (cancellation.IsCancellationRequested)
            {
                status =
                    "Cancelled. Your previous file is unchanged; " +
                    "you can export again.";
            }
            catch (IOException ex)
            {
                if (!closeRequested)
                {
                    MessageBox.Show(
                        "Unable to save the report. " +
                        "Close the file if it is open and " +
                        "check the destination.\n" +
                        ex.Message,
                        "Export Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (UnauthorizedAccessException)
            {
                if (!closeRequested)
                {
                    MessageBox.Show(
                        "You do not have permission to save " +
                        "in this folder. Choose another destination.",
                        "Export Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                if (!closeRequested)
                {
                    MessageBox.Show(
                        "Report export failed:\n" +
                        DatabaseErrors.DescribeUnexpected(ex),
                        "Export Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            finally
            {
                FinishOperation(
                    cancellation,
                    status,
                    completed
                );
            }
        }
    }
}