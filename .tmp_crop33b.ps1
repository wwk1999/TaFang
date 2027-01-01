Add-Type -AssemblyName System.Drawing
$src = "c:\Users\77070\AppData\Roaming\Trae CN\User\workspaceStorage\344d8315072b003e3f8a3253d122a3ca\paste-files\ea1796d2-6727-4849-9172-ed1f9f14bda8_image.png"
$img = [System.Drawing.Image]::FromFile($src)
$r = New-Object System.Drawing.Rectangle 1112, 452, 240, 240
$crop = New-Object System.Drawing.Bitmap 480, 480
$g = [System.Drawing.Graphics]::FromImage($crop)
$dst = New-Object System.Drawing.Rectangle 0, 0, 480, 480
$g.DrawImage($img, $dst, $r, [System.Drawing.GraphicsUnit]::Pixel)
$crop.Save("d:\TFSSS\.tmp_33_scenic.png", [System.Drawing.Imaging.ImageFormat]::Png)
$g.Dispose(); $crop.Dispose(); $img.Dispose()

# 关卡圆景缩略图合集
$dir = "D:\TFSSS\TaFangSSS\Assets\Art\美术终版\关卡弹窗_青绿V03_程序交接\关卡圆景"
$files = Get-ChildItem $dir -Filter *.png | Sort-Object Name
$cell = 120
$cols = 9
$rows = [math]::Ceiling($files.Count / $cols)
$sheet = New-Object System.Drawing.Bitmap ($cols * $cell), ($rows * $cell)
$gg = [System.Drawing.Graphics]::FromImage($sheet)
$gg.Clear([System.Drawing.Color]::FromArgb(255, 30, 30, 30))
$i = 0
foreach ($f in $files) {
    $im = [System.Drawing.Image]::FromFile($f.FullName)
    $x = ($i % $cols) * $cell
    $y = [math]::Floor($i / $cols) * $cell
    $gg.DrawImage($im, (New-Object System.Drawing.Rectangle ($x + 4), ($y + 4), ($cell - 8), ($cell - 8)))
    $im.Dispose()
    $i++
}
$sheet.Save("d:\TFSSS\.tmp_33_yuanjing.png", [System.Drawing.Imaging.ImageFormat]::Png)
$gg.Dispose(); $sheet.Dispose()
Write-Output ("files=" + $files.Count)
