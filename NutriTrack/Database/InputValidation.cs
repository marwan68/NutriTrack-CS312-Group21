using System;
using System.Globalization;
using System.Net.Mail;
using System.Windows.Forms;

namespace NutriTrack
{
    // Point 12: reusable checks, independent of SQL Server.
    internal static class InputValidation
    {
        internal static bool Check(IWin32Window owner, Action validate)
        {
            try { validate(); return true; }
            catch (ArgumentException ex)
            {
                MessageBox.Show(owner, ex.Message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        internal static void Required(string value, int max, string field)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(field + " is required.");
            if (value.Trim().Length > max)
                throw new ArgumentException(field + " must contain at most " + max + " characters.");
        }

        internal static void Email(string value)
        {
            Required(value, 254, "Email");
            string email = value.Trim();
            if (!MailAddress.TryCreate(email, out MailAddress address) ||
                !string.Equals(address.Address, email, StringComparison.Ordinal) ||
                !email.Contains('@'))
                throw new ArgumentException("Please enter a valid email address.");
        }

        internal static void Login(string identifier, string password)
        {
            Required(identifier, 254, "Email or User ID");
            if (!int.TryParse(identifier.Trim(), out int id) || id <= 0)
                Email(identifier);
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Please enter your password.");
        }

        internal static void UniversityID(string value)
        {
            string id = (value ?? "").Trim();
            if (id.Length != 9 || System.Linq.Enumerable.Any(id, c => c < '0' || c > '9'))
                throw new ArgumentException("Enter a valid nine-digit University ID.");
        }

        internal static void Range(decimal value, decimal minimum, decimal maximum, string field)
        {
            if (value < minimum || value > maximum)
                throw new ArgumentException($"{field} must be between {minimum:0.##} and {maximum:0.##}.");
        }

        // NumericUpDown already limits values; also check its current text when available.
        internal static void Number(NumericUpDown control, string field)
        {
            try
            {
                if (!decimal.TryParse(control.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal value))
                    throw new ArgumentException(field + " must be a valid number.");
                Range(value, control.Minimum, control.Maximum, field);
                if (decimal.Round(value, Math.Min(control.DecimalPlaces, 28)) != value)
                    throw new ArgumentException($"{field} allows at most {control.DecimalPlaces} decimal places.");
            }
            catch (ArgumentException)
            {
                control.Focus();
                control.Select(0, control.Text.Length);
                throw;
            }
        }

        internal static void Selection(ComboBox control, string field)
        {
            if (control.SelectedIndex < 0 || string.IsNullOrWhiteSpace(control.Text))
                throw new ArgumentException("Please select " + field + ".");
        }

        internal static void DateNotFuture(DateTime date, string field)
        {
            if (date.Date > DateTime.Today)
                throw new ArgumentException(field + " cannot be in the future.");
        }

        internal static void Meal(string name, string type, DateTime date, TimeSpan? time,
            decimal calories, decimal protein, decimal carbs, decimal fat, string notes)
        {
            Required(name, 150, "Food name");
            Required(type, 30, "Meal type");
            DateNotFuture(date, "Meal date");
            if (time.HasValue && (time.Value < TimeSpan.Zero || time.Value >= TimeSpan.FromDays(1)))
                throw new ArgumentException("Meal time must be within a single day.");
            Range(calories, 0, 99999999.99m, "Calories");
            Range(protein, 0, 999999.99m, "Protein");
            Range(carbs, 0, 999999.99m, "Carbs");
            Range(fat, 0, 999999.99m, "Fat");
            if (notes != null && notes.Trim().Length > 1000)
                throw new ArgumentException("Notes must contain at most 1000 characters.");
        }

        internal static void Weight(DateTime date, decimal kg)
        {
            DateNotFuture(date, "Weight date");
            Range(kg, 20, 300, "Weight (kg)");
        }

        internal static void Water(int amountMl) => Range(amountMl, 1, 5000, "Water (mL)");

        internal static void Profile(string name, string email, int age, string gender,
            decimal height, string goal, decimal targetWeight, int calories)
        {
            Required(name, 100, "Full name");
            Email(email);
            Range(age, 10, 120, "Age");
            Required(gender, 30, "Gender");
            if (gender != "Female" && gender != "Male")
                throw new ArgumentException("Please select a gender from the list.");
            Range(height, 100, 250, "Height (cm)");
            Required(goal, 50, "Goal");
            if (goal != "Lose Weight" && goal != "Maintain Weight" && goal != "Gain Weight")
                throw new ArgumentException("Please select a goal from the list.");
            Range(targetWeight, 20, 300, "Target weight (kg)");
            Range(calories, 800, 6000, "Daily calorie goal");
        }
    }
}
