Add-Type -AssemblyName System.Drawing

$美术 = "D:\TFSSS\TaFangSSS\Assets\Art\美术终版\洪荒_三套UI_程序交接"
$目标 = "D:\TFSSS\TaFangSSS\Assets\Resources\Sprite\灵植园新\信息弹窗"
if (!(Test-Path $目标)) { New-Item -ItemType Directory -Path $目标 -Force | Out-Null }

# 1) 浮窗底框：裁掉四周透明投影，只留卡片本体（535x561）
$源 = "$美术\悟道崖\程序交接\新增UI\05_面板与条目\0026_浮窗底框_650x676.png"
$src = New-Object System.Drawing.Bitmap ([System.Drawing.Image]::FromFile($源))
$rect = New-Object System.Drawing.Rectangle 58, 40, 535, 561
$crop = $src.Clone($rect, $src.PixelFormat)
$crop.Save("$目标\弹窗底框.png", [System.Drawing.Imaging.ImageFormat]::Png)
$crop.Dispose(); $src.Dispose()

# 2) 底栏 / 圆框 / 行底 / 分隔线：直接拷
$拷贝 = @{
    "弹窗底栏.png"   = "$美术\灵矿场\程序交接\新增UI\01_固定底图\0039_弹窗页眉_685x82.png"
    "弹窗圆框.png"   = "$美术\悟道崖\程序交接\新增UI\04_品质与物品\0025_灵植图框_116x116.png"
    "弹窗行底.png"   = "$美术\悟道崖\程序交接\新增UI\05_面板与条目\0027_面板_460x61.png"
    "弹窗分隔线.png" = "$美术\灵矿场\程序交接\新增UI\02_独立花饰与分隔线\0026_横向分隔线_585x1.png"
}
foreach ($k in $拷贝.Keys) { Copy-Item -LiteralPath $拷贝[$k] -Destination "$目标\$k" -Force }

Get-ChildItem $目标 -Filter *.png | ForEach-Object {
    $i = [System.Drawing.Image]::FromFile($_.FullName)
    "{0} {1}x{2}" -f $_.Name, $i.Width, $i.Height
    $i.Dispose()
}
