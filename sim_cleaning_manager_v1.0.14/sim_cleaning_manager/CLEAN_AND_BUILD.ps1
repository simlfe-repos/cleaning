$ErrorActionPreference = 'Stop'

Write-Host 'Cleaning generated MAUI build files...' -ForegroundColor Cyan

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $root

$folders = @('bin', 'obj', '.vs')
foreach ($folder in $folders) {
    $path = Join-Path $root $folder
    if (Test-Path $path) {
        Remove-Item -LiteralPath $path -Recurse -Force
        Write-Host "Removed $folder" -ForegroundColor Green
    }
}

$solution = Join-Path $root 'sim_cleaning_manager.slnx'
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Write-Warning 'dotnet CLI was not found. Install the .NET 10 SDK and the required MAUI workload, then run this script again.'
    exit 1
}

dotnet workload restore $solution
dotnet restore $solution
dotnet build $solution -f net10.0-windows10.0.19041.0 --configuration Debug

Write-Host 'Clean build completed successfully.' -ForegroundColor Green
