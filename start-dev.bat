@echo off
echo ============================================
echo   Device Manager - Start Development
echo ============================================
echo.

echo [1/2] Starting Backend (Minimal API)...
start "DeviceManager API" cmd /k "dotnet run --project src\DeviceManager.Api"
echo       API: http://localhost:5207
echo       Swagger: http://localhost:5207/scalar/v1
echo.

echo [2/2] Starting Frontend (Vue + Vite)...
cd device-manager-app
start "DeviceManager App" cmd /k "npm run dev"
echo       App: http://localhost:5173
echo.

echo ============================================
echo   Both servers are starting!
echo   Close the terminal windows to stop.
echo ============================================