Add-Type -AssemblyName System.Drawing

$new = "D:\TFSSS\TaFangSSS\Assets\Resources\Sprite\灵矿场新"
$out = "D:\TFSSS\TaFangSSS\Assets\Resources\Sprite\灵矿场"

function HsvToRgb([double]$h, [double]$s, [double]$v, [int]$a) {
    $c = $v * $s
    $hp = $h / 60.0
    $x = $c * (1 - [Math]::Abs(($hp % 2) - 1))
    $m = $v - $c
    $r = 0.0; $g = 0.0; $b = 0.0
    if ($hp -lt 1) { $r = $c; $g = $x }
    elseif ($hp -lt 2) { $r = $x; $g = $c }
    elseif ($hp -lt 3) { $g = $c; $b = $x }
    elseif ($hp -lt 4) { $g = $x; $b = $c }
    elseif ($hp -lt 5) { $r = $x; $b = $c }
    else { $r = $c; $b = $x }
    $ri = [int][Math]::Round(($r + $m) * 255)
    $gi = [int][Math]::Round(($g + $m) * 255)
    $bi = [int][Math]::Round(($b + $m) * 255)
    return [System.Drawing.Color]::FromArgb($a, [Math]::Min(255, [Math]::Max(0, $ri)), [Math]::Min(255, [Math]::Max(0, $gi)), [Math]::Min(255, [Math]::Max(0, $bi)))
}

function Recolor($src, $dst, [double]$hue, [double]$sat, [double]$boost) {
    $img = [System.Drawing.Bitmap]::FromFile($src)
    $w = $img.Width; $h = $img.Height
    $bmp = New-Object System.Drawing.Bitmap($w, $h, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    for ($y = 0; $y -lt $h; $y++) {
        for ($x = 0; $x -lt $w; $x++) {
            $c = $img.GetPixel($x, $y)
            if ($c.A -eq 0) { $bmp.SetPixel($x, $y, $c); continue }
            $ch = $c.GetHue(); $cs = $c.GetSaturation(); $cv = $c.GetBrightness()
            # 金色描边保持原色
            if ($ch -ge 25 -and $ch -le 60 -and $cs -ge 0.30 -and $cv -ge 0.42) {
                $bmp.SetPixel($x, $y, $c); continue
            }
            $nv = [Math]::Min(1.0, $cv + $boost)
            $ns = $sat * [Math]::Min(1.0, 0.75 + $cs * 0.55)
            $bmp.SetPixel($x, $y, (HsvToRgb $hue $ns $nv $c.A))
        }
    }
    $img.Dispose()
    $bmp.Save($dst, [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
    Write-Host ("生成 " + (Split-Path $dst -Leaf))
}

function CopyArt($src, $dst) {
    Copy-Item $src $dst -Force
    Write-Host ("复制 " + (Split-Path $dst -Leaf))
}

# 白/蓝/橙/红 品质参数
$qualities = @(
    @{ name = "白"; hue = 42;  sat = 0.10; boost = 0.18 },
    @{ name = "蓝"; hue = 210; sat = 0.45; boost = 0.02 },
    @{ name = "橙"; hue = 30;  sat = 0.58; boost = 0.03 },
    @{ name = "红"; hue = 0;   sat = 0.55; boost = 0.00 }
)

$baseGear = "$new\04_品质与物品\0002_品质图框_119x119.png"
$baseItem = "$new\04_品质与物品\0005_物品底框_217x171.png"
$baseInner = "$new\04_品质与物品\0013_品质图框_185x106.png"
$rainbowGear = "$new\04_品质与物品\0001_品质图框_119x119.png"
$rainbowInner = "$new\04_品质与物品\0006_品质图框_185x106.png"
$stripColor = "$new\04_品质与物品\0008_物品名称条_185x33.png"
$stripDark = "$new\04_品质与物品\0011_物品名称条_186x33.png"

foreach ($q in $qualities) {
    Recolor $baseGear "$out\装备格$($q.name).png" $q.hue $q.sat $q.boost
    Recolor $baseItem "$out\物品底框$($q.name).png" $q.hue $q.sat $q.boost
    Recolor $baseInner "$out\物品品质图框$($q.name).png" $q.hue $q.sat $q.boost
    CopyArt $stripDark "$out\物品名称条$($q.name).png"
}

# 彩：直接使用新美术彩图
CopyArt $rainbowGear "$out\装备格彩.png"
CopyArt $baseItem "$out\物品底框彩.png"
CopyArt $rainbowInner "$out\物品品质图框彩.png"
CopyArt $stripColor "$out\物品名称条彩.png"

# 空装备格
Recolor $baseGear "$out\装备格空.png" 30 0.06 -0.30

# 名册条目：品质色改为新美术守脉矿工底
$roster = "$new\03_按钮与状态\0069_守脉矿工底_309x129.png"
foreach ($n in @("白","蓝","橙","红","彩")) { CopyArt $roster "$out\名册条目$n.png" }

# 筛选页签亮/暗
$tab = "$new\03_按钮与状态\0072_页签_115x60.png"
CopyArt $tab "$out\按钮亮.png"

# 按钮暗：压暗 25%
$img = [System.Drawing.Bitmap]::FromFile($tab)
$bmp = New-Object System.Drawing.Bitmap($img.Width, $img.Height, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
for ($y = 0; $y -lt $img.Height; $y++) {
    for ($x = 0; $x -lt $img.Width; $x++) {
        $c = $img.GetPixel($x, $y)
        $gray = [int](($c.R + $c.G + $c.B) / 3)
        $r = [int]((($c.R * 0.7) + ($gray * 0.3)) * 0.78)
        $g = [int]((($c.G * 0.7) + ($gray * 0.3)) * 0.78)
        $b = [int]((($c.B * 0.7) + ($gray * 0.3)) * 0.78)
        $bmp.SetPixel($x, $y, [System.Drawing.Color]::FromArgb($c.A, $r, $g, $b))
    }
}
$img.Dispose()
$bmp.Save("$out\按钮暗.png", [System.Drawing.Imaging.ImageFormat]::Png)
$bmp.Dispose()
Write-Host "生成 按钮暗.png"
Write-Host "全部完成"
