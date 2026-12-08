@echo off
setlocal
chcp 65001 >nul
pushd "%~dp0" || exit /b 1
where ollama.exe >nul 2>&1
if errorlevel 1 goto missing
set "OLLAMA_HOST=127.0.0.1:11434"
echo Tải mô hình qwen2.5-coder:3b về máy. Dung lượng khoảng 1,9 GB.
ollama.exe pull qwen2.5-coder:3b
if errorlevel 1 goto fail
ollama.exe list
if errorlevel 1 goto fail
echo Đã tải mô hình. Mở 02_Chay_CodeCheck.cmd để chạy ứng dụng.
goto done
:missing
echo Hãy cài và mở Ollama, sau đó chạy lại tệp này.
echo https://ollama.com/download/windows
goto fail
:done
popd
pause
exit /b 0
:fail
echo.
echo Không hoàn tất. Xem thông báo phía trên và hướng dẫn trong README.md.
popd
pause
exit /b 1
