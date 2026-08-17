$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
Get-ChildItem -LiteralPath $root -Directory -Force -ErrorAction SilentlyContinue | Where-Object { $_.Name -in @('bin','obj') } | Remove-Item -Recurse -Force
Write-Host "Removed bin/obj. Open sim_cleaning_manager.slnx and Restore/Build."
