param(
    [string]$UnityEditor,
    [switch]$IncludeIap,
    [switch]$VerifyPublishedGit,
    [string]$GitRevision
)
$ErrorActionPreference = 'Stop'
if ($VerifyPublishedGit -and $IncludeIap) { throw 'Run published Git verification separately from local IAP compilation.' }
$publishedUrl = 'https://github.com/a062680554009/JsonIAP.git#v0.2.0-alpha.1'
$publishedCommit = 'b529dd57c4d25519ab352710de5e9574f6db0abe'
if ($GitRevision) {
    if (-not $VerifyPublishedGit -or $GitRevision -notmatch '^[0-9a-fA-F]{40}
if (-not $UnityEditor) {
    $hub = Join-Path $env:ProgramFiles 'Unity\Hub\Editor'
    if (-not (Test-Path $hub)) { throw 'Unity Hub editor folder not found. Pass -UnityEditor with the full path to Unity.exe.' }
    $editors = @(Get-ChildItem $hub -Directory | Where-Object { $_.Name -match '^(2022\.3|6000\.)' } | Sort-Object Name -Descending | ForEach-Object { Join-Path $_.FullName 'Editor\Unity.exe' } | Where-Object { Test-Path $_ })
    if ($editors.Count -eq 0) { throw 'Install Unity 2022.3 LTS or Unity 6, or specify -UnityEditor.' }
    $UnityEditor = $editors[0]
}
$UnityEditor = (Resolve-Path $UnityEditor).Path
$version = Split-Path (Split-Path (Split-Path $UnityEditor -Parent) -Parent) -Leaf
$work = Join-Path ([System.IO.Path]::GetTempPath()) ('JsonIAP-Test-' + [guid]::NewGuid().ToString('N'))
$project = Join-Path $work 'Project'
$reports = Join-Path $work 'Reports'
New-Item -ItemType Directory -Path $project,$reports | Out-Null

function Invoke-Unity([string[]]$Arguments) {
    # Windows paths cannot contain quotes; quote all arguments to preserve spaces.
    $quoted = ($Arguments | ForEach-Object { '"' + $_ + '"' }) -join ' '
    $proc = Start-Process -FilePath $UnityEditor -ArgumentList $quoted -Wait -PassThru
    return $proc.ExitCode
}

Write-Host "Unity editor: $UnityEditor"
Write-Host "Test project: $project"
Write-Host "Reports: $reports"
$createLog = Join-Path $reports 'create-project.log'
$exit = Invoke-Unity -Arguments @('-batchmode','-nographics','-quit','-createProject',$project,'-logFile',$createLog)
if ($exit -ne 0) { throw "Unity project creation failed ($exit). See $createLog" }

$packages = Join-Path $project 'Packages'
$manifestPath = Join-Path $packages 'manifest.json'
$package = Join-Path $packages 'com.jsoniap.catalog'
if (-not $VerifyPublishedGit) {
New-Item -ItemType Directory -Path $package | Out-Null
foreach ($name in @('Runtime','Editor','Tests','Samples~','Documentation~','package.json','README.md','LICENSE','CHANGELOG.md','SECURITY.md','CONTRIBUTING.md')) {
    Copy-Item -LiteralPath (Join-Path $repo $name) -Destination $package -Recurse
}
}
$manifest = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
if ($VerifyPublishedGit) {
    $manifest.dependencies | Add-Member -NotePropertyName 'com.jsoniap.catalog' -NotePropertyValue $publishedUrl -Force
    Write-Host "Testing pinned Git package: $publishedUrl"
}
if (-not $manifest.dependencies.'com.unity.test-framework') {
    $manifest.dependencies | Add-Member -NotePropertyName 'com.unity.test-framework' -NotePropertyValue '1.1.33' -Force
}
$testables = @($manifest.testables | Where-Object { $_ }) + 'com.jsoniap.catalog'
$manifest | Add-Member -NotePropertyName 'testables' -NotePropertyValue ([string[]]@($testables | Select-Object -Unique)) -Force
if ($IncludeIap) {
    $manifest.dependencies | Add-Member -NotePropertyName 'com.unity.purchasing' -NotePropertyValue '5.4.0' -Force
    $sampleDir = Join-Path $project 'Assets\JsonIAPBridge'
    New-Item -ItemType Directory -Path $sampleDir -Force | Out-Null
    Copy-Item -LiteralPath (Join-Path $repo 'Samples~\Unity IAP Bridge\JsonIapStoreExample.cs') -Destination $sampleDir
}
# Write without BOM for Unity's package parser.
[System.IO.File]::WriteAllText($manifestPath, ($manifest | ConvertTo-Json -Depth 30), (New-Object System.Text.UTF8Encoding($false)))

if ($VerifyPublishedGit) {
    # Resolve and compile packages in a separate editor session before test discovery.
    $resolveLog = Join-Path $reports 'resolve-packages.log'
    Copy-Item -LiteralPath $manifestPath -Destination $reports
    Write-Host 'Resolving Git package and compiling before test discovery...'
    $resolveExit = Invoke-Unity -Arguments @('-batchmode','-nographics','-quit','-projectPath',$project,'-logFile',$resolveLog)
    $lockPath = Join-Path $packages 'packages-lock.json'
    if (Test-Path $lockPath) { Copy-Item -LiteralPath $lockPath -Destination $reports }
    if ($resolveExit -ne 0) { throw "Package import failed ($resolveExit). Check $resolveLog" }
    if (-not (Test-Path $lockPath)) { throw "Package lock missing. Check $resolveLog" }
    $lock = Get-Content -LiteralPath $lockPath -Raw | ConvertFrom-Json
    $resolved = $lock.dependencies.'com.jsoniap.catalog'
    if (-not $resolved -or $resolved.source -ne 'git' -or $resolved.hash -ne $publishedCommit) {
        throw "Git package resolution failed or wrong commit: source=$($resolved.source) hash=$($resolved.hash). Check $resolveLog"
    }
    Write-Host "PASS: Git source verified at $publishedCommit"
    $currentManifest = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
    if (@($currentManifest.testables) -notcontains 'com.jsoniap.catalog') {
        throw 'Package testables entry missing after import.'
    }
    $assemblies = Join-Path $project 'Library\ScriptAssemblies'
    foreach ($dll in @('JsonIAP.Runtime.dll','JsonIAP.Tests.dll')) {
        $compiled = Test-Path (Join-Path $assemblies $dll)
        Write-Host "$dll compiled: $compiled"
    }
}
$results = Join-Path $reports 'results.xml'
$log = Join-Path $reports 'unity-tests.log'
$exit = Invoke-Unity -Arguments @('-batchmode','-nographics','-projectPath',$project,'-runTests','-testPlatform','EditMode','-testFilter','JsonIAP.Tests','-testResults',$results,'-logFile',$log)
if (-not (Test-Path $results)) { throw "No test XML was produced (exit $exit). Check compilation, package resolution and licensing in $log" }
[xml]$xml = Get-Content -LiteralPath $results -Raw
$run = $xml.'test-run'
if (-not $run) { throw "Missing NUnit test-run node in $results" }
$passed = [int]$run.passed
$failed = [int]$run.failed
$total = [int]$run.total
Write-Host "Tests: total=$total passed=$passed failed=$failed; Unity exit=$exit"
Write-Host "Reports retained at $reports"
if ($exit -ne 0 -or $total -lt 18 -or $failed -ne 0 -or $passed -ne $total) {
    if ($total -eq 0) { throw "No tests discovered. Inspect $log and, for Git mode, resolve-packages.log and packages-lock.json in $reports. Do not treat this as a pass." }
    throw 'Tests did not meet the pass gate (all tests must pass, minimum 18).'
}
Write-Host 'PASS: JsonIAP Edit Mode tests. No real purchase was attempted.'
) { throw 'Pass -VerifyPublishedGit with a full 40-character commit SHA.' }
    $publishedCommit = $GitRevision.ToLowerInvariant()
    $publishedUrl = 'https://github.com/a062680554009/JsonIAP.git#' + $publishedCommit
}
$repo = Split-Path -Parent $PSScriptRoot
if (-not $UnityEditor) {
    $hub = Join-Path $env:ProgramFiles 'Unity\Hub\Editor'
    if (-not (Test-Path $hub)) { throw 'Unity Hub editor folder not found. Pass -UnityEditor with the full path to Unity.exe.' }
    $editors = @(Get-ChildItem $hub -Directory | Where-Object { $_.Name -match '^(2022\.3|6000\.)' } | Sort-Object Name -Descending | ForEach-Object { Join-Path $_.FullName 'Editor\Unity.exe' } | Where-Object { Test-Path $_ })
    if ($editors.Count -eq 0) { throw 'Install Unity 2022.3 LTS or Unity 6, or specify -UnityEditor.' }
    $UnityEditor = $editors[0]
}
$UnityEditor = (Resolve-Path $UnityEditor).Path
$version = Split-Path (Split-Path (Split-Path $UnityEditor -Parent) -Parent) -Leaf
$work = Join-Path ([System.IO.Path]::GetTempPath()) ('JsonIAP-Test-' + [guid]::NewGuid().ToString('N'))
$project = Join-Path $work 'Project'
$reports = Join-Path $work 'Reports'
New-Item -ItemType Directory -Path $project,$reports | Out-Null

function Invoke-Unity([string[]]$Arguments) {
    # Windows paths cannot contain quotes; quote all arguments to preserve spaces.
    $quoted = ($Arguments | ForEach-Object { '"' + $_ + '"' }) -join ' '
    $proc = Start-Process -FilePath $UnityEditor -ArgumentList $quoted -Wait -PassThru
    return $proc.ExitCode
}

Write-Host "Unity editor: $UnityEditor"
Write-Host "Test project: $project"
Write-Host "Reports: $reports"
$createLog = Join-Path $reports 'create-project.log'
$exit = Invoke-Unity -Arguments @('-batchmode','-nographics','-quit','-createProject',$project,'-logFile',$createLog)
if ($exit -ne 0) { throw "Unity project creation failed ($exit). See $createLog" }

$packages = Join-Path $project 'Packages'
$manifestPath = Join-Path $packages 'manifest.json'
$package = Join-Path $packages 'com.jsoniap.catalog'
if (-not $VerifyPublishedGit) {
New-Item -ItemType Directory -Path $package | Out-Null
foreach ($name in @('Runtime','Editor','Tests','Samples~','Documentation~','package.json','README.md','LICENSE','CHANGELOG.md','SECURITY.md','CONTRIBUTING.md')) {
    Copy-Item -LiteralPath (Join-Path $repo $name) -Destination $package -Recurse
}
}
$manifest = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
if ($VerifyPublishedGit) {
    $manifest.dependencies | Add-Member -NotePropertyName 'com.jsoniap.catalog' -NotePropertyValue $publishedUrl -Force
    Write-Host "Testing published Git package: $publishedUrl"
}
if (-not $manifest.dependencies.'com.unity.test-framework') {
    $manifest.dependencies | Add-Member -NotePropertyName 'com.unity.test-framework' -NotePropertyValue '1.1.33' -Force
}
$testables = @($manifest.testables | Where-Object { $_ }) + 'com.jsoniap.catalog'
$manifest | Add-Member -NotePropertyName 'testables' -NotePropertyValue ([string[]]@($testables | Select-Object -Unique)) -Force
if ($IncludeIap) {
    $manifest.dependencies | Add-Member -NotePropertyName 'com.unity.purchasing' -NotePropertyValue '5.4.0' -Force
    $sampleDir = Join-Path $project 'Assets\JsonIAPBridge'
    New-Item -ItemType Directory -Path $sampleDir -Force | Out-Null
    Copy-Item -LiteralPath (Join-Path $repo 'Samples~\Unity IAP Bridge\JsonIapStoreExample.cs') -Destination $sampleDir
}
# Write without BOM for Unity's package parser.
[System.IO.File]::WriteAllText($manifestPath, ($manifest | ConvertTo-Json -Depth 30), (New-Object System.Text.UTF8Encoding($false)))

if ($VerifyPublishedGit) {
    # Resolve and compile packages in a separate editor session before test discovery.
    $resolveLog = Join-Path $reports 'resolve-packages.log'
    Copy-Item -LiteralPath $manifestPath -Destination $reports
    Write-Host 'Resolving Git package and compiling before test discovery...'
    $resolveExit = Invoke-Unity -Arguments @('-batchmode','-nographics','-quit','-projectPath',$project,'-logFile',$resolveLog)
    $lockPath = Join-Path $packages 'packages-lock.json'
    if (Test-Path $lockPath) { Copy-Item -LiteralPath $lockPath -Destination $reports }
    if ($resolveExit -ne 0) { throw "Package import failed ($resolveExit). Check $resolveLog" }
    if (-not (Test-Path $lockPath)) { throw "Package lock missing. Check $resolveLog" }
    $lock = Get-Content -LiteralPath $lockPath -Raw | ConvertFrom-Json
    $resolved = $lock.dependencies.'com.jsoniap.catalog'
    if (-not $resolved -or $resolved.source -ne 'git' -or $resolved.hash -ne $publishedCommit) {
        throw "Git package resolution failed or wrong commit: source=$($resolved.source) hash=$($resolved.hash). Check $resolveLog"
    }
    Write-Host "PASS: Git source verified at $publishedCommit"
    $currentManifest = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
    if (@($currentManifest.testables) -notcontains 'com.jsoniap.catalog') {
        throw 'Package testables entry missing after import.'
    }
    $assemblies = Join-Path $project 'Library\ScriptAssemblies'
    foreach ($dll in @('JsonIAP.Runtime.dll','JsonIAP.Tests.dll')) {
        $compiled = Test-Path (Join-Path $assemblies $dll)
        Write-Host "$dll compiled: $compiled"
    }
}
$results = Join-Path $reports 'results.xml'
$log = Join-Path $reports 'unity-tests.log'
$exit = Invoke-Unity -Arguments @('-batchmode','-nographics','-projectPath',$project,'-runTests','-testPlatform','EditMode','-testFilter','JsonIAP.Tests','-testResults',$results,'-logFile',$log)
if (-not (Test-Path $results)) { throw "No test XML was produced (exit $exit). Check compilation, package resolution and licensing in $log" }
[xml]$xml = Get-Content -LiteralPath $results -Raw
$run = $xml.'test-run'
if (-not $run) { throw "Missing NUnit test-run node in $results" }
$passed = [int]$run.passed
$failed = [int]$run.failed
$total = [int]$run.total
Write-Host "Tests: total=$total passed=$passed failed=$failed; Unity exit=$exit"
Write-Host "Reports retained at $reports"
if ($exit -ne 0 -or $total -lt 18 -or $failed -ne 0 -or $passed -ne $total) {
    if ($total -eq 0) { throw "No tests discovered. Inspect $log and, for Git mode, resolve-packages.log and packages-lock.json in $reports. Do not treat this as a pass." }
    throw 'Tests did not meet the pass gate (all tests must pass, minimum 18).'
}
Write-Host 'PASS: JsonIAP Edit Mode tests. No real purchase was attempted.'
