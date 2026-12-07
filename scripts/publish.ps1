$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root
$publish = Join-Path $root 'publish'
$artifacts = Join-Path $root 'artifacts'
New-Item -ItemType Directory -Force -Path $artifacts | Out-Null
if (Test-Path $publish) { Remove-Item $publish -Recurse -Force }
dotnet restore
dotnet publish -c Release -o $publish
$stamp = Get-Date -Format 'yyyy-MM-dd HH:mm:ss zzz'
$commit = git rev-parse HEAD
@("Release publish evidence", "Time: $stamp", "Commit: $commit", "Command: dotnet publish -c Release -o ./publish", "Output: $publish", "Next: run Production smoke tests and attach screenshots") | Set-Content (Join-Path $artifacts 'publish-evidence.txt') -Encoding utf8
Write-Host "Publish completed: $publish"
