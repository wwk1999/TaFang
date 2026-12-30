$ErrorActionPreference = 'Stop'
$src = 'D:\TFSSS\TaFangSSS\Assets\Art\美术终版\洪荒_三套UI_程序交接\灵矿场\程序交接\layout.json'
$j = Get-Content $src -Raw -Encoding UTF8 | ConvertFrom-Json
function Export($idx, $outPath) {
  $w = $j.windows[$idx]
  $sb = New-Object System.Text.StringBuilder
  [void]$sb.AppendLine("WINDOW $idx " + $w.name + "  objects=" + $w.objects.Count + " buttons=" + $w.buttons.Count)
  $i = 0
  foreach ($o in $w.objects) {
    $kind = switch ($o.kind) { 'image' {'I'} 'text' {'T'} 'slot' {'S'} default {$o.kind} }
    $r = ($o.rect -join ',')
    $line = "$i`t$kind " + $o.name + " | " + $r + " | " + $o.group
    if ($o.kind -eq 'image') { $line += " | " + $o.file }
    elseif ($o.kind -eq 'text') { $line += " | s" + $o.size + " " + $o.color + " | " + $o.sample }
    if ($o.control) { $line += " | ctl=" + $o.control }
    [void]$sb.AppendLine($line)
    $i++
  }
  [void]$sb.AppendLine('=== BUTTONS ===')
  $b = 0
  foreach ($btn in $w.buttons) {
    $r = ($btn.rect -join ',')
    $line = "w{0}_h{1:d3} H " -f $idx, $b
    $line += $btn.name + " | " + $r + " | act=" + $btn.action + " arg=" + $btn.arg + " opens=" + $btn.opens + " | bg=" + $btn.background
    if ($btn.textIds) { $line += " | text=" + ($btn.textIds -join '+') }
    [void]$sb.AppendLine($line)
    $b++
  }
  [System.IO.File]::WriteAllText($outPath, $sb.ToString(), (New-Object System.Text.UTF8Encoding($false)))
  Write-Output ("written " + $outPath)
}
Export 15 'D:\TFSSS\.tmp_layout\w16_full.txt'
Export 16 'D:\TFSSS\.tmp_layout\w17_full.txt'
