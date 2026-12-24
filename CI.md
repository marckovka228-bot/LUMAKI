# Local build and public CI preparation

Local Windows x64 prerequisites: .NET Framework 4.8, Windows WPF/WinRT metadata used by the build scripts, Microsoft WebView2 Evergreen Runtime. The exact Microsoft.Web.WebView2 SDK redistributable DLLs and notices are included.

1. Verify the source snapshot using SOURCE-MANIFEST.sha256.
2. Review and run `restore-compiler.cmd` to restore the pinned official Microsoft Roslyn 5.13.0 compiler locally. See TOOLCHAIN.md for signature/digest verification; .tools/ is not part of the repository.
3. Build with `cmd /c package.cmd`. Compile isolated QA with `cmd /c qa.cmd`; use the fixture only in a clean local QA directory.
4. Run `cmd /c verify-cloud-disabled.cmd` to validate actual production cloud-off behavior without network. This tests fail-closed config, not live service functionality.
5. Build installer fixture with `cmd /c setup-fixture.cmd`; run only in a fresh temporary directory. Normal Windows install/registry/uninstall and interactive QA require a clean approved Windows desktop/VM, not user data.
6. Verify publisher metadata, exact package payloads and SHA-256. For reproducibility run two builds from fresh source archives restored separately using same pinned toolchain/Windows dependencies; compare browser, installer, portable ZIP and bundle executable hashes. Publish exact corresponding source with binaries only after approved publication.

ci/workflow.example.yml is a **manual workflow draft**, deliberately outside .github/workflows and not active. After owner approval and rights/config review, place it in .github/workflows/build.yml. Pinned upstream checkout/upload actions, read-only repo permissions, two independent fresh source extractions and SHA gate; no signing/deploy step and no secrets. It builds unsigned artifacts with pinned Roslyn, compiles QA and runs no-network proof. Hosted Windows runner dependencies/CI workflow are not tested yet; validate actual CI before claiming it works.

SignPath Foundation application requires compliant open-source project, publicly reviewable source/build workflow, owner approval and acceptance; GitHub Releases alone does not provide trusted EXE signatures. A separately authorized signed release pipeline, verified publisher and trusted metadata rotation, and real signed release update/rollback desktop tests remain required. Do not commit keys or Firebase credentials or bypass security checks.