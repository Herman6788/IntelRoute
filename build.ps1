$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    & "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /win32icon:IntelRoute.ico /r:System.Management.dll IntelRoute.cs Manual.cs Languages.cs
    if ($LASTEXITCODE) { throw "Build failed" }
    $test = Start-Process .\IntelRoute.exe -ArgumentList /test -WindowStyle Hidden -Wait -PassThru
    if ($test.ExitCode) { throw "Tests failed" }
    Write-Output "Built IntelRoute.exe. Tests passed in all three languages."
} finally { Pop-Location }
