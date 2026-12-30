Add-Type -AssemblyName System.Drawing

$根 = 'D:\TFSSS\TaFangSSS\Assets\Resources\Sprite\灵矿场新'
$源图 = Join-Path $根 '05_面板与条目\0008_卡头_311x101.png'

function 变色($源路径, $输出路径, $目标色, $强度, $宽, $高) {
    $b = [System.Drawing.Bitmap]::new($源路径)
    $out = [System.Drawing.Bitmap]::new($宽, $高, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [System.Drawing.Graphics]::FromImage($out)
    $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $g.DrawImage($b, 0, 0, $宽, $高)
    $g.Dispose()
    $b.Dispose()

    $tr = [int][Convert]::ToInt32($目标色.Substring(1,2),16)
    $tg = [int][Convert]::ToInt32($目标色.Substring(3,2),16)
    $tb = [int][Convert]::ToInt32($目标色.Substring(5,2),16)

    for ($x = 0; $x -lt $宽; $x++) {
        for ($y = 0; $y -lt $高; $y++) {
            $c = $out.GetPixel($x, $y)
            $亮度 = 0.299 * $c.R + 0.587 * $c.G + 0.114 * $c.B
            # 目标色按当前亮度缩放，保持明暗层次
            $基准 = 0.299 * $tr + 0.587 * $tg + 0.114 * $tb
            $k = if ($基准 -le 0) { 1 } else { $亮度 / $基准 }
            $nr = [int][Math]::Min(255, $tr * $k)
            $ng = [int][Math]::Min(255, $tg * $k)
            $nb = [int][Math]::Min(255, $tb * $k)
            $r2 = [int]($c.R + ($nr - $c.R) * $强度)
            $g2 = [int]($c.G + ($ng - $c.G) * $强度)
            $b2 = [int]($c.B + ($nb - $c.B) * $强度)
            $out.SetPixel($x, $y, [System.Drawing.Color]::FromArgb($c.A, $r2, $g2, $b2))
        }
    }
    $out.Save($输出路径, [System.Drawing.Imaging.ImageFormat]::Png)
    $out.Dispose()
}

# 普通（白）/ 永恒（紫）
变色 $源图 (Join-Path $根 '05_面板与条目\0101_卡头_普通_312x101.png') '#9C9C90' 0.72 312 101
变色 $源图 (Join-Path $根 '05_面板与条目\0102_卡头_永恒_312x101.png') '#7A5185' 0.78 312 101

# 灵气图标（灵魂货币）
$图标源 = 'D:\TFSSS\TaFangSSS\Assets\Art\美术终版\洪荒_三套UI_程序交接\灵矿场\程序交接\校对图标\0010_灵气_19x20.png'
Copy-Item $图标源 (Join-Path $根 '图标\灵气_19x20.png') -Force

# 共享切图替换：招募卡片（现在指向品质卡头）
$共享 = 'D:\TFSSS\TaFangSSS\Assets\Resources\Sprite\灵矿场'
Copy-Item (Join-Path $根 '05_面板与条目\0101_卡头_普通_312x101.png') (Join-Path $共享 '招募卡片白.png') -Force
Copy-Item (Join-Path $根 '05_面板与条目\0008_卡头_311x101.png')        (Join-Path $共享 '招募卡片蓝.png') -Force
Copy-Item (Join-Path $根 '05_面板与条目\0011_卡头_312x101.png')        (Join-Path $共享 '招募卡片橙.png') -Force
Copy-Item (Join-Path $根 '05_面板与条目\0003_卡头_312x101.png')        (Join-Path $共享 '招募卡片红.png') -Force
Copy-Item (Join-Path $根 '05_面板与条目\0102_卡头_永恒_312x101.png')   (Join-Path $共享 '招募卡片彩.png') -Force

# 共享切图替换：勾选框（空/勾）
Copy-Item (Join-Path $根 '03_按钮与状态\0052_勾选方框_27x27.png') (Join-Path $共享 '勾选框暗.png') -Force
Copy-Item (Join-Path $根 '03_按钮与状态\0055_勾选方框_27x27.png') (Join-Path $共享 '勾选框亮.png') -Force

# 新增强：开关（关/开）、阶位页签（常态/选中）
Copy-Item (Join-Path $根 '03_按钮与状态\0033_自动解雇开关_45x23.png') (Join-Path $共享 '开关暗.png') -Force
Copy-Item (Join-Path $根 '03_按钮与状态\0032_自动解雇开关_45x23.png') (Join-Path $共享 '开关亮.png') -Force
Copy-Item (Join-Path $根 '03_按钮与状态\0029_阶位页签_179x73.png') (Join-Path $共享 '阶位暗.png') -Force
Copy-Item (Join-Path $根 '03_按钮与状态\0030_阶位页签_179x80.png') (Join-Path $共享 '阶位亮.png') -Force

Get-ChildItem (Join-Path $共享 '招募卡片*.png'), (Join-Path $共享 '勾选框*.png'), (Join-Path $共享 '开关*.png'), (Join-Path $共享 '阶位*.png') | ForEach-Object { "$($_.Name) $($_.Length)" }
