param(
    [string]$Target = (Join-Path $env:LOCALAPPDATA 'Programs\CMPLogAnalysis'),
    [switch]$Quiet
)
$ErrorActionPreference = 'Continue'
$isTest = ($env:CMP_TEST -eq '1')

Get-Process 'LogChart' -ErrorAction SilentlyContinue | Stop-Process -Force

if (-not $isTest) {
    $ws = New-Object -ComObject WScript.Shell
    foreach ($dir in @([Environment]::GetFolderPath('Desktop'), [Environment]::GetFolderPath('Programs'))) {
        $lnk = Join-Path $dir 'CMP测试log读取分析工具.lnk'
        if (Test-Path $lnk) { Remove-Item $lnk -Force -ErrorAction SilentlyContinue }
    }

    Remove-Item 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\CMPLogAnalysis' -Recurse -Force -ErrorAction SilentlyContinue

    # 卸载前留一份设置，防止误删
    $ini = Join-Path $Target 'settings.ini'
    if (Test-Path $ini) {
        $dataDir = Join-Path $env:LOCALAPPDATA 'CMPLogAnalysis'
        New-Item -ItemType Directory -Path $dataDir -Force | Out-Null
        Copy-Item $ini (Join-Path $dataDir 'settings_uninstall.ini') -Force -ErrorAction SilentlyContinue
    }
}

Write-Host '  正在卸载...'
Set-Location $env:TEMP
# 自己正从安装目录运行，直接删会中断脚本；交给后台延迟删除
Start-Process 'cmd.exe' -ArgumentList '/c', ('timeout /t 2 >nul & rmdir /s /q "' + $Target + '"') -WindowStyle Hidden

if (-not $Quiet -and -not $isTest) {
    Write-Host ('  已卸载。原设置备份保存在：' + (Join-Path $env:LOCALAPPDATA 'CMPLogAnalysis\settings_uninstall.ini'))
    Start-Sleep -Seconds 3
}
exit 0
