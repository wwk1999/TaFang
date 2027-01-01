Add-Type -AssemblyName System.Drawing
$src = "c:\Users\77070\AppData\Roaming\Trae CN\User\workspaceStorage\344d8315072b003e3f8a3253d122a3ca\paste-files\ea1796d2-6727-4849-9172-ed1f9f14bda8_image.png"
$img = [System.Drawing.Image]::FromFile($src)
Write-Output ("size=" + $img.Width + "x" + $img.Height)

$items = @(
    @{ n = "pager"; x = 560; y = 860; w = 420; h = 80 },
    @{ n = "drops"; x = 1360; y = 890; w = 460; h = 130 },
    @{ n = "header"; x = 430; y = 200; w = 1500; h = 130 },
    @{ n = "info"; x = 1330; y = 250; w = 700; h = 200 }
)

foreach ($it in $items) {
    $r = New-Object System.Drawing.Rectangle ([int]$it.x), ([int]$it.y), ([int]$it.w), ([int]$it.h)
    $w = [int]($it.w * 2)
    $h = [int]($it.h * 2)
    $crop = New-Object System.Drawing.Bitmap $w, $h
    $g = [System.Drawing.Graphics]::FromImage($crop)
    $dst = New-Object System.Drawing.Rectangle 0, 0, $w, $h
    $g.DrawImage($img, $dst, $r, [System.Drawing.GraphicsUnit]::Pixel)
    $out = "d:\TFSSS\.tmp_33_" + $it.n + ".png"
    $crop.Save($out, [System.Drawing.Imaging.ImageFormat]::Png)
    $g.Dispose()
    $crop.Dispose()
    Write-Output $out
}
$img.Dispose()
