$base = (Get-ChildItem "D:\TFSSS\TaFangSSS\Assets\Art" -Directory -Recurse -Depth 1 | Where-Object { $_.Name -like '*V02*' } | Select-Object -First 1).FullName
$layout = Join-Path $base 'layout.json'
$j = Get-Content -LiteralPath $layout -Raw -Encoding UTF8 | ConvertFrom-Json
$out = New-Object System.Collections.Generic.List[string]
foreach ($w in $j.windows) {
  if ($w.index -ne 3 -and $w.index -ne 4) { continue }
  $out.Add("===== [" + $w.index + "] " + $w.name + " key=" + $w.key)
  foreach ($o in $w.objects) {
    $r = $o.rect
    $out.Add(("{0,4} o{1,-3} {2,-6} {3,-38} g={4,-12} rect={5},{6},{7},{8} {9}" -f $o.id, $o.order, $o.kind, $o.name, $o.group, $r[0], $r[1], $r[2], $r[3], $o.file))
  }
  $out.Add("--- buttons ---")
  foreach ($b in $w.buttons) {
    $r = $b.rect
    $out.Add(("{0,-30} rect={1},{2},{3},{4} primary={5} action={6} arg={7}" -f $b.name, $r[0], $r[1], $r[2], $r[3], $b.primary, $b.action, $b.arg))
  }
}
[System.IO.File]::WriteAllLines("D:\TFSSS\.tmp\hw_layout_0304.txt", $out, [System.Text.UTF8Encoding]::new($false))
Write-Output ("lines=" + $out.Count)
