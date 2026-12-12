$ErrorActionPreference = 'Stop'
$items = @(
  @{ id = '471427790610863'; name = 'hall_hero.png' },
  @{ id = '471427728155257'; name = 'cover_ch01.png' },
  @{ id = '471427738493229'; name = 'cover_ch02.png' }
)
$outDir = Join-Path (Split-Path -Parent $PSScriptRoot) 'src'
foreach ($it in $items) {
  $json = mcode-tools get_asset_url $it.id | Out-String
  $obj = $json | ConvertFrom-Json
  $dest = Join-Path $outDir $it.name
  Invoke-WebRequest -Uri $obj.download_url -OutFile $dest -UseBasicParsing
  $f = Get-Item $dest
  Write-Output ("SAVED|" + $it.id + "|" + $it.name + "|" + $f.Length)
}
