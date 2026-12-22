param(
    [string]$RepoUrl = "https://github.com/tang040106/cat-hero-three-round-trial.git"
)

$ErrorActionPreference = "Stop"
$projectRoot = Split-Path -Parent $PSScriptRoot
$buildDir = Join-Path $projectRoot "Builds\WebGL"
$tempDir = Join-Path ([System.IO.Path]::GetTempPath()) ("cathero-gh-pages-" + [Guid]::NewGuid().ToString("N"))

if (-not (Test-Path -LiteralPath (Join-Path $buildDir "index.html"))) {
    throw "WebGL build not found: $buildDir"
}

if ($RepoUrl -notmatch '^https://github\.com/([^/]+/[^/.]+)(?:\.git)?$') {
    throw "RepoUrl must look like https://github.com/<owner>/<repo>.git"
}
$repoSlug = $Matches[1]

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
    [System.IO.File]::WriteAllText((Join-Path $tempDir ".nojekyll"), "", (New-Object System.Text.UTF8Encoding($false)))

    git -C $tempDir add -A
    if (git -C $tempDir status --porcelain) {
        git -C $tempDir commit -m "Update WebGL build"
        git -C $tempDir push origin gh-pages
        if ($LASTEXITCODE -ne 0) { throw "Failed to push gh-pages build commit" }
    }
    $buildCommit = (git -C $tempDir rev-parse HEAD).Trim()
    $cdnBase = "https://cdn.jsdelivr.net/gh/$repoSlug@$buildCommit"

    $indexPath = Join-Path $tempDir "index.html"
    $html = [System.IO.File]::ReadAllText($indexPath)
    $html = $html.Replace('href="TemplateData/style.css"', ('href="' + $cdnBase + '/TemplateData/style.css"'))
    $html = $html.Replace('var buildUrl = "Build";', ('var buildUrl = "' + $cdnBase + '/Build";'))
    [System.IO.File]::WriteAllText($indexPath, $html, (New-Object System.Text.UTF8Encoding($false)))

    git -C $tempDir add index.html
    if (git -C $tempDir status --porcelain) {
        git -C $tempDir commit -m "Pin jsDelivr assets to immutable build commit"
        git -C $tempDir push origin gh-pages
        if ($LASTEXITCODE -ne 0) { throw "Failed to push gh-pages entry commit" }
    }

    Write-Output "GitHub Pages deployment updated."
    Write-Output "Build commit: $buildCommit"
    Write-Output "Public page: https://$($repoSlug.Split('/')[0]).github.io/$($repoSlug.Split('/')[1])/"
}
finally {
    if (Test-Path -LiteralPath $tempDir) { Remove-Item -LiteralPath $tempDir -Recurse -Force }
}