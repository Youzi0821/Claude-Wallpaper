$ErrorActionPreference='Stop'
Push-Location -LiteralPath $PSScriptRoot
try {
New-Item -ItemType Directory -Path bin -Force | Out-Null
$fw="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
& "$fw\csc.exe" /nologo /codepage:65001 /target:winexe /platform:x64 /optimize+ /win32icon:ClaudeWall.ico /out:bin\ClaudeWallpaper.exe /resource:Mascot.png,Mascot.png /resource:Panel.xaml,Panel.xaml "/reference:$fw\WPF\WindowsBase.dll" /reference:System.Xaml.dll /reference:System.Web.Extensions.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll "/reference:$fw\WPF\PresentationCore.dll" "/reference:$fw\WPF\PresentationFramework.dll" Main.cs Panel.cs Library.cs WindowLink.cs Underlay.cs Ink.cs DesktopExtension.cs Mascot.cs BlinkLayer.cs
if($LASTEXITCODE){throw 'Build failed'}
$test=Start-Process -FilePath "$PSScriptRoot\bin\ClaudeWallpaper.exe" -ArgumentList '--test' -WindowStyle Hidden -Wait -PassThru
Get-Content -LiteralPath "$PSScriptRoot\bin\checks.txt" -Encoding UTF8
if($test.ExitCode){throw 'Checks failed'}
} finally { Pop-Location }
