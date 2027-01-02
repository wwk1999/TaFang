param([string]$Prefab, [string]$RootName, [string]$OutFile)

$allLines = Get-Content -LiteralPath $Prefab -Encoding UTF8
$objs = @{}
$curId = $null
$curClass = 0
$buf = New-Object System.Collections.Generic.List[string]

foreach ($l in $allLines) {
    if ($l -match '^--- !u!(\d+) &(\d+)') {
        if ($null -ne $curId) { $objs[$curId] = @{ cls = $curClass; lines = $buf.ToArray() } }
        $curClass = [int]$matches[1]
        $curId = $matches[2]
        $buf = New-Object System.Collections.Generic.List[string]
        continue
    }
    if ($null -ne $curId) { $buf.Add($l) }
}
if ($null -ne $curId) { $objs[$curId] = @{ cls = $curClass; lines = $buf.ToArray() } }

function GetF($ln, $key) {
    foreach ($l in $ln) { if ($l -match "^\s*$key\s*:\s*(.*)$") { return $matches[1] } }
    return $null
}
function GetFileId($ln, $key) {
    foreach ($l in $ln) { if ($l -match "^\s*$key\s*:\s*\{fileID:\s*(-?\d+).*?guid:\s*([0-9a-f]+)") { return @($matches[1], $matches[2]) } }
    foreach ($l in $ln) { if ($l -match "^\s*$key\s*:\s*\{fileID:\s*(-?\d+)") { return @($matches[1], $null) } }
    return $null
}
function GetSection($ln, $key) {
    $res = New-Object System.Collections.Generic.List[string]
    $on = $false
    foreach ($l in $ln) {
        if (-not $on) { if ($l -match "^\s*$key\s*:\s*$") { $on = $true }; continue }
        if ($l -match '^  \S' -and $l -notmatch '^  - ') { break }
        $res.Add($l)
    }
    return $res.ToArray()
}

# guid -> asset name map for sprite lookup
$guidMap = @{}

function GetTransformOfGo($goFid) {
    foreach ($kv in $objs.GetEnumerator()) {
        if ($kv.Value.cls -eq 224 -or $kv.Value.cls -eq 4) {
            $g = GetFileId $kv.Value.lines 'm_GameObject'
            if ($null -ne $g -and $g[0] -eq $goFid) { return $kv.Key }
        }
    }
    return $null
}

function DecodeName($s) {
    if ($null -eq $s) { return $s }
    return [regex]::Replace($s, '\\u([0-9A-Fa-f]{4})', { param($m) [string][char][Convert]::ToInt32($m.Groups[1].Value, 16) })
}

function FindGoByName($name) {
    foreach ($kv in $objs.GetEnumerator()) {
        if ($kv.Value.cls -eq 1) {
            $n = GetF $kv.Value.lines 'm_Name'
            if ($null -ne $n -and (DecodeName $n).Trim() -eq $name) { return $kv.Key }
        }
    }
    return $null
}

function GetCompInfo($goFid) {
    $o = $objs[$goFid]
    $list = New-Object System.Collections.Generic.List[string]
    foreach ($l in (GetSection $o.lines 'm_Component')) {
        if ($l -match 'component:\s*\{fileID:\s*(-?\d+)\}') {
            $cid = $matches[1]
            $c = $objs[$cid]
            if ($null -eq $c) { continue }
            switch ($c.cls) {
                222 { continue }
                223 { $list.Add('Canvas') ; continue }
                225 { $list.Add('CanvasGroup') ; continue }
                114 {
                    $sg = GetFileId $c.lines 'm_Script'
                    $sgid = $null
                    if ($null -ne $sg) { $sgid = $sg[1] }
                    if ($sgid -eq 'fe87c0e1cc204ed48ad3b37840f39efc') {
                        $sp = GetFileId $c.lines 'm_Sprite'
                        $nm = ''
                        if ($null -ne $sp -and $null -ne $sp[1] -and $null -ne $guidMap) { $nm = $guidMap[$sp[1]] }
                        if ([string]::IsNullOrEmpty($nm)) { $nm = '?' }
                        $sguid = ''
                        if ($null -ne $sp -and $null -ne $sp[1]) { $sguid = $sp[1] }
                        $list.Add("Image[$nm#$sguid]")
                    } elseif ($sgid -eq '5f7201a12d95ffc409449d95f23cf332') {
                        $txt = GetF $c.lines 'm_Text'
                        $list.Add("Text")
                    } elseif ($sgid -eq '4e29b1a8efbd4b44bb3f3716e73f07ff') {
                        $list.Add("Button")
                    } else {
                        $list.Add("MB($sgid)")
                    }
                    continue
                }
                1 { continue }
                default { }
            }
        }
    }
    return ($list -join ',')
}

$targetGo = $null
$targetTr = $null
if ([string]::IsNullOrEmpty($RootName)) {
    foreach ($kv in $objs.GetEnumerator()) {
        if ($kv.Value.cls -eq 224 -or $kv.Value.cls -eq 4) {
            $f = GetFileId $kv.Value.lines 'm_Father'
            if ($null -ne $f -and $f[0] -eq '0') {
                $targetTr = $kv.Key
                $g = GetFileId $kv.Value.lines 'm_GameObject'
                $targetGo = $g[0]
                break
            }
        }
    }
} else {
    $targetGo = FindGoByName $RootName
    if ($null -ne $targetGo) { $targetTr = GetTransformOfGo $targetGo }
}
if ($null -eq $targetGo) { Write-Output "NOT FOUND: $RootName"; exit 1 }

$result = New-Object System.Collections.Generic.List[string]

function DumpNode($trFid, $depth) {
    $t = $objs[$trFid]
    if ($null -eq $t) {
        $script:result.Add((' ' * ($depth * 2)) + "<missing tr $trFid>")
        return
    }
    $g = GetFileId $t.lines 'm_GameObject'
    if ($null -eq $g) { $script:result.Add((' ' * ($depth * 2)) + "<no go tr $trFid>"); return }
    $goFid = $g[0]
    $go = $objs[$goFid]
    if ($null -eq $go) { $script:result.Add((' ' * ($depth * 2)) + "<missing go $goFid>"); return }
    $name = DecodeName (GetF $go.lines 'm_Name').Trim()
    $active = (GetF $go.lines 'm_IsActive')
    $pos = (GetF $t.lines 'm_AnchoredPosition')
    if ([string]::IsNullOrEmpty($pos)) { $pos = ((GetSection $t.lines 'm_AnchoredPosition') -join ' ') }
    $pos = ($pos -replace '\s+', '')
    $size = (GetF $t.lines 'm_SizeDelta')
    if ([string]::IsNullOrEmpty($size)) { $size = ((GetSection $t.lines 'm_SizeDelta') -join ' ') }
    $size = ($size -replace '\s+', '')
    $sc = ((GetSection $t.lines 'm_LocalScale') -join ' ') -replace '\s+', ''
    $amin = GetF $t.lines 'm_AnchorMin'
    $amax = GetF $t.lines 'm_AnchorMax'
    $piv = GetF $t.lines 'm_Pivot'
    $anchor = ''
    if ($null -ne $amin) { $anchor = 'a=(' + ($amin -replace '\s+', '') + '~' + ($amax -replace '\s+', '') + ') p=' + ($piv -replace '\s+', '') }
    $types = GetCompInfo $goFid
    $pad = ' ' * ($depth * 2)
    $flag = ''
    if ($active -ne '1') { $flag = ' [off]' }
    $script:result.Add("$pad$name | ap=$pos sd=$size sc=$sc $anchor | $types | go=$goFid tr=$trFid$flag")
    foreach ($l in (GetSection $t.lines 'm_Children')) {
        if ($l -match 'fileID:\s*(-?\d+)') { DumpNode $matches[1] ($depth + 1) }
    }
}

DumpNode $targetTr 0
[System.IO.File]::WriteAllLines($OutFile, $result, [System.Text.UTF8Encoding]::new($false))
Write-Output ("OK lines=" + $result.Count)
