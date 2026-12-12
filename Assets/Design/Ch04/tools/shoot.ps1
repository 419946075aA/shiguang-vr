param([string[]]$Names = @())

# 《拾光集》CH.04《第七版》界面视觉稿 · 无头截图脚本
# 用法（在 chapters\04-第七版 目录下）：
#   powershell -ExecutionPolicy Bypass -File design\tools\shoot.ps1            # 全部
#   powershell -ExecutionPolicy Bypass -File design\tools\shoot.ps1 -Names u01,u02
# 依赖：无头 Microsoft Edge。每次截图使用全新的 --user-data-dir。
# 输出：design\shots\<name>.png

$ErrorActionPreference = 'Continue'
$design = Split-Path -Parent $PSScriptRoot
$out    = Join-Path $design 'shots'
$tmp    = Join-Path $env:TEMP ('edge_shot_' + [guid]::NewGuid().ToString('N'))

$edge = 'C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe'
if (-not (Test-Path $edge)) { $edge = 'C:\Program Files\Microsoft\Edge\Application\msedge.exe' }
if (-not (Test-Path $edge)) { Write-Error 'msedge.exe not found'; exit 1 }

# name -> width,height（工作站画布见 03-美术与界面规范.md §3.2 / §5.1）
$table = @{}
foreach ($n in 1..40) { $table[('u{0:d2}' -f $n)] = @(1920,1080) }

# 允许 -Names a,b,c 形式（-File 传参时为单个字符串）
$flat = @()
foreach ($x in $Names) { $flat += ($x -split ',' | ForEach-Object { $_.Trim() } | Where-Object { $_ -ne '' }) }
$Names = $flat

if ($Names.Count -eq 0) {
  $Names = Get-ChildItem $design -Filter *.html -File |
           Where-Object { $_.BaseName -ne 'index' } |
           Sort-Object Name |
           ForEach-Object { $_.BaseName }
}
New-Item -ItemType Directory -Force -Path $out | Out-Null
New-Item -ItemType Directory -Force -Path $tmp | Out-Null

$ok = 0; $fail = 0
foreach ($n in $Names) {
  if (-not $table.Contains($n)) {
    if ($n -match '^u5') { $table[$n] = @(1080,2400) }   # U5 手机：1080x2400
    else { $table[$n] = @(1920,1080) }
  }
  $w = $table[$n][0]; $h = $table[$n][1]
  $html = Join-Path $design ($n + '.html')
  if (-not (Test-Path $html)) { Write-Warning "missing: $html"; $fail++; continue }
  $png = Join-Path $out ($n + '.png')
  if (Test-Path $png) { Remove-Item $png -Force }
  $uri = 'file:///' + ($html -replace '\\','/')
  $udd = Join-Path $tmp $n
  & $edge --headless=new --disable-gpu --hide-scrollbars --force-device-scale-factor=1 `
          --window-size="$w,$h" --virtual-time-budget=6000 --user-data-dir="$udd" `
          --screenshot="$png" $uri 2>&1 | Out-Null
  if (Test-Path $png) {
    $im = Get-Item $png
    Write-Output ("OK   {0}  {1}x{2}  {3} KB" -f $n, $w, $h, [int]($im.Length/1024))
    $ok++
  } else {
    Write-Warning ("FAIL {0}" -f $n); $fail++
  }
}
Remove-Item $tmp -Recurse -Force -ErrorAction SilentlyContinue
Write-Output ("---- {0} ok / {1} fail ----" -f $ok, $fail)
