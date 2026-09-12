# Compiles the project headlessly with the editor version pinned in ProjectSettings/ProjectVersion.txt
# and fails if any C# errors are reported. Unity must not already have the project open.
#
#   .\tools\compile-check.ps1              # compile only
#   .\tools\compile-check.ps1 -RunTests    # compile + EditMode tests (results in Logs/editmode-results.xml)

param(
    [switch]$RunTests,
    [string]$HubEditorRoot = "C:\Program Files\Unity\Hub\Editor"
)

$ErrorActionPreference = "Stop"
$projectPath = Split-Path -Parent $PSScriptRoot

$versionLine = Get-Content (Join-Path $projectPath "ProjectSettings\ProjectVersion.txt") | Where-Object { $_ -match "^m_EditorVersion:" }
$version = ($versionLine -split ":\s*")[1].Trim()
$unity = Join-Path $HubEditorRoot "$version\Editor\Unity.exe"
if (-not (Test-Path $unity)) { throw "Unity $version not found at $unity" }

$logDir = Join-Path $projectPath "Logs"
New-Item -ItemType Directory -Force $logDir | Out-Null
$log = Join-Path $logDir "compile-check.log"

$args = @("-batchmode", "-nographics", "-projectPath", $projectPath, "-logFile", $log)
if ($RunTests) {
    $args += @("-runTests", "-testPlatform", "EditMode", "-testResults", (Join-Path $logDir "editmode-results.xml"))
} else {
    $args += "-quit"
}

Write-Host "Unity $version -> $log"
$proc = Start-Process -FilePath $unity -ArgumentList $args -Wait -PassThru -NoNewWindow

$errors = Select-String -Path $log -Pattern "error CS\d+" | ForEach-Object { $_.Line.Trim() } | Sort-Object -Unique
if ($errors) {
    $errors | ForEach-Object { Write-Host $_ -ForegroundColor Red }
    exit 1
}

if ($RunTests) {
    $results = Join-Path $logDir "editmode-results.xml"
    if (-not (Test-Path $results)) { throw "No test results written; see $log" }
    [xml]$xml = Get-Content $results
    $run = $xml."test-run"
    Write-Host "Tests: $($run.passed) passed, $($run.failed) failed, $($run.skipped) skipped"
    if ([int]$run.failed -gt 0) {
        $xml.SelectNodes("//test-case[@result='Failed']") | ForEach-Object {
            Write-Host "FAILED $($_.fullname)" -ForegroundColor Red
            Write-Host "  $($_.failure.message.'#cdata-section')"
        }
        exit 1
    }
} elseif ($proc.ExitCode -ne 0) {
    Write-Host "Unity exited with code $($proc.ExitCode); see $log" -ForegroundColor Red
    exit $proc.ExitCode
}

Write-Host "OK" -ForegroundColor Green
