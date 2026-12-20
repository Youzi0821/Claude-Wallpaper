# Print a config example only. Do not read or modify Claude settings.
$ErrorActionPreference = 'Stop'
$exe = Join-Path $PSScriptRoot 'ClaudeWallpaper.exe'
if (!(Test-Path -LiteralPath $exe -PathType Leaf)) {
    $exe = Join-Path $PSScriptRoot 'bin\ClaudeWallpaper.exe'
}
$command = (Resolve-Path -LiteralPath $exe).Path
@{ mcpServers = @{ 'claude-wallpaper' = @{
    command = $command
    args = @('--claude-extension')
} } } | ConvertTo-Json -Depth 5
