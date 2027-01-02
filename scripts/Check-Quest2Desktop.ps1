# Read-only Windows workstation check for the native MyVR Quest 2 workflow.
# This script does not install software, modify PATH, alter SDK settings, or change the headset.

$ErrorActionPreference = 'Continue'

function Write-Check([string]$Name, [string]$Status, [string]$Detail = '') {
    $suffix = if ($Detail) { " — $Detail" } else { '' }
    Write-Host ("[{0}] {1}{2}" -f $Status, $Name, $suffix)
}

Write-Host 'MyVR Quest 2 desktop readiness (read-only)'
Write-Host '========================================='

$dotnet = Get-Command dotnet -ErrorAction SilentlyContinue
if ($dotnet) {
    $sdkList = & dotnet --list-sdks 2>&1
    $version = & dotnet --version 2>&1
    Write-Check 'dotnet CLI' 'OK' "$($dotnet.Source); selected SDK: $version"
    Write-Host 'Installed SDKs:'
    $sdkList | ForEach-Object { Write-Host "  $_" }
    $workloads = & dotnet workload list 2>&1
    if (($workloads | Out-String) -match '(?im)^\s*android\s') {
        Write-Check '.NET Android workload' 'OK' 'android workload appears installed'
    } else {
        Write-Check '.NET Android workload' 'MISSING' 'run: dotnet workload install android'
    }
} else {
    Write-Check 'dotnet CLI' 'MISSING' 'install .NET 10 SDK'
}

$java = Get-Command java -ErrorAction SilentlyContinue
if ($java) {
    $javaVersion = (& java -version 2>&1 | Select-Object -First 1)
    Write-Check 'Java' 'OK' "$($java.Source); $javaVersion"
} else {
    Write-Check 'Java/JDK' 'MISSING' 'install JDK 17 and add java.exe to PATH'
}

$sdkRoot = if ($env:ANDROID_SDK_ROOT) { $env:ANDROID_SDK_ROOT } elseif ($env:ANDROID_HOME) { $env:ANDROID_HOME } else { $null }
if ($sdkRoot -and (Test-Path $sdkRoot)) {
    Write-Check 'Android SDK root' 'OK' $sdkRoot
    foreach ($relative in @('platform-tools\adb.exe', 'platforms\android-34\android.jar', 'build-tools')) {
        $path = Join-Path $sdkRoot $relative
        if (Test-Path $path) { Write-Check $relative 'OK' $path }
        else { Write-Check $relative 'MISSING' $path }
    }
} else {
    Write-Check 'Android SDK root' 'MISSING' 'set ANDROID_SDK_ROOT or ANDROID_HOME to the SDK directory'
}

$adb = Get-Command adb -ErrorAction SilentlyContinue
if (-not $adb -and $sdkRoot) {
    $candidate = Join-Path $sdkRoot 'platform-tools\adb.exe'
    if (Test-Path $candidate) { $adb = Get-Item $candidate }
}
if ($adb) {
    $adbPath = if ($adb.Source) { $adb.Source } else { $adb.FullName }
    Write-Check 'ADB executable' 'OK' $adbPath
    & $adbPath version
    Write-Host 'Connected Android devices:'
    & $adbPath devices -l
} else {
    Write-Check 'ADB executable' 'MISSING' 'install Android Platform-Tools or use the ADB bundled with Meta Quest Developer Hub'
}

Write-Host ''
Write-Host 'Next: connect the awake Quest with a USB-C data cable, accept USB debugging,'
Write-Host 'then rerun this check. ADB must show the device state as "device", not "unauthorized".'
