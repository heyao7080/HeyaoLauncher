# 构建 Heyao Launcher
# 用法：在 PowerShell 中运行  .\build.ps1
# 说明：项目自带 .NET 11 SDK（tools\dotnet）。若该目录不存在，会回退到系统 PATH 中的 dotnet。

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$localDotnet = Join-Path $root 'tools\dotnet\dotnet.exe'
$dotnet = if (Test-Path $localDotnet) { $localDotnet } else { 'dotnet' }
if (Test-Path (Join-Path $root 'tools\dotnet')) {
    $env:DOTNET_ROOT = Join-Path $root 'tools\dotnet'
    $env:PATH = "$env:DOTNET_ROOT;$env:PATH"
}
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_NOLOGO = '1'
$env:DOTNET_CLI_HOME = Join-Path $root 'tools\dotnet-home'

$project = Join-Path $root 'src\HeyaoLauncher\PCL.Launcher\PCL.Launcher.csproj'
$output = Join-Path $root 'dist\HeyaoLauncher'

Write-Host "使用 dotnet: $dotnet" -ForegroundColor Cyan
& $dotnet --version

Write-Host "开始发布（win-x64，自包含）..." -ForegroundColor Cyan
& $dotnet publish $project `
    -c Release `
    -r win-x64 `
    --self-contained true `
    -p:Platform=x64 `
    -p:PublishSingleFile=false `
    -o $output `
    -v minimal

if ($LASTEXITCODE -ne 0) { throw "构建失败，退出码 $LASTEXITCODE" }

$exe = Join-Path $output 'HeyaoLauncher.exe'
Write-Host "构建完成：$exe" -ForegroundColor Green
Write-Host "双击该 exe 即可启动。" -ForegroundColor Green
