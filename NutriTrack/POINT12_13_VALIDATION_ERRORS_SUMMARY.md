# Points 12 and 13 — Input Validation and Database Exception Handling

Based on Point 10–11. No schema, Designer, resources, team roster or existing feature files removed. No changes to SQL connection string. Keep the local team roster private.

## Point 12
`Database/InputValidation.cs` provides reusable checks. Forms validate input before calling the database. The repository repeats checks on meal creation/editing, weight, water, profile and normal/development login before opening connections. Register also checks required fields, email, password length/confirmation and terms before opening its connection. Search retains its 150-character limit. NumericUpDown controls enforce their existing limits; the checks validate the current text and value. Windows Forms may normalize or clamp typed invalid numeric input before the Save event; the normalized value must still satisfy the bounds. Existing edit-meal limits match the SQL decimal columns; the Log Meal screen retains its original narrower limits. Zero calories/macros are permitted. Optional notes and meal times remain optional.

## Point 13
`Database/DatabaseErrors.cs` maps SqlException.Number to readable messages for connectivity/access, duplicate unique values, constraints, missing fields/objects, invalid types/ranges, timeout/deadlock and other execution errors. It reports the error number and writes diagnostic metadata to Trace. The forms explicitly catch SqlException before Exception. Existing separate post-save reload catches are retained; a refresh failure must not be mistaken for a failed write. The team dialog uses finally to restore its Continue button, and the bound DataSet refresh retains its finally cleanup. `using` continues to dispose connections, commands, readers, transactions and adapters even when an exception occurs. Rollback helper records a rollback failure without masking the original exception. Profile save is disabled if loading the stored profile failed. Invalid selected image files are caught.

## Test on Windows (Debug mode)
1. Rebuild Solution and test normal login and Team Access.
2. Try an empty food name, invalid registration/profile email, mismatched registration passwords, unchecked terms, and an invalid University ID. Expect clear warnings and no new rows. Try weight, water and meal numeric controls with nonnumeric and out-of-range values; controls should reject/normalize them and only valid values may reach SQL.
3. Register with a unique test email and then attempt the same email again. Expect a duplicate warning (2601/2627), not a crash. Check only one account exists.
4. To test an unavailable database safely, make a separate copy of the project, replace the database name in DatabaseConnection.cs with a nonexistent name, rebuild and attempt login. Expect an informative database error. Restore the original database name and rebuild. Do not drop tables or alter real data to test errors.
5. With valid input, add/edit/delete a test meal, log water and weight, save profile, check filtering and restart the app. Verify changes in SSMS.
6. For a technical validation test, set a breakpoint at WriteMeal's connection.Open() and submit an empty name; the invalid input should never reach the database write.

Static source and archive checks only: the Windows/.NET 8 runtime and local SQL Server are not available in the editing environment. Live tests remain required.
