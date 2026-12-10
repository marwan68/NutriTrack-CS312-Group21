CS312 NutriTrack — Database Setup (Point 1)

PREREQUISITES
- A running Microsoft SQL Server instance.
- Permission to create the NutriTrackDB database.
- SQL Server Management Studio (SSMS), or another SQL client able to run SQL Server scripts.

CREATE / VERIFY THE DATABASE
1. Open 01_DatabaseDesign.sql in SSMS.
2. Connect to the SQL Server instance that the application will use.
3. Execute the script. It creates NutriTrackDB if it does not exist, creates any missing tables, constraints and indexes, and inserts missing MealTypes plus one sample user and sample records. It does not drop existing tables or delete existing user data.
4. Execute 02_VerifyDesign.sql to inspect the database tables, relationships, constraints, indexes and sample rows.

TABLES
Users, UserGoals, MealTypes, Meals, WeightRecords, and WaterRecords.
Primary keys, foreign keys, unique constraints and check constraints are defined in 01_DatabaseDesign.sql.

CONNECT THE WINDOWS FORMS APPLICATION
The ADO.NET integration is included in the project source. The default connection is Server=(localdb)\MSSQLLocalDB;Database=NutriTrackDB;Integrated Security=True;TrustServerCertificate=True. For another SQL Server instance or an existing database, set the NUTRITRACK_CONNECTION_STRING environment variable to your full connection string. Restart Visual Studio after setting a persistent environment variable. Never put a private password in source control. The setup scripts consistently create and use NutriTrackDB. See the root README for PowerShell examples.

Open the root NutriTrack.sln (all applications) in Visual Studio 2022, allow NuGet Restore to finish, then select Build > Rebuild Solution. Register a normal test account in the application before testing login. The seeded demo@example.invalid account has no password and is sample data only.

PRIVATE DEVELOPMENT ROSTER
The Debug-only Team Access (DEV) feature reads TeamMembers.local.tsv from the application output folder. That private file is deliberately excluded from the public repository. It is not required for ordinary registration/password login. Never commit university IDs, passwords, or real personal data.

SAFETY
The script is designed to be rerunnable for an existing NutriTrackDB: it creates missing objects and avoids inserting duplicate lookup/sample records. Review the target SQL Server and take a backup before running database scripts on any database containing important data.
