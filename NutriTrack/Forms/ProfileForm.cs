using Microsoft.Data.SqlClient;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace NutriTrack
{
    public partial class ProfileForm : Form
    {
        public ProfileForm()
        {
            InitializeComponent();
            txtProfileName.MaxLength = 100;
            txtProfileEmail.MaxLength = 254;
            btnSaveChanges.Enabled = false;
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
            Navigator.Go(this, new ReportsForm());
        }

        private void btnNavProfile_Click(object sender, EventArgs e)
        {
            // You are already on this screen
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

        private void ProfileForm_Load(object sender, EventArgs e)
        {
            UiHelper.ApplyRoundedCorners(this);
            try
            {
                NutriTrackRepository.LoadCurrentUserData();
                lblProfileName.Text = TrackingData.CurrentUserName ?? string.Empty;
                lblProfileEmail.Text = TrackingData.CurrentUserEmail ?? string.Empty;
                txtProfileName.Text = TrackingData.CurrentUserName ?? string.Empty;
                txtProfileEmail.Text = TrackingData.CurrentUserEmail ?? string.Empty;
                nudAge.Value = Math.Clamp(TrackingData.CurrentUserAge ?? 24, (int)nudAge.Minimum, (int)nudAge.Maximum);
                cmbGender.SelectedItem = TrackingData.CurrentUserGender;
                if (cmbGender.SelectedIndex < 0) cmbGender.SelectedIndex = 0;
                cmbGoal.SelectedItem = TrackingData.GoalType;
                if (cmbGoal.SelectedIndex < 0) cmbGoal.SelectedIndex = 0;
                nudCalorieGoal.Value = Math.Clamp(TrackingData.CalorieGoal, nudCalorieGoal.Minimum, nudCalorieGoal.Maximum);
                nudTargetWeight.Value = Math.Clamp(TrackingData.WeightGoal, nudTargetWeight.Minimum, nudTargetWeight.Maximum);
                nudHeight.Value = Math.Clamp(TrackingData.Height, nudHeight.Minimum, nudHeight.Maximum);

                if (TrackingData.CurrentUserPhoto != null && TrackingData.CurrentUserPhoto.Length > 0)
                {
                    using (MemoryStream stream = new MemoryStream(TrackingData.CurrentUserPhoto))
                    using (Image loaded = Image.FromStream(stream))
                        picAvatar.Image = new Bitmap(loaded);
                }
                RefreshAccountSummary();
                btnSaveChanges.Enabled = true;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Unable to load your profile:\n" + DatabaseErrors.Describe(ex), "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load your profile:\n" + DatabaseErrors.DescribeUnexpected(ex), "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshAccountSummary()
        {
            lblAccMember.Text = $"Member since: {TrackingData.CurrentUserCreatedAt?.ToString("MMM yyyy") ?? "—"}";
            lblAccMeals.Text = $"Meals logged: {TrackingData.Meals.Count:N0}";
            int streak = TrackingData.CurrentMealStreak;
            lblAccStreak.Text = $"Current streak: {streak} {(streak == 1 ? "day" : "days")}";
            lblAccPlan.Text = $"Plan: {TrackingData.GoalType}";
        }

        private void btnChangePhoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "Choose a profile photo";
                dlg.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (Image selected = Image.FromFile(dlg.FileName))
                        {
                            picAvatar.Image = new Bitmap(selected);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, "Unable to load the selected image. Choose a valid image file.\n" + DatabaseErrors.DescribeUnexpected(ex),
                            "Image Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProfileName.Text) || string.IsNullOrWhiteSpace(txtProfileEmail.Text))
            {
                MessageBox.Show("Name and email are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!InputValidation.Check(this, () =>
            {
                InputValidation.Selection(cmbGender, "a gender");
                InputValidation.Selection(cmbGoal, "a goal");
                InputValidation.Number(nudAge, "Age");
                InputValidation.Number(nudHeight, "Height");
                InputValidation.Number(nudTargetWeight, "Target weight");
                InputValidation.Number(nudCalorieGoal, "Calorie goal");
                InputValidation.Profile(txtProfileName.Text, txtProfileEmail.Text,
                    (int)nudAge.Value, cmbGender.Text, nudHeight.Value, cmbGoal.Text,
                    nudTargetWeight.Value, (int)nudCalorieGoal.Value);
            })) return;

            try
            {
                NutriTrackRepository.SaveProfile(
                    txtProfileName.Text,
                    txtProfileEmail.Text,
                    (int)nudAge.Value,
                    cmbGender.Text,
                    nudHeight.Value,
                    cmbGoal.Text,
                    nudTargetWeight.Value,
                    (int)nudCalorieGoal.Value,
                    NutriTrackRepository.ImageToBytes(picAvatar.Image)
                );
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Your profile could not be saved:\n" + DatabaseErrors.Describe(ex), "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Your profile could not be saved:\n" + DatabaseErrors.DescribeUnexpected(ex), "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                NutriTrackRepository.LoadCurrentUserData();
                lblProfileName.Text = txtProfileName.Text = TrackingData.CurrentUserName;
                lblProfileEmail.Text = txtProfileEmail.Text = TrackingData.CurrentUserEmail;
                nudCalorieGoal.Value = Math.Clamp(TrackingData.CalorieGoal, nudCalorieGoal.Minimum, nudCalorieGoal.Maximum);
                nudTargetWeight.Value = Math.Clamp(TrackingData.WeightGoal, nudTargetWeight.Minimum, nudTargetWeight.Maximum);
                nudHeight.Value = Math.Clamp(TrackingData.Height, nudHeight.Minimum, nudHeight.Maximum);
                RefreshAccountSummary();
                MessageBox.Show("Your profile and goals have been saved to the database.", "Profile Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Your profile was saved, but the display could not reload. Reopen the page to retry.\n" + DatabaseErrors.Describe(ex), "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Your profile was saved, but the display could not reload. Reopen the page to retry.\n" + DatabaseErrors.DescribeUnexpected(ex), "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
