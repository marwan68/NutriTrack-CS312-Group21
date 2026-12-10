# Team Access (DEV) — Debug configuration only

The Debug-only Team Access flow is a convenience for the six project developers. The roster is stored at `NutriTrack/TeamMembers.local.tsv` and is included in this repository at the project owner's request.

## Use it

1. Open the root `NutriTrack.sln` in Visual Studio 2022 with .NET 8 desktop development support.
2. Select **Debug** and rebuild the solution. The client project copies `TeamMembers.local.tsv` beside the Debug executable.
3. Create the `NutriTrackDB` database using `Database/Setup/01_DatabaseDesign.sql`.
4. Run the application, choose **Team Access (DEV)**, enter the assigned university ID, and continue.
5. The application creates or reuses a separate development account and its default `UserGoals` row in a SQL transaction.

Each roster entry maps to its own development account. Regular email/password login remains available.

## Important security notes

- The roster contains university IDs and is tracked in this public repository by explicit owner decision. Anyone who can access the repository can read those IDs. Do not add more personal information or duplicate IDs in screenshots/issues.
- University IDs are not passwords. The Debug flow is a convenience for local classroom testing, not authentication suitable for production.
- Release builds exclude the passwordless development implementation. Use ordinary registered accounts for instructor/public demonstrations.
- Do not put real health data or other sensitive personal data in development accounts.
- The application defaults to SQL Server LocalDB. Set `NUTRITRACK_CONNECTION_STRING` for another SQL Server instance; see the root README.

## Suggested checks

- Each valid roster ID opens the corresponding separate development account.
- An unknown ID is rejected without changing account records.
- Ordinary email/password login continues to work; incorrect passwords are rejected.
- Test meals, weight and water records persist after navigating away and signing in again.
- Release does not expose Team Access (DEV).
