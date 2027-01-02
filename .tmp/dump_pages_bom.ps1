$Prefab = "D:\TFSSS\TaFangSSS\Assets\Resources\Prefabs\Window\MainWindow.prefab"
$Dest = "d:\TFSSS\.tmp\pages_nodes.txt"

$lines = Get-Content -LiteralPath $Prefab -Encoding UTF8
$objs = @{}
$curId = $null
$curClass = 0
$buf = New-Object System.Collections.Generic.List[string]
function Flush {
    if ($null -ne $script:curId) { $script:objs[$script:curId] = @{ cls = $script:curClass; lines = $script:buf.ToArray() } }
    $script:buf = New-Object System.Collections.Generic.List[string]
    $script:curId = $null
}
foreach ($l in $lines) {
    if ($l -match '^--- !u!(\d+) &(\d+)') { Flush; $script:curClass = [int]$matches[1]; $script:curId = $matches[2]; continue }
    if ($null -ne $script:curId) { $script:buf.Add($l) }
}
Flush

function Dec($s) {
    if ($null -eq $s) { return '' }
    $s = $s.Trim()
    if ($s.Length -ge 2 -and $s.StartsWith('"') -and $s.EndsWith('"')) { $s = $s.Substring(1, $s.Length - 2) }
    return [regex]::Replace($s, '\\u([0-9A-Fa-f]{4})', { param($m) [char][Convert]::ToInt32($m.Groups[1].Value, 16) })
}

function GetField($ls, $key) { foreach ($l in $ls) { if ($l -match "^  $key`: (.*)$") { return (Dec $matches[1]) } } return $null }
function GetFileId($ls, $key) { foreach ($l in $ls) { if ($l -match "^  $key`: \{fileID: (-?\d+)") { return $matches[1] } } return $null }
function GetSection($ls, $key) {
    $res = New-Object System.Collections.Generic.List[string]; $on = $false
    foreach ($l in $ls) {
        if (-not $on) { if ($l -match "^  $key`: *$") { $on = $true }; continue }
        if ($l -match '^  \S') { break }
        $res.Add($l)
    }
    return $res.ToArray()
}

$monoName = @{}
foreach ($kv in $objs.GetEnumerator()) {
    if ($kv.Value.cls -eq 114) {
        $g = GetFileId $kv.Value.lines 'm_Script'
        if ($null -ne $g -and $objs.ContainsKey($g)) { $n = GetField $objs[$g].lines 'm_Name'; if ($n) { $monoName[$kv.Key] = $n } }
    }
}

function CompName($id) {
    $o = $objs[$id]; if ($null -eq $o) { return '?' }
    switch ($o.cls) {
        224 { return 'RT' }
        222 { return 'CR' }
        114 { if ($monoName.ContainsKey($id)) { return $monoName[$id] } else { return 'Mono' } }
        223 { return 'MeshRenderer' }
        225 {
            $s = GetFileId $o.lines 'm_Script'
            if ($s -eq '198045') { return 'Image' } elseif ($s -eq '157136') { return 'Text' } elseif ($s -eq '2108161') { return 'Button' } else { return 'UI' }
        }
        default { return ('cls' + $o.cls) }
    }
}

$goName = @{}
foreach ($kv in $objs.GetEnumerator()) { if ($kv.Value.cls -eq 1) { $n = GetField $kv.Value.lines 'm_Name'; if ($null -ne $n) { $goName[$kv.Key] = $n } } }

$R = New-Object System.Collections.Generic.List[string]
function Dump($trFid, $depth) {
    $t = $objs[$trFid]; if ($null -eq $t) { return }
    $goFid = GetFileId $t.lines 'm_GameObject'
    $go = $objs[$goFid]
    $name = ''; if ($null -ne $go -and $goName.ContainsKey($goFid)) { $name = $goName[$goFid] }
    $comps = New-Object System.Collections.Generic.List[string]
    if ($null -ne $go) {
        foreach ($l in (GetSection $go.lines 'm_Component')) { if ($l -match 'component: \{fileID: (-?\d+)\}') { $comps.Add((CompName $matches[1])) } }
    }
    $ap = (GetSection $t.lines 'm_AnchoredPosition') -join '' -replace '\s', ''
    $sd = (GetSection $t.lines 'm_SizeDelta') -join '' -replace '\s', ''
    $pad = ' ' * ($depth * 2)
    $R.Add("$pad$name | tr=$trFid | $($comps -join ',') | ap=$ap sd=$sd")
    foreach ($l in (GetSection $t.lines 'm_Children')) { if ($l -match 'fileID: (-?\d+)') { Dump $matches[1] ($depth + 1) } }
}

$mapTr = $null
foreach ($kv in $objs.GetEnumerator()) {
    if ($kv.Value.cls -eq 224) {
        $goFid = GetFileId $kv.Value.lines 'm_GameObject'
        if ($null -ne $goFid -and $goName.ContainsKey($goFid) -and $goName[$goFid] -eq '地图') { $mapTr = $kv.Key }
    }
}
$R.Add("MAPTR=$mapTr")
if ($null -ne $mapTr) { Dump $mapTr 0 }
$R -join "`r`n" | Set-Content -LiteralPath $Dest -Encoding UTF8
"OK lines=" + $R.Count
