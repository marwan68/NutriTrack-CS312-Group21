using System;
using System.Drawing;
using System.Windows.Forms;

namespace NutriTrack
{
    /// <summary>Small modal editor used by Manage Meals; it does not replace the existing form.</summary>
    internal sealed class MealEditDialog : Form
    {
        private readonly TextBox txtName = new();
        private readonly ComboBox cmbType = new();
        private readonly DateTimePicker dtpDate = new();
        private readonly DateTimePicker dtpTime = new();
        private readonly NumericUpDown nudCalories = MakeNumber(99999999.99m, 2);
        private readonly NumericUpDown nudProtein = MakeNumber(999999.99m, 2);
        private readonly NumericUpDown nudCarbs = MakeNumber(999999.99m, 2);
        private readonly NumericUpDown nudFat = MakeNumber(999999.99m, 2);
        private readonly TextBox txtNotes = new();

        internal string FoodName => txtName.Text.Trim();
        internal string MealType => cmbType.Text;
        internal DateTime MealDate => dtpDate.Value.Date;
        internal TimeSpan? MealTime => dtpTime.Checked ? dtpTime.Value.TimeOfDay : null;
        internal decimal Calories => nudCalories.Value;
        internal decimal Protein => nudProtein.Value;
        internal decimal Carbs => nudCarbs.Value;
        internal decimal Fat => nudFat.Value;
        internal string Notes => txtNotes.Text;

        internal MealEditDialog(TrackingData.Meal meal)
        {
            Text = "Edit Meal";
            ClientSize = new Size(520, 610);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9.5f);

            var title = new Label
            {
                Text = "Edit Meal",
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 41, 35),
                Location = new Point(24, 18),
                AutoSize = true
            };
            Controls.Add(title);

            AddLabel("Food name", 24, 70);
            txtName.SetBounds(180, 66, 300, 30);
            txtName.MaxLength = 150;
            txtName.Text = meal.Name;
            Controls.Add(txtName);

            AddLabel("Meal type", 24, 116);
            cmbType.SetBounds(180, 112, 300, 30);
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Items.AddRange(new object[] { "Breakfast", "Lunch", "Dinner", "Snack" });
            cmbType.SelectedItem = meal.Type;
            if (cmbType.SelectedIndex < 0)
            {
                cmbType.Items.Add(meal.Type);
                cmbType.SelectedItem = meal.Type;
            }
            Controls.Add(cmbType);

            AddLabel("Date", 24, 162);
            dtpDate.SetBounds(180, 158, 300, 30);
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.MaxDate = DateTime.Today;
            dtpDate.Value = meal.Date.Date > DateTime.Today ? DateTime.Today : meal.Date.Date;
            Controls.Add(dtpDate);

            AddLabel("Time", 24, 208);
            dtpTime.SetBounds(180, 204, 300, 30);
            dtpTime.Format = DateTimePickerFormat.Time;
            dtpTime.ShowUpDown = true;
            dtpTime.ShowCheckBox = true;
            dtpTime.Value = DateTime.Today.Add(meal.Time ?? TimeSpan.Zero);
            dtpTime.Checked = meal.Time.HasValue;
            Controls.Add(dtpTime);

            AddLabel("Calories (kcal)", 24, 254);
            AddNumber(nudCalories, 180, 250);
            nudCalories.Value = Clamp(meal.Calories, nudCalories);

            AddLabel("Protein (g)", 24, 300);
            AddNumber(nudProtein, 180, 296);
            nudProtein.Value = Clamp(meal.Protein, nudProtein);

            AddLabel("Carbs (g)", 24, 346);
            AddNumber(nudCarbs, 180, 342);
            nudCarbs.Value = Clamp(meal.Carbs, nudCarbs);

            AddLabel("Fat (g)", 24, 392);
            AddNumber(nudFat, 180, 388);
            nudFat.Value = Clamp(meal.Fat, nudFat);

            AddLabel("Notes", 24, 438);
            txtNotes.SetBounds(180, 434, 300, 78);
            txtNotes.MaxLength = 1000;
            txtNotes.Multiline = true;
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Text = meal.Notes ?? string.Empty;
            Controls.Add(txtNotes);

            var cancel = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Bounds = new Rectangle(180, 545, 140, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(232, 239, 229),
                ForeColor = Color.FromArgb(46, 94, 62)
            };
            var save = new Button
            {
                Text = "Save Changes",
                Bounds = new Rectangle(340, 545, 140, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(46, 94, 62),
                ForeColor = Color.White
            };
            save.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(FoodName))
                {
                    MessageBox.Show("Enter a food name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtName.Focus();
                    return;
                }
                if (!InputValidation.Check(this, () =>
                {
                    InputValidation.Selection(cmbType, "a meal type");
                    InputValidation.Number(nudCalories, "Calories");
                    InputValidation.Number(nudProtein, "Protein");
                    InputValidation.Number(nudCarbs, "Carbs");
                    InputValidation.Number(nudFat, "Fat");
                    InputValidation.Meal(FoodName, MealType, MealDate, MealTime,
                        Calories, Protein, Carbs, Fat, Notes);
                })) return;
                DialogResult = DialogResult.OK;
                Close();
            };
            Controls.Add(cancel);
            Controls.Add(save);
            AcceptButton = save;
            CancelButton = cancel;
            UiHelper.ApplyRoundedCorners(this);
        }

        private void AddLabel(string text, int x, int y)
        {
            Controls.Add(new Label
            {
                Text = text,
                Location = new Point(x, y + 5),
                Size = new Size(145, 24),
                ForeColor = Color.FromArgb(55, 65, 57)
            });
        }

        private void AddNumber(NumericUpDown control, int x, int y)
        {
            control.SetBounds(x, y, 300, 30);
            Controls.Add(control);
        }

        private static NumericUpDown MakeNumber(decimal max, int decimals) => new StrictNumericUpDown()
        {
            Minimum = 0,
            Maximum = max,
            DecimalPlaces = decimals,
            Increment = 0.5m,
            ThousandsSeparator = true
        };

        private static decimal Clamp(decimal value, NumericUpDown control) =>
            Math.Min(control.Maximum, Math.Max(control.Minimum, value));
    }
}
