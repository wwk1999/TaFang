param([string]$Prefab, [string]$RootName, [string]$Out)
if ($RootName -eq 'DONG') { $RootName = [string][char]0x4E1C + [char]0x80DC + [char]0x795E + [char]0x5DDE }
if ($RootName -eq 'MAP') { $RootName = [string][char]0x5730 + [char]0x56FE }
if ($RootName -eq 'DUCHANG') { $RootName = [string][char]0x9053 + [char]0x573A }

$lines = Get-Content -LiteralPath $Prefab -Encoding UTF8
$objs = @{}
$curId = $null
$curClass = 0
$buf = New-Object System.Collections.Generic.List[string]

function Flush {
    if ($null -ne $script:curId) {
        $script:objs[$script:curId] = @{ cls = $script:curClass; lines = $script:buf.ToArray() }
    }
    $script:buf = New-Object System.Collections.Generic.List[string]
    $script:curId = $null
}

foreach ($l in $lines) {
    if ($l -match '^--- !u!(\d+) &(\d+)') {
        Flush
        $curClass = [int]$matches[1]
        $curId = $matches[2]
        continue
    }
    if ($null -ne $curId) { $buf.Add($l) }
}
Flush

function GetF($lines, $key) {
    for ($i = 0; $i -lt $lines.Count; $i++) {
        if ($lines[$i] -match "^\s*$key\s*:\s*(.*)$") { return $matches[1] }
    }
    return $null
}
function GetFileId($lines, $key) {
    for ($i = 0; $i -lt $lines.Count; $i++) {
        if ($lines[$i] -match "^\s*$key\s*:\s*\{fileID:\s*(-?\d+)\}") { return $matches[1] }
    }
    return $null
}
function GetSection($lines, $key) {
    $res = New-Object System.Collections.Generic.List[string]
    $on = $false
    for ($i = 0; $i -lt $lines.Count; $i++) {
        $l = $lines[$i]
        if (-not $on) {
            if ($l -match "^\s*$key\s*:\s*$") { $on = $true }
            continue
        }
        if ($l -match '^  \S') { break }
        $res.Add($l)
    }
    return $res.ToArray()
}

# component type name lookup
$typeName = @{}
foreach ($kv in $objs.GetEnumerator()) {
    $ln = $kv.Value.lines
    $t = GetF $ln 'm_Script'
    $hasImage = $false
    foreach ($l in $ln) { if ($l -match '^Image:\s*$') { $hasImage = $true } }
    $typeName[$kv.Key] = $hasImage
}

function GetGoName($fid) {
    $o = $objs[$fid]
    if ($null -eq $o) { return "?" }
    return (GetF $o.lines 'm_Name').Trim()
}

function GetCompTypes($goFid) {
    $o = $objs[$goFid]
    $names = New-Object System.Collections.Generic.List[string]
    $sec = GetSection $o.lines 'm_Component'
    foreach ($l in $sec) {
        if ($l -match 'component:\s*\{fileID:\s*(-?\d+)\}') {
            $cid = $matches[1]
            $c = $objs[$cid]
            if ($null -eq $c) { continue }
            switch ($c.cls) {
                114 { $names.Add('MonoBehaviour') }
                222 { $names.Add('CanvasRenderer') }
                223 { $names.Add('Canvas') }
                225 { $names.Add('CanvasGroup') }
                95 { $names.Add('Animator') }
                default {
                    $f = GetF $c.lines 'm_Script'
                    if ($c.cls -eq 114) { }
                    $first = ($c.lines | Where-Object { $_ -match '^\w+:\s*$' } | Select-Object -First 1)
                    if ($first) { $names.Add($first.Trim().TrimEnd(':')) }
                }
            }
        }
    }
    return $names
}

# find transform of a GameObject name
function FindGoByName($name) {
    foreach ($kv in $objs.GetEnumerator()) {
        if ($kv.Value.cls -eq 1) {
            $n = (GetF $kv.Value.lines 'm_Name')
            if ($null -ne $n -and $n.Trim() -eq $name) { return $kv.Key }
        }
    }
    return $null
}

function GetTransformOfGo($goFid) {
    foreach ($kv in $objs.GetEnumerator()) {
        if ($kv.Value.cls -eq 224 -or $kv.Value.cls -eq 4) {
            $g = GetFileId $kv.Value.lines 'm_GameObject'
            if ($g -eq $goFid) { return $kv.Key }
        }
    }
    return $null
}

$targetGo = FindGoByName $RootName
if ($null -eq $targetGo) { "NOT FOUND: $RootName"; exit 1 }
$targetTr = GetTransformOfGo $targetGo

$out = New-Object System.Collections.Generic.List[string]

function DumpNode($trFid, $depth) {
    $t = $objs[$trFid]
    if ($null -eq $t) { return }
    $goFid = GetFileId $t.lines 'm_GameObject'
    $go = $objs[$goFid]
    $name = (GetF $go.lines 'm_Name').Trim()
    $active = (GetF $go.lines 'm_IsActive')
    $pos = (GetSection $t.lines 'm_AnchoredPosition') -join ' '
    $pos = $pos -replace '\s+', ''
    $size = (GetSection $t.lines 'm_SizeDelta') -join ' '
    $size = $size -replace '\s+', ''
    $scale = (GetSection $t.lines 'm_LocalScale') -join ' '
    $scale = $scale -replace '\s+', ''
    $types = (GetCompTypes $goFid) -join ','
    $pad = ' ' * ($depth * 2)
    $flag = ''
    if ($active -ne '1') { $flag = ' (off)' }
    $out.Add("$pad$name | tr=$trFid | ap=$pos sd=$size sc=$scale | $types$flag")
    $ch = GetSection $t.lines 'm_Children'
    foreach ($l in $ch) {
        if ($l -match 'fileID:\s*(-?\d+)') { DumpNode $matches[1] ($depth + 1) }
    }
}

DumpNode $targetTr 0
$out -join "`r`n" | Set-Content -LiteralPath $Out -Encoding UTF8
"OK lines=$($out.Count) go=$targetGo tr=$targetTr"
