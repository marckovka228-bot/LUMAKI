@echo off
rem SPDX-FileCopyrightText: 2026 LUMAKI contributors
rem SPDX-License-Identifier: GPL-3.0-only
cd /d "%~dp0"
call build.cmd
if errorlevel 1 exit /b 1
"%LUMAKI_ROSLYN_CSC%" /deterministic+ /pathmap:"%CD%=/_/src" /lib:"%fx%" /langversion:5 /nologo /target:winexe /win32icon:LUMAKI.ico /platform:x64 /optimize+ /out:LUMAKI-Setup-x64.exe /resource:LUMAKI.exe /resource:Microsoft.Web.WebView2.Core.dll /resource:Microsoft.Web.WebView2.Wpf.dll /resource:WebView2Loader.dll /resource:LICENSE.txt /resource:NOTICE.txt /resource:README.txt /resource:rules09.txt /resource:uAssets-ads.txt /resource:uAssets-privacy.txt /resource:uAssets-notice.txt /resource:EasyList.txt /resource:FILTERS.txt Setup.cs BetaIdentity41.cs
if errorlevel 1 exit /b 1
"%LUMAKI_ROSLYN_CSC%" /deterministic+ /pathmap:"%CD%=/_/src" /lib:"%fx%" /langversion:5 /nologo /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /out:Bundle13.exe Bundle13.cs
if errorlevel 1 exit /b 1
Bundle13.exe