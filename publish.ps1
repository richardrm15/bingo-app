# Genera el ejecutable único y autónomo de la aplicación.
#   Uso:  powershell -ExecutionPolicy Bypass -File .\publish.ps1
#
# Resultado: publish\win-x64\Bingo.App.exe
# Incluye el runtime de .NET y WPF, así que funciona en cualquier Windows x64
# sin instalar nada más.

$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot

try {
    Get-Process -Name 'Bingo.App' -ErrorAction SilentlyContinue | Stop-Process -Force
    Start-Sleep -Seconds 1

    dotnet publish 'src\Bingo.App\Bingo.App.csproj' `
        -p:PublishProfile=win-x64 `
        -p:DebugType=None `
        -p:DebugSymbols=false `
        --nologo

    $exe = Join-Path $PSScriptRoot 'publish\win-x64\Bingo.App.exe'
    $size = [math]::Round((Get-Item -LiteralPath $exe).Length / 1MB, 1)
    Write-Host ""
    Write-Host "Ejecutable listo: $exe ($size MB)" -ForegroundColor Green
}
finally {
    Pop-Location
}
