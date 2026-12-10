# Team Access (DEV) — local development only

The Debug-only Team Access flow is a convenience for the six project developers. It uses `TeamMembers.local.tsv`, the existing six-member roster retained in this public repository at the project owner's request. This is a development convenience, not secure authentication.

## Local setup

1. Use the roster already included beside the client project file. Do not duplicate university IDs in public issues, README files or screenshots.
2. Place `TeamMembers.local.tsv` beside `NutriTrack.csproj` before building, so the project copies it to the Debug output directory.
3. Open `NutriTrack.sln`, select the **Debug** configuration, and rebuild.
4. Run the app, choose **Team Access (DEV)**, enter the assigned university ID, and press Enter or Continue.
5. The application creates or reuses a dedicated development account and its default `UserGoals` row in one SQL transaction. Each roster slot maps to a separate development account.

## Important security notes

- The existing roster is tracked by explicit owner decision. Ignore rules prevent new untracked copies from being added automatically; they do not hide the tracked file. Treat the IDs as public and use synthetic test data.
- University IDs are not passwords. Anyone who obtains a roster ID and can access the configured Debug environment may use that development account.
- The development login grants no administrator privileges and must not be used for public or production deployment.
- Release builds exclude the passwordless development implementation. Use ordinary registered accounts and password login for instructor/public demonstrations.
- Do not put real or sensitive personal data in development accounts.
- Each developer must configure the `NUTRITRACK_CONNECTION_STRING` environment variable if not using the default LocalDB instance and have the `NutriTrackDB` schema created before using database-backed features.

## Suggested checks

- Each valid roster ID welcomes the corresponding developer and opens that developer's separate test account.
- An unknown ID is rejected without changing account records.
- Ordinary email/password login continues to work and incorrect passwords are rejected.
- Test meals, weights and water records persist after navigating away and signing in again to the same development account.
- The Release build does not expose Team Access (DEV).
