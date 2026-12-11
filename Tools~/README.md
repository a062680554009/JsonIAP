# Local Unity test runner (Windows)

Prerequisites: Unity Hub with an activated Unity 2022.3 LTS or Unity 6 editor, Git, network access for Unity package resolution. No store accounts are required for the core tests.

From the cloned preview repository, in PowerShell:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\Tools~\Run-UnityTests.ps1
```

To also compile the optional Unity IAP bridge with the selected Unity editor:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\Tools~\Run-UnityTests.ps1 -IncludeIap
```

The script creates a fresh project under your temporary directory and copies the package into it without the legacy image. It never edits an existing Unity project. The optional bridge uses IAP 5.4.0; if package resolution fails, inspect the log and verify editor support. Supply -UnityEditor "C:\path\to\Unity.exe" if the automatically selected editor is unsuitable.

The script retains the project, XML and logs; paths are printed on screen. A pass requires at least 18 tests, no failed or skipped cases, and a successful editor exit. The optional bridge is compiled, not exercised against a store. No live purchases are performed. Delete the temporary project manually after reviewing the results.

The maintainer reported two successful runs on Windows with Unity 6000.5.4f1 on 2026-12-11 (18/18 tests each). Raw reports have not been independently inspected. If it fails, share the final console message and relevant log excerpts, with any credentials or personal data removed.

## Verify the published alpha.1 Git tag

From the updated development checkout, run:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\Tools~\Run-UnityTests.ps1 -VerifyPublishedGit
```

This creates a separate test project and installs the published package through Unity's Git dependency mechanism instead of embedding the local source. It checks the resolved Git commit and retains the package lock alongside the test XML. This mode has not yet been run. Do not combine it with -IncludeIap.

### Git discovery troubleshooting

The first maintainer run returned zero discovered tests, exit 0. The verification mode now imports packages in a separate Unity session, checks the pinned Git lock before running tests, prints assembly presence and preserves resolution diagnostics. This is a proposed fix; the updated mode has not yet been executed.

### Test a corrected Git candidate

The alpha.1 tag lacks asset metadata and the maintainer's Git import resolved the commit but discovered no tests. Do not repeat the alpha.1 test expecting it to pass. To test a corrected development commit, use -VerifyPublishedGit -GitRevision followed by its full SHA. This verifies the candidate rather than moving the published tag.
