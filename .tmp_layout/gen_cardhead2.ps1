Add-Type -AssemblyName System.Drawing
$根 = 'D:\TFSSS\TaFangSSS\Assets\Resources\Sprite\灵矿场新'
$源 = Join-Path $根 '05_面板与条目\0008_卡头_311x101.png'
$输出 = Join-Path $根 '05_面板与条目\0101_卡头_普通_312x101.png'
$目标 = '#DCD5C2'
$强度 = 0.82

$b = [System.Drawing.Bitmap]::new($源)
$out = [System.Drawing.Bitmap]::new(312, 101, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$g = [System.Drawing.Graphics]::FromImage($out)
$g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$g.DrawImage($b, 0, 0, 312, 101)
$g.Dispose(); $b.Dispose()

$tr = [int][Convert]::ToInt32($目标.Substring(1,2),16)
$tg = [int][Convert]::ToInt32($目标.Substring(3,2),16)
$tb = [int][Convert]::ToInt32($目标.Substring(5,2),16)

for ($x = 0; $x -lt 312; $x++) {
    for ($y = 0; $y -lt 101; $y++) {
        $c = $out.GetPixel($x, $y)
        $r2 = [int]($c.R + ($tr - $c.R) * $强度)
        $g2 = [int]($c.G + ($tg - $c.G) * $强度)
        $b2 = [int]($c.B + ($tb - $c.B) * $强度)
        $out.SetPixel($x, $y, [System.Drawing.Color]::FromArgb($c.A, $r2, $g2, $b2))
    }
}
$out.Save($输出, [System.Drawing.Imaging.ImageFormat]::Png)
$out.Dispose()

$共享 = 'D:\TFSSS\TaFangSSS\Assets\Resources\Sprite\灵矿场'
Copy-Item $输出 (Join-Path $共享 '招募卡片白.png') -Force
"ok"
