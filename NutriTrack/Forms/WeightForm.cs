using Microsoft.Data.SqlClient;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace NutriTrack
{
    public partial class WeightForm : Form
    {
        public WeightForm()
        {
            InitializeComponent();
            AcceptButton = btnAddWeight;
        }

        // NumericUpDown can consume Enter itself; route it to the same validated save handler.
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter && nudWeight.ContainsFocus && btnAddWeight.Enabled)
            {
                btnAddWeight.PerformClick();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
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
            // You are already on this screen
        }

        private void btnNavAnalytics_Click(object sender, EventArgs e)
        {
            Navigator.Go(this, new AnalyticsForm());
        }

        private void btnNavReports_Click(object sender, EventArgs e)
        {
            Navigator.Go(this, new ReportsForm());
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

        private void WeightForm_Load(object sender, EventArgs e)
        {
            UiHelper.ApplyRoundedCorners(this);
            dtpWeightDate.MaxDate = DateTime.Today;
            try
            {
                NutriTrackRepository.LoadCurrentUserData();
                RefreshWeight();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Unable to load weight records:\n" + DatabaseErrors.Describe(ex), "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load weight records:\n" + DatabaseErrors.DescribeUnexpected(ex), "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshWeight()
        {
            lblWStartValue.Text=$"{TrackingData.Start:0.0} kg";
            lblWNowValue.Text=$"{TrackingData.Current:0.0} kg";
            lblWTargetValue.Text=$"{TrackingData.WeightGoal:0.0} kg";
            var recent=TrackingData.WeightPeriod(30);
            lblWChangeValue.Text=recent.Length<2?"—":$"{recent.Last().Value-recent.First().Value:+0.0;-0.0;0.0} kg";
            lblBmi.Text=$"BMI: {TrackingData.Current/((TrackingData.Height/100)*(TrackingData.Height/100)):0.0}   (Height: {TrackingData.Height:0} cm)";
            picWeightChartLarge.Configure("weight");
        }
        private void btnAddWeight_Click(object sender, EventArgs e)
        {
            if (!InputValidation.Check(this, () =>
            {
                InputValidation.Number(nudWeight, "Weight");
                InputValidation.Weight(dtpWeightDate.Value, nudWeight.Value);
            })) return;

            try
            {
                NutriTrackRepository.SaveWeight(dtpWeightDate.Value.Date, nudWeight.Value);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Weight could not be saved:\n" + DatabaseErrors.Describe(ex), "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Weight could not be saved:\n" + DatabaseErrors.DescribeUnexpected(ex), "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                NutriTrackRepository.LoadCurrentUserData();
                RefreshWeight();
                MessageBox.Show("Weight " + nudWeight.Value + " kg was saved for " + dtpWeightDate.Value.ToShortDateString() + ".", "Weight Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Weight was saved, but the display could not reload. Reopen the page to retry.\n" + DatabaseErrors.Describe(ex), "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Weight was saved, but the display could not reload. Reopen the page to retry.\n" + DatabaseErrors.DescribeUnexpected(ex), "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
