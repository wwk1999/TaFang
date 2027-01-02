$j = Get-Content "D:\TFSSS\TaFangSSS\Assets\Art\美术终版\选关地图_全六图_V07_程序包\layout.json" -Raw -Encoding UTF8 | ConvertFrom-Json

# 页面名 / 源洲目录 / 贴图目录 / 地景 / id→现有节点名 / 顺序
$页表 = @(
  @{ i = 1; 页面 = "南蟾部洲"; 洲目录 = "地图组件/02_南赡部洲/"; 贴图 = "Assets/Resources/Sprite/南蟾部洲新/"; 地景 = "纯地景/02_南赡部洲.png";
     顺序 = @("aolaiguo","jiuyouxuehai","gaolaozhuang","xiaoleiyinsi","nverguo");
     名 = @{ aolaiguo="傲来国"; jiuyouxuehai="九幽血海"; gaolaozhuang="高老庄"; xiaoleiyinsi="小雷音寺"; nverguo="女儿国" } },
  @{ i = 2; 页面 = "西牛贺州"; 洲目录 = "地图组件/03_西牛贺洲/"; 贴图 = "Assets/Resources/Sprite/西牛贺州新/"; 地景 = "纯地景/03_西牛贺洲.png";
     顺序 = @("huoyanshan","shijieshu","yuanguyiji","pingdingshan","bajiaodong","liushahe");
     名 = @{ huoyanshan="火焰山"; shijieshu="世界树"; yuanguyiji="远古遗迹"; pingdingshan="平顶山"; bajiaodong="芭蕉洞"; liushahe="流沙河" } },
  @{ i = 3; 页面 = "北俱芦洲"; 洲目录 = "地图组件/04_北俱芦洲/"; 贴图 = "Assets/Resources/Sprite/北俱芦洲新/"; 地景 = "纯地景/04_北俱芦洲.png";
     顺序 = @("shituoling","fuwenzhidi","tongtianhe","mingfu");
     名 = @{ shituoling="狮驼岭"; fuwenzhidi="符文之地"; tongtianhe="通天河"; mingfu="冥府" } },
  @{ i = 4; 页面 = "天庭"; 洲目录 = "地图组件/05_天庭/"; 贴图 = "Assets/Resources/Sprite/天庭新/"; 地景 = "纯地景/05_天庭.png";
     顺序 = @("nantianmen","sanshisan","yumajian","yaochixianjing","doushuaigong","haotiandian","pantaoyuan","ziweigong","zhanyaotai");
     名 = @{ nantianmen="南天门"; sanshisan="三十三重天"; yumajian="御马监"; yaochixianjing="瑶池仙境"; doushuaigong="兜率宫"; haotiandian="昊天殿"; pantaoyuan="蟠桃园"; ziweigong="紫薇宫"; zhanyaotai="斩妖台" } }
)

function Num($v) { return ([double]$v).ToString([System.Globalization.CultureInfo]::InvariantCulture) }

function Slice($p) {
  if ($null -eq $p) { return "null" }
  $r = $p.rect
  return 'new 切片{ 图="' + $p.file + '", x=' + (Num $r[0]) + 'f, y=' + (Num $r[1]) + 'f, w=' + (Num $r[2]) + 'f, h=' + (Num $r[3]) + 'f, 色="' + $p.tint + '" }'
}

$o = New-Object System.Collections.Generic.List[string]
$o.Add("    static readonly 洲配置[] 洲表 =")
$o.Add("    {")
foreach ($页 in $页表) {
  $d = $j.maps[$页.i]
  $o.Add("        new 洲配置")
  $o.Add("        {")
  $o.Add('            页面 = "' + $页.页面 + '",')
  $o.Add('            洲目录 = "' + $页.洲目录 + '",')
  $o.Add('            贴图目录 = "' + $页.贴图 + '",')
  $o.Add('            地景 = "' + $页.地景 + '",')
  $o.Add("            关卡 = new 关卡配置[]")
  $o.Add("            {")
  foreach ($id in $页.顺序) {
    $it = $d.items | Where-Object { $_.id -eq $id }
    $r = $it.rect
    $o.Add('                new 关卡配置 { 节点="' + $页.名[$id] + '", x=' + (Num $r[0]) + 'f, y=' + (Num $r[1]) + 'f, w=' + (Num $r[2]) + 'f, h=' + (Num $r[3]) + 'f,')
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
  $o.Add("            点景 = new (切片 片, string 显示)[]")
  $o.Add("            {")
  if ($d.deco) {
    foreach ($dc in $d.deco) {
      $show = ""
      if ($dc.PSObject.Properties.Name -contains 'show') { $show = $dc.show }
      $rr = $dc.rect
      $o.Add('                (new 切片{ 图="' + $dc.file + '", x=' + (Num $rr[0]) + 'f, y=' + (Num $rr[1]) + 'f, w=' + (Num $rr[2]) + 'f, h=' + (Num $rr[3]) + 'f, 色="#ffffff" }, "' + $show + '"),')
    }
  }
  $o.Add("            },")
  $o.Add("        },")
}
$o.Add("    };")
$o.Add("")

$o -join "`r`n" | Set-Content -LiteralPath "d:\TFSSS\.tmp\si4_data.cs.txt" -Encoding UTF8
"lines=" + $o.Count
