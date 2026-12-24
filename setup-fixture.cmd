@echo off
rem SPDX-FileCopyrightText: 2026 LUMAKI contributors
rem SPDX-License-Identifier: GPL-3.0-only
cd /d "%~dp0"
set "fx=%windir%\Microsoft.NET\Framework64\v4.0.30319"
call compiler-env.cmd
if errorlevel 1 exit /b 1
"%LUMAKI_ROSLYN_CSC%" /deterministic+ /pathmap:"%CD%=/_/src" /lib:"%fx%" /langversion:5 /nologo /target:winexe /win32icon:LUMAKI.ico /platform:x64 /optimize+ /define:QA_SETUP41 /out:SetupFixture41.exe /resource:LUMAKI.exe /resource:Microsoft.Web.WebView2.Core.dll /resource:Microsoft.Web.WebView2.Wpf.dll /resource:WebView2Loader.dll /resource:LICENSE.txt /resource:NOTICE.txt /resource:README.txt /resource:rules09.txt /resource:uAssets-ads.txt /resource:uAssets-privacy.txt /resource:uAssets-notice.txt /resource:EasyList.txt /resource:FILTERS.txt Setup.cs BetaIdentity41.cs
exit /b %errorlevel%
