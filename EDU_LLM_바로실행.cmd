@echo off
setlocal EnableExtensions DisableDelayedExpansion
chcp 65001 >nul
title EDU LLM
set "EDULLM_ROOT=%~dp0EDU_LLM_Windows"
set "EDULLM_LAUNCH_EXE=%EDULLM_ROOT%\EduLLM.exe"
if not exist "%EDULLM_LAUNCH_EXE%" goto incomplete
if not exist "%EDULLM_ROOT%\torch_cpu.dll" goto incomplete
if not exist "%EDULLM_ROOT%\torch_cuda.dll" goto incomplete

rem Reopen only a healthy server owned by this extracted executable.
powershell.exe -NoLogo -NoProfile -NonInteractive -Command "$ErrorActionPreference='Stop'; try { $apps = @(Get-Process -Name EduLLM -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $env:EDULLM_LAUNCH_EXE }); foreach ($app in $apps) { foreach ($listener in @(Get-NetTCPConnection -LocalAddress 127.0.0.1 -State Listen -OwningProcess $app.Id -ErrorAction SilentlyContinue)) { $url='http://127.0.0.1:' + $listener.LocalPort; try { $health=Invoke-RestMethod -UseBasicParsing -TimeoutSec 2 -Uri ($url + '/api/health') } catch { continue }; if ($health.app -eq 'edu-llm-studio') { Write-Host $url; Start-Process $url; exit 0 } } } } catch {}; exit 1"
if not errorlevel 1 exit /b 0

set "VIZ_PORT=0"
pushd "%EDULLM_ROOT%" || goto incomplete
echo EDU LLM을 시작합니다. 브라우저가 열리지 않으면 아래에 표시되는 주소를 여세요.
"%EDULLM_LAUNCH_EXE%"
set "EDULLM_EXIT=%ERRORLEVEL%"
popd
if "%EDULLM_EXIT%"=="0" exit /b 0
echo.
echo 실행이 중단되었습니다. 종료 코드 %EDULLM_EXIT%
echo 위의 오류 메시지를 확인하세요. DLL 또는 모델 파일이 없으면 ZIP 전체를 다시 압축 해제하세요.
pause
exit /b %EDULLM_EXIT%

:incomplete
echo "%EDULLM_ROOT%"에서 실행 파일 또는 필수 DLL을 찾을 수 없습니다.
echo EDU_LLM_Windows_x64.zip 전체를 이 바로실행 파일 옆에 압축 해제하세요.
echo 압축을 푼 폴더 안에 EduLLM.exe와 torch_cpu.dll이 함께 있어야 합니다.
pause
exit /b 1
