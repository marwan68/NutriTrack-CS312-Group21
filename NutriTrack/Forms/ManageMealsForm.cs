using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace NutriTrack
{
    public partial class ManageMealsForm : Form
    {
        // Point 8: the grid binds to an in-memory DataTable through a BindingSource.
        private readonly BindingSource mealsBindingSource = new BindingSource();
        private DataSet boundResults;
        private bool bindingDisposed;
        // Only Search or Enter commits the typed search text.
        private string appliedSearch = string.Empty;

        public ManageMealsForm()
        {
            InitializeComponent();
            txtSearch.MaxLength = 150;
            AcceptButton = btnSearch;
            ConfigureMealBinding();
        }

        private void ConfigureMealBinding()
        {
            // Retain the original designer columns, widths, headers and colors.
            dgvMeals.AutoGenerateColumns = false;
            colMealName.DataPropertyName = "FoodName";
            colMealType.DataPropertyName = "TypeName";
            colCalories.DataPropertyName = "Calories";
            colProtein.DataPropertyName = "ProteinG";
            colDate.DataPropertyName = "MealDate";
            colCalories.DefaultCellStyle.Format = "0.##";
            colProtein.DefaultCellStyle.Format = "0.##";
            colDate.DefaultCellStyle.Format = "dd/MM/yyyy";
            colMealName.SortMode = DataGridViewColumnSortMode.Automatic;
            colMealType.SortMode = DataGridViewColumnSortMode.Automatic;
            colCalories.SortMode = DataGridViewColumnSortMode.Automatic;
            colProtein.SortMode = DataGridViewColumnSortMode.Automatic;
            colDate.SortMode = DataGridViewColumnSortMode.Automatic;
            // Action columns are not bound to SQL fields.
            colEdit.SortMode = DataGridViewColumnSortMode.NotSortable;
            colDelete.SortMode = DataGridViewColumnSortMode.NotSortable;
            colEdit.DefaultCellStyle.NullValue = colEdit.Image;
            colDelete.DefaultCellStyle.NullValue = colDelete.Image;
            dgvMeals.CellFormatting += dgvMeals_CellFormatting;
            dgvMeals.ReadOnly = true;
            dgvMeals.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMeals.MultiSelect = false;
            dgvMeals.DataSource = mealsBindingSource;
            dgvMeals.CellDoubleClick += dgvMeals_CellDoubleClick;
            KeyPreview = true;
            KeyDown += (sender, e) =>
            {
                if (e.KeyCode != Keys.F5) return;
                e.Handled = true;
                e.SuppressKeyPress = true;
                ReloadMealsFromDatabase();
            };
        }

        private void dgvMeals_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (e.ColumnIndex == colEdit.Index)
            {
                e.Value = colEdit.Image;
                e.FormattingApplied = true;
            }
            else if (e.ColumnIndex == colDelete.Index)
            {
                e.Value = colDelete.Image;
                e.FormattingApplied = true;
            }
        }

        private void ClearBoundMeals()
        {
            // Detach the data before disposing its owning DataSet.
            mealsBindingSource.DataSource = null;
            boundResults?.Dispose();
            boundResults = null;
        }

        private void DisposeMealBinding()
        {
            if (bindingDisposed) return;
            bindingDisposed = true;
            if (dgvMeals != null && !dgvMeals.IsDisposed)
            {
                dgvMeals.CellFormatting -= dgvMeals_CellFormatting;
                dgvMeals.CellDoubleClick -= dgvMeals_CellDoubleClick;
                dgvMeals.DataSource = null;
            }
            ClearBoundMeals();
            mealsBindingSource.Dispose();
        }

        private void btnNavDashboard_Click(object sender, EventArgs e) => Navigator.Go(this, new DashboardForm());
        private void btnNavLogMeal_Click(object sender, EventArgs e) => Navigator.Go(this, new LogMealForm());
        private void btnNavManageMeals_Click(object sender, EventArgs e) { }
        private void btnNavWeight_Click(object sender, EventArgs e) => Navigator.Go(this, new WeightForm());
        private void btnNavAnalytics_Click(object sender, EventArgs e) => Navigator.Go(this, new AnalyticsForm());
        private void btnNavReports_Click(object sender, EventArgs e) => Navigator.Go(this, new ReportsForm());
        private void btnNavProfile_Click(object sender, EventArgs e) => Navigator.Go(this, new ProfileForm());

        private void btnNavLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Logout",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                TrackingData.ClearSession();
                Navigator.Go(this, new LoginForm());
            }
        }

        private void ManageMealsForm_Load(object sender, EventArgs e)
        {
            UiHelper.ApplyRoundedCorners(this);
            cmbFilterType.SelectedIndex = 0;
            cmbFilterType.SelectedIndexChanged += (s, args) =>
            {
                if (!updatingMealTypes)
                    ReloadMealsFromDatabase();
            };
            ReloadMealsFromDatabase();
        }

        // ExecuteScalar retrieval: count, sum, maximum and minimum calories.
        // These are database values for the signed-in user, not in-memory estimates.
        private void RefreshDatabaseSummary()
        {
            var summary = NutriTrackRepository.GetCurrentUserMealSummary();

            lblHeaderSubtitle.AutoSize = false;
            lblHeaderSubtitle.Size = new System.Drawing.Size(610, 24);
            lblHeaderSubtitle.AutoEllipsis = true;
            lblHeaderSubtitle.Text = summary.Count == 0
                ? "No saved meals yet. Add a meal to begin."
                : $"{summary.Count} saved meals  •  {summary.TotalCalories:N0} kcal total  •  " +
                  $"Highest: {summary.MaximumCalories:N0} kcal  •  Lowest: {summary.MinimumCalories:N0} kcal";
        }

        private bool mealsLoaded;
        private bool updatingMealTypes;

        private void ReloadMealsFromDatabase(string completedOperation = null, int? preferredMealID = null)
        {
            // Capture identity and sorting before detaching the old DataTable.
            mealsLoaded = false;
            try
            {
                int? selectedID = preferredMealID ?? SelectedMealID();
                string sort = mealsBindingSource.Sort;
                ClearBoundMeals();
                NutriTrackRepository.LoadCurrentUserData();
                RefreshMeals();
                if (!string.IsNullOrWhiteSpace(sort))
                    mealsBindingSource.Sort = sort;
                RestoreMealSelection(selectedID);
                RefreshDatabaseSummary();
                mealsLoaded = true;
                if (completedOperation != null)
                    MessageBox.Show(completedOperation, "Meal Management", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                mealsLoaded = false;
                ClearBoundMeals();
                lblHeaderSubtitle.Text = "Unable to refresh meals. Press F5, click Search or reopen this page to retry.";
                MessageBox.Show((completedOperation == null ? "Unable to load meals." : completedOperation + "\nThe change was saved, but the display could not refresh.") +
                    "\n" + DatabaseErrors.Describe(ex), "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                mealsLoaded = false;
                ClearBoundMeals();
                lblHeaderSubtitle.Text = "Unable to refresh meals. Press F5, click Search or reopen this page to retry.";
                MessageBox.Show((completedOperation == null ? "Unable to load meals." : completedOperation + "\nThe change was saved, but the display could not refresh.") +
                    "\n" + DatabaseErrors.DescribeUnexpected(ex), "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Search/filter the database itself, not TrackingData.Meals.
        private void RefreshMeals()
        {
            string mealType = cmbFilterType.SelectedIndex <= 0 ? null : cmbFilterType.Text;
            DataSet results = NutriTrackRepository.SearchMeals(appliedSearch, mealType);
            try
            {
                DataTable meals = results.Tables["Meals"]
                    ?? throw new InvalidOperationException("The Meals result table is missing.");
                DataTable types = results.Tables["MealTypes"]
                    ?? throw new InvalidOperationException("The MealTypes result table is missing.");
                // Fill has completed and the SQL connection is closed.
                RefreshMealTypes(types);
                ClearBoundMeals();
                // Keep the DataSet alive while its DataTable is bound to the grid.
                boundResults = results;
                results = null; // ownership transferred to the form
                mealsBindingSource.DataSource = meals;
                dgvMeals.ClearSelection();
            }
            finally
            {
                // Dispose an unbound result if a failure happened before transfer.
                results?.Dispose();
            }
        }

        // Keep the same filter UI, but retrieve valid meal types from SQL Server.
        private void RefreshMealTypes(DataTable types)
        {
            string selectedType = cmbFilterType.SelectedIndex <= 0 ? null : cmbFilterType.Text;
            var options = new System.Collections.Generic.List<string> { "All Meals" };
            foreach (DataRow row in types.Rows)
            {
                string typeName = row.Field<string>("TypeName");
                if (!string.IsNullOrWhiteSpace(typeName))
                    options.Add(typeName);
            }

            // Preserve the current filter even if a category was removed externally;
            // the current query correctly returns no matches in that case.
            if (selectedType != null && !options.Contains(selectedType))
                options.Add(selectedType);

            bool optionsUnchanged = cmbFilterType.Items.Count == options.Count;
            for (int i = 0; optionsUnchanged && i < options.Count; i++)
                optionsUnchanged = string.Equals(cmbFilterType.Items[i].ToString(), options[i], StringComparison.Ordinal);
            if (optionsUnchanged)
                return;

            updatingMealTypes = true;
            try
            {
                cmbFilterType.BeginUpdate();
                cmbFilterType.Items.Clear();
                cmbFilterType.Items.AddRange(options.ToArray());
                cmbFilterType.SelectedIndex = selectedType == null ? 0 : options.IndexOf(selectedType);
            }
            finally
            {
                cmbFilterType.EndUpdate();
                updatingMealTypes = false;
            }
        }

        private int? SelectedMealID()
        {
            if (dgvMeals.SelectedRows.Count == 1 &&
                dgvMeals.SelectedRows[0].DataBoundItem is DataRowView row)
                return row.Row.Field<int>("MealID");
            return null;
        }

        private void RestoreMealSelection(int? mealID)
        {
            dgvMeals.ClearSelection();
            dgvMeals.CurrentCell = null;
            if (!mealID.HasValue) return;
            foreach (DataGridViewRow gridRow in dgvMeals.Rows)
            {
                if (gridRow.DataBoundItem is DataRowView row &&
                    row.Row.Field<int>("MealID") == mealID.Value)
                {
                    dgvMeals.CurrentCell = gridRow.Cells[colMealName.Index];
                    gridRow.Selected = true;
                    break;
                }
            }
        }

        private void btnAddNewMeal_Click(object sender, EventArgs e)
        {
            Navigator.Go(this, new LogMealForm());
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text.Trim().Length > 150)
            {
                MessageBox.Show("Search text must contain at most 150 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            appliedSearch = txtSearch.Text.Trim();
            ReloadMealsFromDatabase();
        }

        private void dgvMeals_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Double-click a data cell to edit; action icons keep their existing behavior.
            if (e.ColumnIndex < 0 || e.ColumnIndex == colEdit.Index || e.ColumnIndex == colDelete.Index)
                return;
            RunMealAction(e.RowIndex, true);
        }

        private void dgvMeals_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex < 0 || (e.ColumnIndex != colEdit.Index && e.ColumnIndex != colDelete.Index)) return;
            RunMealAction(e.RowIndex, e.ColumnIndex == colEdit.Index);
        }

        private void RunMealAction(int rowIndex, bool edit)
        {
            if (!mealsLoaded || rowIndex < 0 || rowIndex >= dgvMeals.Rows.Count) return;
            if (!(dgvMeals.Rows[rowIndex].DataBoundItem is DataRowView selectedRow)) return;

            try
            {
                int mealID = selectedRow.Row.Field<int>("MealID");
                // Retrieve the latest persisted values, not an older in-memory snapshot.
                TrackingData.Meal meal = NutriTrackRepository.GetMealByID(mealID);
                if (meal == null)
                {
                    MessageBox.Show("This meal no longer exists. The list will reload.", "Meal Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ReloadMealsFromDatabase();
                    return;
                }
                if (edit)
                {
                    using (MealEditDialog dialog = new MealEditDialog(meal))
                    {
                        if (dialog.ShowDialog(this) != DialogResult.OK) return;
                        int affectedRows = NutriTrackRepository.UpdateMeal(
                            mealID, dialog.FoodName, dialog.MealType, dialog.MealDate,
                            dialog.MealTime, dialog.Calories, dialog.Protein, dialog.Carbs,
                            dialog.Fat, dialog.Notes, meal.Photo);
                        ReloadMealsFromDatabase($"Meal updated successfully. Rows updated: {affectedRows}.", mealID);
                    }
                }
                else if (MessageBox.Show("Delete \"" + meal.Name + "\" permanently?", "Delete Meal",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    int affectedRows = NutriTrackRepository.DeleteMeal(mealID);
                    ReloadMealsFromDatabase($"Meal deleted successfully. Rows deleted: {affectedRows}.");
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("The meal operation failed:\n" + DatabaseErrors.Describe(ex), "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("The meal operation failed:\n" + DatabaseErrors.DescribeUnexpected(ex), "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
