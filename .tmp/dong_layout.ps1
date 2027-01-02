$j = Get-Content "D:\TFSSS\TaFangSSS\Assets\Art\美术终版\选关地图_全六图_V07_程序包\layout.json" -Raw -Encoding UTF8 | ConvertFrom-Json
$d = $j.maps[0]
$o = New-Object System.Collections.Generic.List[string]
$o.Add("canvas: " + ($j.canvas -join ',') + "  origin=" + $j.origin + " alphaMode=" + $j.alphaMode + " hitAlpha=" + $j.hitAlphaThreshold)
$o.Add("stateOrder: " + ($j.stateOrder -join ','))
$o.Add("titleText: " + $d.titleText + "  initialSelectedId=" + $d.initialSelectedId)
$o.Add("hitOrder: " + ($d.hitOrder -join ','))
$o.Add("terrain: " + $d.terrain.file + " rect=" + ($d.terrain.rect -join ',') + " kind=" + $d.terrain.kind)
$o.Add("")
$o.Add("=== title / titleLayers ===")
$o.Add(($d.title | ConvertTo-Json -Depth 8 -Compress))
foreach ($tl in $d.titleLayers) { $o.Add("titleLayer: " + ($tl | ConvertTo-Json -Depth 8 -Compress)) }
$o.Add("")
$o.Add("=== deco ===")
foreach ($dc in $d.deco) { $o.Add(($dc | ConvertTo-Json -Depth 8 -Compress)) }
$o.Add("")
$o.Add("=== items ===")
foreach ($it in $d.items) {
  $o.Add("---- id=" + $it.id + " name=" + $it.name + " prefix=" + $it.prefix + " kind=" + $it.kind + " rect=" + ($it.rect -join ',') + " hitPoint=" + ($it.hitPoint -join ',') )
  $o.Add("     hit=" + $it.hit)
  $o.Add("     fx=" + (($it.fx | ForEach-Object { if ($null -eq $_) { "null" } else { $_ } }) -join ' | '))
  foreach ($st in $it.states) {
    $line = "     [" + $st.state + "] "
    foreach ($part in @('frame','divider','prefix','name')) {
      $p = $st.$part
      if ($null -ne $p) {
        $line += $part + "{" + $p.file + " rect=" + ($p.rect -join ',') + " tint=" + $p.tint
        if ($p.PSObject.Properties.Name -contains 'sprite') { $line += " sprite=" + $p.sprite }
        $line += "} "
      } else { $line += $part + "{null} " }
    }
    $o.Add($line)
  }
}
$o -join "`r`n" | Set-Content -LiteralPath "d:\TFSSS\.tmp\dong_layout.txt" -Encoding UTF8
"done " + $o.Count
