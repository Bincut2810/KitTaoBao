#Requires -Version 5.1
<#
.SYNOPSIS
  DEVELOPMENT ONLY — free KitTaoBao launch ports if needed, then `dotnet run`.

.DESCRIPTION
  Reads HTTP/HTTPS ports from src/KitTaoBao.Web/Properties/launchSettings.json.
  If a port is held by KitTaoBao.Web (or a matching dotnet host), stops it safely.
  If another process owns the port, shows PID/name and asks before terminating.
  Never kills unrelated processes silently.

  Do NOT use this script in production or Docker.
#>

[CmdletBinding()]
param(
    [ValidateSet("http", "https")]
    [string]$Profile = "https",

    [string]$LaunchSettingsPath = "",

    [string]$ProjectPath = ""
)

$ErrorActionPreference = "Stop"

$repoRoot = if ($PSScriptRoot) { $PSScriptRoot } else { Get-Location | Select-Object -ExpandProperty Path }
if (-not $LaunchSettingsPath) {
    $LaunchSettingsPath = Join-Path $repoRoot "src\KitTaoBao.Web\Properties\launchSettings.json"
}
if (-not $ProjectPath) {
    $ProjectPath = Join-Path $repoRoot "src\KitTaoBao.Web\KitTaoBao.Web.csproj"
}

Write-Host ""
Write-Host "KitTaoBao DEV runner (local development only)" -ForegroundColor Cyan
Write-Host "Repo: $repoRoot"
Write-Host ""

if (-not (Test-Path -LiteralPath $LaunchSettingsPath)) {
    throw "launchSettings.json not found: $LaunchSettingsPath"
}
if (-not (Test-Path -LiteralPath $ProjectPath)) {
    throw "Web project not found: $ProjectPath"
}

function Get-LaunchPorts {
    param(
        [string]$SettingsPath,
        [string]$ProfileName
    )

    $json = Get-Content -LiteralPath $SettingsPath -Raw | ConvertFrom-Json
    $profiles = $json.profiles
    if (-not $profiles) {
        throw "No profiles found in launchSettings.json"
    }

    $profileObj = $profiles.$ProfileName
    if (-not $profileObj) {
        $available = @($profiles.PSObject.Properties.Name) -join ", "
        throw "Profile '$ProfileName' not found. Available: $available"
    }

    $applicationUrl = [string]$profileObj.applicationUrl
    if ([string]::IsNullOrWhiteSpace($applicationUrl)) {
        throw "Profile '$ProfileName' has no applicationUrl."
    }

    $ports = [System.Collections.Generic.List[int]]::new()
    foreach ($part in ($applicationUrl -split ";")) {
        $trimmed = $part.Trim()
        if ([string]::IsNullOrWhiteSpace($trimmed)) { continue }
        try {
            $uri = [Uri]$trimmed
            if ($uri.Port -gt 0) {
                if (-not $ports.Contains($uri.Port)) {
                    $ports.Add($uri.Port)
                }
            }
        }
        catch {
            Write-Warning "Could not parse URL segment: $trimmed"
        }
    }

    if ($ports.Count -eq 0) {
        throw "No ports could be parsed from applicationUrl: $applicationUrl"
    }

    return @{
        ApplicationUrl = $applicationUrl
        Ports          = $ports.ToArray()
    }
}

function Test-IsKitTaoBaoWebProcess {
    param([int]$ProcessId)

    try {
        $proc = Get-Process -Id $ProcessId -ErrorAction Stop
    }
    catch {
        return $false
    }

    $name = $proc.ProcessName
    if ($name -ieq "KitTaoBao.Web") {
        return $true
    }

    # Hosted via `dotnet run` / `dotnet exec`
    if ($name -ieq "dotnet" -or $name -ieq "dotnet.exe") {
        try {
            $cim = Get-CimInstance Win32_Process -Filter "ProcessId = $ProcessId" -ErrorAction Stop
            $cmd = [string]$cim.CommandLine
            if ($cmd -match 'KitTaoBao\.Web') {
                return $true
            }
        }
        catch {
            return $false
        }
    }

    return $false
}

function Get-ProcessDetails {
    param([int]$ProcessId)

    $proc = Get-Process -Id $ProcessId -ErrorAction SilentlyContinue
    $cmd = $null
    try {
        $cim = Get-CimInstance Win32_Process -Filter "ProcessId = $ProcessId" -ErrorAction SilentlyContinue
        $cmd = $cim.CommandLine
    }
    catch { }

    return [pscustomobject]@{
        Pid         = $ProcessId
        ProcessName = if ($proc) { $proc.ProcessName } else { "(unknown)" }
        CommandLine = $cmd
    }
}

function Get-PidsListeningOnPort {
    param([int]$Port)

    $pids = [System.Collections.Generic.HashSet[int]]::new()

    # Prefer Get-NetTCPConnection when available
    try {
        $conns = Get-NetTCPConnection -LocalPort $Port -State Listen -ErrorAction Stop
        foreach ($c in $conns) {
            if ($c.OwningProcess -gt 0) {
                [void]$pids.Add([int]$c.OwningProcess)
            }
        }
    }
    catch {
        # Fallback: netstat parsing (works without NetTCPIP module)
        $lines = netstat -ano -p tcp | Select-String -Pattern ":$Port\s+.*LISTENING"
        foreach ($line in $lines) {
            $parts = ($line.ToString() -split "\s+") | Where-Object { $_ }
            if ($parts.Count -ge 5) {
                $procId = 0
                if ([int]::TryParse($parts[-1], [ref]$procId) -and $procId -gt 0) {
                    [void]$pids.Add($procId)
                }
            }
        }
    }

    return @($pids)
}

function Stop-ProcessSafe {
    param(
        [int]$ProcessId,
        [switch]$ForceConfirm
    )

    $details = Get-ProcessDetails -ProcessId $ProcessId
    $isOurs = Test-IsKitTaoBaoWebProcess -ProcessId $ProcessId

    if ($isOurs) {
        Write-Host "Stopping KitTaoBao.Web development process PID $($details.Pid) ($($details.ProcessName))..." -ForegroundColor Yellow
        Stop-Process -Id $ProcessId -Force -ErrorAction Stop
        return
    }

    Write-Host ""
    Write-Host "Port is owned by an UNRELATED process:" -ForegroundColor Red
    Write-Host "  PID:          $($details.Pid)"
    Write-Host "  Process name: $($details.ProcessName)"
    if ($details.CommandLine) {
        Write-Host "  Command line: $($details.CommandLine)"
    }
    Write-Host ""

    $answer = Read-Host "Terminate this process? Type YES to confirm"
    if ($answer -ceq "YES") {
        Write-Host "Terminating PID $($details.Pid)..." -ForegroundColor Yellow
        Stop-Process -Id $ProcessId -Force -ErrorAction Stop
    }
    else {
        throw "Aborted. Port is still in use by PID $($details.Pid) ($($details.ProcessName))."
    }
}

function Clear-Ports {
    param([int[]]$Ports)

    foreach ($port in $Ports) {
        $owners = Get-PidsListeningOnPort -Port $port
        if ($owners.Count -eq 0) {
            Write-Host "Port $port is free." -ForegroundColor Green
            continue
        }

        Write-Host "Port $port is in use by PID(s): $($owners -join ', ')" -ForegroundColor Yellow
        foreach ($ownerPid in $owners) {
            # Never touch PID 0 / System idle
            if ($ownerPid -le 4) {
                Write-Warning "Skipping system PID $ownerPid on port $port."
                continue
            }
            Stop-ProcessSafe -ProcessId $ownerPid
        }

        Start-Sleep -Milliseconds 500
        $still = Get-PidsListeningOnPort -Port $port
        if ($still.Count -gt 0) {
            throw "Port $port is still in use after stop attempts (PID: $($still -join ', '))."
        }

        Write-Host "Port $port is now free." -ForegroundColor Green
    }
}

$launch = Get-LaunchPorts -SettingsPath $LaunchSettingsPath -ProfileName $Profile
Write-Host "Launch profile: $Profile"
Write-Host "applicationUrl: $($launch.ApplicationUrl)"
Write-Host "Ports: $($launch.Ports -join ', ')"
Write-Host ""

Clear-Ports -Ports $launch.Ports

Write-Host ""
Write-Host "Starting: dotnet run --project `"$ProjectPath`" --launch-profile $Profile" -ForegroundColor Cyan
Write-Host "(Ctrl+C stops this session; use .\dev-stop.ps1 to stop orphaned instances)" -ForegroundColor DarkGray
Write-Host ""

Set-Location -LiteralPath $repoRoot
dotnet run --project $ProjectPath --launch-profile $Profile
exit $LASTEXITCODE
