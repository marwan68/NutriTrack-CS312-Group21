NutriTrack — SQL Server database setup

REQUIREMENTS
- Windows with SQL Server Express LocalDB, SQL Server Express, or another SQL Server instance.
- Permission to create the NutriTrackDB database.
- SQL Server Management Studio (SSMS) or another SQL Server client.

CREATE AND VERIFY THE DATABASE
1. Open 01_DatabaseDesign.sql in SSMS.
2. Connect to the SQL Server instance the application will use.
3. Execute the script. It creates NutriTrackDB when missing, creates missing tables/constraints/indexes, and inserts missing lookup/sample rows. It does not drop existing tables or delete existing user records.
4. Execute 02_VerifyDesign.sql to inspect the schema and sample records.
5. Back up any existing database before running setup scripts against important data.

TABLES
Users, UserGoals, MealTypes, Meals, WeightRecords, and WaterRecords.
Primary keys, foreign keys, unique constraints, check constraints, and indexes are defined in 01_DatabaseDesign.sql.

APPLICATION CONNECTION
The application default is:
Server=(localdb)\MSSQLLocalDB;Database=NutriTrackDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=10;

For SQL Server Express, for example:
$env:NUTRITRACK_CONNECTION_STRING = 'Server=.\SQLEXPRESS;Database=NutriTrackDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=10;'

Set NUTRITRACK_CONNECTION_STRING before starting NutriTrack. If using Visual Studio, set a persistent Windows environment variable or launch Visual Studio from the configured PowerShell session. Never commit database passwords or machine-specific connection strings.

SOLUTION
Open the root NutriTrack.sln in Visual Studio 2022 with .NET 8 desktop development support. It contains all five projects: the Windows Forms client, Windows Forms review server, shared networking library, TCP integration checks, and report tests. Do not open a nested/legacy solution.

TEAM DEVELOPMENT ACCESS
The Debug-only Team Access flow reads NutriTrack/TeamMembers.local.tsv. The roster is included in this repository at the project owner's request. It is not required for normal registration/password login and is not secure authentication. University IDs in this file are visible to anyone who can access the public repository. Use only the Debug configuration and synthetic test data; use normal accounts for Release demonstrations.

The seeded demo@example.invalid user has no usable password. Register a normal test account to try login.

SAFETY
The scripts are designed to be rerunnable and avoid dropping existing data. Inspect the target server/database before execution. The review TCP server does not require SQL Server; only the NutriTrack client database features do.
