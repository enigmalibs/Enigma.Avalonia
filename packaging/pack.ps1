#Requires -Version 5.1
<#
.SYNOPSIS
    Builds the NuGet packages of Enigma.Avalonia.Desktop and Enigma.Avalonia.Mobile.

.DESCRIPTION
    Writes them to artifacts\, at the root of the repository. Runs, from wherever it is started:

        1. git clean -dxf    deletes every file git does not track, ignored ones included
                             (bin\, obj\, artifacts\, .vs\, and any new file not yet added)
        2. dotnet pack       both libraries, in Release

    The version is the <Version> of the two projects, which must be the same. It pushes nothing:
    docs\RELEASE.md has the rest of a release.

    git and the .NET 10 SDK must be on the PATH. Everything is checked before anything is deleted.

.EXAMPLE
    .\packaging\pack.ps1

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File packaging\pack.ps1

    Windows PowerShell's default policy refuses to run local scripts; this runs this one without
    changing the policy. pack.bat, beside this script, does the same from a cmd prompt.
#>

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$libraries = 'Enigma.Avalonia.Desktop', 'Enigma.Avalonia.Mobile'

function Stop-Pack([string] $Reason, [int] $ExitCode = 1) {
    [Console]::Error.WriteLine("pack: $Reason")
    exit $ExitCode
}

function Write-Step([string] $Text) {
    Write-Host ''
    Write-Host "==> $Text" -ForegroundColor Cyan
}

function Get-ProjectPath([string] $Library) {
    Join-Path $root "src/$Library/$Library.csproj"
}

# Resolved from this script rather than the current directory, so it runs from anywhere.
$root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$artifacts = Join-Path $root 'artifacts'

if (-not (Get-Command git -ErrorAction SilentlyContinue)) {
    Stop-Pack 'git is not on the PATH: install Git for Windows.'
}

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Stop-Pack 'dotnet is not on the PATH: install the .NET 10 SDK.'
}

# In a copy without its own .git, inside another repository, git clean would delete the sources.
# Asked through .git rather than git rev-parse: Windows PowerShell 5.1 turns what a native command
# writes to a redirected stderr into a terminating error.
if (-not (Test-Path -LiteralPath (Join-Path $root '.git'))) {
    Stop-Pack "$root is not the root of a git repository."
}

$version = $null
foreach ($library in $libraries) {
    # XmlDocument.Load honours the file's UTF-8 encoding, which Get-Content would read as ANSI.
    $project = New-Object System.Xml.XmlDocument
    $project.Load((Get-ProjectPath $library))
    $node = $project.SelectSingleNode('/Project/PropertyGroup/Version')

    if ($null -eq $node) {
        Stop-Pack "$library.csproj has no <Version>."
    }

    $found = $node.InnerText.Trim()
    if ($null -ne $version -and $found -ne $version) {
        Stop-Pack "$library is at $found, but $($libraries[0]) is at ${version}: they are released together."
    }

    $version = $found
}

# dotnet takes the SDK version from the global.json above the current directory.
Push-Location -LiteralPath $root
try {
    Write-Step 'Cleaning the repository: git clean -dxf'
    & git clean -dxf
    if ($LASTEXITCODE -ne 0) {
        Stop-Pack "git clean failed (exit code $LASTEXITCODE). Is a file open in another program?" $LASTEXITCODE
    }

    foreach ($library in $libraries) {
        Write-Step "Packing $library $version"
        & dotnet pack (Get-ProjectPath $library) -c Release -o $artifacts
        if ($LASTEXITCODE -ne 0) {
            Stop-Pack "$library could not be packed (exit code $LASTEXITCODE)." $LASTEXITCODE
        }
    }
}
finally {
    Pop-Location
}

Write-Step "Packages in $artifacts"
Get-ChildItem -LiteralPath $artifacts | ForEach-Object { Write-Host $_.Name }
