# LUMAKI Open Source Preview 0.41.1

LUMAKI is a Windows x64 WPF/C# browser shell using Microsoft Edge WebView2 (Evergreen Chromium-based runtime). This release candidate is intended for local evaluation, not a fully certified secure browser.

## Features
- Local browser profiles, tabs, bookmarks, history, downloads and interface customization.
- HTTPS-only policy with explicit origin-scoped exception and stricter worker handling.
- Independent, limited local blocking-list parser; it is not uBlock Origin or a full antivirus.
- Separate application and data identity: the Open Source Preview does not overwrite the primary browser or earlier candidates.

Online LUMAKI accounts, production sync and production automatic updates are **disabled**. The project-specific service configuration is intentionally absent. Local profiles remain available. No anonymity or complete network/iframe protection is promised; use the [privacy notice](PRIVACY.md) and [security policy](SECURITY.md) for limitations.

## Build
Requirements: Windows x64, .NET Framework 4.8, WebView2 Evergreen Runtime; the exact redistributable SDK files and their notices are included. Review and restore the pinned official Roslyn toolchain locally (see TOOLCHAIN.md) before building. From the project root:
```cmd
restore-compiler.cmd
build.cmd
package.cmd
qa.cmd
verify-cloud-disabled.cmd
```
`package.cmd` creates an unsigned local installer and portable ZIP. `qa.cmd` compiles the separate QA executable; never distribute or run it against personal profiles. `setup-fixture.cmd` creates the isolated setup test executable. The actual desktop WebView2 and account fixtures require a safe local Windows test environment; see [QA summary](QA-SUMMARY.md).

See [CI draft](CI.md) for a manual build workflow example. CI and signing for the public release are not yet established. The deterministic Roslyn build and stable ZIP metadata are configured; see POST-LICENSE-QA.md for actual same-host repeated-build results, not cross-machine proof. Do not bypass SmartScreen/Defender.

## License and corresponding source
Project-owned source, scripts, tests and new neutral geometric placeholders: **GPL-3.0-only**, see [LICENSE](LICENSE), [application notice](NOTICE-APPLICATION.txt) and [licensing scope](LICENSING.md). Third-party licenses remain separate: [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md), [LICENSE-INVENTORY.tsv](LICENSE-INVENTORY.tsv). LICENSE.txt and NOTICE.txt are Microsoft SDK documents, not the LUMAKI project license. The previous personal artwork and reference logos are not included; see [asset provenance](ASSET-LICENSES.md).

A corresponding-source archive for this exact binary version must accompany any public binary distribution, with all build inputs and notices. Every candidate artifact is accompanied by SHA-256 checksums. No public release, signing or external application was submitted from this local snapshot.

## Кратко по-русски
Локальная предварительная GPLv3-сборка для Windows. Облачные аккаунты, синхронизация и автоматическое обновление отключены; никаких реальных ключей сервиса в исходном коде нет. Прежняя версия браузера не заменяется. Публичный выпуск и подписание требуют отдельного согласования.