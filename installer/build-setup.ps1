param(
    [string]$Version = (Get-Date -Format 'yyyy.MM.dd'),
    [switch]$SkipBuild,
    [switch]$SkipTest,
    [switch]$KeepWork,
    [string]$ProjectRoot
)
$ErrorActionPreference = 'Stop'

if (-not $ProjectRoot) {
    $dir = (Get-Location).Path
    for ($i = 0; $i -le 8; $i++) {
        if (Test-Path (Join-Path $dir 'LogChart.csproj')) { $ProjectRoot = $dir; break }
        $parent = Split-Path -Parent $dir
        if (-not $parent -or $parent -eq $dir) { break }
        $dir = $parent
    }
}
if (-not $ProjectRoot) { Write-Host 'FAIL LogChart.csproj not found, run in project root or use -ProjectRoot'; exit 1 }
$ProjectRoot = (Resolve-Path $ProjectRoot).Path

$InstallerDir = Join-Path $ProjectRoot 'installer'
$ReleaseDir = Join-Path $ProjectRoot 'bin\Release'
$DistDir = Join-Path $ProjectRoot 'dist'
$Csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$Icon = Join-Path $ProjectRoot 'app.ico'
$SetupName = 'CMPLogTool_Setup_' + $Version + '.exe'

function Fail([string]$Message) {
    Write-Host ('FAIL ' + $Message) -ForegroundColor Red
    exit 1
}

Write-Host '== CMP Log Tool Setup build =='
Write-Host ('Project : ' + $ProjectRoot)
Write-Host ('Version : ' + $Version)

if (-not (Test-Path $InstallerDir)) { Fail ('missing installer dir: ' + $InstallerDir) }
if (-not (Test-Path $Icon)) { Fail ('missing icon: ' + $Icon) }

if (-not $SkipBuild) {
    Write-Host '1/6 compile Release...'
    Get-Process 'LogChart' -ErrorAction SilentlyContinue | Stop-Process -Force
    New-Item -ItemType Directory -Path $ReleaseDir -Force | Out-Null
    $exeOut = Join-Path $ReleaseDir 'LogChart.exe'
    & $Csc /nologo /target:winexe /codepage:65001 ('/win32icon:' + $Icon) ('/out:' + $exeOut) `
        /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:Microsoft.CSharp.dll `
        (Join-Path $ProjectRoot 'Program.cs') `
        (Join-Path $ProjectRoot 'Form1.cs') `
        (Join-Path $ProjectRoot 'Form1.Designer.cs') `
        (Join-Path $ProjectRoot 'LogData.cs') `
        (Join-Path $ProjectRoot 'ExcelExporter.cs') `
        (Join-Path $ProjectRoot 'Properties\AssemblyInfo.cs')
    if ($LASTEXITCODE -ne 0) { Fail ('csc build failed, exit ' + $LASTEXITCODE) }
    Copy-Item (Join-Path $ProjectRoot 'App.config') (Join-Path $ReleaseDir 'LogChart.exe.config') -Force
} else {
    Write-Host '1/6 skip build'
}

$stamp = Get-Date -Format 'yyyyMMdd_HHmmss'
$work = Join-Path $env:TEMP ('cmp_setup_' + $stamp)
$payload = Join-Path $work 'payload'
New-Item -ItemType Directory -Path $payload -Force | Out-Null

Write-Host '2/6 collect files...'
foreach ($f in @('LogChart.exe', 'LogChart.exe.config')) {
    $src = Join-Path $ReleaseDir $f
    if (-not (Test-Path $src)) { Fail ('missing file: ' + $src) }
    Copy-Item $src $payload -Force
}
Copy-Item $Icon $payload -Force
$readme = Join-Path $ProjectRoot 'README.md'
if (Test-Path $readme) { Copy-Item $readme $payload -Force }

Copy-Item (Join-Path $InstallerDir 'install.cmd') $payload -Force
Copy-Item (Join-Path $InstallerDir 'uninstall.cmd') $payload -Force

# .NET Framework 4.8 离线安装包（体积大，放在 installer/dotnet，不进 git）
$netPkg = Join-Path $InstallerDir 'dotnet\NDP48-x86-x64-AllOS-ENU.exe'
if (Test-Path $netPkg) {
    Write-Host '  embed NDP48 offline installer'
    Copy-Item $netPkg $payload -Force
}

$uninstall = Get-Content (Join-Path $InstallerDir 'uninstall.ps1') -Raw -Encoding UTF8
Set-Content -Path (Join-Path $payload 'uninstall.ps1') -Value $uninstall -Encoding UTF8

$install = Get-Content (Join-Path $InstallerDir 'install.ps1') -Raw -Encoding UTF8
$install = $install.Replace('{{VERSION}}', $Version)
Set-Content -Path (Join-Path $payload 'install.ps1') -Value $install -Encoding UTF8

if (-not (Test-Path (Join-Path $payload 'LogChart.exe'))) { Fail 'payload missing LogChart.exe' }
if (-not (Test-Path (Join-Path $payload 'install.cmd'))) { Fail 'payload missing install.cmd' }

$sizeMb = [math]::Round(((Get-ChildItem $payload -Recurse -File | Measure-Object Length -Sum).Sum / 1KB), 1)
Write-Host ('  payload ' + $sizeMb + ' KB')

Write-Host '3/6 zip payload...'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip = Join-Path $work 'payload.zip'
if (Test-Path $zip) { Remove-Item $zip -Force }
[System.IO.Compression.ZipFile]::CreateFromDirectory($payload, $zip, [System.IO.Compression.CompressionLevel]::Optimal, $false)
Write-Host ('  zip ' + [math]::Round(((Get-Item $zip).Length / 1KB), 1) + ' KB')

Write-Host '4/6 compile Setup.exe...'
New-Item -ItemType Directory -Path $DistDir -Force | Out-Null
$setup = Join-Path $DistDir $SetupName
if (Test-Path $setup) { Remove-Item $setup -Force }

& $Csc /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 ('/out:' + $setup) `
    ('/resource:' + $zip + ',payload.zip') `
    ('/win32manifest:' + (Join-Path $InstallerDir 'app.manifest')) `
    ('/win32icon:' + $Icon) `
    /r:System.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll `
    /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll `
    (Join-Path $InstallerDir 'Setup.cs')
if ($LASTEXITCODE -ne 0) { Fail ('Setup compile failed, exit ' + $LASTEXITCODE) }
Write-Host '5/6 Setup.exe OK'

if (-not $SkipTest) {
    Write-Host '6/6 silent install self-test...'
    $testTarget = Join-Path $env:TEMP ('cmp_setup_test_' + [guid]::NewGuid().ToString('N'))
    $argLine = '/S /T /D="' + $testTarget + '"'
    $p = Start-Process -FilePath $setup -ArgumentList $argLine -Wait -PassThru
    if ($p.ExitCode -ne 0) { Fail ('silent install failed, exit ' + $p.ExitCode) }
    if (-not (Test-Path (Join-Path $testTarget 'LogChart.exe'))) { Fail 'self-test: LogChart.exe missing' }
    if (-not (Test-Path (Join-Path $testTarget 'LogChart.exe.config'))) { Fail 'self-test: config missing' }
    if (-not (Test-Path (Join-Path $testTarget 'uninstall.cmd'))) { Fail 'self-test: uninstall.cmd missing' }

    Get-Process 'LogChart' -ErrorAction SilentlyContinue | Stop-Process -Force
    for ($i = 0; $i -lt 8; $i++) {
        try { Remove-Item $testTarget -Recurse -Force -ErrorAction Stop; break }
        catch { Start-Sleep -Seconds 1 }
    }
    Write-Host '  PASS silent install self-test'
} else {
    Write-Host '6/6 skip self-test'
}

if (-not $KeepWork) {
    Remove-Item $work -Recurse -Force -ErrorAction SilentlyContinue
} else {
    Write-Host ('work dir kept: ' + $work)
}

$hash = (Get-FileHash $setup -Algorithm SHA256).Hash
$finalMb = [math]::Round(((Get-Item $setup).Length / 1MB), 2)
Write-Host ''
Write-Host '== BUILD OK ==' -ForegroundColor Green
Write-Host ('Setup : ' + $setup)
Write-Host ('Size  : ' + $finalMb + ' MB')
Write-Host ('SHA256: ' + $hash)
exit 0
