using Microsoft.Data.SqlClient;

using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NutriTrack
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
            AddNutritionConnectButton();
        }

        private void AddNutritionConnectButton()
        {
            // The networking client is part of the signed-in nutrition workflow.
            // Its modal window owns its connection until Disconnect / Close.
            var connect = new Button
            {
                Name = "btnNutritionConnect",
                Text = "Nutrition Connect",
                Location = new Point(470, 26),
                Size = new Size(192, 36),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.FromArgb(52, 100, 70),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                AccessibleDescription = "Send a saved nutrition report to the review server and receive feedback."
            };
            connect.FlatAppearance.BorderSize = 0;
            connect.Click += (sender, args) =>
            {
                using var dialog = new NutritionConnectForm();
                dialog.ShowDialog(this);
            };
            pnlContent.Controls.Add(connect);
            connect.BringToFront();
            lblWelcome.AutoSize = false;
            lblWelcome.AutoEllipsis = true;
            lblWelcome.Width = 430;
        }

        // ==========================================
        // LOAD REAL DATA FROM SQL SERVER
        // ==========================================

        private void LoadUserDataFromDatabase()
        {
            NutriTrackRepository.LoadCurrentUserData();
        }

        // ==========================================
        // NAVIGATION BUTTONS
        // ==========================================

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            // Already on Dashboard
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
            Navigator.Go(this, new ProfileForm());
        }

        private void btnNavLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) == DialogResult.Yes)
            {
                TrackingData.ClearSession();
                Navigator.Go(this, new LoginForm());
            }
        }

        // ==========================================
        // DASHBOARD LOAD
        // ==========================================

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            UiHelper.ApplyRoundedCorners(this);

            try
            {
                // Load all database information first
                LoadUserDataFromDatabase();
                RefreshDashboard();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Unable to load dashboard data:\n\n" + DatabaseErrors.Describe(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load dashboard data:\n\n" + DatabaseErrors.DescribeUnexpected(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshDashboard()
        {
            lblWelcome.Text = "Welcome, " + (string.IsNullOrWhiteSpace(TrackingData.CurrentUserName) ? "there" : TrackingData.CurrentUserName) + "!";

            lblToday.Text =
                DateTime.Today.ToString("ddd, MMM d, yyyy");

            // Calories
            int caloriePercent = TrackingData.Percent;

            prgCalories.Maximum = Math.Max(
                100,
                (int)(Math.Ceiling(caloriePercent / 100m) * 100)
            );

            prgCalories.Value = caloriePercent;

            lblGoalPercent.Text = $"{caloriePercent}%";
            lblCaloriesRemaining.Text = TrackingData.Remaining;

            lblStatCaloriesValue.Text =
                $"{TrackingData.Calories:N0} kcal";

            lblStatCaloriesSub.Text =
                $"of {TrackingData.CalorieGoal:N0} kcal goal";

            // Protein
            lblStatProteinValue.Text =
                $"{TrackingData.Protein:0.#} g";
            lblStatProteinSub.Text =
                $"of {TrackingData.ProteinGoal:0.#} g goal";

            // Weight
            lblStatWeightValue.Text =
                $"{TrackingData.Current:0.0} kg";

            lblStatWeightSub.Text =
                $"Goal: {TrackingData.WeightGoal:0.0} kg";

            lblWeightStartValue.Text =
                $"{TrackingData.Start:0.0} kg";

            lblWeightCurrentValue.Text =
                lblStatWeightValue.Text;

            lblWeightGoalValue.Text =
                $"{TrackingData.WeightGoal:0.0} kg";

            lblWeightTip.Text =
                $"Weight change since start: " +
                $"{TrackingData.Change:+0.0;-0.0;0.0} kg";

            // Today's meals
            BuildMealRows();

            // Weight chart
            picWeightChart.Configure("weight");

            // Water
            RefreshWater();
        }

        // ==========================================
        // TODAY'S MEALS
        // ==========================================

        private void BuildMealRows()
        {
            foreach (Control control in new Control[]
            {
                lblMealType1, lblMealType2, lblMealType3, lblMealType4,
                lblMealFood1, lblMealFood2, lblMealFood3, lblMealFood4,
                lblMealKcal1, lblMealKcal2, lblMealKcal3, lblMealKcal4,
                sepMeal1, sepMeal2, sepMeal3, sepMeal4
            })
            {
                control.Visible = false;
            }

            // Replace only the previously generated list, not the designer controls.
            pnlTodayMeals.Controls["pnlDynamicMealRows"]?.Dispose();
            var list = new Panel
            {
                Name = "pnlDynamicMealRows",
                Location = new Point(18, 44),
                Size = new Size(384, 136),
                AutoScroll = true,
                BackColor = Color.White
            };

            pnlTodayMeals.Controls.Add(list);
            list.BringToFront();

            var types = new[]
            {
                "Breakfast",
                "Lunch",
                "Snack",
                "Dinner"
            };

            var today = TrackingData.Today.ToArray();

            int count = types.Sum(type =>
                Math.Max(1, today.Count(m => m.Type == type))
            );

            int width = list.ClientSize.Width -
                (count > 4
                    ? SystemInformation.VerticalScrollBarWidth
                    : 0);

            int y = 0;

            foreach (string type in types)
            {
                var meals = today
                    .Where(m => m.Type == type)
                    .ToArray();

                if (meals.Length == 0)
                {
                    AddMealRow(
                        list,
                        width,
                        y,
                        type,
                        "Not logged yet",
                        "—",
                        true
                    );

                    y += 34;
                }
                else
                {
                    foreach (var meal in meals)
                    {
                        AddMealRow(
                            list,
                            width,
                            y,
                            type,
                            meal.Name,
                            $"{meal.Calories:N0} kcal",
                            false
                        );

                        y += 34;
                    }
                }
            }

            list.AutoScrollMinSize = new Size(0, y);
        }

        private void AddMealRow(
            Panel list,
            int width,
            int y,
            string type,
            string food,
            string calories,
            bool empty)
        {
            var row = new Panel
            {
                Location = new Point(0, y),
                Size = new Size(width, 34),
                BackColor = Color.White
            };

            var category = new Label
            {
                Location = new Point(0, 0),
                Size = new Size(86, 28),
                Font = lblMealType1.Font,
                ForeColor = lblMealType1.ForeColor,
                Text = type,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var name = new Label
            {
                Location = new Point(88, 0),
                Size = new Size(width - 192, 28),
                Font = lblMealFood1.Font,
                ForeColor = empty
                    ? lblMealType1.ForeColor
                    : lblMealFood1.ForeColor,
                Text = food,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                UseMnemonic = false
            };

            var kcal = new Label
            {
                Location = new Point(width - 100, 0),
                Size = new Size(100, 28),
                Font = lblMealKcal1.Font,
                ForeColor = lblMealKcal1.ForeColor,
                Text = calories,
                TextAlign = ContentAlignment.MiddleRight
            };

            row.Controls.Add(category);
            row.Controls.Add(name);
            row.Controls.Add(kcal);

            row.Controls.Add(new Panel
            {
                Location = new Point(0, 33),
                Size = new Size(width, 1),
                BackColor = Color.FromArgb(229, 234, 227)
            });

            list.Controls.Add(row);
        }

        // ==========================================
        // WATER DISPLAY
        // ==========================================

        private void RefreshWater()
        {
            int ml = TrackingData.WaterTodayMl;
            int goal = TrackingData.WaterGoalMl;
            int percent = TrackingData.WaterPercent;

            lblStatWaterValue.Text =
                $"{ml / 1000m:0.##} L";

            lblStatWaterSub.Text =
                $"of {goal / 1000m:0.##} L goal";

            lblWaterPercent.Text =
                $"{percent}%";

            prgWater.Maximum = Math.Max(
                100,
                (int)(Math.Ceiling(percent / 100m) * 100)
            );

            prgWater.GoalMarker = 100;
            prgWater.Value = percent;

            string status =
                ml < goal
                    ? $"{goal - ml:N0} mL remaining"
                    : ml == goal
                        ? "Goal reached"
                        : $"{ml - goal:N0} mL over goal";

            lblWaterRemaining.Text =
                $"{ml / 1000m:0.##} / {goal / 1000m:0.##} L • {status}";
        }

        // ==========================================
        // LOG WATER
        // ==========================================

        private void btnLogWater_Click(object sender, EventArgs e)
        {
            using var dialog = new WaterLogForm();

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    NutriTrackRepository.AddWater(dialog.AmountMl);
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Water could not be saved:\n" + DatabaseErrors.Describe(ex), "Database Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Water could not be saved:\n" + DatabaseErrors.DescribeUnexpected(ex), "Database Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                try
                {
                    NutriTrackRepository.LoadCurrentUserData();
                    RefreshDashboard();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Water was saved, but the display could not reload. Reopen the page to retry.\n" + DatabaseErrors.Describe(ex), "Database Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Water was saved, but the display could not reload. Reopen the page to retry.\n" + DatabaseErrors.DescribeUnexpected(ex), "Database Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ==========================================
        // QUICK LOG MEAL
        // ==========================================

        private void btnQuickLogMeal_Click(object sender, EventArgs e)
        {
            Navigator.Go(this, new LogMealForm());
        }

        // Existing event - preserved
        private void button1_Click(object sender, EventArgs e)
        {
        }
    }
}
