namespace NutriTrack
{
    partial class DashboardForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlContent = new Panel();
            lblWelcome = new Label();
            lblWelcomeSub = new Label();
            pnlDate = new Panel();
            picCalendar = new PictureBox();
            lblToday = new Label();
            pnlStatCalories = new Panel();
            picStatCalories = new PictureBox();
            lblStatCaloriesTitle = new Label();
            lblStatCaloriesValue = new Label();
            lblStatCaloriesSub = new Label();
            pnlStatProtein = new Panel();
            picStatProtein = new PictureBox();
            lblStatProteinTitle = new Label();
            lblStatProteinValue = new Label();
            lblStatProteinSub = new Label();
            pnlStatWater = new Panel();
            picStatWater = new PictureBox();
            lblStatWaterTitle = new Label();
            lblStatWaterValue = new Label();
            lblStatWaterSub = new Label();
            pnlStatWeight = new Panel();
            picStatWeight = new PictureBox();
            lblStatWeightTitle = new Label();
            lblStatWeightValue = new Label();
            lblStatWeightSub = new Label();
            pnlTodayMeals = new Panel();
            picTodayMealsIcon = new PictureBox();
            lblTodayMealsTitle = new Label();
            lblMealType1 = new Label();
            lblMealFood1 = new Label();
            lblMealKcal1 = new Label();
            sepMeal1 = new Panel();
            lblMealType2 = new Label();
            lblMealFood2 = new Label();
            lblMealKcal2 = new Label();
            sepMeal2 = new Panel();
            lblMealType3 = new Label();
            lblMealFood3 = new Label();
            lblMealKcal3 = new Label();
            sepMeal3 = new Panel();
            lblMealType4 = new Label();
            lblMealFood4 = new Label();
            lblMealKcal4 = new Label();
            sepMeal4 = new Panel();
            lblGoalProgress = new Label();
            lblGoalPercent = new Label();
            prgCalories = new RoundedProgressBar();
            lblCaloriesRemaining = new Label();
            btnQuickLogMeal = new Button();
            lblWaterProgress = new Label();
            lblWaterPercent = new Label();
            prgWater = new RoundedProgressBar();
            lblWaterRemaining = new Label();
            btnLogWater = new Button();
            pnlWeightProgress = new Panel();
            picWeightProgressIcon = new PictureBox();
            lblWeightProgressTitle = new Label();
            picWeightChart = new DynamicChart();
            lblWeightStartTitle = new Label();
            lblWeightStartValue = new Label();
            lblWeightCurrentTitle = new Label();
            lblWeightCurrentValue = new Label();
            lblWeightGoalTitle = new Label();
            lblWeightGoalValue = new Label();
            pnlWeightTip = new Panel();
            lblWeightTip = new Label();
            pnlSidebar = new Panel();
            picSidebarLogo = new PictureBox();
            lblSidebarBrand = new Label();
            btnNavDashboard = new Button();
            btnNavLogMeal = new Button();
            btnNavManageMeals = new Button();
            btnNavWeight = new Button();
            btnNavAnalytics = new Button();
            btnNavReports = new Button();
            btnNavProfile = new Button();
            btnNavLogout = new Button();
            pnlContent.SuspendLayout();
            pnlDate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCalendar).BeginInit();
            pnlStatCalories.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picStatCalories).BeginInit();
            pnlStatProtein.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picStatProtein).BeginInit();
            pnlStatWater.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picStatWater).BeginInit();
            pnlStatWeight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picStatWeight).BeginInit();
            pnlTodayMeals.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picTodayMealsIcon).BeginInit();
            pnlWeightProgress.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picWeightProgressIcon).BeginInit();
            pnlWeightTip.SuspendLayout();
            pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picSidebarLogo).BeginInit();
            SuspendLayout();
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(246, 247, 242);
            pnlContent.Controls.Add(lblWelcome);
            pnlContent.Controls.Add(lblWelcomeSub);
            pnlContent.Controls.Add(pnlDate);
            pnlContent.Controls.Add(pnlStatCalories);
            pnlContent.Controls.Add(pnlStatProtein);
            pnlContent.Controls.Add(pnlStatWater);
            pnlContent.Controls.Add(pnlStatWeight);
            pnlContent.Controls.Add(pnlTodayMeals);
            pnlContent.Controls.Add(pnlWeightProgress);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(210, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(890, 680);
            pnlContent.TabIndex = 0;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(33, 41, 35);
            lblWelcome.Location = new Point(22, 16);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(231, 37);
            lblWelcome.TabIndex = 11;
            lblWelcome.Text = "Welcome, Sarah!";
            // 
            // lblWelcomeSub
            // 
            lblWelcomeSub.AutoSize = true;
            lblWelcomeSub.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWelcomeSub.ForeColor = Color.FromArgb(110, 120, 112);
            lblWelcomeSub.Location = new Point(25, 56);
            lblWelcomeSub.Name = "lblWelcomeSub";
            lblWelcomeSub.Size = new Size(264, 19);
            lblWelcomeSub.TabIndex = 12;
            lblWelcomeSub.Text = "Let's keep going on your healthy journey!";
            // 
            // pnlDate
            // 
            pnlDate.BackColor = Color.White;
            pnlDate.Controls.Add(picCalendar);
            pnlDate.Controls.Add(lblToday);
            pnlDate.Location = new Point(680, 24);
            pnlDate.Name = "pnlDate";
            pnlDate.Size = new Size(187, 38);
            pnlDate.TabIndex = 13;
            pnlDate.Tag = "round";
            // 
            // picCalendar
            // 
            picCalendar.Image = Properties.Resources.ic_calendar;
            picCalendar.Location = new Point(12, 10);
            picCalendar.Name = "picCalendar";
            picCalendar.Size = new Size(18, 18);
            picCalendar.SizeMode = PictureBoxSizeMode.CenterImage;
            picCalendar.TabIndex = 0;
            picCalendar.TabStop = false;
            // 
            // lblToday
            // 
            lblToday.AutoSize = true;
            lblToday.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblToday.ForeColor = Color.FromArgb(33, 41, 35);
            lblToday.Location = new Point(36, 9);
            lblToday.Name = "lblToday";
            lblToday.Size = new Size(121, 19);
            lblToday.TabIndex = 14;
            lblToday.Text = "Thu, Nov 5, 2026";
            // 
            // pnlStatCalories
            // 
            pnlStatCalories.BackColor = Color.FromArgb(236, 243, 232);
            pnlStatCalories.Controls.Add(picStatCalories);
            pnlStatCalories.Controls.Add(lblStatCaloriesTitle);
            pnlStatCalories.Controls.Add(lblStatCaloriesValue);
            pnlStatCalories.Controls.Add(lblStatCaloriesSub);
            pnlStatCalories.Location = new Point(22, 88);
            pnlStatCalories.Name = "pnlStatCalories";
            pnlStatCalories.Size = new Size(200, 124);
            pnlStatCalories.TabIndex = 15;
            pnlStatCalories.Tag = "round";
            // 
            // picStatCalories
            // 
            picStatCalories.Image = Properties.Resources.ic_apple;
            picStatCalories.Location = new Point(84, 12);
            picStatCalories.Name = "picStatCalories";
            picStatCalories.Size = new Size(32, 32);
            picStatCalories.SizeMode = PictureBoxSizeMode.CenterImage;
            picStatCalories.TabIndex = 0;
            picStatCalories.TabStop = false;
            // 
            // lblStatCaloriesTitle
            // 
            lblStatCaloriesTitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatCaloriesTitle.ForeColor = Color.FromArgb(110, 120, 112);
            lblStatCaloriesTitle.Location = new Point(0, 48);
            lblStatCaloriesTitle.Name = "lblStatCaloriesTitle";
            lblStatCaloriesTitle.Size = new Size(200, 20);
            lblStatCaloriesTitle.TabIndex = 16;
            lblStatCaloriesTitle.Text = "Calories Today";
            lblStatCaloriesTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStatCaloriesValue
            // 
            lblStatCaloriesValue.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatCaloriesValue.ForeColor = Color.FromArgb(33, 41, 35);
            lblStatCaloriesValue.Location = new Point(0, 68);
            lblStatCaloriesValue.Name = "lblStatCaloriesValue";
            lblStatCaloriesValue.Size = new Size(200, 30);
            lblStatCaloriesValue.TabIndex = 17;
            lblStatCaloriesValue.Text = "1,450 kcal";
            lblStatCaloriesValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStatCaloriesSub
            // 
            lblStatCaloriesSub.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatCaloriesSub.ForeColor = Color.FromArgb(110, 120, 112);
            lblStatCaloriesSub.Location = new Point(0, 98);
            lblStatCaloriesSub.Name = "lblStatCaloriesSub";
            lblStatCaloriesSub.Size = new Size(200, 18);
            lblStatCaloriesSub.TabIndex = 18;
            lblStatCaloriesSub.Text = "of 2,000 kcal goal";
            lblStatCaloriesSub.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlStatProtein
            // 
            pnlStatProtein.BackColor = Color.FromArgb(236, 243, 232);
            pnlStatProtein.Controls.Add(picStatProtein);
            pnlStatProtein.Controls.Add(lblStatProteinTitle);
            pnlStatProtein.Controls.Add(lblStatProteinValue);
            pnlStatProtein.Controls.Add(lblStatProteinSub);
            pnlStatProtein.Location = new Point(237, 88);
            pnlStatProtein.Name = "pnlStatProtein";
            pnlStatProtein.Size = new Size(200, 124);
            pnlStatProtein.TabIndex = 19;
            pnlStatProtein.Tag = "round";
            // 
            // picStatProtein
            // 
            picStatProtein.Image = Properties.Resources.ic_dumbbell;
            picStatProtein.Location = new Point(84, 12);
            picStatProtein.Name = "picStatProtein";
            picStatProtein.Size = new Size(32, 32);
            picStatProtein.SizeMode = PictureBoxSizeMode.CenterImage;
            picStatProtein.TabIndex = 0;
            picStatProtein.TabStop = false;
            // 
            // lblStatProteinTitle
            // 
            lblStatProteinTitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatProteinTitle.ForeColor = Color.FromArgb(110, 120, 112);
            lblStatProteinTitle.Location = new Point(0, 48);
            lblStatProteinTitle.Name = "lblStatProteinTitle";
            lblStatProteinTitle.Size = new Size(200, 20);
            lblStatProteinTitle.TabIndex = 20;
            lblStatProteinTitle.Text = "Protein";
            lblStatProteinTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStatProteinValue
            // 
            lblStatProteinValue.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatProteinValue.ForeColor = Color.FromArgb(33, 41, 35);
            lblStatProteinValue.Location = new Point(0, 68);
            lblStatProteinValue.Name = "lblStatProteinValue";
            lblStatProteinValue.Size = new Size(200, 30);
            lblStatProteinValue.TabIndex = 21;
            lblStatProteinValue.Text = "82 g";
            lblStatProteinValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStatProteinSub
            // 
            lblStatProteinSub.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatProteinSub.ForeColor = Color.FromArgb(110, 120, 112);
            lblStatProteinSub.Location = new Point(0, 98);
            lblStatProteinSub.Name = "lblStatProteinSub";
            lblStatProteinSub.Size = new Size(200, 18);
            lblStatProteinSub.TabIndex = 22;
            lblStatProteinSub.Text = "of 120 g goal";
            lblStatProteinSub.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlStatWater
            // 
            pnlStatWater.BackColor = Color.FromArgb(236, 243, 232);
            pnlStatWater.Controls.Add(picStatWater);
            pnlStatWater.Controls.Add(lblStatWaterTitle);
            pnlStatWater.Controls.Add(lblStatWaterValue);
            pnlStatWater.Controls.Add(lblStatWaterSub);
            pnlStatWater.Location = new Point(452, 88);
            pnlStatWater.Name = "pnlStatWater";
            pnlStatWater.Size = new Size(200, 124);
            pnlStatWater.TabIndex = 23;
            pnlStatWater.Tag = "round";
            // 
            // picStatWater
            // 
            picStatWater.Image = Properties.Resources.ic_water;
            picStatWater.Location = new Point(84, 12);
            picStatWater.Name = "picStatWater";
            picStatWater.Size = new Size(32, 32);
            picStatWater.SizeMode = PictureBoxSizeMode.CenterImage;
            picStatWater.TabIndex = 0;
            picStatWater.TabStop = false;
            // 
            // lblStatWaterTitle
            // 
            lblStatWaterTitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatWaterTitle.ForeColor = Color.FromArgb(110, 120, 112);
            lblStatWaterTitle.Location = new Point(0, 48);
            lblStatWaterTitle.Name = "lblStatWaterTitle";
            lblStatWaterTitle.Size = new Size(200, 20);
            lblStatWaterTitle.TabIndex = 24;
            lblStatWaterTitle.Text = "Water";
            lblStatWaterTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStatWaterValue
            // 
            lblStatWaterValue.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatWaterValue.ForeColor = Color.FromArgb(33, 41, 35);
            lblStatWaterValue.Location = new Point(0, 68);
            lblStatWaterValue.Name = "lblStatWaterValue";
            lblStatWaterValue.Size = new Size(200, 30);
            lblStatWaterValue.TabIndex = 25;
            lblStatWaterValue.Text = "1.5 L";
            lblStatWaterValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStatWaterSub
            // 
            lblStatWaterSub.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatWaterSub.ForeColor = Color.FromArgb(110, 120, 112);
            lblStatWaterSub.Location = new Point(0, 98);
            lblStatWaterSub.Name = "lblStatWaterSub";
            lblStatWaterSub.Size = new Size(200, 18);
            lblStatWaterSub.TabIndex = 26;
            lblStatWaterSub.Text = "of 2.5 L goal";
            lblStatWaterSub.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlStatWeight
            // 
            pnlStatWeight.BackColor = Color.FromArgb(236, 243, 232);
            pnlStatWeight.Controls.Add(picStatWeight);
            pnlStatWeight.Controls.Add(lblStatWeightTitle);
            pnlStatWeight.Controls.Add(lblStatWeightValue);
            pnlStatWeight.Controls.Add(lblStatWeightSub);
            pnlStatWeight.Location = new Point(667, 88);
            pnlStatWeight.Name = "pnlStatWeight";
            pnlStatWeight.Size = new Size(200, 124);
            pnlStatWeight.TabIndex = 27;
            pnlStatWeight.Tag = "round";
            // 
            // picStatWeight
            // 
            picStatWeight.Image = Properties.Resources.ic_scale;
            picStatWeight.Location = new Point(84, 12);
            picStatWeight.Name = "picStatWeight";
            picStatWeight.Size = new Size(32, 32);
            picStatWeight.SizeMode = PictureBoxSizeMode.CenterImage;
            picStatWeight.TabIndex = 0;
            picStatWeight.TabStop = false;
            // 
            // lblStatWeightTitle
            // 
            lblStatWeightTitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatWeightTitle.ForeColor = Color.FromArgb(110, 120, 112);
            lblStatWeightTitle.Location = new Point(0, 48);
            lblStatWeightTitle.Name = "lblStatWeightTitle";
            lblStatWeightTitle.Size = new Size(200, 20);
            lblStatWeightTitle.TabIndex = 28;
            lblStatWeightTitle.Text = "Current Weight";
            lblStatWeightTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStatWeightValue
            // 
            lblStatWeightValue.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatWeightValue.ForeColor = Color.FromArgb(33, 41, 35);
            lblStatWeightValue.Location = new Point(0, 68);
            lblStatWeightValue.Name = "lblStatWeightValue";
            lblStatWeightValue.Size = new Size(200, 30);
            lblStatWeightValue.TabIndex = 29;
            lblStatWeightValue.Text = "68.5 kg";
            lblStatWeightValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStatWeightSub
            // 
            lblStatWeightSub.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatWeightSub.ForeColor = Color.FromArgb(110, 120, 112);
            lblStatWeightSub.Location = new Point(0, 98);
            lblStatWeightSub.Name = "lblStatWeightSub";
            lblStatWeightSub.Size = new Size(200, 18);
            lblStatWeightSub.TabIndex = 30;
            lblStatWeightSub.Text = "Goal: 65.0 kg";
            lblStatWeightSub.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlTodayMeals
            // 
            pnlTodayMeals.BackColor = Color.White;
            pnlTodayMeals.Controls.Add(picTodayMealsIcon);
            pnlTodayMeals.Controls.Add(lblTodayMealsTitle);
            pnlTodayMeals.Controls.Add(lblMealType1);
            pnlTodayMeals.Controls.Add(lblMealFood1);
            pnlTodayMeals.Controls.Add(lblMealKcal1);
            pnlTodayMeals.Controls.Add(sepMeal1);
            pnlTodayMeals.Controls.Add(lblMealType2);
            pnlTodayMeals.Controls.Add(lblMealFood2);
            pnlTodayMeals.Controls.Add(lblMealKcal2);
            pnlTodayMeals.Controls.Add(sepMeal2);
            pnlTodayMeals.Controls.Add(lblMealType3);
            pnlTodayMeals.Controls.Add(lblMealFood3);
            pnlTodayMeals.Controls.Add(lblMealKcal3);
            pnlTodayMeals.Controls.Add(sepMeal3);
            pnlTodayMeals.Controls.Add(lblMealType4);
            pnlTodayMeals.Controls.Add(lblMealFood4);
            pnlTodayMeals.Controls.Add(lblMealKcal4);
            pnlTodayMeals.Controls.Add(sepMeal4);
            pnlTodayMeals.Controls.Add(lblGoalProgress);
            pnlTodayMeals.Controls.Add(lblGoalPercent);
            pnlTodayMeals.Controls.Add(prgCalories);
            pnlTodayMeals.Controls.Add(lblCaloriesRemaining);
            pnlTodayMeals.Controls.Add(btnQuickLogMeal);
            pnlTodayMeals.Controls.Add(lblWaterProgress);
            pnlTodayMeals.Controls.Add(lblWaterPercent);
            pnlTodayMeals.Controls.Add(prgWater);
            pnlTodayMeals.Controls.Add(lblWaterRemaining);
            pnlTodayMeals.Controls.Add(btnLogWater);
            pnlTodayMeals.Location = new Point(22, 228);
            pnlTodayMeals.Name = "pnlTodayMeals";
            pnlTodayMeals.Size = new Size(420, 424);
            pnlTodayMeals.TabIndex = 31;
            pnlTodayMeals.Tag = "round";
            // 
            // picTodayMealsIcon
            // 
            picTodayMealsIcon.Image = Properties.Resources.ic_bowl;
            picTodayMealsIcon.Location = new Point(18, 18);
            picTodayMealsIcon.Name = "picTodayMealsIcon";
            picTodayMealsIcon.Size = new Size(20, 20);
            picTodayMealsIcon.SizeMode = PictureBoxSizeMode.CenterImage;
            picTodayMealsIcon.TabIndex = 0;
            picTodayMealsIcon.TabStop = false;
            // 
            // lblTodayMealsTitle
            // 
            lblTodayMealsTitle.AutoSize = true;
            lblTodayMealsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTodayMealsTitle.ForeColor = Color.FromArgb(33, 41, 35);
            lblTodayMealsTitle.Location = new Point(46, 16);
            lblTodayMealsTitle.Name = "lblTodayMealsTitle";
            lblTodayMealsTitle.Size = new Size(183, 21);
            lblTodayMealsTitle.TabIndex = 32;
            lblTodayMealsTitle.Text = "Today's Meals & Water";
            lblTodayMealsTitle.UseMnemonic = false;
            // 
            // lblMealType1
            // 
            lblMealType1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMealType1.ForeColor = Color.FromArgb(110, 120, 112);
            lblMealType1.Location = new Point(18, 48);
            lblMealType1.Name = "lblMealType1";
            lblMealType1.Size = new Size(86, 20);
            lblMealType1.TabIndex = 33;
            lblMealType1.Text = "Breakfast";
            // 
            // lblMealFood1
            // 
            lblMealFood1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMealFood1.ForeColor = Color.FromArgb(33, 41, 35);
            lblMealFood1.Location = new Point(106, 48);
            lblMealFood1.Name = "lblMealFood1";
            lblMealFood1.Size = new Size(188, 20);
            lblMealFood1.TabIndex = 34;
            lblMealFood1.Text = "Oatmeal Bowl";
            // 
            // lblMealKcal1
            // 
            lblMealKcal1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMealKcal1.ForeColor = Color.FromArgb(33, 41, 35);
            lblMealKcal1.Location = new Point(300, 48);
            lblMealKcal1.Name = "lblMealKcal1";
            lblMealKcal1.Size = new Size(102, 20);
            lblMealKcal1.TabIndex = 35;
            lblMealKcal1.Text = "450 kcal";
            lblMealKcal1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sepMeal1
            // 
            sepMeal1.BackColor = Color.FromArgb(229, 234, 227);
            sepMeal1.Location = new Point(18, 74);
            sepMeal1.Name = "sepMeal1";
            sepMeal1.Size = new Size(384, 1);
            sepMeal1.TabIndex = 36;
            // 
            // lblMealType2
            // 
            lblMealType2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMealType2.ForeColor = Color.FromArgb(110, 120, 112);
            lblMealType2.Location = new Point(18, 82);
            lblMealType2.Name = "lblMealType2";
            lblMealType2.Size = new Size(86, 20);
            lblMealType2.TabIndex = 37;
            lblMealType2.Text = "Lunch";
            // 
            // lblMealFood2
            // 
            lblMealFood2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMealFood2.ForeColor = Color.FromArgb(33, 41, 35);
            lblMealFood2.Location = new Point(106, 82);
            lblMealFood2.Name = "lblMealFood2";
            lblMealFood2.Size = new Size(188, 20);
            lblMealFood2.TabIndex = 38;
            lblMealFood2.Text = "Grilled Chicken Salad";
            // 
            // lblMealKcal2
            // 
            lblMealKcal2.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMealKcal2.ForeColor = Color.FromArgb(33, 41, 35);
            lblMealKcal2.Location = new Point(300, 82);
            lblMealKcal2.Name = "lblMealKcal2";
            lblMealKcal2.Size = new Size(102, 20);
            lblMealKcal2.TabIndex = 39;
            lblMealKcal2.Text = "600 kcal";
            lblMealKcal2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sepMeal2
            // 
            sepMeal2.BackColor = Color.FromArgb(229, 234, 227);
            sepMeal2.Location = new Point(18, 108);
            sepMeal2.Name = "sepMeal2";
            sepMeal2.Size = new Size(384, 1);
            sepMeal2.TabIndex = 40;
            // 
            // lblMealType3
            // 
            lblMealType3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMealType3.ForeColor = Color.FromArgb(110, 120, 112);
            lblMealType3.Location = new Point(18, 116);
            lblMealType3.Name = "lblMealType3";
            lblMealType3.Size = new Size(86, 20);
            lblMealType3.TabIndex = 41;
            lblMealType3.Text = "Snack";
            // 
            // lblMealFood3
            // 
            lblMealFood3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMealFood3.ForeColor = Color.FromArgb(33, 41, 35);
            lblMealFood3.Location = new Point(106, 116);
            lblMealFood3.Name = "lblMealFood3";
            lblMealFood3.Size = new Size(188, 20);
            lblMealFood3.TabIndex = 42;
            lblMealFood3.Text = "Yogurt & Granola";
            lblMealFood3.UseMnemonic = false;
            // 
            // lblMealKcal3
            // 
            lblMealKcal3.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMealKcal3.ForeColor = Color.FromArgb(33, 41, 35);
            lblMealKcal3.Location = new Point(300, 116);
            lblMealKcal3.Name = "lblMealKcal3";
            lblMealKcal3.Size = new Size(102, 20);
            lblMealKcal3.TabIndex = 43;
            lblMealKcal3.Text = "400 kcal";
            lblMealKcal3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sepMeal3
            // 
            sepMeal3.BackColor = Color.FromArgb(229, 234, 227);
            sepMeal3.Location = new Point(18, 142);
            sepMeal3.Name = "sepMeal3";
            sepMeal3.Size = new Size(384, 1);
            sepMeal3.TabIndex = 44;
            // 
            // lblMealType4
            // 
            lblMealType4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMealType4.ForeColor = Color.FromArgb(110, 120, 112);
            lblMealType4.Location = new Point(18, 150);
            lblMealType4.Name = "lblMealType4";
            lblMealType4.Size = new Size(86, 20);
            lblMealType4.TabIndex = 45;
            lblMealType4.Text = "Dinner";
            // 
            // lblMealFood4
            // 
            lblMealFood4.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMealFood4.ForeColor = Color.FromArgb(110, 120, 112);
            lblMealFood4.Location = new Point(106, 150);
            lblMealFood4.Name = "lblMealFood4";
            lblMealFood4.Size = new Size(188, 20);
            lblMealFood4.TabIndex = 46;
            lblMealFood4.Text = "Not logged yet";
            // 
            // lblMealKcal4
            // 
            lblMealKcal4.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMealKcal4.ForeColor = Color.FromArgb(33, 41, 35);
            lblMealKcal4.Location = new Point(300, 150);
            lblMealKcal4.Name = "lblMealKcal4";
            lblMealKcal4.Size = new Size(102, 20);
            lblMealKcal4.TabIndex = 47;
            lblMealKcal4.Text = "—";
            lblMealKcal4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // sepMeal4
            // 
            sepMeal4.BackColor = Color.FromArgb(229, 234, 227);
            sepMeal4.Location = new Point(18, 176);
            sepMeal4.Name = "sepMeal4";
            sepMeal4.Size = new Size(384, 1);
            sepMeal4.TabIndex = 48;
            // 
            // lblGoalProgress
            // 
            lblGoalProgress.AutoSize = true;
            lblGoalProgress.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGoalProgress.ForeColor = Color.FromArgb(33, 41, 35);
            lblGoalProgress.Location = new Point(18, 190);
            lblGoalProgress.Name = "lblGoalProgress";
            lblGoalProgress.Size = new Size(112, 19);
            lblGoalProgress.TabIndex = 49;
            lblGoalProgress.Text = "Daily calorie goal";
            // 
            // lblGoalPercent
            // 
            lblGoalPercent.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGoalPercent.ForeColor = Color.FromArgb(46, 94, 62);
            lblGoalPercent.Location = new Point(300, 190);
            lblGoalPercent.Name = "lblGoalPercent";
            lblGoalPercent.Size = new Size(102, 20);
            lblGoalPercent.TabIndex = 50;
            lblGoalPercent.Text = "72%";
            lblGoalPercent.TextAlign = ContentAlignment.MiddleRight;
            // 
            // prgCalories
            // 
            prgCalories.FillColor = Color.FromArgb(55, 119, 83);
            prgCalories.FillEndColor = Color.FromArgb(55, 119, 83);
            prgCalories.GoalMarker = 0;
            prgCalories.Location = new Point(18, 214);
            prgCalories.Maximum = 100;
            prgCalories.Name = "prgCalories";
            prgCalories.Size = new Size(384, 16);
            prgCalories.TabIndex = 51;
            prgCalories.TabStop = false;
            prgCalories.TrackColor = Color.FromArgb(224, 236, 221);
            prgCalories.Value = 72;
            // 
            // lblCaloriesRemaining
            // 
            lblCaloriesRemaining.AutoSize = true;
            lblCaloriesRemaining.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCaloriesRemaining.ForeColor = Color.FromArgb(110, 120, 112);
            lblCaloriesRemaining.Location = new Point(18, 235);
            lblCaloriesRemaining.Name = "lblCaloriesRemaining";
            lblCaloriesRemaining.Size = new Size(139, 15);
            lblCaloriesRemaining.TabIndex = 52;
            lblCaloriesRemaining.Text = "550 kcal remaining today";
            // 
            // btnQuickLogMeal
            // 
            btnQuickLogMeal.BackColor = Color.FromArgb(46, 94, 62);
            btnQuickLogMeal.Cursor = Cursors.Hand;
            btnQuickLogMeal.FlatAppearance.BorderSize = 0;
            btnQuickLogMeal.FlatAppearance.MouseOverBackColor = Color.FromArgb(62, 123, 79);
            btnQuickLogMeal.FlatStyle = FlatStyle.Flat;
            btnQuickLogMeal.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnQuickLogMeal.ForeColor = Color.White;
            btnQuickLogMeal.Image = Properties.Resources.btn_plus;
            btnQuickLogMeal.Location = new Point(18, 358);
            btnQuickLogMeal.Name = "btnQuickLogMeal";
            btnQuickLogMeal.Size = new Size(186, 44);
            btnQuickLogMeal.TabIndex = 53;
            btnQuickLogMeal.Tag = "round";
            btnQuickLogMeal.Text = "Log Meal";
            btnQuickLogMeal.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnQuickLogMeal.UseVisualStyleBackColor = false;
            btnQuickLogMeal.Click += btnQuickLogMeal_Click;
            // 
            // lblWaterProgress
            // 
            lblWaterProgress.Font = new Font("Segoe UI", 10F);
            lblWaterProgress.Location = new Point(18, 268);
            lblWaterProgress.Name = "lblWaterProgress";
            lblWaterProgress.Size = new Size(270, 20);
            lblWaterProgress.TabIndex = 54;
            lblWaterProgress.Text = "Daily water goal";
            // 
            // lblWaterPercent
            // 
            lblWaterPercent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblWaterPercent.ForeColor = Color.FromArgb(46, 94, 62);
            lblWaterPercent.Location = new Point(300, 268);
            lblWaterPercent.Name = "lblWaterPercent";
            lblWaterPercent.Size = new Size(102, 20);
            lblWaterPercent.TabIndex = 55;
            lblWaterPercent.Text = "60%";
            lblWaterPercent.TextAlign = ContentAlignment.MiddleRight;
            // 
            // prgWater
            // 
            prgWater.FillColor = Color.FromArgb(55, 119, 83);
            prgWater.FillEndColor = Color.FromArgb(55, 119, 83);
            prgWater.GoalMarker = 0;
            prgWater.Location = new Point(18, 292);
            prgWater.Maximum = 100;
            prgWater.Name = "prgWater";
            prgWater.Size = new Size(384, 16);
            prgWater.TabIndex = 56;
            prgWater.TabStop = false;
            prgWater.TrackColor = Color.FromArgb(224, 236, 221);
            prgWater.Value = 60;
            // 
            // lblWaterRemaining
            // 
            lblWaterRemaining.Font = new Font("Segoe UI", 9F);
            lblWaterRemaining.ForeColor = Color.FromArgb(110, 120, 112);
            lblWaterRemaining.Location = new Point(18, 313);
            lblWaterRemaining.Name = "lblWaterRemaining";
            lblWaterRemaining.Size = new Size(384, 22);
            lblWaterRemaining.TabIndex = 57;
            lblWaterRemaining.Text = "1.5 / 2.5 L";
            // 
            // btnLogWater
            // 
            btnLogWater.BackColor = Color.FromArgb(46, 94, 62);
            btnLogWater.Cursor = Cursors.Hand;
            btnLogWater.FlatAppearance.BorderSize = 0;
            btnLogWater.FlatAppearance.MouseOverBackColor = Color.FromArgb(62, 123, 79);
            btnLogWater.FlatStyle = FlatStyle.Flat;
            btnLogWater.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnLogWater.ForeColor = Color.White;
            btnLogWater.Image = Properties.Resources.btn_plus;
            btnLogWater.Location = new Point(216, 358);
            btnLogWater.Name = "btnLogWater";
            btnLogWater.Size = new Size(186, 44);
            btnLogWater.TabIndex = 54;
            btnLogWater.Tag = "round";
            btnLogWater.Text = "Log Water";
            btnLogWater.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLogWater.UseVisualStyleBackColor = false;
            btnLogWater.Click += btnLogWater_Click;
            // 
            // pnlWeightProgress
            // 
            pnlWeightProgress.BackColor = Color.White;
            pnlWeightProgress.Controls.Add(picWeightProgressIcon);
            pnlWeightProgress.Controls.Add(lblWeightProgressTitle);
            pnlWeightProgress.Controls.Add(picWeightChart);
            pnlWeightProgress.Controls.Add(lblWeightStartTitle);
            pnlWeightProgress.Controls.Add(lblWeightStartValue);
            pnlWeightProgress.Controls.Add(lblWeightCurrentTitle);
            pnlWeightProgress.Controls.Add(lblWeightCurrentValue);
            pnlWeightProgress.Controls.Add(lblWeightGoalTitle);
            pnlWeightProgress.Controls.Add(lblWeightGoalValue);
            pnlWeightProgress.Controls.Add(pnlWeightTip);
            pnlWeightProgress.Location = new Point(457, 228);
            pnlWeightProgress.Name = "pnlWeightProgress";
            pnlWeightProgress.Size = new Size(410, 424);
            pnlWeightProgress.TabIndex = 54;
            pnlWeightProgress.Tag = "round";
            // 
            // picWeightProgressIcon
            // 
            picWeightProgressIcon.Image = Properties.Resources.ic_chartline;
            picWeightProgressIcon.Location = new Point(18, 18);
            picWeightProgressIcon.Name = "picWeightProgressIcon";
            picWeightProgressIcon.Size = new Size(20, 20);
            picWeightProgressIcon.SizeMode = PictureBoxSizeMode.CenterImage;
            picWeightProgressIcon.TabIndex = 0;
            picWeightProgressIcon.TabStop = false;
            // 
            // lblWeightProgressTitle
            // 
            lblWeightProgressTitle.AutoSize = true;
            lblWeightProgressTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWeightProgressTitle.ForeColor = Color.FromArgb(33, 41, 35);
            lblWeightProgressTitle.Location = new Point(46, 16);
            lblWeightProgressTitle.Name = "lblWeightProgressTitle";
            lblWeightProgressTitle.Size = new Size(135, 21);
            lblWeightProgressTitle.TabIndex = 55;
            lblWeightProgressTitle.Text = "Weight Progress";
            // 
            // picWeightChart
            // 
            picWeightChart.BackColor = Color.White;
            picWeightChart.Location = new Point(10, 50);
            picWeightChart.Name = "picWeightChart";
            picWeightChart.Size = new Size(390, 230);
            picWeightChart.TabIndex = 56;
            // 
            // lblWeightStartTitle
            // 
            lblWeightStartTitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWeightStartTitle.ForeColor = Color.FromArgb(110, 120, 112);
            lblWeightStartTitle.Location = new Point(18, 296);
            lblWeightStartTitle.Name = "lblWeightStartTitle";
            lblWeightStartTitle.Size = new Size(120, 18);
            lblWeightStartTitle.TabIndex = 56;
            lblWeightStartTitle.Text = "Start";
            // 
            // lblWeightStartValue
            // 
            lblWeightStartValue.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWeightStartValue.ForeColor = Color.FromArgb(33, 41, 35);
            lblWeightStartValue.Location = new Point(18, 314);
            lblWeightStartValue.Name = "lblWeightStartValue";
            lblWeightStartValue.Size = new Size(120, 26);
            lblWeightStartValue.TabIndex = 57;
            lblWeightStartValue.Text = "69.0 kg";
            // 
            // lblWeightCurrentTitle
            // 
            lblWeightCurrentTitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWeightCurrentTitle.ForeColor = Color.FromArgb(110, 120, 112);
            lblWeightCurrentTitle.Location = new Point(148, 296);
            lblWeightCurrentTitle.Name = "lblWeightCurrentTitle";
            lblWeightCurrentTitle.Size = new Size(120, 18);
            lblWeightCurrentTitle.TabIndex = 58;
            lblWeightCurrentTitle.Text = "Current";
            // 
            // lblWeightCurrentValue
            // 
            lblWeightCurrentValue.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWeightCurrentValue.ForeColor = Color.FromArgb(46, 94, 62);
            lblWeightCurrentValue.Location = new Point(148, 314);
            lblWeightCurrentValue.Name = "lblWeightCurrentValue";
            lblWeightCurrentValue.Size = new Size(120, 26);
            lblWeightCurrentValue.TabIndex = 59;
            lblWeightCurrentValue.Text = "68.5 kg";
            // 
            // lblWeightGoalTitle
            // 
            lblWeightGoalTitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWeightGoalTitle.ForeColor = Color.FromArgb(110, 120, 112);
            lblWeightGoalTitle.Location = new Point(278, 296);
            lblWeightGoalTitle.Name = "lblWeightGoalTitle";
            lblWeightGoalTitle.Size = new Size(120, 18);
            lblWeightGoalTitle.TabIndex = 60;
            lblWeightGoalTitle.Text = "Goal";
            // 
            // lblWeightGoalValue
            // 
            lblWeightGoalValue.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWeightGoalValue.ForeColor = Color.FromArgb(33, 41, 35);
            lblWeightGoalValue.Location = new Point(278, 314);
            lblWeightGoalValue.Name = "lblWeightGoalValue";
            lblWeightGoalValue.Size = new Size(120, 26);
            lblWeightGoalValue.TabIndex = 61;
            lblWeightGoalValue.Text = "65.0 kg";
            // 
            // pnlWeightTip
            // 
            pnlWeightTip.BackColor = Color.FromArgb(236, 243, 232);
            pnlWeightTip.Controls.Add(lblWeightTip);
            pnlWeightTip.Location = new Point(18, 356);
            pnlWeightTip.Name = "pnlWeightTip";
            pnlWeightTip.Size = new Size(374, 46);
            pnlWeightTip.TabIndex = 62;
            pnlWeightTip.Tag = "round";
            // 
            // lblWeightTip
            // 
            lblWeightTip.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWeightTip.ForeColor = Color.FromArgb(46, 94, 62);
            lblWeightTip.Location = new Point(12, 0);
            lblWeightTip.Name = "lblWeightTip";
            lblWeightTip.Size = new Size(356, 46);
            lblWeightTip.TabIndex = 63;
            lblWeightTip.Text = "You've lost 0.5 kg in the last 30 days. Keep it up!";
            lblWeightTip.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(46, 94, 62);
            pnlSidebar.Controls.Add(picSidebarLogo);
            pnlSidebar.Controls.Add(lblSidebarBrand);
            pnlSidebar.Controls.Add(btnNavDashboard);
            pnlSidebar.Controls.Add(btnNavLogMeal);
            pnlSidebar.Controls.Add(btnNavManageMeals);
            pnlSidebar.Controls.Add(btnNavWeight);
            pnlSidebar.Controls.Add(btnNavAnalytics);
            pnlSidebar.Controls.Add(btnNavReports);
            pnlSidebar.Controls.Add(btnNavProfile);
            pnlSidebar.Controls.Add(btnNavLogout);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(210, 680);
            pnlSidebar.TabIndex = 1;
            // 
            // picSidebarLogo
            // 
            picSidebarLogo.Image = Properties.Resources.logo_small;
            picSidebarLogo.Location = new Point(88, 20);
            picSidebarLogo.Name = "picSidebarLogo";
            picSidebarLogo.Size = new Size(34, 34);
            picSidebarLogo.SizeMode = PictureBoxSizeMode.CenterImage;
            picSidebarLogo.TabIndex = 0;
            picSidebarLogo.TabStop = false;
            // 
            // lblSidebarBrand
            // 
            lblSidebarBrand.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSidebarBrand.ForeColor = Color.White;
            lblSidebarBrand.Location = new Point(0, 58);
            lblSidebarBrand.Name = "lblSidebarBrand";
            lblSidebarBrand.Size = new Size(210, 30);
            lblSidebarBrand.TabIndex = 2;
            lblSidebarBrand.Text = "NutriTrack";
            lblSidebarBrand.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnNavDashboard
            // 
            btnNavDashboard.BackColor = Color.FromArgb(78, 128, 92);
            btnNavDashboard.Cursor = Cursors.Hand;
            btnNavDashboard.FlatAppearance.BorderSize = 0;
            btnNavDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(78, 128, 92);
            btnNavDashboard.FlatStyle = FlatStyle.Flat;
            btnNavDashboard.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNavDashboard.ForeColor = Color.White;
            btnNavDashboard.Image = Properties.Resources.nav_dashboard;
            btnNavDashboard.ImageAlign = ContentAlignment.MiddleLeft;
            btnNavDashboard.Location = new Point(12, 110);
            btnNavDashboard.Name = "btnNavDashboard";
            btnNavDashboard.Padding = new Padding(14, 0, 0, 0);
            btnNavDashboard.Size = new Size(186, 40);
            btnNavDashboard.TabIndex = 3;
            btnNavDashboard.Tag = "round";
            btnNavDashboard.Text = "  Dashboard";
            btnNavDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnNavDashboard.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNavDashboard.UseVisualStyleBackColor = false;
            btnNavDashboard.Click += btnNavDashboard_Click;
            // 
            // btnNavLogMeal
            // 
            btnNavLogMeal.BackColor = Color.FromArgb(46, 94, 62);
            btnNavLogMeal.Cursor = Cursors.Hand;
            btnNavLogMeal.FlatAppearance.BorderSize = 0;
            btnNavLogMeal.FlatAppearance.MouseOverBackColor = Color.FromArgb(62, 112, 77);
            btnNavLogMeal.FlatStyle = FlatStyle.Flat;
            btnNavLogMeal.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNavLogMeal.ForeColor = Color.White;
            btnNavLogMeal.Image = Properties.Resources.nav_logmeal;
            btnNavLogMeal.ImageAlign = ContentAlignment.MiddleLeft;
            btnNavLogMeal.Location = new Point(12, 156);
            btnNavLogMeal.Name = "btnNavLogMeal";
            btnNavLogMeal.Padding = new Padding(14, 0, 0, 0);
            btnNavLogMeal.Size = new Size(186, 40);
            btnNavLogMeal.TabIndex = 4;
            btnNavLogMeal.Tag = "round";
            btnNavLogMeal.Text = "  Log Meal";
            btnNavLogMeal.TextAlign = ContentAlignment.MiddleLeft;
            btnNavLogMeal.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNavLogMeal.UseVisualStyleBackColor = false;
            btnNavLogMeal.Click += btnNavLogMeal_Click;
            // 
            // btnNavManageMeals
            // 
            btnNavManageMeals.BackColor = Color.FromArgb(46, 94, 62);
            btnNavManageMeals.Cursor = Cursors.Hand;
            btnNavManageMeals.FlatAppearance.BorderSize = 0;
            btnNavManageMeals.FlatAppearance.MouseOverBackColor = Color.FromArgb(62, 112, 77);
            btnNavManageMeals.FlatStyle = FlatStyle.Flat;
            btnNavManageMeals.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNavManageMeals.ForeColor = Color.White;
            btnNavManageMeals.Image = Properties.Resources.nav_manage;
            btnNavManageMeals.ImageAlign = ContentAlignment.MiddleLeft;
            btnNavManageMeals.Location = new Point(12, 202);
            btnNavManageMeals.Name = "btnNavManageMeals";
            btnNavManageMeals.Padding = new Padding(14, 0, 0, 0);
            btnNavManageMeals.Size = new Size(186, 40);
            btnNavManageMeals.TabIndex = 5;
            btnNavManageMeals.Tag = "round";
            btnNavManageMeals.Text = "  Manage Meals";
            btnNavManageMeals.TextAlign = ContentAlignment.MiddleLeft;
            btnNavManageMeals.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNavManageMeals.UseVisualStyleBackColor = false;
            btnNavManageMeals.Click += btnNavManageMeals_Click;
            // 
            // btnNavWeight
            // 
            btnNavWeight.BackColor = Color.FromArgb(46, 94, 62);
            btnNavWeight.Cursor = Cursors.Hand;
            btnNavWeight.FlatAppearance.BorderSize = 0;
            btnNavWeight.FlatAppearance.MouseOverBackColor = Color.FromArgb(62, 112, 77);
            btnNavWeight.FlatStyle = FlatStyle.Flat;
            btnNavWeight.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNavWeight.ForeColor = Color.White;
            btnNavWeight.Image = Properties.Resources.nav_weight;
            btnNavWeight.ImageAlign = ContentAlignment.MiddleLeft;
            btnNavWeight.Location = new Point(12, 248);
            btnNavWeight.Name = "btnNavWeight";
            btnNavWeight.Padding = new Padding(14, 0, 0, 0);
            btnNavWeight.Size = new Size(186, 40);
            btnNavWeight.TabIndex = 6;
            btnNavWeight.Tag = "round";
            btnNavWeight.Text = "  Weight";
            btnNavWeight.TextAlign = ContentAlignment.MiddleLeft;
            btnNavWeight.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNavWeight.UseVisualStyleBackColor = false;
            btnNavWeight.Click += btnNavWeight_Click;
            // 
            // btnNavAnalytics
            // 
            btnNavAnalytics.BackColor = Color.FromArgb(46, 94, 62);
            btnNavAnalytics.Cursor = Cursors.Hand;
            btnNavAnalytics.FlatAppearance.BorderSize = 0;
            btnNavAnalytics.FlatAppearance.MouseOverBackColor = Color.FromArgb(62, 112, 77);
            btnNavAnalytics.FlatStyle = FlatStyle.Flat;
            btnNavAnalytics.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNavAnalytics.ForeColor = Color.White;
            btnNavAnalytics.Image = Properties.Resources.nav_analytics;
            btnNavAnalytics.ImageAlign = ContentAlignment.MiddleLeft;
            btnNavAnalytics.Location = new Point(12, 294);
            btnNavAnalytics.Name = "btnNavAnalytics";
            btnNavAnalytics.Padding = new Padding(14, 0, 0, 0);
            btnNavAnalytics.Size = new Size(186, 40);
            btnNavAnalytics.TabIndex = 7;
            btnNavAnalytics.Tag = "round";
            btnNavAnalytics.Text = "  Analytics";
            btnNavAnalytics.TextAlign = ContentAlignment.MiddleLeft;
            btnNavAnalytics.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNavAnalytics.UseVisualStyleBackColor = false;
            btnNavAnalytics.Click += btnNavAnalytics_Click;
            // 
            // btnNavReports
            // 
            btnNavReports.BackColor = Color.FromArgb(46, 94, 62);
            btnNavReports.Cursor = Cursors.Hand;
            btnNavReports.FlatAppearance.BorderSize = 0;
            btnNavReports.FlatAppearance.MouseOverBackColor = Color.FromArgb(62, 112, 77);
            btnNavReports.FlatStyle = FlatStyle.Flat;
            btnNavReports.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNavReports.ForeColor = Color.White;
            btnNavReports.Image = Properties.Resources.nav_reports;
            btnNavReports.ImageAlign = ContentAlignment.MiddleLeft;
            btnNavReports.Location = new Point(12, 340);
            btnNavReports.Name = "btnNavReports";
            btnNavReports.Padding = new Padding(14, 0, 0, 0);
            btnNavReports.Size = new Size(186, 40);
            btnNavReports.TabIndex = 8;
            btnNavReports.Tag = "round";
            btnNavReports.Text = "  Reports";
            btnNavReports.TextAlign = ContentAlignment.MiddleLeft;
            btnNavReports.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNavReports.UseVisualStyleBackColor = false;
            btnNavReports.Click += btnNavReports_Click;
            // 
            // btnNavProfile
            // 
            btnNavProfile.BackColor = Color.FromArgb(46, 94, 62);
            btnNavProfile.Cursor = Cursors.Hand;
            btnNavProfile.FlatAppearance.BorderSize = 0;
            btnNavProfile.FlatAppearance.MouseOverBackColor = Color.FromArgb(62, 112, 77);
            btnNavProfile.FlatStyle = FlatStyle.Flat;
            btnNavProfile.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNavProfile.ForeColor = Color.White;
            btnNavProfile.Image = Properties.Resources.nav_profile;
            btnNavProfile.ImageAlign = ContentAlignment.MiddleLeft;
            btnNavProfile.Location = new Point(12, 386);
            btnNavProfile.Name = "btnNavProfile";
            btnNavProfile.Padding = new Padding(14, 0, 0, 0);
            btnNavProfile.Size = new Size(186, 40);
            btnNavProfile.TabIndex = 9;
            btnNavProfile.Tag = "round";
            btnNavProfile.Text = "  Profile";
            btnNavProfile.TextAlign = ContentAlignment.MiddleLeft;
            btnNavProfile.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNavProfile.UseVisualStyleBackColor = false;
            btnNavProfile.Click += btnNavProfile_Click;
            // 
            // btnNavLogout
            // 
            btnNavLogout.BackColor = Color.FromArgb(46, 94, 62);
            btnNavLogout.Cursor = Cursors.Hand;
            btnNavLogout.FlatAppearance.BorderSize = 0;
            btnNavLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(62, 112, 77);
            btnNavLogout.FlatStyle = FlatStyle.Flat;
            btnNavLogout.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNavLogout.ForeColor = Color.White;
            btnNavLogout.Image = Properties.Resources.nav_logout;
            btnNavLogout.ImageAlign = ContentAlignment.MiddleLeft;
            btnNavLogout.Location = new Point(12, 616);
            btnNavLogout.Name = "btnNavLogout";
            btnNavLogout.Padding = new Padding(14, 0, 0, 0);
            btnNavLogout.Size = new Size(186, 40);
            btnNavLogout.TabIndex = 10;
            btnNavLogout.Tag = "round";
            btnNavLogout.Text = "  Logout";
            btnNavLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnNavLogout.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNavLogout.UseVisualStyleBackColor = false;
            btnNavLogout.Click += btnNavLogout_Click;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 247, 242);
            ClientSize = new Size(1100, 680);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = Properties.Resources.app;
            MaximizeBox = false;
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NutriTrack - Dashboard";
            Load += DashboardForm_Load;
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            pnlDate.ResumeLayout(false);
            pnlDate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCalendar).EndInit();
            pnlStatCalories.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picStatCalories).EndInit();
            pnlStatProtein.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picStatProtein).EndInit();
            pnlStatWater.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picStatWater).EndInit();
            pnlStatWeight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picStatWeight).EndInit();
            pnlTodayMeals.ResumeLayout(false);
            pnlTodayMeals.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picTodayMealsIcon).EndInit();
            pnlWeightProgress.ResumeLayout(false);
            pnlWeightProgress.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picWeightProgressIcon).EndInit();
            pnlWeightTip.ResumeLayout(false);
            pnlSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picSidebarLogo).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.PictureBox picSidebarLogo;
        private System.Windows.Forms.Label lblSidebarBrand;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavLogMeal;
        private System.Windows.Forms.Button btnNavManageMeals;
        private System.Windows.Forms.Button btnNavWeight;
        private System.Windows.Forms.Button btnNavAnalytics;
        private System.Windows.Forms.Button btnNavReports;
        private System.Windows.Forms.Button btnNavProfile;
        private System.Windows.Forms.Button btnNavLogout;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblWelcomeSub;
        private System.Windows.Forms.Panel pnlDate;
        private System.Windows.Forms.PictureBox picCalendar;
        private System.Windows.Forms.Label lblToday;
        private System.Windows.Forms.Panel pnlStatCalories;
        private System.Windows.Forms.PictureBox picStatCalories;
        private System.Windows.Forms.Label lblStatCaloriesTitle;
        private System.Windows.Forms.Label lblStatCaloriesValue;
        private System.Windows.Forms.Label lblStatCaloriesSub;
        private System.Windows.Forms.Panel pnlStatProtein;
        private System.Windows.Forms.PictureBox picStatProtein;
        private System.Windows.Forms.Label lblStatProteinTitle;
        private System.Windows.Forms.Label lblStatProteinValue;
        private System.Windows.Forms.Label lblStatProteinSub;
        private System.Windows.Forms.Panel pnlStatWater;
        private System.Windows.Forms.PictureBox picStatWater;
        private System.Windows.Forms.Label lblStatWaterTitle;
        private System.Windows.Forms.Label lblStatWaterValue;
        private System.Windows.Forms.Label lblStatWaterSub;
        private System.Windows.Forms.Panel pnlStatWeight;
        private System.Windows.Forms.PictureBox picStatWeight;
        private System.Windows.Forms.Label lblStatWeightTitle;
        private System.Windows.Forms.Label lblStatWeightValue;
        private System.Windows.Forms.Label lblStatWeightSub;
        private System.Windows.Forms.Panel pnlTodayMeals;
        private System.Windows.Forms.PictureBox picTodayMealsIcon;
        private System.Windows.Forms.Label lblTodayMealsTitle;
        private System.Windows.Forms.Label lblMealType1;
        private System.Windows.Forms.Label lblMealFood1;
        private System.Windows.Forms.Label lblMealKcal1;
        private System.Windows.Forms.Panel sepMeal1;
        private System.Windows.Forms.Label lblMealType2;
        private System.Windows.Forms.Label lblMealFood2;
        private System.Windows.Forms.Label lblMealKcal2;
        private System.Windows.Forms.Panel sepMeal2;
        private System.Windows.Forms.Label lblMealType3;
        private System.Windows.Forms.Label lblMealFood3;
        private System.Windows.Forms.Label lblMealKcal3;
        private System.Windows.Forms.Panel sepMeal3;
        private System.Windows.Forms.Label lblMealType4;
        private System.Windows.Forms.Label lblMealFood4;
        private System.Windows.Forms.Label lblMealKcal4;
        private System.Windows.Forms.Panel sepMeal4;
        private System.Windows.Forms.Label lblGoalProgress;
        private System.Windows.Forms.Label lblGoalPercent;
        private NutriTrack.RoundedProgressBar prgCalories;
        private System.Windows.Forms.Label lblCaloriesRemaining;
        private System.Windows.Forms.Button btnQuickLogMeal;
        private System.Windows.Forms.Label lblWaterProgress;
        private System.Windows.Forms.Label lblWaterPercent;
        private NutriTrack.RoundedProgressBar prgWater;
        private System.Windows.Forms.Label lblWaterRemaining;
        private System.Windows.Forms.Button btnLogWater;
        private System.Windows.Forms.Panel pnlWeightProgress;
        private System.Windows.Forms.PictureBox picWeightProgressIcon;
        private System.Windows.Forms.Label lblWeightProgressTitle;
        private NutriTrack.DynamicChart picWeightChart;
        private System.Windows.Forms.Label lblWeightStartTitle;
        private System.Windows.Forms.Label lblWeightStartValue;
        private System.Windows.Forms.Label lblWeightCurrentTitle;
        private System.Windows.Forms.Label lblWeightCurrentValue;
        private System.Windows.Forms.Label lblWeightGoalTitle;
        private System.Windows.Forms.Label lblWeightGoalValue;
        private System.Windows.Forms.Panel pnlWeightTip;
        private System.Windows.Forms.Label lblWeightTip;
    }
}
