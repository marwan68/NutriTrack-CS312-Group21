using Microsoft.Data.SqlClient;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace NutriTrack
{
    public partial class LogMealForm : Form
    {
        private Image _defaultMealPhoto;
        public LogMealForm()
        {
            InitializeComponent();
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            Navigator.Go(this, new DashboardForm());
        }

        private void btnNavLogMeal_Click(object sender, EventArgs e)
        {
            // You are already on this screen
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

        private void LogMealForm_Load(object sender, EventArgs e)
        {
            try
            {
                NutriTrackRepository.LoadCurrentUserData();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Unable to load your data:\n" + DatabaseErrors.Describe(ex), "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load your data:\n" + DatabaseErrors.DescribeUnexpected(ex), "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            cmbMealType.SelectedIndex = 0;
            txtFoodName.MaxLength = 150;
            txtNotes.MaxLength = 1000;

            // Retain the genuine, editable input widgets and their behaviour, but
            // surround them with soft rounded frames instead of square borders.
            RoundedInputHost.Wrap(cmbMealType);
            RoundedInputHost.Wrap(txtFoodName);
            RoundedInputHost.Wrap(dtpMealDate);
            RoundedInputHost.Wrap(dtpMealTime);
            RoundedInputHost.Wrap(txtNotes);
            RoundedInputHost.Wrap(nudCalories);
            RoundedInputHost.Wrap(nudProtein);
            RoundedInputHost.Wrap(nudCarbs);
            RoundedInputHost.Wrap(nudFat);

            // The default meal photo comes from the project resources (set in the designer).
            // User-selected photos still replace it with the existing Choose Photo button.
            _defaultMealPhoto = picMeal.Image;
            picMeal.SizeMode = PictureBoxSizeMode.Zoom;

            AddDailyCalorieGoalCard();
            UiHelper.ApplyRoundedCorners(this, 12);
        }

        private void AddDailyCalorieGoalCard()
        {
            // This is the same goal visual used on the Dashboard, now included
            // beside the Log a Meal heading as shown in the approved design.
            var card = new Panel
            {
                Name = "pnlDailyCalorieGoal",
                Location = new Point(435, 7),
                Size = new Size(433, 79),
                BackColor = Color.FromArgb(238, 246, 234),
                Tag = "round"
            };
            var label = new Label
            {
                Text = "Daily calorie goal",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(35, 51, 39),
                Location = new Point(18, 7),
                Size = new Size(245, 24)
            };
            var percentage = new Label
            {
                Text = $"{TrackingData.Percent}%",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.FromArgb(29, 114, 43),
                Location = new Point(353, 7),
                Size = new Size(59, 24),
                TextAlign = ContentAlignment.MiddleRight
            };
            var goalBar = new RoundedProgressBar
            {
                Name = "goalProgressBar",
                Maximum = Math.Max(100, (int)(Math.Ceiling(TrackingData.Percent / 100m) * 100)),
                Value = TrackingData.Percent,
                GoalMarker = 100,
                Location = new Point(18, 34),
                Size = new Size(394, 16)
            };
            var remaining = new Label
            {
                Text = TrackingData.Remaining,
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(99, 112, 100),
                Location = new Point(18, 54),
                Size = new Size(300, 19)
            };
            card.Controls.Add(label);
            card.Controls.Add(percentage);
            card.Controls.Add(goalBar);
            card.Controls.Add(remaining);
            pnlContent.Controls.Add(card);
            card.BringToFront();
        }

        private void btnChoosePhoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "Choose a meal photo";
                dlg.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    // Copy into memory so the chosen image file is not locked.
                    try
                    {
                        using (var selected = Image.FromFile(dlg.FileName))
                        {
                            Image previous = picMeal.Image;
                            picMeal.Image = new Bitmap(selected);
                            if (previous != _defaultMealPhoto)
                                previous?.Dispose();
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

        private void btnAddMeal_Click(object sender, EventArgs e)
        {
            if (TrackingData.CurrentUserID <= 0)
            {
                MessageBox.Show("Please login before adding a meal.", "Login Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFoodName.Text))
            {
                MessageBox.Show("Enter a food name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFoodName.Focus();
                return;
            }

            if (dtpMealDate.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Choose today or an earlier date.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!InputValidation.Check(this, () =>
            {
                InputValidation.Selection(cmbMealType, "a meal type");
                InputValidation.Number(nudCalories, "Calories");
                InputValidation.Number(nudProtein, "Protein");
                InputValidation.Number(nudCarbs, "Carbs");
                InputValidation.Number(nudFat, "Fat");
                InputValidation.Meal(txtFoodName.Text, cmbMealType.Text, dtpMealDate.Value,
                    dtpMealTime.Value.TimeOfDay, nudCalories.Value, nudProtein.Value,
                    nudCarbs.Value, nudFat.Value, txtNotes.Text);
            })) return;

            int affectedRows;
            try
            {
                byte[] photo = NutriTrackRepository.ImageToBytes(picMeal.Image);

                affectedRows = NutriTrackRepository.CreateMeal(
                    txtFoodName.Text.Trim(),
                    cmbMealType.Text,
                    dtpMealDate.Value.Date,
                    dtpMealTime.Value.TimeOfDay,
                    nudCalories.Value,
                    nudProtein.Value,
                    nudCarbs.Value,
                    nudFat.Value,
                    txtNotes.Text,
                    photo
                );

            }
            catch (SqlException ex)
            {
                MessageBox.Show("The meal could not be saved:\n" + DatabaseErrors.Describe(ex), "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("The meal could not be saved:\n" + DatabaseErrors.DescribeUnexpected(ex), "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Refresh separately: a failed read must not imply the INSERT failed.
            try
            {
                NutriTrackRepository.LoadCurrentUserData();

                var oldCard = pnlContent.Controls["pnlDailyCalorieGoal"];
                if (oldCard != null) oldCard.Dispose();
                AddDailyCalorieGoalCard();

                MessageBox.Show(
                    txtFoodName.Text + " was saved successfully to your " + cmbMealType.Text +
                    " meals.\nRows inserted: " + affectedRows,
                    "Meal Added",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (SqlException ex)
            {
                MessageBox.Show("The meal was saved, but the display could not refresh. " +
                    "Do not add it again; reopen the page to reload it.\n" + DatabaseErrors.Describe(ex),
                    "Refresh Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("The meal was saved, but the display could not refresh. " +
                    "Do not add it again; reopen the page to reload it.\n" + DatabaseErrors.DescribeUnexpected(ex),
                    "Refresh Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFoodName.Clear();
            txtNotes.Clear();
            cmbMealType.SelectedIndex = 0;
            nudCalories.Value = 0;
            nudProtein.Value = 0;
            nudCarbs.Value = 0;
            nudFat.Value = 0;
            dtpMealDate.Value = DateTime.Today;
            dtpMealTime.Value = DateTime.Now;
            Image previous = picMeal.Image;
            picMeal.Image = _defaultMealPhoto;
            if (previous != _defaultMealPhoto)
                previous?.Dispose();
        }
    }
}
