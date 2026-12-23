$ErrorActionPreference='Stop'
$compiler='C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
& $compiler /nologo /target:winexe /optimize+ /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Web.Extensions.dll /reference:System.Core.dll "/out:$PSScriptRoot\Oyunlar Menüsü.exe" "$PSScriptRoot\MenuData.cs" "$PSScriptRoot\MenuApp.cs" "$PSScriptRoot\ShortcutDiscovery.cs" "$PSScriptRoot\EpicInstalled.cs" "$PSScriptRoot\InstalledGames.cs"
if($LASTEXITCODE -ne 0){throw 'Derleme tamamlanamadı.'}