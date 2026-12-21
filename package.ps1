$ErrorActionPreference = 'Stop'
$version = '2.2.0'
$name = "Claude-Wallpaper-$version-win-x64"
& "$PSScriptRoot\build.ps1"
$dist = Join-Path $PSScriptRoot 'dist'
New-Item -ItemType Directory -Path $dist -Force | Out-Null
$archive = Join-Path $dist "$name.zip"
Add-Type -AssemblyName System.IO.Compression.FileSystem
Add-Type -AssemblyName System.IO.Compression
$stream = [IO.File]::Create($archive)
try {
    $zip = [IO.Compression.ZipArchive]::new($stream, [IO.Compression.ZipArchiveMode]::Create)
    try {
        foreach ($item in @('bin/ClaudeWallpaper.exe','bin/ClaudeWallpaper-Setup.exe','Install.cmd','Uninstall.cmd','show-config.ps1','README.md','LICENSE','NOTICE.md','docs/launcher.png')) {
            $path = Join-Path $PSScriptRoot $item
            [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $path, ($item -replace '^bin/', '')) | Out-Null
        }
    } finally { $zip.Dispose() }
} finally { $stream.Dispose() }
$hash = (Get-FileHash -Algorithm SHA256 -LiteralPath $archive).Hash.ToLowerInvariant()
"$hash  $name.zip" | Set-Content -LiteralPath "$archive.sha256" -Encoding ascii
$setup = Join-Path $dist 'ClaudeWallpaper-Setup.exe'
Copy-Item -LiteralPath "$PSScriptRoot\bin\ClaudeWallpaper-Setup.exe" -Destination $setup -Force
$setupHash = (Get-FileHash -LiteralPath $setup -Algorithm SHA256).Hash.ToLowerInvariant()
"$setupHash  ClaudeWallpaper-Setup.exe" | Set-Content -LiteralPath "$setup.sha256" -Encoding ascii
Write-Output $archive, $setup
