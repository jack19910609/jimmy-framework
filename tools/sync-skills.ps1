<#
.SYNOPSIS
    Mirrors .agents/skills (source of truth) into .claude/skills.
.DESCRIPTION
    Codex reads skills from .agents/skills; Claude Code only reads .claude/skills.
    Symlinks are unreliable on Windows checkouts (core.symlinks=false), so the
    mirror is a plain copy kept identical by this script.
.PARAMETER Check
    Do not copy; exit 1 if the mirror differs from the source.
#>
param(
    [switch]$Check
)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
$source = Join-Path $repoRoot '.agents/skills'
$mirror = Join-Path $repoRoot '.claude/skills'

function Get-FileMap([string]$root)
{
    $map = @{}
    if (Test-Path $root)
    {
        Get-ChildItem -Path $root -Recurse -File | ForEach-Object {
            $relative = $_.FullName.Substring($root.Length).TrimStart('\', '/')
            $map[$relative] = (Get-FileHash -Path $_.FullName -Algorithm SHA256).Hash
        }
    }
    return $map
}

$sourceMap = Get-FileMap (Resolve-Path $source).Path
$mirrorMap = Get-FileMap $mirror

$drift = @()
foreach ($key in $sourceMap.Keys)
{
    if (-not $mirrorMap.ContainsKey($key)) { $drift += "missing in mirror: $key" }
    elseif ($mirrorMap[$key] -ne $sourceMap[$key]) { $drift += "differs: $key" }
}
foreach ($key in $mirrorMap.Keys)
{
    if (-not $sourceMap.ContainsKey($key)) { $drift += "extra in mirror: $key" }
}

if ($Check)
{
    if ($drift.Count -gt 0)
    {
        $drift | ForEach-Object { Write-Host $_ }
        Write-Host 'Skills mirror is out of date. Run tools/sync-skills.ps1.'
        exit 1
    }
    Write-Host 'Skills mirror is in sync.'
    exit 0
}

if ($drift.Count -eq 0)
{
    Write-Host 'Skills mirror already in sync.'
    exit 0
}

if (Test-Path $mirror)
{
    Remove-Item -Path $mirror -Recurse -Force
}
Copy-Item -Path $source -Destination $mirror -Recurse
$drift | ForEach-Object { Write-Host "synced ($_)" }
