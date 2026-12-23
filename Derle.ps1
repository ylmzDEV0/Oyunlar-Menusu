$ErrorActionPreference='Stop'
$compiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if(!(Test-Path -LiteralPath $compiler)){$compiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'}
if(!(Test-Path -LiteralPath $compiler)){throw '.NET Framework derleyicisi bulunamadı.'}
$icon=Join-Path $PSScriptRoot 'Uygulama.ico'
$output=Join-Path $PSScriptRoot 'Oyunlar Menüsü.exe'
$files=@('MenuApp.cs','MenuData.cs','Discovery.cs','Artwork.cs') | ForEach-Object {Join-Path $PSScriptRoot $_}
& $compiler /nologo /target:winexe /optimize+ "/win32icon:$icon" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Web.Extensions.dll /reference:System.Core.dll "/out:$output" $files
if($LASTEXITCODE -ne 0){throw 'Derleme başarısız.'}
Write-Output $output
