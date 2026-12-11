# Verification plan

## Current evidence

The package manifest and three assembly definitions were parsed as JSON. Runtime assembly references, editor-only assembly configuration, and example catalog structure were checked. The test sources contain 18 declared NUnit cases. These are structural checks, not executed C# tests.

## Maintainer-reported local execution — 2026-12-11

| Configuration | Editor | Passed | Failed | Exit |
| --- | --- | ---: | ---: | ---: |
| Core only | 6000.5.4f1 | 18 | 0 | 0 |
| Core + optional IAP bridge (5.4.0 requested) | 6000.5.4f1 | 18 | 0 | 0 |

Evidence: maintainer-provided screenshots of the Windows PowerShell runner output. This is not CI output; the XML reports, resolved package lock and editor logs have not been independently inspected. Both runs execute the same 18 cases; the second additionally imports the optional bridge for compilation. No store transaction, device, Git URL installation or Unity 2022.3 test was performed.

## Local execution

See [Windows test runner](../Tools~/README.md). Execute once without IAP, then with -IncludeIap. Keep both XML reports. Record the editor and resolved purchasing package versions.

## Release gates

- Core Edit Mode test report passes, including all 18 cases.
- Optional IAP bridge compiles against IAP 5.4.0.
- Integration verifies cancellation, disconnection, pending order replay, confirmation failures, and purchase history behavior in sandbox.
- App-specific durable, idempotent fulfillment and verification are implemented and reviewed.
- License scope is reviewed; legacy image is excluded from any distribution unless separately authorized.

No stable release should be claimed until the applicable checks are complete.

## Alpha.2 development checks (pending)

Run the new Git verification mode against the published alpha.1 tag. Separately compile and manually exercise the Catalog Playground sample in an isolated editor project. These checks are not covered by the previous 18/18 reports.

The first published-tag verification attempt reported zero discovered tests and exit code 0. It failed the minimum test count gate; Git resolution was not checked by that run. The updated runner separates package resolution from test discovery and retains diagnostic files. Retest pending.

## Git import diagnosis

The second maintainer run verified the alpha.1 Git commit but neither JsonIAP.Runtime.dll nor JsonIAP.Tests.dll was present; zero tests were discovered. The repository lacked Unity asset metadata, a known cause of ignored assets in immutable Git packages. Alpha.2 adds persistent .meta files for package code, assembly definitions, relevant directories, samples and package documentation. The original alpha.1 tag is unchanged. Test the corrected candidate by pinning a full commit SHA; this fix is not verified until Unity discovers and passes all tests.
