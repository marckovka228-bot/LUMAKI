@echo off
rem SPDX-FileCopyrightText: 2026 LUMAKI contributors
rem SPDX-License-Identifier: GPL-3.0-only
cd /d "%~dp0"
call bootstrap-toolchain.cmd
if errorlevel 1 exit /b 1
ToolchainBootstrap.exe restore "%~1" "%~2"
exit /b %errorlevel%