$src = "D:\TFSSS\TaFangSSS\Assets\Art\美术终版\洪荒_三套UI_程序交接\灵矿场\程序交接\新增UI"
$dst = "D:\TFSSS\TaFangSSS\Assets\Resources\Sprite\灵矿场新"

New-Item -ItemType Directory -Force -Path $dst | Out-Null

$map = @{
  "01_固定底图"        = @("0001_*", "0002_*", "0003_*", "0004_*", "0005_*")
  "02_独立花饰与分隔线" = @("0001_*", "0002_*", "0003_*", "0004_*", "0005_*", "0006_*", "0007_*", "0008_*", "0009_*", "0010_*", "0011_*")
  "03_按钮与状态"      = @("0001_*", "0002_*", "0003_*", "0004_*", "0015_*", "0016_*", "0017_*", "0018_*", "0019_*", "0020_*", "0021_*", "0022_*", "0023_*", "0024_*", "0025_*", "0026_*")
  "05_面板与条目"      = @("0001_*", "0002_*")
  "06_进度组件"        = @("0001_*", "0002_*", "0003_*", "0004_*")
  "08_通用交互"        = @("*.png")
}

foreach ($k in $map.Keys) {
  $out = Join-Path $dst $k
  New-Item -ItemType Directory -Force -Path $out | Out-Null
  foreach ($pat in $map[$k]) {
    Get-ChildItem -Path (Join-Path $src $k) -Filter $pat -File | ForEach-Object {
      Copy-Item $_.FullName (Join-Path $out $_.Name) -Force
    }
  }
}

Copy-Item (Join-Path $src "07_矿洞与土层") (Join-Path $dst "07_矿洞与土层") -Recurse -Force

"copied=" + (Get-ChildItem $dst -Recurse -File -Filter *.png | Measure-Object).Count
