Write-Host "============================================" -ForegroundColor Cyan
Write-Host "  Device Manager - Start Development" -ForegroundColor Cyan
Write-Host "============================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "[1/2] Starting Backend (Minimal API)..." -ForegroundColor Yellow
Start-Process -FilePath "dotnet" -ArgumentList "run --project src/DeviceManager.Api" -WorkingDirectory $PSScriptRoot
Write-Host "      API: http://localhost:5207" -ForegroundColor Green
Write-Host "      Swagger: http://localhost:5207/scalar/v1" -ForegroundColor Green
Write-Host ""

Write-Host "[2/2] Starting Frontend (Vue + Vite)..." -ForegroundColor Yellow
Start-Process -FilePath "npm" -ArgumentList "run dev" -WorkingDirectory "$PSScriptRoot\device-manager-app"
Write-Host "      App: http://localhost:5173" -ForegroundColor Green
Write-Host ""

Write-Host "============================================" -ForegroundColor Cyan
Write-Host "  Both servers are starting!" -ForegroundColor Cyan
Write-Host "  Close the terminal windows to stop." -ForegroundColor Cyan
Write-Host "============================================" -ForegroundColor Cyan