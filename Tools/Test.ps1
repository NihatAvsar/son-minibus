$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
Push-Location -LiteralPath $root
$previous = [Environment]::CurrentDirectory
try {
    [Environment]::CurrentDirectory = $root
    New-Item -ItemType Directory -Force -Path Work | Out-Null
    Add-Type -Path @('Assets/Scripts/Shift.cs','Assets/Scripts/Line.cs','Assets/Scripts/Evidence.cs','Assets/Scripts/Paint.cs','Assets/Scripts/Story.cs','Tools/RouteTests.cs')
    [RouteTests]::new().Run()
    Get-Content Work/tests.txt
} finally {
    [Environment]::CurrentDirectory = $previous
    Pop-Location
}
