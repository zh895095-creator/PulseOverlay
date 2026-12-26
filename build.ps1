# Pulse 性能小窗：一键编译脚本（使用 Windows 自带的 .NET Framework 编译器，无需安装 Visual Studio）
# 用法：
#   仅编译到当前目录 dist\（不安装）: powershell -ExecutionPolicy Bypass -File .\build.ps1
#   编译并安装到本机 + 创建桌面快捷方式: powershell -ExecutionPolicy Bypass -File .\build.ps1 -Install
#   编译安装并开启开机自启动: powershell -ExecutionPolicy Bypass -File .\build.ps1 -Install -Startup
[CmdletBinding()]
param(
    [switch]$Install,
    [switch]$Startup
)

$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$src = Join-Path $here 'PulseOverlay.cs'
$manifest = Join-Path $here 'PulseOverlay.manifest'
$ico = Join-Path $here 'Pulse.ico'
$distDir = Join-Path $here 'dist'
$outExe = Join-Path $distDir 'PulseOverlay.exe'

if (-not (Test-Path -LiteralPath $ico)) {
    $py = Get-Command py -ErrorAction SilentlyContinue
    if ($py) {
        & py (Join-Path $here 'make_icon.py')
    } else {
        throw "缺少 Pulse.ico，且未找到 py 启动器来运行 make_icon.py。"
    }
}

$stageDir = Join-Path $env:TEMP ('PulseOverlay-build-' + $PID)
New-Item -ItemType Directory -Force -Path $stageDir | Out-Null
$stageExe = Join-Path $stageDir 'PulseOverlay.exe'

try {
    Write-Host "正在编译 PulseOverlay.exe ..."
    $csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    if (-not (Test-Path -LiteralPath $csc)) {
        $csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
    }
    if (-not (Test-Path -LiteralPath $csc)) {
        throw "未找到系统自带的 .NET Framework C# 编译器 csc.exe。"
    }

    $refs = 'System.dll,System.Drawing.dll,System.Windows.Forms.dll'
    & $csc /nologo /target:winexe /platform:anycpu /optimize+ /utf8output /codepage:65001 `
        /out:"$stageExe" /win32icon:"$ico" /win32manifest:"$manifest" `
        /reference:$refs "$src"

    if ($LASTEXITCODE -ne 0 -or -not (Test-Path -LiteralPath $stageExe)) {
        throw "编译失败，csc 退出码：$LASTEXITCODE"
    }

    New-Item -ItemType Directory -Force -Path $distDir | Out-Null
    Copy-Item -LiteralPath $stageExe -Destination $outExe -Force
    Write-Host "编译成功：$outExe" -ForegroundColor Green
}
finally {
    Remove-Item -LiteralPath $stageDir -Recurse -Force -ErrorAction SilentlyContinue
}

if ($Startup -and -not $Install) {
    Write-Host "提示：-Startup 需配合 -Install 使用，本次仅编译不写入开机启动项。" -ForegroundColor Yellow
}

if ($Install) {
    $installDir = Join-Path $env:LOCALAPPDATA 'Programs\PulseOverlay'
    New-Item -ItemType Directory -Force -Path $installDir | Out-Null

    Get-Process -Name 'PulseOverlay' -ErrorAction SilentlyContinue | Stop-Process -Force
    Start-Sleep -Milliseconds 400

    $destExe = Join-Path $installDir 'PulseOverlay.exe'
    Copy-Item -LiteralPath $outExe -Destination $destExe -Force
    Copy-Item -LiteralPath $ico -Destination (Join-Path $installDir 'Pulse.ico') -Force
    $txtFile = Join-Path $here '使用说明.txt'
    if (Test-Path -LiteralPath $txtFile) {
        Copy-Item -LiteralPath $txtFile -Destination (Join-Path $installDir '使用说明.txt') -Force
    }

    $wshell = New-Object -ComObject WScript.Shell
    $desktop = [Environment]::GetFolderPath('Desktop')
    $lnkPath = Join-Path $desktop 'Pulse 性能小窗.lnk'
    $sc = $wshell.CreateShortcut($lnkPath)
    $sc.TargetPath = $destExe
    $sc.WorkingDirectory = $installDir
    $sc.IconLocation = "$destExe,0"
    $sc.WindowStyle = 1
    $sc.Description = 'Pulse 性能小窗：CPU / 内存 / GPU / 实时帧率 · 6 套主题'
    $sc.Save()

    Write-Host "已安装到：$installDir" -ForegroundColor Green
    Write-Host "桌面快捷方式：$lnkPath" -ForegroundColor Green

    if ($Startup) {
        $startupDir = [Environment]::GetFolderPath('Startup')
        $startLnk = Join-Path $startupDir 'Pulse 性能小窗.lnk'
        $ss = $wshell.CreateShortcut($startLnk)
        $ss.TargetPath = $destExe
        $ss.WorkingDirectory = $installDir
        $ss.IconLocation = "$destExe,0"
        $ss.WindowStyle = 1
        $ss.Description = 'Pulse 性能小窗（开机自启动）'
        $ss.Save()
        Write-Host "开机自启动已开启：$startLnk" -ForegroundColor Green
    }
}
