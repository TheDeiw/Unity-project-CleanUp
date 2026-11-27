<#
.SYNOPSIS
  Frees disk space by deleting regenerable Unity cache folders (Library, Temp, obj, Logs).
  Unity rebuilds them on next project open (first open = full reimport, can take minutes).

.EXAMPLE
  .\Clean-UnityProjects.ps1                  # dry run: only shows what would be freed
  .\Clean-UnityProjects.ps1 -Delete          # deletes Library/Temp/obj/Logs in all projects
  .\Clean-UnityProjects.ps1 -BeeOnly -Delete # deletes only Library\Bee (build cache, no reimport needed)
  .\Clean-UnityProjects.ps1 -Root 'E:\Other' -Delete
#>
param(
    [string]$Root = $PSScriptRoot,
    [switch]$Delete,
    [switch]$BeeOnly
)

$targets = if ($BeeOnly) { @('Library\Bee') } else { @('Library', 'Temp', 'obj', 'Logs') }

function Get-SizeBytes($path) {
    (Get-ChildItem -LiteralPath $path -Recurse -File -Force -ErrorAction SilentlyContinue | Measure-Object Length -Sum).Sum ?? 0
}

function Test-ProjectOpen($project) {
    # Unity holds an exclusive lock on Temp\UnityLockfile while the editor has the project open.
    $lock = Join-Path $project 'Temp\UnityLockfile'
    if (-not (Test-Path -LiteralPath $lock)) { return $false }
    try { [IO.File]::Open($lock, 'Open', 'ReadWrite', 'None').Dispose(); return $false } catch { return $true }
}

# A Unity project = folder with Assets\ and ProjectSettings\ProjectVersion.txt. Skip copies inside Library/PackageCache.
$projects = Get-ChildItem -LiteralPath $Root -Recurse -Depth 6 -Filter ProjectVersion.txt -File -Force -ErrorAction SilentlyContinue |
    Where-Object { $_.Directory.Name -eq 'ProjectSettings' -and $_.FullName -notmatch '\\(Library|PackageCache)\\' } |
    ForEach-Object { $_.Directory.Parent.FullName } |
    Where-Object { Test-Path -LiteralPath (Join-Path $_ 'Assets') } |
    Sort-Object -Unique

$total = 0
foreach ($project in $projects) {
    $name = $project.Substring($Root.TrimEnd('\').Length).TrimStart('\')
    if (-not $name) { $name = Split-Path $project -Leaf }
    if (Test-ProjectOpen $project) { Write-Host "SKIP (open in Unity): $name" -ForegroundColor Yellow; continue }

    $bytes = 0
    foreach ($t in $targets) {
        $dir = Join-Path $project $t
        if (-not (Test-Path -LiteralPath $dir)) { continue }
        $size = Get-SizeBytes $dir
        if ($Delete) {
            Remove-Item -LiteralPath $dir -Recurse -Force -ErrorAction SilentlyContinue
            if (Test-Path -LiteralPath $dir) { Write-Host "  could not fully delete: $dir" -ForegroundColor Red; $size -= Get-SizeBytes $dir }
        }
        $bytes += $size
    }
    if ($bytes -gt 0) { '{0,8:N2} GB  {1}' -f ($bytes / 1GB), $name }
    $total += $bytes
}

$verb = if ($Delete) { 'Freed' } else { 'Would free (dry run, add -Delete)' }
Write-Host ("`n{0}: {1:N2} GB in {2} projects" -f $verb, ($total / 1GB), $projects.Count) -ForegroundColor Green
