# Privacy notice — LUMAKI Open Source Preview

This notice describes the local source preview, not any future hosted account service. The production LUMAKI account service, cloud synchronization and automatic update channel are disabled. The preview has no configured project account API key or desktop OAuth client ID.

## Local data
The application uses a separate Windows user data directory for its profiles, settings, bookmarks, browser history and download records. Microsoft Edge WebView2 manages its own website storage, cookies, cache and browser autofill/storage behavior inside the application profile. Access is subject to Windows user permissions; neither a local profile nor operating-system credential protection guarantees protection from malware running under the same Windows account. The application does not promise to recognize or remove all sensitive data stored by a website.

Downloaded files remain wherever the user chooses to save them. Browser controls and user-managed profile cleanup are available, but a private session is not an anonymity guarantee: downloaded files, network traffic, DNS, operating system activity and website activity can remain outside the browser's control.

## Network access
Browsing a website or using a search provider sends information to that website/provider and network intermediaries (for example IP address and normal HTTP/HTTPS/browser metadata). The HTTPS-only and limited local blocking policies do not prevent all tracking, fingerprinting, cross-origin communication or network traffic. Microsoft WebView2/Windows runtime, security and update functions are separate software and may have their own network and diagnostic behavior or administrative policies. See https://learn.microsoft.com/microsoft-edge/webview2/ for runtime documentation. We do not claim that Windows, runtime and websites send no data or telemetry.

The bundled filter data are local and do not require a LUMAKI account. No unverified remote filter updates or browser update distribution are enabled in this preview. A network/privacy audit of all possible runtime and website behavior has not been completed.

## User control and diagnostics
The preview does not migrate another installed LUMAKI profile. Use the local profile controls and browser settings to view or remove stored browsing data. Do not share a profile directory, saved website credentials, account/session tokens, real browser history or personal data in support reports. Diagnostic export is user-initiated; inspect and redact exported details before sharing.

There is no configured hosted account controller, email recovery service or public support disclosure address in this preview. Before enabling any online service, publish a specific service privacy notice covering data handled by that service, purpose, retention, rights and contact information, and verify isolation, recovery and protection independently. This document does not promise legal compliance or absolute security.