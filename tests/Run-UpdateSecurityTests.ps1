$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$projectRoot = Split-Path -Parent $PSScriptRoot
$temporary = Join-Path ([IO.Path]::GetTempPath()) ('stredit-security-' + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $temporary | Out-Null
try {
    foreach ($edition in @('STREDIT', 'STREDIT_EMS', 'STREDIT_OLDMS')) {
        $output = Join-Path $temporary ($edition + '.exe')
        & $compiler /nologo /nowarn:0436 /out:$output (Join-Path $PSScriptRoot 'UpdateSecurityTests.cs') (Join-Path $projectRoot "$edition\AppUpdates.cs")
        if ($LASTEXITCODE -ne 0) { throw "Compilation failed: $edition" }
        Push-Location $temporary
        try { & $output; $testExitCode = $LASTEXITCODE } finally { Pop-Location }
        if ($testExitCode -ne 0) { throw "Update security regression: $edition" }
    }
} finally {
    $resolved = [IO.Path]::GetFullPath($temporary)
    $tempRoot = [IO.Path]::GetFullPath([IO.Path]::GetTempPath())
    if (!$resolved.StartsWith($tempRoot, [StringComparison]::OrdinalIgnoreCase) -or !(Split-Path -Leaf $resolved).StartsWith('stredit-security-')) { throw 'Unexpected temporary path' }
    Remove-Item -LiteralPath $resolved -Recurse -Force
}
