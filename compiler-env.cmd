@echo off
rem SPDX-FileCopyrightText: 2026 LUMAKI contributors
rem SPDX-License-Identifier: GPL-3.0-only
cd /d "%~dp0"
call bootstrap-toolchain.cmd
if errorlevel 1 exit /b 1
set "LUMAKI_ROSLYN_CSC="
for /f "delims=" %%C in ('ToolchainBootstrap.exe verify') do set "LUMAKI_ROSLYN_CSC=%%C"
if not defined LUMAKI_ROSLYN_CSC (
 echo Pinned Roslyn compiler unavailable. Review and run restore-compiler.cmd first.
 exit /b 2
)
exit /b 0