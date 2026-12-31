# Builds "SE4 3 Allies Setup.exe" with the C# compiler that comes with Windows.
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$out = Join-Path $root 'SE4 3 Allies Setup.exe'
$ico = Join-Path $PSScriptRoot 'setup.ico'
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$res = foreach ($f in Get-ChildItem "$root\mod" -Recurse -File) {
  $from = if ($f.Name -eq 'SE4AIM.exe') { "$root\changed\SE4AIM.exe" } else { $f.FullName }
  '/resource:"' + $from + '","mod/' + $f.FullName.Substring("$root\mod\".Length).Replace('\', '/') + '"'
}
$rsp = [IO.Path]::GetTempFileName()
@('/nologo', '/target:winexe', '/optimize+', '/platform:anycpu', "/out:`"$out`"", "/win32icon:`"$ico`"", "/win32manifest:`"$PSScriptRoot\app.manifest`"",
  '/r:System.dll', '/r:System.Core.dll', '/r:System.Drawing.dll', '/r:System.Windows.Forms.dll') + $res + "`"$PSScriptRoot\Setup.cs`"" | Set-Content $rsp -Encoding UTF8
try { & $csc /noconfig "@$rsp"; if ($LASTEXITCODE) { throw 'The build failed.' } } finally { Remove-Item $rsp }
Get-FileHash $out | Format-List Hash, Path
