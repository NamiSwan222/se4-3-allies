param([string]$GameBin,[string]$SaveDir="$env:LOCALAPPDATA\SniperElite4",[string]$BackupRoot,[string]$ShortcutDir,[switch]$Remove)
$ErrorActionPreference='Stop'
$sha='7e409ba357977c6eaca4243c8d3a09ec6ef931a2e9bbcbb2522becd7cc268ab3'
$mod=Join-Path $PSScriptRoot 'mod'
if(-not $BackupRoot){ $BackupRoot=Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'SE4 3 Allies save backups' }
if(-not $ShortcutDir){ $ShortcutDir=[Environment]::GetFolderPath('Desktop') }
$link=Join-Path $ShortcutDir 'Sniper Elite 4 - 3 Allies.lnk'
function Find-GameBin {
  $steam=(Get-ItemProperty 'HKCU:\Software\Valve\Steam' -ErrorAction SilentlyContinue).SteamPath
  $roots=@($steam,"${env:ProgramFiles(x86)}\Steam") | Where-Object { $_ }
  foreach($r in @($roots)){ $v=Join-Path $r 'steamapps\libraryfolders.vdf'
    if(Test-Path -LiteralPath $v){ $roots+=[regex]::Matches([IO.File]::ReadAllText($v),'"path"\s+"([^"]+)"') | ForEach-Object { $_.Groups[1].Value -replace '\\\\','\' } } }
  foreach($r in $roots){ $b=$r.Replace('/','\').TrimEnd('\')+'\steamapps\common\Sniper Elite 4\bin'
    if(Test-Path -LiteralPath "$b\SniperElite4_DX12.exe"){ return $b } }
}
try {
  if(-not $GameBin){ $GameBin=Find-GameBin }
  if(-not $GameBin -or -not (Test-Path -LiteralPath "$GameBin\SniperElite4_DX12.exe")){ throw 'Sniper Elite 4 was not found. Install it in Steam first, then run this again.' }
  if(Get-Process -Name 'SniperElite4*','SE4AIM' -ErrorAction SilentlyContinue){ throw 'Close Sniper Elite 4 first, then run this again.' }
  $exe=Join-Path $GameBin 'SE4AIM.exe'; $mis=Join-Path $GameBin 'missions\on_the_double'
  if($Remove){
    foreach($p in $exe,$mis,$link){ if(Test-Path -LiteralPath $p){ Remove-Item -LiteralPath $p -Recurse -Force } }
    Write-Host 'The 3 Allies mod is removed. Your saves and save backups were not touched.'; exit 0 }
  $src=Join-Path $mod 'SE4AIM.exe'
  if(-not (Test-Path -LiteralPath $src)){ throw 'SE4AIM.exe is missing. Unzip the whole folder first. If your antivirus removed it, stop and tell the friend who sent you this.' }
  if((Get-FileHash -LiteralPath $src).Hash -ne $sha){ throw 'SE4AIM.exe is not the version that was checked. Nothing was installed.' }
  $saves=Join-Path $SaveDir 'PC_ProfileSaves'
  if(Test-Path -LiteralPath $saves){
    $to=Join-Path $BackupRoot (Get-Date -Format 'yyyy-MM-dd HH-mm-ss'); New-Item -ItemType Directory -Force $to | Out-Null
    Copy-Item -LiteralPath $saves -Destination $to -Recurse
    foreach($f in Get-ChildItem -LiteralPath $saves -Recurse -File){ $c=Join-Path "$to\PC_ProfileSaves" $f.FullName.Substring($saves.Length+1)
      if((Get-FileHash -LiteralPath $f.FullName).Hash -ne (Get-FileHash -LiteralPath $c).Hash){ throw 'The save backup did not copy correctly. Nothing was installed.' } }
    Write-Host "Saves backed up to: $to"
  } else { Write-Host 'No saves found yet, so there was nothing to back up.' }
  New-Item -ItemType Directory -Force "$GameBin\missions" | Out-Null
  Copy-Item -LiteralPath $src -Destination $exe -Force
  Copy-Item -Path "$mod\missions\*" -Destination "$GameBin\missions" -Recurse -Force
  if((Get-FileHash -LiteralPath $exe).Hash -ne $sha){ throw 'The mod did not copy correctly.' }
  $s=(New-Object -ComObject WScript.Shell).CreateShortcut($link); $s.TargetPath=$exe; $s.WorkingDirectory=$GameBin; $s.IconLocation="$GameBin\SniperElite4_DX12.exe,0"; $s.Save()
  Write-Host 'Done. Start the game with the "Sniper Elite 4 - 3 Allies" icon on your desktop.'
  exit 0
} catch { Write-Host "STOPPED: $($_.Exception.Message)" -ForegroundColor Red; exit 1 }
