@echo off
setlocal
set "CUDA_VISIBLE_DEVICES=-1"
set "EDULLM_ROOT=%~dp0"
pushd "%~dp0" || exit /b 1
"%~dp0EduLLM.exe" %*
set "EDULLM_EXIT=%ERRORLEVEL%"
popd
exit /b %EDULLM_EXIT%
