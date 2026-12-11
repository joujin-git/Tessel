# SPDX-License-Identifier: GPL-3.0-or-later
#
# Direct2D 흔적 측정 — D2DTrace.exe 를 모드별로 실행하고, 실행 전후를 비교해 새로 생기거나 바뀐 것을 보고한다.
#   1) 그래픽 캐시 폴더 (D3DSCache, AMD·NVIDIA·Intel 드라이버 캐시)
#   2) HKCU 레지스트리 (Direct3D·DirectX·Direct2D·그래픽 드라이버 키)
#   3) %LOCALAPPDATA%·%APPDATA% 전체에서 실행 중에 쓰인 파일 (다른 프로그램 잡음 포함 — none 대조군과 비교)
# 이 스크립트는 아무것도 쓰지 않는다. 결과는 표준 출력으로만.
#
#   pwsh -NoProfile -File Measure-Trace.ps1 -Exe <D2DTrace.exe 경로> [-Modes none,hw,hw,sw]

param(
    [Parameter(Mandatory)][string]$Exe,
    [string[]]$Modes = @('none', 'hw', 'hw', 'sw')
)

$ErrorActionPreference = 'Stop'
$OutputEncoding = [Console]::OutputEncoding = [System.Text.UTF8Encoding]::new($false)

$cacheRoots = @(
    "$env:LOCALAPPDATA\D3DSCache",
    "$env:LOCALAPPDATA\AMD",
    "$env:LOCALAPPDATA\NVIDIA",
    "$env:LOCALAPPDATA\NVIDIA Corporation",
    "$env:LOCALAPPDATA\Intel",
    "$env:ProgramData\NVIDIA Corporation\NV_Cache",
    "$env:ProgramData\AMD"
)
$regRoots = @(
    'HKCU:\Software\Microsoft\Direct3D',
    'HKCU:\Software\Microsoft\DirectX',
    'HKCU:\Software\Microsoft\Direct2D',
    'HKCU:\Software\AMD',
    'HKCU:\Software\ATI',
    'HKCU:\Software\NVIDIA Corporation',
    'HKCU:\Software\Intel'
)
# 전체 훑기 대상 — %LOCALAPPDATA%·%APPDATA%·LocalLow (Intel 셰이더 캐시가 LocalLow 를 쓰는 경우가 있다)
$sweepRoots = @($env:LOCALAPPDATA, $env:APPDATA, (Join-Path (Split-Path $env:LOCALAPPDATA -Parent) 'LocalLow'))
# 전체 훑기에서 뺄 곳 — 이 측정을 돌리는 Claude 세션 자신의 임시 파일
$sweepExclude = @("$env:LOCALAPPDATA\Temp\claude")
# 다른 프로그램이 늘 쓰는 곳 — 목록에서 접어서 개수만 보인다(전체 훑기가 실제로 쓰기를 잡는다는 양성 대조군 역할도 한다).
$knownNoise = 'BraveSoftware|Naver Whale|Microsoft\\Olk|Microsoft\\Edge|Microsoft\\OneDrive|Microsoft\\PowerShell|Microsoft\\Windows\\Explorer|Google\\|npm-cache|\\Roaming\\Claude\\|\\Temp\\[^\\]{15,30}\\ssr\\|\\Temp\\eonbdr-test-|\\Temp\\[0-9a-f-]{36}\.tmp$|\\Packages\\'
# 이 실험과 관련 있을 만한 경로 — 잡음 접기와 무관하게 늘 보인다. 대소문자를 구분해서(-cmatch) 16진수 파일 이름의 'd3d' 같은 우연한 일치를 피한다.
$suspect = 'D2DTrace|D3DSCache|DXCache|DxcCache|ShaderCache|NV_Cache|GLCache|Direct2D|DirectX|\\NVIDIA|\\AMD\\|\\Intel\\'


function Get-FileSnapshot([string[]]$roots) {
    $h = @{}
    foreach ($r in $roots) {
        if (-not (Test-Path $r)) { continue }
        foreach ($f in Get-ChildItem $r -Recurse -File -Force -ErrorAction SilentlyContinue) {
            $h[$f.FullName] = "$($f.Length)|$($f.LastWriteTimeUtc.Ticks)"
        }
    }
    return $h
}

function Get-RegSnapshot([string[]]$roots) {
    $h = @{}
    foreach ($r in $roots) {
        if (-not (Test-Path $r)) { continue }
        $keys = @(Get-Item $r) + @(Get-ChildItem $r -Recurse -ErrorAction SilentlyContinue)
        foreach ($k in $keys) {
            $h["$($k.Name)\"] = '(키)'
            foreach ($n in $k.GetValueNames()) { $h["$($k.Name)\$n"] = [string]$k.GetValue($n) }
        }
    }
    return $h
}

function Compare-Snapshot($before, $after) {
    $out = New-Object System.Collections.Generic.List[string]
    foreach ($k in $after.Keys) {
        if (-not $before.ContainsKey($k)) { $out.Add("  + 새로 생김: $k = $($after[$k])") }
        elseif ($before[$k] -ne $after[$k]) { $out.Add("  ~ 바뀜: $k") }
    }
    foreach ($k in $before.Keys) { if (-not $after.ContainsKey($k)) { $out.Add("  - 사라짐: $k") } }
    return $out
}

function Get-WrittenSince([datetime]$since) {
    $list = New-Object System.Collections.Generic.List[string]
    foreach ($root in $sweepRoots) {
        foreach ($f in Get-ChildItem $root -Recurse -File -Force -ErrorAction SilentlyContinue) {
            if ($f.LastWriteTime -lt $since) { continue }
            $skip = $false
            foreach ($x in $sweepExclude) { if ($f.FullName.StartsWith($x, [StringComparison]::OrdinalIgnoreCase)) { $skip = $true; break } }
            if (-not $skip) { $list.Add($f.FullName) }
        }
    }
    return $list
}

$exePath = (Resolve-Path $Exe).Path
Write-Output "측정 대상: $exePath"
Write-Output "GPU: $((Get-CimInstance Win32_VideoController | Select-Object -ExpandProperty Name) -join ' / ')"
Write-Output ''

$run = 0
foreach ($mode in $Modes) {
    $run++
    $filesBefore = Get-FileSnapshot $cacheRoots
    $regBefore = Get-RegSnapshot $regRoots
    $since = Get-Date
    Start-Sleep -Milliseconds 300

    $result = & $exePath $mode
    Start-Sleep -Seconds 2   # 드라이버가 캐시를 늦게 쓰는 경우 대비

    $fileDiff = Compare-Snapshot $filesBefore (Get-FileSnapshot $cacheRoots)
    $regDiff = Compare-Snapshot $regBefore (Get-RegSnapshot $regRoots)
    $written = Get-WrittenSince $since

    Write-Output "=== 실행 $run — mode=$mode ==="
    Write-Output "  $result"
    Write-Output "그래픽 캐시 폴더: $(if ($fileDiff.Count) { "$($fileDiff.Count)건" } else { '변화 없음' })"
    $fileDiff | Select-Object -First 15 | ForEach-Object { Write-Output $_ }
    Write-Output "레지스트리(HKCU 그래픽 키): $(if ($regDiff.Count) { "$($regDiff.Count)건" } else { '변화 없음' })"
    $regDiff | Select-Object -First 15 | ForEach-Object { Write-Output $_ }
    $noise = @($written | Where-Object { $_ -match $knownNoise -and $_ -cnotmatch $suspect })
    $rest = @($written | Where-Object { $_ -notmatch $knownNoise -or $_ -cmatch $suspect })
    Write-Output "AppData 전체(Local·Roaming·LocalLow)에서 실행 중 쓰인 파일: $($written.Count)건 — 다른 프로그램 잡음 $($noise.Count)건 접음, 나머지 $($rest.Count)건:"
    $rest | ForEach-Object { Write-Output "  * $_" }
    $hits = @($written | Where-Object { $_ -cmatch $suspect })
    Write-Output "  실험 관련 경로 포함 파일: $($hits.Count)건"
    Write-Output ''
}
