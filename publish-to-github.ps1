param(
    [string]$Version = "",
    [string]$Repo = "",
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64",
    [switch]$Draft
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

if (-not $Repo) {
    $origin = git config --get remote.origin.url 2>$null
    if ($origin -match "[:/]([^/]+)/([^/.]+)(\.git)?$") {
        $Repo = "$($matches[1])/$($matches[2])"
    } else {
        $Repo = "quinc/decksim"
    }
}

if (-not $Version) {
    $Version = "v0.1.0-" + (Get-Date -Format "yyyyMMddHHmmss")
}

if (-not $env:GH_TOKEN) {
    throw "GH_TOKEN environment variable is required to publish."
}

$publishRoot = Join-Path $PSScriptRoot "artifacts"
New-Item -ItemType Directory -Force -Path $publishRoot | Out-Null
$publishDir = Join-Path $publishRoot "publish"
New-Item -ItemType Directory -Force -Path $publishDir | Out-Null

Write-Host "Building DeckSim ($Configuration, $Runtime)..." -ForegroundColor Cyan
dotnet publish ".\DeckSim\DeckSim.csproj" `
    -c $Configuration -r $Runtime `
    /p:PublishSingleFile=true `
    /p:SelfContained=true `
    /p:IncludeAllContentForSelfExtract=true `
    /p:PublishTrimmed=false `
    /p:EnableCompressionInSingleFile=true `
    -o $publishDir

$sourceExe = Join-Path $publishDir "DeckSim.exe"
if (-not (Test-Path $sourceExe)) {
    throw "Publish output not found at $sourceExe"
}

$installerPath = Join-Path $publishRoot "decksim_installer.exe"
Copy-Item $sourceExe $installerPath -Force
Write-Host "Installer ready at $installerPath"

Write-Host "Creating GitHub release $Version for $Repo" -ForegroundColor Cyan
$releaseBody = @{
    tag_name   = $Version
    name       = "DeckSim $Version"
    body       = "Automated build for DeckSim."
    draft      = [bool]$Draft
    prerelease = $true
}

$headers = @{
    "Authorization" = "Bearer $($env:GH_TOKEN)"
    "User-Agent"    = "DeckSim-Publisher"
    "Accept"        = "application/vnd.github+json"
}

$releaseResponse = Invoke-RestMethod -Method Post -Uri "https://api.github.com/repos/$Repo/releases" `
    -Headers $headers -Body ($releaseBody | ConvertTo-Json)

$uploadUrl = $releaseResponse.upload_url -replace "{\?name,label}", "?name=$(Split-Path $installerPath -Leaf)"

Write-Host "Uploading asset..." -ForegroundColor Cyan
Invoke-RestMethod -Method Post -Uri $uploadUrl `
    -Headers ($headers + @{"Content-Type"="application/octet-stream"}) `
    -InFile $installerPath

Write-Host "Release created and installer uploaded." -ForegroundColor Green
