@echo off
rem SPDX-FileCopyrightText: 2026 LUMAKI contributors
rem SPDX-License-Identifier: GPL-3.0-only
cd /d "%~dp0"
set "fx=%windir%\Microsoft.NET\Framework64\v4.0.30319"
"%fx%\csc.exe" /nologo /target:exe /platform:x64 /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /r:System.Security.dll /out:ToolchainBootstrap.exe build-tools\ToolchainBootstrap.cs
exit /b %errorlevel%