# Third-party notices and candidate SPDX inventory

The owner confirmed GPL-3.0-only for LUMAKI's own code. This does not relicense third-party components. Preserve the following independent third-party copyright/license obligations; do not attribute every resource to the browser or replace third-party license terms.

- Microsoft.Web.WebView2 SDK 1.0.4402.50: bundled Microsoft.Web.WebView2.Core.dll, Microsoft.Web.WebView2.Wpf.dll, WebView2Loader.dll; BSD-3-Clause text in LICENSE.txt and accompanying third-party notices in NOTICE.txt. Microsoft's WebView2 Evergreen Runtime is installed and updated separately; not bundled. https://www.nuget.org/packages/Microsoft.Web.WebView2
- uAssets ads/privacy: GPL-3.0-only per upstream license; exact source data files and full GPL text uAssets-notice.txt preserved. https://github.com/uBlockOrigin/uAssets/blob/master/LICENSE
- EasyList authors: GPL-3.0-or-later OR CC-BY-SA-3.0 (upstream permits later CC versions). Proposed distribution option here GPL-3.0-or-later, standalone immutable source list with authors' attribution and GPL text already present. https://easylist.to/pages/licence.html
- AdAway hosts data: CC-BY-3.0 as declared in bundled file header; attribution preserved. https://github.com/AdAway/adaway.github.io/blob/master/hosts.txt
- Browser implementation and optional QA/release tools: GPL-3.0-only for project-owned original code; no third-party code license asserted.
- Neutral asset replacements: original geometric placeholder generator and generated outputs included, not prior personal art or copied logos; GPL-3.0-only as project-generated neutral assets.
- Built-in Windows .NET Framework/WPF and Windows APIs used but not redistributed as part of this source. 
- Klever is a reference/inspiration, not bundled. Its upstream project own-code license has not been selected: https://github.com/dlsi13/klever-browser/blob/main/THIRD_PARTY.md . Do not assume permission for code/assets from a public repository.

Inventory uses SPDX expressions where confirmed and NOASSERTION when third-party rights remain unresolved. It is not a legal opinion.
Build-only external Microsoft.Net.Compilers.Toolset 5.13.0 is MIT according to its signed package nuspec. NuGet CLI/compiler binaries are not bundled or distributed in this source snapshot. Restore instructions and digests in TOOLCHAIN.md.
