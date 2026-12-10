param(
    [ValidateRange(1, 4)]
    [int]$ClientCount = 2,
    [switch]$SkipBuild
)

$ErrorActionPreference = 'Stop'
if ([Environment]::OSVersion.Platform -ne [PlatformID]::Win32NT) {
    throw 'Windows is required to run the two Windows Forms applications.'
}
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'Install the .NET SDK with Windows desktop support, or use Visual Studio to build and run the solution.'
}

if (-not $SkipBuild) {
    & dotnet build (Join-Path $PSScriptRoot 'NutriTrack.sln') --configuration Release
    if ($LASTEXITCODE -ne 0) { throw 'The build failed. Resolve the displayed errors before starting the demo.' }
}

$serverExecutable = Join-Path $PSScriptRoot 'NutriTrack.Server\bin\Release\net8.0-windows\NutriTrack.Server.exe'
$clientExecutable = Join-Path $PSScriptRoot 'NutriTrack\bin\Release\net8.0-windows\NutriTrack.exe'
foreach ($executable in @($serverExecutable, $clientExecutable)) {
    if (-not (Test-Path -LiteralPath $executable)) { throw "Missing executable: $executable. Build Release first." }
}
Start-Process -FilePath $serverExecutable
for ($clientNumber = 0; $clientNumber -lt $ClientCount; $clientNumber++) {
    Start-Process -FilePath $clientExecutable
}
Write-Host 'In the server window, click Start server (127.0.0.1:5050).'
Write-Host 'In each client, sign in and open Dashboard > Nutrition Connect.'
Write-Host 'The SQL database must already be configured; see README.md.'
