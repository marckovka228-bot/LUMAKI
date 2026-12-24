# GitHub release draft — owner review before publishing

Tag: v0.41.1-preview
Title: LUMAKI Open Source Preview 0.41.1 (unsigned)

First proposed GPL-3.0-only source preview of LUMAKI, a Windows x64 browser shell using WebView2. This candidate keeps its own profile/install folder apart from earlier releases. Local profiles, bookmarks/history, appearance controls, basic blocking lists and HTTPS-only worker scope are available. The project-owned code and neutral geometric placeholder assets are GPL-3.0-only; third-party SDK/list licenses remain separate. Earlier private artwork/reference logos are intentionally absent.

The GPL snapshot was rebuilt separately twice on the same host; four unsigned outputs had identical hashes. This is not a cross-host or signed-release guarantee. The preview does **not** provide production cloud accounts/sync or production auto-update. It is unsigned, not a stable public release, not a pentested browser and not an anonymity solution. Actual public signing/CI/release delivery and normal clean Windows install/uninstall remain separate checks. Do not bypass SmartScreen/Defender. For evidence and limits see QA-SUMMARY.md, POST-LICENSE-QA.md, PRIVACY.md, SECURITY.md and corresponding source.

Proposed assets, only after separate owner approval:
- LUMAKI-0.41.1-Publication-Candidate-Source.zip — exact corresponding source, official LICENSE, notices, generated assets/generator, build scripts, source SHA manifest and sanitized QA summary.
- LUMAKI-0.41.1-Publication-Candidate-Setup-x64.exe — unsigned preview installer.
- LUMAKI-0.41.1-Publication-Candidate-Portable-x64.zip — unsigned portable preview.
- ARTIFACT-SHA256SUMS.txt — exact SHA-256 for the above files. Download source with binary releases and verify checksum before execution.

Do not publish earlier private archives, prior art/logo files, actual service credentials/configuration, raw QA logs, test executables, local rights checklist or any user profile. This is a draft; no tag, repository, release or signing request has been created.