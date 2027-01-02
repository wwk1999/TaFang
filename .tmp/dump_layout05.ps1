$base = (Get-ChildItem "D:\TFSSS\TaFangSSS\Assets\Art" -Directory -Recurse -Depth 1 | Where-Object { $_.Name -like '*V02*' } | Select-Object -First 1).FullName
$j = Get-Content -LiteralPath (Join-Path $base 'layout.json') -Raw -Encoding UTF8 | ConvertFrom-Json
$out = New-Object System.Collections.Generic.List[string]
foreach ($w in $j.windows) {
  if ($w.index -ne 5) { continue }
  $out.Add("===== [" + $w.index + "] " + $w.name)
  foreach ($o in $w.objects) {
    $r = $o.rect
    $out.Add(("{0,4} o{1,-3} {2,-6} {3,-34} rect={4},{5},{6},{7} {8}" -f $o.id, $o.order, $o.kind, $o.name, $r[0], $r[1], $r[2], $r[3], $o.file))
  }
  $out.Add("--- buttons ---")
  foreach ($b in $w.buttons) { $r = $b.rect; $out.Add(("{0,-26} rect={1},{2},{3},{4} action={5} arg={6}" -f $b.name, $r[0], $r[1], $r[2], $r[3], $b.action, $b.arg)) }
}
[System.IO.File]::WriteAllLines("D:\TFSSS\.tmp\hw_layout_05.txt", $out, [System.Text.UTF8Encoding]::new($false))
Write-Output ("lines=" + $out.Count)
