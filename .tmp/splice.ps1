$cs = 'D:\TFSSS\TaFangSSS\Assets\Editor\东胜神州地图拼装.cs'
$dataPath = 'd:\TFSSS\.tmp\dong_data.cs.txt'

$t = [Text.Encoding]::UTF8.GetString([IO.File]::ReadAllBytes($cs)).TrimStart([char]0xFEFF)
$d = [Text.Encoding]::UTF8.GetString([IO.File]::ReadAllBytes($dataPath)).TrimStart([char]0xFEFF)
$d = $d.TrimEnd("`r", "`n")

$marker = '// @@' + [char]0x6570 + [char]0x636E + '@@'
if (-not $t.Contains($marker)) { Write-Output 'MARKER NOT FOUND'; exit 1 }
$t = $t.Replace($marker, $d.TrimStart())
[IO.File]::WriteAllText($cs, $t, (New-Object Text.UTF8Encoding($true)))
Write-Output ('OK bytes=' + (Get-Item $cs).Length)
