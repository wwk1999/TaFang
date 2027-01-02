$j = Get-Content "D:\TFSSS\TaFangSSS\Assets\Art\美术终版\选关地图_全六图_V07_程序包\layout.json" -Raw -Encoding UTF8 | ConvertFrom-Json
$d = $j.maps[5]

# 顺序按现有页面子节点顺序
$顺序 = @("yonghengta","bajinggong","yuxugong","biyougong","xumigong","wahuanggong","futumijing")
$名 = @{
  yonghengta = "永恒塔"; bajinggong = "八景宫"; yuxugong = "玉虚宫"; biyougong = "碧游宫"
  xumigong = "须弥宫"; wahuanggong = "娲皇宫"; futumijing = "浮屠秘境"
}

function Num($v) { return ([double]$v).ToString([System.Globalization.CultureInfo]::InvariantCulture) }

function Slice($p, [string]$名) {
  if ($null -eq $p) { return "null" }
  $r = $p.rect
  return 'new 切片{ 图="' + $p.file + '", x=' + (Num $r[0]) + 'f, y=' + (Num $r[1]) + 'f, w=' + (Num $r[2]) + 'f, h=' + (Num $r[3]) + 'f, 色="' + $p.tint + '" }'
}

# 题字框：包住 title 与 titleLayers 的最小矩形
$xs = @($d.title.rect[0]) + @($d.titleLayers | ForEach-Object { $_.rect[0] })
$ys = @($d.title.rect[1]) + @($d.titleLayers | ForEach-Object { $_.rect[1] })
$xe = @($d.title.rect[0] + $d.title.rect[2]) + @($d.titleLayers | ForEach-Object { $_.rect[0] + $_.rect[2] })
$ye = @($d.title.rect[1] + $d.title.rect[3]) + @($d.titleLayers | ForEach-Object { $_.rect[1] + $_.rect[3] })
$bx = ($xs | Measure-Object -Minimum).Minimum
$by = ($ys | Measure-Object -Minimum).Minimum
$bw = ($xe | Measure-Object -Maximum).Maximum - $bx
$bh = ($ye | Measure-Object -Maximum).Maximum - $by

$o = New-Object System.Collections.Generic.List[string]
$o.Add("        new 洲配置")
$o.Add("        {")
$o.Add('            页面 = "天外天",')
$o.Add('            洲目录 = "地图组件/06_天外天/",')
$o.Add('            贴图目录 = "Assets/Resources/Sprite/天外天新/",')
$o.Add('            地景 = "纯地景/06_天外天.png",')
$o.Add("            关卡 = new 关卡配置[]")
$o.Add("            {")
foreach ($id in $顺序) {
  $it = $d.items | Where-Object { $_.id -eq $id }
  $r = $it.rect
  $o.Add('                new 关卡配置 { 节点="' + $名[$id] + '", x=' + (Num $r[0]) + 'f, y=' + (Num $r[1]) + 'f, w=' + (Num $r[2]) + 'f, h=' + (Num $r[3]) + 'f,')
  $o.Add('                    遮罩="' + $it.hit + '", 预选="' + $it.fx[1] + '", 按下="' + $it.fx[3] + '",')
  $o.Add('                    状态 = new[]')
  $o.Add('                    {')
  foreach ($st in $it.states) {
    $o.Add('                        new 名签状态 { 名="' + $st.state + '", frame=' + (Slice $st.frame) + ', 分隔=' + (Slice $st.divider) + ',')
    $o.Add('                            序号=' + (Slice $st.prefix) + ', 地名=' + (Slice $st.name) + ' },')
  }
  $o.Add('                    } },')
}
$o.Add("            },")
$o.Add("            点景 = new (切片 片, string 显示)[0],")
$o.Add('            题字框 = new 切片{ 图="", x=' + (Num $bx) + 'f, y=' + (Num $by) + 'f, w=' + (Num $bw) + 'f, h=' + (Num $bh) + 'f, 色="#ffffff" },')
$o.Add("            题字层 = new 切片[]")
$o.Add("            {")
# 绘制顺序：左右饰线 → 题字 → 印底 → 印文
$order = @()
$order += ($d.titleLayers | Where-Object { $_.file -like "*左右饰线*" })
$order += ,$d.title
$order += ($d.titleLayers | Where-Object { $_.file -like "*印底*" })
$order += ($d.titleLayers | Where-Object { $_.file -like "*印文*" })
foreach ($p in $order) {
  $r = $p.rect
  $tint = "#ffffff"
  if ($p.PSObject.Properties.Name -contains 'tint' -and $p.tint) { $tint = $p.tint }
  $o.Add('                new 切片{ 图="' + $p.file + '", x=' + (Num $r[0]) + 'f, y=' + (Num $r[1]) + 'f, w=' + (Num $r[2]) + 'f, h=' + (Num $r[3]) + 'f, 色="' + $tint + '" },')
}
$o.Add("            },")
$o.Add("        },")

$o -join "`r`n" | Set-Content -LiteralPath "d:\TFSSS\.tmp\tianwai_data.cs.txt" -Encoding UTF8
"box=" + $bx + "," + $by + "," + $bw + "," + $bh + " lines=" + $o.Count
