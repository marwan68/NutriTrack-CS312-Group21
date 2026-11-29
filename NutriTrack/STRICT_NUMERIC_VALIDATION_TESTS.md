# Point 12 follow-up: strict numeric entry

Native NumericUpDown clamps typed input when it validates on focus loss. The new StrictNumericUpDown preserves invalid typed text in both validation and formatting paths, allowing the existing InputValidation.Number calls to reject it before any database write. The repository's existing validation remains in place.

Applied to Log Meal, Edit Meal, Weight, Profile numeric inputs and Water amount. Existing minimum/maximum, precision, layout and control names are unchanged. Water preset buttons intentionally replace invalid input with the selected valid amount.

## Manual tests (Windows / SQL Server)
1. Log Meal: enter a unique name, select a type, set protein to -10, click Add Meal. Expect a warning and no INSERT. Repeat independently for carbs, fat and calories. Try both keyboard input and paste, and tab away before submitting.
2. Enter 0 for a macro; expect valid input. Correct all invalid values and save a meal; expect success.
3. Manage Meals: edit the test meal, enter negative protein/carbs/fat, save. Expect warning and unchanged SQL record. Correct the value and save; expect update.
4. Weight: enter -70, 0, 19 or 301; click Add Weight. Expect range warning (20 to 300 kg), no INSERT or UPDATE. Enter 70.5 and save successfully.
5. Water: enter a negative amount, attempt save; expect warning. Choose a valid preset and save successfully.
6. Profile: enter negative target weight, height or calorie goal; expect warning, no update. Correct and save.
7. Try a blank number, pasted nonnumeric text and too many fractional digits; expect clear validation warnings before saving.
8. Verify persisted values in SSMS and reopen the application.

No schema changes. No original files deleted. Static archive/source checks only; Windows Forms runtime and SQL Server tests must be run on the target computer.
