$ErrorActionPreference = "Stop"
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
$path = "D:\TFSSS\TaFangSSS\Assets\Art\美术终版\洪荒_三套UI_程序交接\赌坊\程序交接\layout.json"
$json = Get-Content $path -Raw -Encoding UTF8 | ConvertFrom-Json
$out = New-Object System.Collections.ArrayList
foreach($w in $json.windows){
    [void]$out.Add("=== window index=$($w.index) key=$($w.key) name=$($w.name) presentation=$($w.presentation) ===")
    foreach($o in $w.objects){
        $r = $o.rect
        if($r -and $r.Count -ge 4 -and [double]$r[1] -ge 920 -and [double]$r[1] -le 985 -and [double]$r[0] -ge 80 -and [double]$r[0] -le 330){
            [void]$out.Add(("order={0} id={1} rect={2} file={3} text={4}" -f $o.order, $o.id, ($r -join ','), $o.file, $o.text))
        }
    }
}
$out | Set-Content "D:\TFSSS\.tmp\pager_objects.txt" -Encoding UTF8
Write-Output "rows=$($out.Count)"
