# Start here — NutriTrack Group 21

## What was added

- Background report generation and export with real progress and a Cancel button.
- A separate Windows Forms TCP server.
- **Dashboard → Nutrition Connect** inside the existing application.
- Real SQL report sharing, server acknowledgements, individual feedback, and broadcasts.
- Multiple clients, safe disconnect/reconnect, logs, and input/error handling.
- Tests, a requirement-by-requirement code map, and an explanation for your evaluation.

## Get it running on your Windows computer

1. Clone the [Group 21 repository](https://github.com/marwan68/NutriTrack-CS312-Group21), or download and extract its source ZIP. Keep all folders together.
2. Open the **top-level `NutriTrack.sln`** in Visual Studio with the .NET desktop development workload and .NET 8 support.
3. Create the database by running `NutriTrack/Database/Setup/01_DatabaseDesign.sql` in SSMS. The default instance is `(localdb)\MSSQLLocalDB`. If you use another instance, follow the root README's connection-string section.
4. Build the solution in **Release**.
5. Launch **NutriTrack.Server** and click **Start server** using **127.0.0.1**, port **5050**.
6. Launch **NutriTrack**, register/sign in, and add some meal/water records.
7. Open **Dashboard → Nutrition Connect**, click **Connect**, **Load saved summary**, then **Send summary for review**.
8. Select the client in the server and send feedback. Start a second NutriTrack process to demonstrate two clients and broadcasting.
9. Open **Reports** to demonstrate background work, progress, cancellation, and all five export formats. Small datasets may finish before you have time to cancel; the test guide explains how to demonstrate cancellation with a larger test dataset.

You can also run `Start-Demo.ps1` from PowerShell to build and launch one server plus two client windows. It does not create the database automatically.

## Before submitting

Run the Windows/SQL checks in `docs/DEMO_AND_TESTS.md`. Read `docs/VALIDATION_RESULTS.md` to see which checks were already performed and which require your Windows machine.

The complete project is already published. [Windows CI](https://github.com/marwan68/NutriTrack-CS312-Group21/actions/runs/48490626709) passed all 41 automated checks. Do not add generated files or passwords; the existing team roster is tracked for Debug development only.

Create your individual submission file:

```powershell
.\Create-SubmissionFile.ps1 -StudentId 'YOUR_ID' -RepositoryUrl 'https://github.com/marwan68/NutriTrack-CS312-Group21'
```

Upload that generated `.txt` file to E-learning. The assignment message requires **Thursday, December 10, 2026, at 3:00 PM**; use the course platform's time zone. Each student submits separately. The ZIP itself is not the E-learning submission.

The repository has been published. Each student must still generate their own link file and submit it individually on E-learning.
