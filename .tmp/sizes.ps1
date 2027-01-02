Add-Type -AssemblyName System.Drawing
$root = "D:\TFSSS\TaFangSSS\Assets\Art\美术终版\选关地图_全六图_V07_程序包"
$list = @(
  "纯地景\01_东胜神洲.png",
  "地图组件\01_东胜神洲\交互\01_花果山\点击遮罩.png",
  "地图组件\01_东胜神洲\交互\01_花果山\预选浅金.png",
  "地图组件\01_东胜神洲\交互\01_花果山\按下.png",
  "地图组件\01_东胜神洲\交互\02_水帘洞\点击遮罩.png",
  "地图组件\01_东胜神洲\地名\花果山.png",
  "地图组件\共用\名签\關卡\三字_常态.png",
  "地图组件\共用\名签\祕境\四字_常态.png",
  "地图组件\01_东胜神洲\标题\東勝神洲.png",
  "地图组件\01_东胜神洲\标题\09_11_左右饰线.png",
  "地图组件\共用\题印\洪荒印底.png",
  "地图组件\共用\题印\洪荒印文.png",
  "地图组件\01_东胜神洲\点景\飞鹤.png",
  "地图组件\01_东胜神洲\点景\东海_收起.png",
  "地图组件\01_东胜神洲\点景\东海_展开.png"
)
$o = New-Object System.Collections.Generic.List[string]
foreach ($f in $list) {
  $p = Join-Path $root $f
  if (Test-Path -LiteralPath $p) {
    $i = [System.Drawing.Image]::FromFile($p)
    $o.Add($f + " = " + $i.Width + "x" + $i.Height)
    $i.Dispose()
  } else { $o.Add($f + " = MISSING") }
}
$o -join "`r`n" | Set-Content -LiteralPath "d:\TFSSS\.tmp\sizes.txt" -Encoding UTF8
"ok"
