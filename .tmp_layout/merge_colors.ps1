$lines = Get-Content "d:\TFSSS\.tmp_layout\text_pos.txt" -Encoding UTF8
$ink = "32,59,54"
$red = "146,61,43"
$gold = "130,100,52"
$ink2 = "24,61,54"
$teal = "23,106,88"
$tipc = "46,81,70"
$out = @()
foreach ($ln in $lines) {
    $f = $ln -split "`t"
    $path = $f[0]
    $color = $f[4]
    if ($path -match '右panel/bg/content/(最终伤害资质|暴击伤害资质|元素伤害资质)/(数值/|Text|无暇)') { $color = $ink }
    if ($path -match '右panel/bg/content/(品级|血脉|元素)/Text') { $color = $ink }
    if ($path -match '右panel/bg/content/(品级|血脉|元素)/count') { $color = $red }
    if ($path -match '右panel/bg/content/道龄/') { $color = $ink }
    if ($path -match '右panel/bg/content/资质title') { $color = $ink }
    if ($path -match '右panel/bg/content/介绍') { $color = $ink }
    if ($path -match '孵化父母panel/.*/(父系灵兽|母系灵兽)') { $color = $gold }
    if ($path -match '孵化父母panel/.*/(name|血脉count)') { $color = $ink }
    if ($path -match '孵化父母panel/.*/text$') { $color = $ink }
    if ($path -match '/孵化进度/') { $color = $ink }
    if ($path -match '孵化panel/孵化背包/.*/count') { $color = $teal }
    if ($path -match '(^|/)tip1?$') { $color = $tipc }
    if ($path -match '/num$') { $color = $ink2 }
    if ($path -match '血晶/count') { $color = $ink2 }
    $out += ("{0}`t{1}" -f $path, $color)
}
$out -join "`r`n" | Set-Content -Encoding UTF8 "d:\TFSSS\.tmp_layout\text_final.txt"
"lines=$($out.Count)"
