param([string]$Prefab, [string]$RootName, [int]$MaxDepth = 99)
$ErrorActionPreference = 'Stop'
$text = [System.IO.File]::ReadAllText($Prefab)
$docs = @{}
$classMap = @{}
$parts = $text -split "(?m)^--- !u!(\d+) &(\d+)"
for ($i = 1; $i -lt $parts.Length; $i += 3) {
  $cls = $parts[$i]; $id = $parts[$i+1]; $body = $parts[$i+2]
  $docs[$id] = $body
  $classMap[$id] = $cls
}
function Field($body, $key) {
  $m = [regex]::Match($body, "(?m)^\s*" + [regex]::Escape($key) + ":\s*(.+)$")
  if ($m.Success) { return $m.Groups[1].Value.Trim() } else { return $null }
}
function Decode([string]$s) {
  if ($null -eq $s) { return '' }
  if ($s.StartsWith('"') -and $s.EndsWith('"')) {
    $r = [regex]::Replace($s, '\\u([0-9A-Fa-f]{4})', { param($m) [char][Convert]::ToInt32($m.Groups[1].Value, 16) })
    return $r.Trim('"')
  }
  return $s
}
function NameOf($goId) { Decode (Field $docs[$goId] 'm_Name') }
function RefList($body, $key) {
  $m = [regex]::Match($body, "(?ms)^\s*" + [regex]::Escape($key) + ":\s*\r?\n((?:\s*-\s*\{[^\r\n]*\}\s*\r?\n)+)")
  $out = @()
  if ($m.Success) { foreach ($mm in [regex]::Matches($m.Groups[1].Value, 'fileID:\s*(-?\d+)')) { $out += $mm.Groups[1].Value } }
  return $out
}
$scriptRoot = Split-Path $Prefab -Parent
$scriptMap = @{}
Get-ChildItem -Path (Resolve-Path (Join-Path $scriptRoot '../../../Scripts') -ErrorAction SilentlyContinue).Path -Filter '*.cs.meta' -Recurse -ErrorAction SilentlyContinue | ForEach-Object {
  $mt = Select-String -Path $_.FullName -Pattern '^guid: (\w+)' -List
  if ($mt) { $scriptMap[$mt.Matches.Groups[1].Value] = $_.BaseName }
}
function CompName($id) {
  $cls = $classMap[$id]
  if ($cls -eq '1') { return 'GameObject' }
  if ($cls -eq '224' -or $cls -eq '4') { return 'Rect' }
  if ($cls -eq '222') { return 'CanvasRenderer' }
  if ($cls -eq '114') {
    $m = [regex]::Match($docs[$id], 'm_Script: \{fileID: -?\d+, guid: (\w+)')
    if ($m.Success -and $scriptMap.ContainsKey($m.Groups[1].Value)) { return $scriptMap[$m.Groups[1].Value] }
    return 'Mono'
  }
  return ('cls' + $cls)
}
$goOf = @{}
$tfOf = @{}
foreach ($k in $docs.Keys) {
  if ($classMap[$k] -eq '224' -or $classMap[$k] -eq '4') {
    $g = Field $docs[$k] 'm_GameObject'
    $mm = [regex]::Match($g, 'fileID:\s*(-?\d+)')
    if ($mm.Success) { $goOf[$mm.Groups[1].Value] = $k; $tfOf[$k] = $mm.Groups[1].Value }
  }
}
function Dump($tfId, $depth) {
  $goId = $tfOf[$tfId]
  if (-not $goId) { return }
  if ($depth -gt $MaxDepth) { return }
  $gb = $docs[$goId]
  $name = NameOf $goId
  $active = Field $gb 'm_IsActive'
  $comps = RefList $gb 'm_Component'
  $tf = $goOf[$goId]
  $info = ('  ' * $depth) + $name + ' [' + $active + ']'
  if ($tf) {
    $tb = $docs[$tf]
    $ap = Field $tb 'm_AnchoredPosition'; $sd = Field $tb 'm_SizeDelta'; $ls = Field $tb 'm_LocalScale'
    $info += ' ' + ($ap -replace '[\r\n\s]+', '')
    $info += ' ' + ($sd -replace '[\r\n\s]+', '')
    if ($ls -and ($ls -notmatch 'x: 1, y: 1')) { $info += ' scale=' + ($ls -replace '[\r\n\s]+', '') }
  }
  $mos = @()
  foreach ($c in $comps) { $n = CompName $c; if ($n -ne 'GameObject' -and $n -ne 'Rect' -and $n -ne 'CanvasRenderer') { $mos += $n } }
  if ($mos.Count -gt 0) { $info += '  <' + ($mos -join ',') + '>' }
  Write-Output $info
  if ($tf) { foreach ($ch in (RefList $docs[$tf] 'm_Children')) { if ($tfOf.ContainsKey($ch)) { Dump $ch ($depth + 1) } } }
}
$hits = @()
foreach ($id in $docs.Keys) { if ($classMap[$id] -eq '1' -and (NameOf $id) -eq $RootName) { $hits += $id } }
Write-Output ("ROOT HITS: " + $hits.Count)
foreach ($h in $hits) { Write-Output ('--- GameObject ' + $h); Dump $goOf[$h] 0 }
