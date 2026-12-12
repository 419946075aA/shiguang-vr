$ErrorActionPreference = 'Stop'
$json = mcode-tools get_asset_url '471428384793567' | Out-String
$obj = $json | ConvertFrom-Json
$dest = Join-Path (Join-Path (Split-Path -Parent $PSScriptRoot) 'src') 'cover_ch01.png'
Invoke-WebRequest -Uri $obj.download_url -OutFile $dest -UseBasicParsing
$f = Get-Item $dest
Write-Output ("SAVED|" + $f.Length + "|" + $dest)
