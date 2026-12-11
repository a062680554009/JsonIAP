# Verification plan

## Current evidence

The package manifest and three assembly definitions were parsed as JSON. Runtime assembly references, editor-only assembly configuration, and example catalog structure were checked. The test sources contain 18 declared NUnit cases. These are structural checks, not executed C# tests.

Unity is required to validate compilation and runtime behavior. No Unity test results or device test results are available yet.

## Local execution

See [Windows test runner](../Tools~/README.md). Execute once without IAP, then with -IncludeIap. Keep both XML reports. Record the editor and resolved purchasing package versions.

## Release gates

- Core Edit Mode test report passes, including all 18 cases.
- Optional IAP bridge compiles against IAP 5.4.0.
- Integration verifies cancellation, disconnection, pending order replay, confirmation failures, and purchase history behavior in sandbox.
- App-specific durable, idempotent fulfillment and verification are implemented and reviewed.
- License scope is reviewed; legacy image is excluded from any distribution unless separately authorized.

No stable release should be claimed until the applicable checks are complete.
