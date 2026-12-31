Add-Type -AssemblyName System.Drawing
$src = [System.Drawing.Image]::FromFile("D:\TFSSS\_ref\huipin.jpg")

# dongtian: right column upper
$x = 528
$y = 8
$w = 512
$h = 245
$scale = 2
$crop = New-Object System.Drawing.Bitmap $w, $h
$g = [System.Drawing.Graphics]::FromImage($crop)
$destRect = New-Object System.Drawing.Rectangle 0, 0, $w, $h
$srcRect = New-Object System.Drawing.Rectangle $x, $y, $w, $h
$g.DrawImage($src, $destRect, $srcRect, [System.Drawing.GraphicsUnit]::Pixel)
$g.Dispose()
$dw = $w * $scale
$dh = $h * $scale
$big = New-Object System.Drawing.Bitmap $dw, $dh
$g2 = [System.Drawing.Graphics]::FromImage($big)
$g2.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$g2.DrawImage($crop, 0, 0, $dw, $dh)
$g2.Dispose()
$big.Save("D:\TFSSS\_ref\ref_dongtian.png", [System.Drawing.Imaging.ImageFormat]::Png)
$big.Dispose()
$crop.Dispose()

# tongtianta: right column middle
$x = 528
$y = 492
$w = 512
$h = 210
$scale = 2
$crop = New-Object System.Drawing.Bitmap $w, $h
$g = [System.Drawing.Graphics]::FromImage($crop)
$destRect = New-Object System.Drawing.Rectangle 0, 0, $w, $h
$srcRect = New-Object System.Drawing.Rectangle $x, $y, $w, $h
$g.DrawImage($src, $destRect, $srcRect, [System.Drawing.GraphicsUnit]::Pixel)
$g.Dispose()
$dw = $w * $scale
$dh = $h * $scale
$big = New-Object System.Drawing.Bitmap $dw, $dh
$g2 = [System.Drawing.Graphics]::FromImage($big)
$g2.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$g2.DrawImage($crop, 0, 0, $dw, $dh)
$g2.Dispose()
$big.Save("D:\TFSSS\_ref\ref_tongtian.png", [System.Drawing.Imaging.ImageFormat]::Png)
$big.Dispose()
$crop.Dispose()

$src.Dispose()
Write-Output "ok"
