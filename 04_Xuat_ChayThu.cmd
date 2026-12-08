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

echo Đang tạo bản chạy thử cho Windows x64...
dotnet publish "KiemTraCodeAI\KiemTraCodeAI.csproj" -c Release -r win-x64 --self-contained false -o "ChayThu"
if errorlevel 1 goto fail
if not exist "ChayThu\KiemTraCodeAI.exe" goto fail
echo Hoàn tất. Mở ChayThu\KiemTraCodeAI.exe
popd
pause
exit /b 0
:fail
echo.
echo Không hoàn tất. Xem thông báo phía trên và hướng dẫn trong README.md.
popd
pause
exit /b 1
