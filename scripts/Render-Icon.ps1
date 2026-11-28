<#
.SYNOPSIS
  Renders assets/icon.svg to the app icon (assets/icon.ico) and the MSIX package images (packaging/Assets).
  Run after editing the SVG:  pwsh -STA -File scripts/Render-Icon.ps1
  Supports the SVG subset the icon uses: <rect rx>, <path d fill-rule>, <line> with fill/stroke.
#>
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName PresentationCore, WindowsBase
$root = Split-Path $PSScriptRoot
[xml]$svg = Get-Content (Join-Path $root 'assets/icon.svg') -Raw
$viewSize = [double]($svg.svg.viewBox -split ' ')[2]
$brushes = [System.Windows.Media.BrushConverter]::new()

function Get-Brush([string]$color) { if ($color -and $color -ne 'none') { $brushes.ConvertFromString($color) } }

function Get-IconPng([int]$size) {
    $visual = [System.Windows.Media.DrawingVisual]::new()
    $dc = $visual.RenderOpen()
    $dc.PushTransform([System.Windows.Media.ScaleTransform]::new($size / $viewSize, $size / $viewSize))
    foreach ($e in $svg.svg.ChildNodes | Where-Object NodeType -eq 'Element') {
        $fill = Get-Brush $e.GetAttribute('fill')
        $pen = $null
        if ($e.GetAttribute('stroke')) {
            $pen = [System.Windows.Media.Pen]::new((Get-Brush $e.GetAttribute('stroke')), [double]$e.GetAttribute('stroke-width'))
            if ($e.GetAttribute('stroke-linecap') -eq 'round') { $pen.StartLineCap = $pen.EndLineCap = 'Round' }
        }
        switch ($e.LocalName) {
            'rect' {
                $rx = [double]$e.GetAttribute('rx')
                $dc.DrawRoundedRectangle($fill, $pen, [System.Windows.Rect]::new(0, 0, [double]$e.width, [double]$e.height), $rx, $rx)
            }
            'path' {
                $rule = if ($e.GetAttribute('fill-rule') -eq 'evenodd') { 'F0 ' } else { 'F1 ' }
                $dc.DrawGeometry($fill, $pen, [System.Windows.Media.Geometry]::Parse($rule + $e.d))
            }
            'line' {
                $dc.DrawLine($pen, [System.Windows.Point]::new([double]$e.x1, [double]$e.y1), [System.Windows.Point]::new([double]$e.x2, [double]$e.y2))
            }
            default { throw "Unsupported SVG element <$($e.LocalName)> in icon.svg" }
        }
    }
    $dc.Close()
    $bitmap = [System.Windows.Media.Imaging.RenderTargetBitmap]::new($size, $size, 96, 96, [System.Windows.Media.PixelFormats]::Pbgra32)
    $bitmap.Render($visual)
    $encoder = [System.Windows.Media.Imaging.PngBitmapEncoder]::new()
    $encoder.Frames.Add([System.Windows.Media.Imaging.BitmapFrame]::Create($bitmap))
    $stream = [IO.MemoryStream]::new()
    $encoder.Save($stream)
    , $stream.ToArray()
}

# App icon: an .ico with PNG-compressed entries (supported since Windows Vista).
$icoSizes = 16, 24, 32, 48, 64, 256
$pngs = $icoSizes | ForEach-Object { , (Get-IconPng $_) }
$ico = [IO.MemoryStream]::new()
$w = [IO.BinaryWriter]::new($ico)
$w.Write([uint16]0); $w.Write([uint16]1); $w.Write([uint16]$icoSizes.Count)
$offset = 6 + 16 * $icoSizes.Count
for ($i = 0; $i -lt $icoSizes.Count; $i++) {
    $dim = if ($icoSizes[$i] -ge 256) { 0 } else { $icoSizes[$i] }  # 0 means 256 in the ICO format
    $w.Write([byte]$dim); $w.Write([byte]$dim); $w.Write([byte]0); $w.Write([byte]0)
    $w.Write([uint16]1); $w.Write([uint16]32); $w.Write([uint32]$pngs[$i].Length); $w.Write([uint32]$offset)
    $offset += $pngs[$i].Length
}
foreach ($png in $pngs) { $w.Write($png) }
$w.Flush()
[IO.File]::WriteAllBytes((Join-Path $root 'assets/icon.ico'), $ico.ToArray())

# MSIX images. Scale-qualified names are resolved through resources.pri (see Pack-Msix.ps1).
$assets = Join-Path $root 'packaging/Assets'
New-Item -ItemType Directory -Force $assets | Out-Null
$images = [ordered]@{
    'StoreLogo.scale-100.png' = 50;                  'StoreLogo.scale-200.png' = 100
    'Square150x150Logo.scale-100.png' = 150;         'Square150x150Logo.scale-200.png' = 300
    'Square44x44Logo.scale-100.png' = 44;            'Square44x44Logo.scale-200.png' = 88
}
foreach ($t in 16, 24, 32, 48, 256) { $images["Square44x44Logo.targetsize-$($t)_altform-unplated.png"] = $t }
foreach ($name in $images.Keys) { [IO.File]::WriteAllBytes((Join-Path $assets $name), (Get-IconPng $images[$name])) }

"Rendered assets/icon.ico ($($icoSizes -join ', ') px) and $($images.Count) images in packaging/Assets"
