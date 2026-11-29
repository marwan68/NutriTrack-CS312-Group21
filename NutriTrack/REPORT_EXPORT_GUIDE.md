# NutriTrack: report and export upgrade

## Calories Trend
The report queries the current user's meals for the inclusive selected date range (7, 30, or 90 days). SQL groups by MealDate and sums Calories. Each point is one recorded day's total, not an individual meal. Consecutive recorded days are joined; gaps are not assumed to be zero. Hover over a dot to see its date and calories. The dashed line is the current calorie goal, not a historical goal. Average calories and goal achievement use logged meal days only. Weight change requires at least two weight records in the period.

## Export Report
The existing button opens a file picker with five formats. All exports use the same in-memory result as the current report, so navigating back to Reports or changing the period loads a new result. No export modifies the database.

- PDF: paginated A4 health report with chart, summary, daily calorie totals, meal categories, meals, weight and daily water. Pages are rendered by GDI+ and embedded as JPEG images; text is not searchable/selectable. No additional package or PDF printer required.
- Excel (.xlsx): genuine OOXML workbook with six named sheets, numeric cells, styled headers, frozen first row and filters on detail sheets. Dates are ISO text. No Office installation or extra NuGet package required. Open it in Excel or another compatible viewer to inspect it.
- HTML: standalone styled printable report with embedded chart and all sections. Open in a browser; use Print for a selectable-text PDF if supported by the browser.
- CSV: flat UTF-8 meal-detail table with user, period, date/time, type and macros. Formula-like user-entered text is escaped. This is the analysis format, not the formatted report.
- PNG: calorie trend chart only.

The summary includes current calorie goal, logged days, counts, total and average calories, goal achievement, macros, most logged category, weight and water. Missing records are not invented. The exports do not include passwords, emails, university IDs, notes or photos. Private report files contain the user's name and health data; share appropriately.

## Verify in Visual Studio
1. Rebuild Solution in Debug and log in. No SQL schema change or package change is needed.
2. Create test meals: two on one date (400 and 600 kcal), one on the following date (1500 kcal). Report should show daily totals 1000 and 1500, meal count 3, average 1250 over two logged days, and total 2500.
3. Create meals on separated dates: the chart leaves the missing days blank. Check tooltips, goal reference line, 7/30/90 day periods and no-record state. Add two weight entries and log water.
4. Click Export Report. Save each format using the corresponding file extension. Open PDF, Excel, HTML, CSV and PNG. Verify values and dates match the screen; check all sheets and the last page of PDF. For CSV, test a food name containing comma, quotation mark and a leading equals sign. For Excel, ensure calories remain numeric and meal names remain text.
5. Change period and repeat. Try cancel and a path you cannot write to: the app should remain open and show a useful message for a save failure.
6. Check Dashboard, Analytics, manual Search, CRUD and Team Access are unaffected.

Verification: source and archive checks performed; Windows Forms, GDI+, actual PDF/Excel generation and SQL Server require runtime testing on Windows. No claim of a successful Windows build is made.
