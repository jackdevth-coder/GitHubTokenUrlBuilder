Add-Type -AssemblyName System.Drawing

$repoRoot = Split-Path -Parent $PSScriptRoot
$assetsDir = Join-Path $repoRoot "Assets"
New-Item -Path $assetsDir -ItemType Directory -Force | Out-Null

$pngPath = Join-Path $assetsDir "AppIcon.png"
$icoPath = Join-Path $assetsDir "AppIcon.ico"

$size = 256
$bitmap = New-Object System.Drawing.Bitmap $size, $size
$graphics = [System.Drawing.Graphics]::FromImage($bitmap)
$graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$graphics.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::ClearTypeGridFit

function New-RoundedRectPath {
    param(
        [System.Drawing.RectangleF]$Rect,
        [float]$Radius
    )

    $path = New-Object System.Drawing.Drawing2D.GraphicsPath
    $diameter = $Radius * 2
    $arc = [System.Drawing.RectangleF]::new($Rect.X, $Rect.Y, $diameter, $diameter)

    $path.AddArc($arc, 180, 90)
    $arc.X = $Rect.Right - $diameter
    $path.AddArc($arc, 270, 90)
    $arc.Y = $Rect.Bottom - $diameter
    $path.AddArc($arc, 0, 90)
    $arc.X = $Rect.X
    $path.AddArc($arc, 90, 90)
    $path.CloseFigure()
    return $path
}

$graphics.Clear([System.Drawing.Color]::Transparent)

$shadowPath = New-RoundedRectPath ([System.Drawing.RectangleF]::new(28, 34, 200, 198)) 38
$shadowBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(42, 9, 30, 66))
$graphics.FillPath($shadowBrush, $shadowPath)

$cardPath = New-RoundedRectPath ([System.Drawing.RectangleF]::new(22, 22, 200, 198)) 38
$cardBrush = New-Object System.Drawing.Drawing2D.LinearGradientBrush(
    [System.Drawing.Rectangle]::new(22, 22, 200, 198),
    [System.Drawing.Color]::FromArgb(18, 126, 235),
    [System.Drawing.Color]::FromArgb(10, 74, 173),
    [System.Drawing.Drawing2D.LinearGradientMode]::ForwardDiagonal
)
$graphics.FillPath($cardBrush, $cardPath)

$shineBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(42, 255, 255, 255))
$graphics.FillEllipse($shineBrush, 38, 32, 138, 82)

$documentPath = New-RoundedRectPath ([System.Drawing.RectangleF]::new(70, 50, 116, 144)) 16
$documentBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(246, 248, 250))
$graphics.FillPath($documentBrush, $documentPath)

$foldBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(215, 225, 238))
$foldPoints = @(
    [System.Drawing.PointF]::new(154, 50),
    [System.Drawing.PointF]::new(186, 82),
    [System.Drawing.PointF]::new(154, 82)
)
$graphics.FillPolygon($foldBrush, $foldPoints)

$linePen = New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb(91, 103, 117)), 8
$linePen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
$linePen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
$graphics.DrawLine($linePen, 98, 102, 158, 102)
$graphics.DrawLine($linePen, 98, 126, 158, 126)

$keyPen = New-Object System.Drawing.Pen ([System.Drawing.Color]::White), 14
$keyPen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
$keyPen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
$graphics.DrawEllipse($keyPen, 60, 142, 42, 42)
$graphics.DrawLine($keyPen, 100, 164, 176, 164)
$graphics.DrawLine($keyPen, 146, 164, 146, 186)
$graphics.DrawLine($keyPen, 168, 164, 168, 182)

$accentPen = New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb(52, 211, 153)), 9
$accentPen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
$accentPen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
$graphics.DrawLine($accentPen, 78, 214, 178, 214)

$bitmap.Save($pngPath, [System.Drawing.Imaging.ImageFormat]::Png)

$pngBytes = [System.IO.File]::ReadAllBytes($pngPath)
$stream = [System.IO.File]::Create($icoPath)
$writer = New-Object System.IO.BinaryWriter $stream

$writer.Write([UInt16]0)
$writer.Write([UInt16]1)
$writer.Write([UInt16]1)
$writer.Write([byte]0)
$writer.Write([byte]0)
$writer.Write([byte]0)
$writer.Write([byte]0)
$writer.Write([UInt16]1)
$writer.Write([UInt16]32)
$writer.Write([UInt32]$pngBytes.Length)
$writer.Write([UInt32]22)
$writer.Write($pngBytes)

$writer.Dispose()
$stream.Dispose()
$graphics.Dispose()
$bitmap.Dispose()

Write-Host "Created $icoPath"
