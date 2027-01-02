$j = Get-Content "D:\TFSSS\TaFangSSS\Assets\Art\美术终版\选关地图_全六图_V07_程序包\layout.json" -Raw -Encoding UTF8 | ConvertFrom-Json
$o = New-Object System.Collections.Generic.List[string]
for ($i = 0; $i -lt $j.maps.Count; $i++) {
  $m = $j.maps[$i]
  $o.Add("=== maps[$i]  key=" + $m.map + "  name=" + $m.name)
  $o.Add("  terrain: " + $m.terrain)
  $o.Add("  keys: " + (($m.PSObject.Properties.Name) -join ","))
  $o.Add("  title: " + $(if ($m.title) { $m.title.file + " " + ($m.title.rect -join ",") } else { "null" }))
  if ($m.titleLayers) { foreach ($tl in $m.titleLayers) { $o.Add("  titleLayer: " + $tl.file + " " + ($tl.rect -join ",")) } }
  $o.Add("  hitOrder: " + ($m.hitOrder -join ","))
  foreach ($it in $m.items) {
    $o.Add("  item id=" + $it.id + " name=" + $it.name + " rect=" + ($it.rect -join ",") + " hit=" + $it.hit)
    $o.Add("    fx: " + ($it.fx -join " | "))
    foreach ($st in $it.states) {
      $fr = if ($st.frame) { $st.frame.file + " " + ($st.frame.rect -join ",") + " " + $st.frame.tint } else { "-" }
      $dv = if ($st.divider) { $st.divider.file + " " + ($st.divider.rect -join ",") + " " + $st.divider.tint } else { "-" }
      $pf = if ($st.prefix) { $st.prefix.file + " " + ($st.prefix.rect -join ",") + " " + $st.prefix.tint } else { "-" }
      $nm = if ($st.name) { $st.name.file + " " + ($st.name.rect -join ",") + " " + $st.name.tint } else { "-" }
      $o.Add("    st " + $st.state + " frame=" + $fr)
      $o.Add("        divider=" + $dv)
      $o.Add("        prefix=" + $pf)
      $o.Add("        name=" + $nm)
    }
  }
  if ($m.deco) { foreach ($dc in $m.deco) { $o.Add("  deco: " + $dc.file + " " + ($dc.rect -join ",") + " show=" + $dc.show) } }
}
$o -join "`r`n" | Set-Content -LiteralPath "d:\TFSSS\.tmp\maps14.txt" -Encoding UTF8
"lines=" + $o.Count
