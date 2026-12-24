$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $out = Join-Path $env:TEMP "MoonVaultCheck-$PID.exe"
    & "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo "/out:$out" /codepage:65001 "..\Assets\Scripts\Core\VaultRun.cs" CheckRun.cs
    if ($LASTEXITCODE) {throw "Compile failed"}
    & $out
    if ($LASTEXITCODE) {throw "Test failed"}
} finally { Pop-Location }

