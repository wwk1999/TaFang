$cs = "D:\TFSSS\TaFangSSS\Assets\Editor\四洲地图拼装.cs"
$data = Get-Content -LiteralPath "d:\TFSSS\.tmp\si4_data.cs.txt" -Raw -Encoding UTF8
$data = $data.TrimStart([char]0xFEFF)
$txt = Get-Content -LiteralPath $cs -Raw -Encoding UTF8
if ($txt.IndexOf("//@DATA@") -lt 0) { throw "占位符不存在" }
$txt = $txt.Replace("//@DATA@", $data.TrimEnd())
$enc = New-Object System.Text.UTF8Encoding($true)
[System.IO.File]::WriteAllText($cs, $txt, $enc)
"OK lines=" + (Get-Content -LiteralPath $cs -Encoding UTF8).Count
