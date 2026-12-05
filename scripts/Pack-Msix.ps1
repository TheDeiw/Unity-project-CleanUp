<#
.SYNOPSIS
  Builds publish/UnityCleanUp-<Version>.msix for Microsoft Store upload. Needs the Windows 10/11 SDK (makeappx, makepri).

.DESCRIPTION
  The package is not signed: the Store signs it on submission. Take IdentityName, Publisher and
  PublisherDisplayName from Partner Center → your app → Product identity.

  The defaults are this app's Store identity; forks publishing their own package pass their own values.

.EXAMPLE
  ./scripts/Pack-Msix.ps1 -Version 1.1.0
#>
param(
    [string]$Version = '1.1.0',
    [string]$IdentityName = 'TheDeiw.UnityProjectCleanUp',
    [string]$Publisher = 'CN=02EE7233-504D-4455-B106-B13DBD7E600E',
    [string]$PublisherDisplayName = 'TheDeiw',
    [string]$DisplayName = 'Unity Project CleanUp'
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$out = Join-Path $root 'publish'
$layout = Join-Path $out 'msix-layout'

if ($Version -notmatch '^\d+\.\d+\.\d+$') { throw "Version must look like 1.2.3, got '$Version'" }

$sdk = Get-ChildItem "${env:ProgramFiles(x86)}\Windows Kits\10\bin\*\x64\makeappx.exe" -ErrorAction SilentlyContinue |
    Sort-Object { [version]$_.Directory.Parent.Name } | Select-Object -Last 1
if (-not $sdk) { throw 'makeappx.exe not found. Install the Windows 10/11 SDK.' }
$bin = $sdk.DirectoryName

# MSIX needs a plain folder of files, not the single-file exe used for GitHub releases.
if (Test-Path $layout) { Remove-Item $layout -Recurse -Force }
dotnet publish (Join-Path $root 'src/UnityCleanUp') -c Release -r win-x64 -o $layout `
    -p:PublishSingleFile=false -p:IncludeAllContentForSelfExtract=false -p:Version=$Version
if ($LASTEXITCODE) { throw 'dotnet publish failed' }

Copy-Item (Join-Path $root 'packaging/Assets') (Join-Path $layout 'Assets') -Recurse
$manifest = (Get-Content (Join-Path $root 'packaging/AppxManifest.xml') -Raw).
    Replace('$IdentityName$', $IdentityName).
    Replace('$Publisher$', [Security.SecurityElement]::Escape($Publisher)).
    Replace('$PublisherDisplayName$', [Security.SecurityElement]::Escape($PublisherDisplayName)).
    Replace('$DisplayName$', [Security.SecurityElement]::Escape($DisplayName)).
    Replace('$Version$', "$Version.0")  # the Store requires the 4th part to be 0
Set-Content (Join-Path $layout 'AppxManifest.xml') $manifest -Encoding utf8

# resources.pri maps Assets\Square44x44Logo.png to the scale/targetsize variants.
# Index only Assets (not WPF's language folders) and keep everything in one .pri (no split packages).
$priRoot = Join-Path $out 'pri-root'
if (Test-Path $priRoot) { Remove-Item $priRoot -Recurse -Force }
Copy-Item (Join-Path $root 'packaging/Assets') (Join-Path $priRoot 'Assets') -Recurse
$priConfig = Join-Path $out 'priconfig.xml'
& "$bin\makepri.exe" createconfig /cf $priConfig /dq en-US /pv 10.0.0 /o | Out-Null
if ($LASTEXITCODE) { throw 'makepri createconfig failed' }
[xml]$config = Get-Content $priConfig
$packaging = $config.resources.SelectSingleNode('packaging')
if ($packaging) { [void]$config.resources.RemoveChild($packaging) }
$config.Save($priConfig)
& "$bin\makepri.exe" new /pr $priRoot /cf $priConfig /mn (Join-Path $layout 'AppxManifest.xml') /of (Join-Path $layout 'resources.pri') /o | Out-Null
if ($LASTEXITCODE) { throw 'makepri new failed' }

$msix = Join-Path $out "UnityCleanUp-$Version.msix"
& "$bin\makeappx.exe" pack /d $layout /p $msix /o
if ($LASTEXITCODE) { throw 'makeappx pack failed' }
"Created $msix"
