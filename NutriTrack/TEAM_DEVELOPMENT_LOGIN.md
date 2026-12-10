# Team Access (DEV) — optional local Debug feature

Team Access is a development convenience available only in Debug builds. It is not required for normal application use, and the public repository does not include a team roster or any team-member identifiers.

## Normal use

For ordinary demonstrations, register an account with an email address and password. This workflow works in both Debug and Release and does not require a roster file.

## Optional local setup

If the development team needs Team Access on a private workstation:

1. Open the root `NutriTrack.sln` in Visual Studio 2022 with .NET 8 desktop development support.
2. Create `NutriTrack/TeamMembers.local.tsv` locally. Do not commit or upload this file.
3. Use one tab-separated row per authorized developer, with exactly three columns: a unique two-digit slot (`01`–`06`), that developer's university ID, and a display name.
4. Keep all six rows unique. Do not copy real identifiers into source code, documentation, screenshots, issues, or public commits.
5. Build the solution in Debug. The project copies the local file beside the Debug executable when it exists.
6. Create the `NutriTrackDB` database using `NutriTrack/Database/Setup/01_DatabaseDesign.sql`, then run the application and choose **Team Access (DEV)**.

The local file is excluded by the repository's `.gitignore`. If it is absent, Team Access cannot authenticate a developer; use normal registration and password login instead.

## Security notes

- University IDs are identifiers, not passwords. This convenience flow is not production authentication.
- Release builds exclude the passwordless development implementation.
- Never publish the local roster. Anyone who obtains it can see the identifiers and display names it contains.
- Do not use real health data in development accounts.
- The application defaults to SQL Server LocalDB. Set `NUTRITRACK_CONNECTION_STRING` for another SQL Server instance; see the root README.
