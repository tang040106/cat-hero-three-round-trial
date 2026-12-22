param(
    [string]$RepoUrl = "https://github.com/tang040106/cat-hero-three-round-trial.git",
    [string]$CdnBase = "https://cdn.jsdelivr.net/gh/tang040106/cat-hero-three-round-trial@gh-pages"
)

$ErrorActionPreference = "Stop"
$projectRoot = Split-Path -Parent $PSScriptRoot
$buildDir = Join-Path $projectRoot "Builds\WebGL"
$tempDir = Join-Path ([System.IO.Path]::GetTempPath()) ("cathero-gh-pages-" + [Guid]::NewGuid().ToString("N"))

if (-not (Test-Path -LiteralPath (Join-Path $buildDir "index.html"))) {
    throw "WebGL build not found: $buildDir"
}

try {
    $cloned = $false
    for ($attempt = 1; $attempt -le 3; $attempt++) {
        if (Test-Path -LiteralPath $tempDir) { Remove-Item -LiteralPath $tempDir -Recurse -Force }
        git -c http.version=HTTP/1.1 clone --depth 1 --branch gh-pages --single-branch $RepoUrl $tempDir
        if ($LASTEXITCODE -eq 0) { $cloned = $true; break }
        Start-Sleep -Seconds 3
    }
    if (-not $cloned) { throw "Failed to clone gh-pages branch from $RepoUrl" }
    Get-ChildItem -LiteralPath $tempDir -Force | Where-Object { $_.Name -ne ".git" } | Remove-Item -Recurse -Force

    robocopy $buildDir $tempDir /E /NFL /NDL /NJH /NJS /R:1 /W:1 | Out-Null
    if ($LASTEXITCODE -ge 8) { throw "Failed to copy WebGL build: robocopy exit $LASTEXITCODE" }

    $indexPath = Join-Path $tempDir "index.html"
    $html = [System.IO.File]::ReadAllText($indexPath)
    $html = $html.Replace('href="TemplateData/style.css"', ('href="' + $CdnBase + '/TemplateData/style.css"'))
    $html = $html.Replace('var buildUrl = "Build";', ('var buildUrl = "' + $CdnBase + '/Build";'))
    [System.IO.File]::WriteAllText($indexPath, $html, (New-Object System.Text.UTF8Encoding($false)))
    [System.IO.File]::WriteAllText((Join-Path $tempDir ".nojekyll"), "", (New-Object System.Text.UTF8Encoding($false)))

    git -C $tempDir add -A
    $changes = git -C $tempDir status --porcelain
    if ($changes) {
        git -C $tempDir commit -m "Update WebGL site"
        git -C $tempDir push origin gh-pages
    } else {
        Write-Output "No gh-pages changes to push."
    }

    $purgeBase = "https://purge.jsdelivr.net/gh/tang040106/cat-hero-three-round-trial@gh-pages/"
    foreach ($path in @("", "index.html", "Build/WebGL.loader.js", "Build/WebGL.framework.js.unityweb", "Build/WebGL.data.unityweb", "Build/WebGL.wasm.unityweb", "TemplateData/style.css")) {
        try { Invoke-RestMethod -Uri ($purgeBase + $path) -TimeoutSec 30 | Out-Null } catch { Write-Warning "jsDelivr purge failed for /$path" }
    }
    Write-Output "GitHub Pages deployment updated."
}
finally {
    if (Test-Path -LiteralPath $tempDir) { Remove-Item -LiteralPath $tempDir -Recurse -Force }
}