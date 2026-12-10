param(
    [Parameter(Mandatory = $true)]
    [ValidatePattern('^[0-9]+$')]
    [string]$StudentId,
    [Parameter(Mandatory = $true)]
    [string]$RepositoryUrl
)

$ErrorActionPreference = 'Stop'
$repositoryUri = $null
if (-not [Uri]::TryCreate($RepositoryUrl.Trim(), [UriKind]::Absolute, [ref]$repositoryUri) -or
    $repositoryUri.Scheme -ne 'https' -or $repositoryUri.Host -ne 'github.com' -or
    $repositoryUri.AbsolutePath -notmatch '^/[^/]+/[^/]+/?$' -or
    $repositoryUri.UserInfo -or $repositoryUri.Query -or $repositoryUri.Fragment) {
    throw 'Enter the real HTTPS GitHub repository URL, for example https://github.com/group/repository.'
}

$submissionPath = Join-Path $PSScriptRoot "CS312_Group21_${StudentId}_Multithreading_Network.txt"
if (Test-Path -LiteralPath $submissionPath) {
    throw "That submission file already exists. Review it before replacing it: $submissionPath"
}
[IO.File]::WriteAllText($submissionPath, $repositoryUri.AbsoluteUri.TrimEnd('/') + [Environment]::NewLine,
    [Text.UTF8Encoding]::new($false))
Write-Host "Created $submissionPath"
Write-Host 'Check that the repository contains the complete project, then upload this text file individually to E-learning.'
