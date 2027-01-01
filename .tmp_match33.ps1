Add-Type -AssemblyName System.Drawing
$mockPath = "c:\Users\77070\AppData\Roaming\Trae CN\User\workspaceStorage\344d8315072b003e3f8a3253d122a3ca\paste-files\ea1796d2-6727-4849-9172-ed1f9f14bda8_image.png"
$sceneFile = Get-ChildItem -Path "D:\TFSSS\TaFangSSS\Assets\Art" -Recurse -Filter "*0065*1411x982.png" | Where-Object { $_.FullName -notlike "*\V04_*" } | Select-Object -First 1
if ($sceneFile -eq $null) { Write-Output "scene not found"; exit }
Write-Output ("scene=" + $sceneFile.FullName)

$mock = New-Object System.Drawing.Bitmap $mockPath
$scene = New-Object System.Drawing.Bitmap $sceneFile.FullName
Write-Output ("mock=" + $mock.Width + "x" + $mock.Height + " scene=" + $scene.Width + "x" + $scene.Height)

$k = [double]$mock.Width / 2560.0
$cx = [double](488 + 753 + 122.5) * $k
$cy = [double](270 + 244 + 122.5) * $k
$r = [double]122.5 * $k
Write-Output ("k=" + $k + " cx=" + [int]$cx + " cy=" + [int]$cy + " r=" + [math]::Round($r, 2))

$pts = @()
for ($i = -5; $i -le 5; $i++) {
    for ($j = -5; $j -le 5; $j++) {
        $dx = $i / 5.0 * 0.75
        $dy = $j / 5.0 * 0.75
        if (($dx * $dx + $dy * $dy) -le 0.75 * 0.75) {
            $px = [int]($cx + $dx * $r)
            $py = [int]($cy + $dy * $r)
            $c = $mock.GetPixel($px, $py)
            $pts += , @($dx, $dy, ($c.R * 0.299 + $c.G * 0.587 + $c.B * 0.114))
        }
    }
}
Write-Output ("samples=" + $pts.Count)

$best = $null
$bestErr = 1e9
foreach ($t in @(1.2, 1.5, 1.8, 2.2, 2.6)) {
    $half = $r * $t
    for ($sx = [int]$half + 2; $sx -lt ($scene.Width - $half - 2); $sx += 24) {
        for ($sy = [int]$half + 2; $sy -lt ($scene.Height - $half - 2); $sy += 24) {
            $err = 0.0
            foreach ($p in $pts) {
                $x = [int]($sx + $p[0] * $half)
                $y = [int]($sy + $p[1] * $half)
                $c = $scene.GetPixel($x, $y)
                $g = $c.R * 0.299 + $c.G * 0.587 + $c.B * 0.114
                $err += [math]::Abs($g - $p[2])
            }
            $err = $err / $pts.Count
            if ($err -lt $bestErr) { $bestErr = $err; $best = @($sx, $sy, $t, $half) }
        }
    }
    Write-Output ("scale " + $t + " bestErr=" + [math]::Round($bestErr, 2))
}

Write-Output ("BEST x=" + $best[0] + " y=" + $best[1] + " t=" + $best[2] + " half=" + [int]$best[3] + " err=" + [math]::Round($bestErr, 2))

$side = [int](2 * $best[3])
$left = [math]::Max(0, [int]($best[0] - $best[3]))
$top = [math]::Max(0, [int]($best[1] - $best[3]))
if ($left + $side -gt $scene.Width) { $side = $scene.Width - $left }
if ($top + $side -gt $scene.Height) { $side = $scene.Height - $top }
$crop = New-Object System.Drawing.Bitmap 640, 640
$g = [System.Drawing.Graphics]::FromImage($crop)
$g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$srcRect = New-Object System.Drawing.Rectangle $left, $top, $side, $side
$dstRect = New-Object System.Drawing.Rectangle 0, 0, 640, 640
$g.DrawImage($scene, $dstRect, $srcRect, [System.Drawing.GraphicsUnit]::Pixel)
$crop.Save("d:\TFSSS\.tmp_33_scenic_match.png", [System.Drawing.Imaging.ImageFormat]::Png)
$g.Dispose(); $crop.Dispose()
Write-Output ("crop=" + $left + "," + $top + "," + $side)
$mock.Dispose(); $scene.Dispose()
