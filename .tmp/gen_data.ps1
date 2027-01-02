$j = Get-Content "D:\TFSSS\TaFangSSS\Assets\Art\美术终版\选关地图_全六图_V07_程序包\layout.json" -Raw -Encoding UTF8 | ConvertFrom-Json
$d = $j.maps[0]

$节点名 = @{
  huaguoshan   = "花果山"
  shuiliandong = "水帘洞"
  penglai      = "蓬莱仙岛"
  wuxingshan   = "五行山"
  zixiaogong   = "紫霄宫"
  dongtian     = "洞天福地"
  tongtianta   = "通天塔"
}
$顺序 = @("huaguoshan","wuxingshan","tongtianta","zixiaogong","dongtian","penglai","shuiliandong")

function Num($v) { return ([double]$v).ToString([System.Globalization.CultureInfo]::InvariantCulture) }

function Slice($p) {
  if ($null -eq $p) { return "null" }
  $r = $p.rect
  return 'new 切片{ 图="' + $p.file + '", x=' + (Num $r[0]) + 'f, y=' + (Num $r[1]) + 'f, w=' + (Num $r[2]) + 'f, h=' + (Num $r[3]) + 'f, 色="' + $p.tint + '" }'
}

$o = New-Object System.Collections.Generic.List[string]
$o.Add("    static readonly 关卡配置[] 关卡 =")
$o.Add("    {")
foreach ($id in $顺序) {
  $it = $d.items | Where-Object { $_.id -eq $id }
  $r = $it.rect
  $o.Add('        new 关卡配置 { 节点="' + $节点名[$id] + '", x=' + (Num $r[0]) + 'f, y=' + (Num $r[1]) + 'f, w=' + (Num $r[2]) + 'f, h=' + (Num $r[3]) + 'f,')
  $o.Add('            遮罩="' + $it.hit + '", 预选="' + $it.fx[1] + '", 按下="' + $it.fx[3] + '",')
  $o.Add('            状态 = new[]')
  $o.Add('            {')
  foreach ($st in $it.states) {
    $o.Add('                new 名签状态 { 名="' + $st.state + '", frame=' + (Slice $st.frame) + ', 分隔=' + (Slice $st.divider) + ',')
    $o.Add('                    序号=' + (Slice $st.prefix) + ', 地名=' + (Slice $st.name) + ' },')
  }
  $o.Add('            } },')
}
$o.Add("    };")
$o.Add("")
$o.Add("    static readonly 切片[] 题字 =")
$o.Add("    {")
$o.Add('        ' + (Slice $d.title) + ',')
foreach ($tl in $d.titleLayers) {
  $o.Add('        new 切片{ 图="' + $tl.file + '", x=' + (Num $tl.rect[0]) + 'f, y=' + (Num $tl.rect[1]) + 'f, w=' + (Num $tl.rect[2]) + 'f, h=' + (Num $tl.rect[3]) + 'f, 色="#ffffff" },')
}
$o.Add("    };")
$o.Add("")
$o.Add("    static readonly (切片 片, string 显示)[] 点景 =")
$o.Add("    {")
foreach ($dc in $d.deco) {
  $show = ""
  if ($dc.PSObject.Properties.Name -contains 'show') { $show = $dc.show }
  $o.Add('        (new 切片{ 图="' + $dc.file + '", x=' + (Num $dc.rect[0]) + 'f, y=' + (Num $dc.rect[1]) + 'f, w=' + (Num $dc.rect[2]) + 'f, h=' + (Num $dc.rect[3]) + 'f, 色="#ffffff" }, "' + $show + '"),')
}
$o.Add("    };")
$o.Add("")
$o.Add('    const string 地景 = "纯地景/01_东胜神洲.png";')

$o -join "`r`n" | Set-Content -LiteralPath "d:\TFSSS\.tmp\dong_data.cs.txt" -Encoding UTF8
"lines=" + $o.Count
