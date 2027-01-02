$ErrorActionPreference = 'Stop'
$src = 'D:\TFSSS\TaFangSSS\Assets\Art\美术终版\关卡弹窗_青绿V03_程序交接\layout.json'
$j = Get-Content $src -Raw -Encoding UTF8 | ConvertFrom-Json
$sb = New-Object System.Text.StringBuilder
foreach ($idx in 3,4) {
  $w = $j.windows[$idx]
  [void]$sb.AppendLine("===== WINDOW $idx " + $w.name + " size=" + ($w.size -join 'x') + " pos=" + ($w.position -join ',') + " objects=" + $w.objects.Count + " buttons=" + $w.buttons.Count)
  $i = 0
  foreach ($o in $w.objects) {
    $kind = switch ($o.kind) { 'image' {'I'} 'text' {'T'} 'slot' {'S'} default {$o.kind} }
    $line = "$i`t$kind " + $o.name + " | " + ($o.rect -join ',') + " | ord=" + $o.order
    if ($o.kind -eq 'image') { $line += " | " + $o.file }
    if ($o.kind -eq 'text') { $line += " | s" + $o.size + " " + $o.color + " | " + $o.sample + " | align=" + $o.align }
    if ($o.kind -eq 'slot') { $line += " | " + $o.slot }
    if ($o.control) { $line += " | ctl=" + $o.control }
    if ($o.group) { $line += " | grp=" + $o.group }
    if ($o.visible ) { $line += " | vis=" + $o.visible }
    [void]$sb.AppendLine($line)
    $i++
  }
  [void]$sb.AppendLine('=== BUTTONS ===')
  $b = 0
  foreach ($btn in $w.buttons) {
    $line = "H{0:d3} " -f $b
    $line += $btn.name + " | " + ($btn.rect -join ',') + " | act=" + $btn.action + " arg=" + $btn.arg + " opens=" + $btn.opens + " | bg=" + $btn.background
    if ($btn.textIds) { $line += " | text=" + ($btn.textIds -join '+') }
    if ($btn.states) { $line += " | states=" + ($btn.states -join ',') }
    [void]$sb.AppendLine($line)
    $b++
  }
  [void]$sb.AppendLine('')
}
$out = 'D:\TFSSS\.tmp_layout\dt_prob_shentong.txt'
[System.IO.File]::WriteAllText($out, $sb.ToString(), (New-Object System.Text.UTF8Encoding($false)))
Write-Output ("written " + $out)
