@echo off
setlocal
chcp 65001 >nul
pushd "%~dp0" || exit /b 1
where dotnet.exe >nul 2>&1
if errorlevel 1 goto missing
dotnet --list-sdks | findstr /R /C:"^[0-9]" >nul
if errorlevel 1 goto missing
goto start
:missing
echo Cần cài .NET 8 SDK x64 trên Windows. https://dotnet.microsoft.com/download/dotnet/8.0
goto fail
:start

echo Biên dịch ứng dụng WinForms...
dotnet build "KiemTraCodeAI.sln" -c Release
if errorlevel 1 goto fail
echo Chạy kiểm thử với dữ liệu tạm và HTTP giả lập...
dotnet run --project "KiemThu\KiemThu.csproj" -c Release
if errorlevel 1 goto fail
echo Hoàn tất bộ kiểm thử.
popd
pause
exit /b 0
:fail
echo.
echo Không hoàn tất. Xem thông báo phía trên và hướng dẫn trong README.md.
popd
pause
exit /b 1
