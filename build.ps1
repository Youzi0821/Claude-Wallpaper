$ErrorActionPreference='Stop'
Push-Location -LiteralPath $PSScriptRoot
try {
New-Item -ItemType Directory -Path bin -Force | Out-Null
$fw="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
& "$fw\csc.exe" /nologo /codepage:65001 /target:winexe /platform:x64 /optimize+ /win32icon:ClaudeWall.ico /out:bin\ClaudeWallpaper.exe /resource:Mascot.png,Mascot.png /resource:Panel.xaml,Panel.xaml "/reference:$fw\WPF\WindowsBase.dll" /reference:System.Xaml.dll /reference:System.Web.Extensions.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll "/reference:$fw\WPF\PresentationCore.dll" "/reference:$fw\WPF\PresentationFramework.dll" Main.cs Panel.cs Library.cs WindowLink.cs Underlay.cs Ink.cs DesktopExtension.cs Mascot.cs BlinkLayer.cs GestureLayer.cs HeadPat.cs WallOptions.cs VideoStage.cs
if($LASTEXITCODE){throw 'Build failed'}
$test=Start-Process -FilePath "$PSScriptRoot\bin\ClaudeWallpaper.exe" -ArgumentList '--test' -WindowStyle Hidden -Wait -PassThru
Get-Content -LiteralPath "$PSScriptRoot\bin\checks.txt" -Encoding UTF8
if($test.ExitCode){throw 'Checks failed'}
$common = @('/nologo','/codepage:65001','/platform:x64','/optimize+',
    '/reference:System.Web.Extensions.dll','/reference:System.Windows.Forms.dll',
    '/resource:bin\ClaudeWallpaper.exe,ClaudeWallpaper.exe','installer\Config.cs','installer\Installer.cs')
& "$fw\csc.exe" /target:winexe /win32icon:ClaudeWall.ico /out:bin\ClaudeWallpaper-Setup.exe @common
if ($LASTEXITCODE) { throw 'Setup build failed' }
& "$fw\csc.exe" /target:exe /main:ClaudeWall.Setup.InstallerTests /out:bin\InstallerTests.exe @common installer\InstallerTests.cs
if ($LASTEXITCODE) { throw 'Setup tests build failed' }
& "$PSScriptRoot\bin\InstallerTests.exe"
if ($LASTEXITCODE) { throw 'Setup tests failed' }
} finally { Pop-Location }
