using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using System.IO;

namespace NutriTrack
{
    public partial class ReportsForm : Form
    {
        private ReportExport currentExport;
        private DateTime reportDate;

        public ReportsForm()
        {
            InitializeComponent();
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            Navigator.Go(this, new DashboardForm());
        }

        private void btnNavLogMeal_Click(object sender, EventArgs e)
        {
            Navigator.Go(this, new LogMealForm());
        }

        private void btnNavManageMeals_Click(object sender, EventArgs e)
        {
            Navigator.Go(this, new ManageMealsForm());
        }

        private void btnNavWeight_Click(object sender, EventArgs e)
        {
            Navigator.Go(this, new WeightForm());
        }

        private void btnNavAnalytics_Click(object sender, EventArgs e)
        {
            Navigator.Go(this, new AnalyticsForm());
        }

        private void btnNavReports_Click(object sender, EventArgs e)
        {
            // You are already on this screen
        }

        private void btnNavProfile_Click(object sender, EventArgs e)
        {
            Navigator.Go(this, new ProfileForm());
        }

        private void btnNavLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Logout",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                TrackingData.ClearSession();
                Navigator.Go(this, new LoginForm());
            }
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            UiHelper.ApplyRoundedCorners(this);
            lblRepAvgCaloriesTitle.Text = "Avg. Logged-Day kcal";
            lblTrendTitle.Text = "Calories Trend (logged days)";
            lblRepGoalDaysTitle.Text = "Goal Days (Logged)";
            lblHeaderSubtitle.Text = "Actual saved records • logged days only";
            ClearReport("Loading report data...");
            try
            {
                NutriTrackRepository.LoadCurrentUserData();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Unable to load report data:\n" + DatabaseErrors.Describe(ex), "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load report data:\n" + DatabaseErrors.DescribeUnexpected(ex), "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            cmbPeriod.SelectedIndex = 1;
            cmbPeriod.SelectedIndexChanged += (s, e) => RefreshReport();
            RefreshReport();
        }

        // Point 15: report values and chart points are queried from the current
        // user's actual SQL Server records, not from hardcoded sample values.
        private void RefreshReport()
        {
            int days = cmbPeriod.SelectedIndex == 0 ? 7 : cmbPeriod.SelectedIndex == 2 ? 90 : 30;

            try
            {
                DateTime end = DateTime.Today;
                DateTime start = end.AddDays(1 - days);
                using DataSet report = NutriTrackRepository.GetReportData(days, end);
                DataRow summary = report.Tables["Summary"].Rows[0];

                int mealsLogged = Convert.ToInt32(summary["MealsLogged"]);
                decimal totalCalories = Convert.ToDecimal(summary["TotalCalories"]);
                decimal averageDailyCalories = Convert.ToDecimal(summary["AverageDailyCalories"]);
                int goalDays = Convert.ToInt32(summary["GoalDays"]);
                int loggedDays = Convert.ToInt32(summary["LoggedDays"]);

                lblRepAvgCaloriesValue.Text = loggedDays == 0 ? "—" : $"{averageDailyCalories:N0} kcal";
                lblRepMealsLoggedValue.Text = $"{mealsLogged} meals";
                decimal goalRate = loggedDays == 0 ? 0m : 100m * goalDays / loggedDays;
                lblRepGoalDaysValue.Text = loggedDays == 0
                    ? "—"
                    : $"{goalDays} / {loggedDays} ({goalRate:0}%)";

                DataRow weightSummary = report.Tables["WeightSummary"].Rows[0];
                if (Convert.ToInt32(weightSummary["WeightEntries"]) < 2 || weightSummary.IsNull("StartWeight") || weightSummary.IsNull("CurrentWeight"))
                {
                    lblRepWeightChangeValue.Text = "—";
                }
                else
                {
                    decimal startWeight = Convert.ToDecimal(weightSummary["StartWeight"]);
                    decimal currentWeight = Convert.ToDecimal(weightSummary["CurrentWeight"]);
                    lblRepWeightChangeValue.Text = $"{currentWeight - startWeight:+0.0;-0.0;0.0} kg";
                }

                DataTable categories = report.Tables["MealTypeDistribution"];
                if (categories.Rows.Count == 0)
                {
                    lblHighlight1.Text = "•  No meals were logged in this period.";
                }
                else
                {
                    DataRow topCategory = categories.Rows[0];
                    lblHighlight1.Text = $"•  Most logged category: {topCategory["TypeName"]} ({topCategory["MealCount"]} meals).";
                }

                DataRow water = report.Tables["WaterSummary"].Rows[0];
                int waterDays = Convert.ToInt32(water["WaterDays"]);
                decimal averageWaterMl = waterDays == 0 ? 0m :
                    Convert.ToDecimal(water["TotalWaterMl"]) / waterDays;
                lblHighlight2.Text = loggedDays == 0
                    ? $"•  No meal days recorded. Water logged: {Convert.ToDecimal(water["TotalWaterMl"]):N0} mL."
                    : $"•  {totalCalories:N0} kcal total; {averageDailyCalories:N0} kcal/day; water avg: {(waterDays == 0 ? "—" : averageWaterMl.ToString("N0") + " mL/day")}.";

                picCaloriesTrend.ConfigureReportTrend(start, end, report.Tables["DailyCalories"], Convert.ToDecimal(summary["CalorieGoal"]));
                currentExport = new ReportExport(report, TrackingData.CurrentUserName, start, end, DateTime.Now);
                reportDate = end;
                btnExportReport.Enabled = true;
            }
            catch (SqlException ex)
            {
                ClearReport("Report data could not be loaded.");
                MessageBox.Show("Unable to calculate the report:\n" + DatabaseErrors.Describe(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                ClearReport("Report data could not be loaded.");
                MessageBox.Show("Unable to calculate the report:\n" + DatabaseErrors.DescribeUnexpected(ex),
                    "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
            picCaloriesTrend.ConfigureData("calories", 30, null, "MealDate", "TotalCalories");
        }
        private void btnExportReport_Click(object sender, EventArgs e)
        {
            if (currentExport == null) return;
            // Export the exact snapshot used by the visible report.
            using var dialog = new SaveFileDialog
            {
                Title = "Export NutriTrack Report",
                Filter = "PDF Report (*.pdf)|*.pdf|Excel Workbook (*.xlsx)|*.xlsx|HTML Printable Report (*.html)|*.html|CSV Meal Details (*.csv)|*.csv|Calories Chart Image (*.png)|*.png",
                FilterIndex = 1,
                AddExtension = true,
                OverwritePrompt = true,
                FileName = "NutriTrack_Report_" + reportDate.ToString("yyyyMMdd")
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            string[] extensions = { ".pdf", ".xlsx", ".html", ".csv", ".png" };
            if (!string.Equals(Path.GetExtension(dialog.FileName), extensions[dialog.FilterIndex - 1], StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Please use the file extension matching the selected export format.", "Export Report", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            btnExportReport.Enabled = false;
            try
            {
                currentExport.Save(dialog.FileName, dialog.FilterIndex);
                MessageBox.Show("Report exported successfully.\n" + dialog.FileName, "Export Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (IOException ex)
            {
                MessageBox.Show("Unable to save the report. Close the file if it is open and check the destination.\n" + ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("You do not have permission to save in this folder. Choose another destination.", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Report export failed:\n" + DatabaseErrors.DescribeUnexpected(ex), "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { btnExportReport.Enabled = currentExport != null; }
        }
    }
}
