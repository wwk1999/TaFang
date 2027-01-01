Add-Type -AssemblyName System.Drawing
$sceneFile = Get-ChildItem -Path "D:\TFSSS\TaFangSSS\Assets\Art" -Recurse -Filter "*0065*1411x982.png" | Where-Object { $_.FullName -notlike "*\V04_*" } | Select-Object -First 1
$scene = New-Object System.Drawing.Bitmap $sceneFile.FullName
$regions = @(
    @{ n = "a"; x = 790; y = 50; s = 300 },
    @{ n = "b"; x = 800; y = 60; s = 360 },
    @{ n = "c"; x = 740; y = 80; s = 320 }
)
foreach ($r in $regions) {
    $crop = New-Object System.Drawing.Bitmap 480, 480
    $g = [System.Drawing.Graphics]::FromImage($crop)
    $src = New-Object System.Drawing.Rectangle $r.x, $r.y, $r.s, $r.s
    $dst = New-Object System.Drawing.Rectangle 0, 0, 480, 480
    $g.DrawImage($scene, $dst, $src, [System.Drawing.GraphicsUnit]::Pixel)
    $g.Dispose()
    $crop.Save("d:\TFSSS\.tmp_33_cand_" + $r.n + ".png", [System.Drawing.Imaging.ImageFormat]::Png)
    $crop.Dispose()
    Write-Output ("saved " + $r.n + " " + $r.x + "," + $r.y + "," + $r.s)
}
$scene.Dispose()
