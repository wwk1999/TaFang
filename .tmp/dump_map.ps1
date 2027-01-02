param([string]$Prefab, [string]$Out)

$MAP = [string][char]0x5730 + [char]0x56FE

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
        $script:curClass = [int]$matches[1]
        $script:curId = $matches[2]
        continue
    }
    if ($null -ne $script:curId) { $script:buf.Add($l) }
}
Flush

$G = @{}
foreach ($kv in $objs.GetEnumerator()) { $G[$kv.Key] = $kv.Value }

function GetField($lines, $key) {
    foreach ($l in $lines) {
        if ($l -match "^  $key`: (.*)$") { return $matches[1] }
    }
    return $null
}
function GetFileId($lines, $key) {
    foreach ($l in $lines) {
        if ($l -match "^  $key`: \{fileID: (-?\d+)\}") { return $matches[1] }
    }
    return $null
}
function GetSection($lines, $key) {
    $res = New-Object System.Collections.Generic.List[string]
    $on = $false
    foreach ($l in $lines) {
        if (-not $on) {
            if ($l -match "^  $key`: *$") { $on = $true }
            continue
        }
        if ($l -match '^  \S') { break }
        $res.Add($l)
    }
    return $res.ToArray()
}

$out = New-Object System.Collections.Generic.List[string]

$mapTr = $null
foreach ($kv in $G.GetEnumerator()) {
    if ($kv.Value.cls -eq 224) {
        $goFid = GetFileId $kv.Value.lines 'm_GameObject'
        $go = $G[$goFid]
        if ($null -ne $go) {
            $n = GetField $go.lines 'm_Name'
            if ($null -ne $n -and $n.Trim() -eq $MAP) { $mapTr = $kv.Key }
        }
    }
}
$out.Add("MAPTR=$mapTr")

function Dump($trFid, $depth) {
    $t = $G[$trFid]
    if ($null -eq $t) { return }
    $goFid = GetFileId $t.lines 'm_GameObject'
    $go = $G[$goFid]
    $name = (GetField $go.lines 'm_Name')
    if ($null -eq $name) { $name = '<null>' }
    $name = $name.Trim()
    $cps = ($name.ToCharArray() | ForEach-Object { ('{0:X4}' -f [int]$_) }) -join ' '
    $ap = (GetSection $t.lines 'm_AnchoredPosition') -join '' -replace '\s', ''
    $sd = (GetSection $t.lines 'm_SizeDelta') -join '' -replace '\s', ''
    $sc = (GetSection $t.lines 'm_LocalScale') -join '' -replace '\s', ''
    $am = (GetSection $t.lines 'm_AnchorMin') -join '' -replace '\s', ''
    $pad = ' ' * ($depth * 2)
    $out.Add("$pad$name | tr=$trFid | ap=$ap sd=$sd sc=$sc am=$am | cps=$cps")
    foreach ($l in (GetSection $t.lines 'm_Children')) {
        if ($l -match 'fileID: (-?\d+)') { Dump $matches[1] ($depth + 1) }
    }
}

if ($null -ne $mapTr) { Dump $mapTr 0 }
$out -join "`r`n" | Set-Content -LiteralPath $Out -Encoding UTF8
"OK"
