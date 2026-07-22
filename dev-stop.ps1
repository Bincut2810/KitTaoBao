#Requires -Version 5.1
<#
.SYNOPSIS
  DEVELOPMENT ONLY — gracefully stop local KitTaoBao.Web processes.

.DESCRIPTION
  Finds running KitTaoBao.Web.exe and `dotnet` hosts whose command line
  references KitTaoBao.Web, then stops them. Does not touch unrelated apps.

  Do NOT use this script in production or Docker.
#>

[CmdletBinding()]
param(
    [switch]$Force
)

$ErrorActionPreference = "Stop"

Write-Host ""
Write-Host "KitTaoBao DEV stop (local development only)" -ForegroundColor Cyan
Write-Host ""

function Get-KitTaoBaoWebPids {
    $result = [System.Collections.Generic.List[int]]::new()

    Get-Process -Name "KitTaoBao.Web" -ErrorAction SilentlyContinue | ForEach-Object {
        $result.Add([int]$_.Id)
    }

    Get-CimInstance Win32_Process -Filter "Name = 'dotnet.exe'" -ErrorAction SilentlyContinue |
        Where-Object { $_.CommandLine -match 'KitTaoBao\.Web' } |
        ForEach-Object {
            if (-not $result.Contains([int]$_.ProcessId)) {
                $result.Add([int]$_.ProcessId)
            }
        }

    return @($result)
}

$pids = Get-KitTaoBaoWebPids
if ($pids.Count -eq 0) {
    Write-Host "No KitTaoBao.Web development processes found." -ForegroundColor Green
    exit 0
}

Write-Host "Found KitTaoBao.Web-related process(es):" -ForegroundColor Yellow
foreach ($procId in $pids) {
    $proc = Get-Process -Id $procId -ErrorAction SilentlyContinue
    $cmd = $null
    try {
        $cmd = (Get-CimInstance Win32_Process -Filter "ProcessId = $procId" -ErrorAction SilentlyContinue).CommandLine
    }
    catch { }

    Write-Host ("  PID {0,-6}  {1}" -f $procId, $(if ($proc) { $proc.ProcessName } else { "?" }))
    if ($cmd) {
        Write-Host "           $cmd" -ForegroundColor DarkGray
    }
}

if (-not $Force) {
    $answer = Read-Host "Stop these processes? [Y/N]"
    if ($answer -notmatch '^[Yy]$') {
        Write-Host "Aborted." -ForegroundColor DarkYellow
        exit 1
    }
}

foreach ($procId in $pids) {
    try {
        $proc = Get-Process -Id $procId -ErrorAction Stop

        # Graceful close request first (works for apps with a message loop;
        # for console hosts this often no-ops, then we fall back to Stop-Process).
        $null = $proc.CloseMainWindow()
        Start-Sleep -Milliseconds 800

        if (-not $proc.HasExited) {
            Stop-Process -Id $procId -ErrorAction SilentlyContinue
            Start-Sleep -Milliseconds 400
        }

        $still = Get-Process -Id $procId -ErrorAction SilentlyContinue
        if ($still -and -not $still.HasExited) {
            Write-Host "Force-stopping PID $procId..." -ForegroundColor Yellow
            Stop-Process -Id $procId -Force -ErrorAction Stop
        }

        Write-Host "Stopped PID $procId." -ForegroundColor Green
    }
    catch {
        Write-Warning "Could not stop PID ${procId}: $($_.Exception.Message)"
    }
}

$remaining = Get-KitTaoBaoWebPids
if ($remaining.Count -eq 0) {
    Write-Host ""
    Write-Host "All KitTaoBao.Web development processes stopped." -ForegroundColor Green
    exit 0
}

Write-Host ""
Write-Host "Still running: $($remaining -join ', ')" -ForegroundColor Red
exit 1
