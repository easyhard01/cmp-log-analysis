param(
    [string]$Target = (Join-Path $env:LOCALAPPDATA 'Programs\CMPLogAnalysis'),
    [switch]$Quiet
)
$ErrorActionPreference = 'Stop'
$src = Split-Path -Parent $MyInvocation.MyCommand.Path
$exe = Join-Path $Target 'LogChart.exe'
$isTest = ($env:CMP_TEST -eq '1')

function Show-Msg([string]$Text, [string]$Icon) {
    if ($Quiet) { return }
    Add-Type -AssemblyName System.Windows.Forms
    $kind = if ($Icon -eq 'Error') { [System.Windows.Forms.MessageBoxIcon]::Error } else { [System.Windows.Forms.MessageBoxIcon]::Information }
    [System.Windows.Forms.MessageBox]::Show($Text, 'CMP测试log读取分析工具', [System.Windows.Forms.MessageBoxButtons]::OK, $kind) | Out-Null
}

try {
    # .NET Framework 4.8 检查：未装则用安装包内置的离线包自动安装
    $release = 0
    try { $release = [int](Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full' -ErrorAction Stop).Release } catch { }
    if ($release -lt 528040) {
        $netPkg = Join-Path $src 'NDP48-x86-x64-AllOS-ENU.exe'
        if (Test-Path $netPkg) {
            Write-Host ''
            Write-Host '  未检测到 .NET Framework 4.8，正在自动安装（约 2-5 分钟，如弹出权限提示请点"是"）...'
            Start-Process -FilePath $netPkg -ArgumentList '/q', '/norestart' -Wait | Out-Null
            Start-Sleep -Seconds 2
            try { $release = [int](Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full' -ErrorAction Stop).Release } catch { }
        }
        if ($release -lt 528040) {
            throw '本程序需要 .NET Framework 4.8 或更高版本。自动安装未成功，请手动双击运行 NDP48-x86-x64-AllOS-ENU.exe 安装后再试'
        }
    }

    Write-Host ''
    Write-Host '  CMP测试log读取分析工具 安装程序'
    Write-Host ('  安装位置：' + $Target)
    Write-Host ''

    Get-Process 'LogChart' -ErrorAction SilentlyContinue | Stop-Process -Force
    New-Item -ItemType Directory -Path $Target -Force | Out-Null

    # 升级时保留上次的设置
    $keep = Join-Path $env:TEMP ('cmp_keep_' + [guid]::NewGuid().ToString('N'))
    New-Item -ItemType Directory -Path $keep -Force | Out-Null
    $old = Join-Path $Target 'settings.ini'
    if (Test-Path $old) { Copy-Item $old (Join-Path $keep 'settings.ini') -Force }

    & robocopy.exe $src $Target /E /XF install.cmd install.ps1 /NFL /NDL /NJH /NJS /NP | Out-Null
    if ($LASTEXITCODE -ge 8) { throw ('复制文件失败，robocopy 错误码 ' + $LASTEXITCODE) }

    $bak = Join-Path $keep 'settings.ini'
    if (Test-Path $bak) { Copy-Item $bak (Join-Path $Target 'settings.ini') -Force }
    Remove-Item $keep -Recurse -Force -ErrorAction SilentlyContinue

    if (-not (Test-Path $exe)) { throw '主程序未复制成功' }

    if (-not $isTest) {
        # 桌面 + 开始菜单快捷方式
        $ws = New-Object -ComObject WScript.Shell
        foreach ($dir in @([Environment]::GetFolderPath('Desktop'), [Environment]::GetFolderPath('Programs'))) {
            $lnk = Join-Path $dir 'CMP测试log读取分析工具.lnk'
            $s = $ws.CreateShortcut($lnk)
            $s.TargetPath = $exe
            $s.WorkingDirectory = $Target
            $s.IconLocation = $exe + ',0'
            $s.Description = 'CMP测试log读取分析工具'
            $s.Save()
        }

        # 控制面板卸载入口
        $key = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\CMPLogAnalysis'
        New-Item -Path $key -Force | Out-Null
        Set-ItemProperty $key -Name DisplayName -Value 'CMP测试log读取分析工具'
        Set-ItemProperty $key -Name DisplayVersion -Value '{{VERSION}}'
        Set-ItemProperty $key -Name Publisher -Value '总体部 张喜旺'
        Set-ItemProperty $key -Name InstallLocation -Value $Target
        Set-ItemProperty $key -Name DisplayIcon -Value $exe
        Set-ItemProperty $key -Name UninstallString -Value ('cmd.exe /c ""' + (Join-Path $Target 'uninstall.cmd') + '""')
        Set-ItemProperty $key -Name NoModify -Value 1 -Type DWord
        Set-ItemProperty $key -Name NoRepair -Value 1 -Type DWord

        Write-Host '  安装完成。桌面和开始菜单已创建快捷方式。'
        Show-Msg '安装完成。桌面和开始菜单已创建“CMP测试log读取分析工具”快捷方式。' 'Info'
    } else {
        Write-Host '  测试安装完成（未创建快捷方式/卸载项）。'
    }
    exit 0
}
catch {
    Write-Host ('  安装失败：' + $_.Exception.Message)
    Show-Msg ('安装失败：' + $_.Exception.Message) 'Error'
    exit 1
}
