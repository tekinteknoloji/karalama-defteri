param(
    [string]$Version = '0.8.0',
    [int]$VersionCode = 76,
    [string]$OutputDirectory,
    [string]$BuildLogDirectory
)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$localSdk = Join-Path $root '.sdk'
$jdk = Join-Path $localSdk 'java17-compatible'
$certificate = Join-Path $root 'secrets/android-release.p12'
$protectedPassword = Join-Path $root 'secrets/android-release-password.dpapi'
$output = if ($OutputDirectory) { $OutputDirectory } else { Join-Path $PSScriptRoot "artifacts/$Version" }
$logDirectory = if ($BuildLogDirectory) { $BuildLogDirectory } else { Join-Path $PSScriptRoot 'logs' }
New-Item -ItemType Directory -Force -Path $output, $logDirectory | Out-Null
if (!(Test-Path -LiteralPath $certificate) -or !(Test-Path -LiteralPath $protectedPassword)) {
    throw 'Mevcut yayın anahtarı veya şifreli parola kaydı eksik.'
}
$playSdk = Join-Path $PSScriptRoot 'tools/dotnet/dotnet.exe'
if (!(Test-Path -LiteralPath $playSdk)) {
    throw 'Google Play için .NET 10 SDK play/tools/dotnet altında bulunamadı.'
}
& (Join-Path $PSScriptRoot 'Prepare-SqlCipher.ps1')
$env:DOTNET_CLI_HOME = Join-Path $PSScriptRoot 'tools/cli-home'
$env:NUGET_PACKAGES = Join-Path $root '.nuget'
Add-Type -AssemblyName System.Security.Cryptography.ProtectedData
$secret = [Security.Cryptography.ProtectedData]::Unprotect(
    [IO.File]::ReadAllBytes($protectedPassword), $null,
    [Security.Cryptography.DataProtectionScope]::CurrentUser)
try {
    $env:KARALAMA_PLAY_SIGNING_PASSWORD = [Convert]::ToBase64String($secret)
    $options = @(
        'publish', (Join-Path $root 'src/KaralamaDefteri.Mobile/KaralamaDefteri.Mobile.csproj'),
        '-c', 'Release', '-m:1', '-nr:false',
        '-p:GooglePlayBuild=true', '-p:UseSharedCompilation=false',
        '-p:AndroidManifest=../../play/AndroidManifest.xml',
        "-p:ApplicationDisplayVersion=$Version", "-p:ApplicationVersion=$VersionCode",
        '-p:AndroidKeyStore=true', "-p:AndroidSigningKeyStore=$certificate",
        '-p:AndroidSigningKeyAlias=karalama',
        '-p:AndroidSigningStorePass=env:KARALAMA_PLAY_SIGNING_PASSWORD',
        '-p:AndroidSigningKeyPass=env:KARALAMA_PLAY_SIGNING_PASSWORD',
        '-p:NuGetAudit=false', '-o', $output
    )
    & $playSdk @options 2>&1 |
        Tee-Object -FilePath (Join-Path $logDirectory "$Version-build.log")
    if ($LASTEXITCODE) { throw 'Google Play AAB derlenemedi.' }
    $bundle = Join-Path $output 'com.tekinteknoloji.karalamadefteri-Signed.aab'
    if (!(Test-Path -LiteralPath $bundle)) { throw 'İmzalı AAB bulunamadı.' }
    $destination = Join-Path $output "KaralamaDefteri-$Version-Signed.aab"
    Copy-Item -LiteralPath $bundle -Destination $destination -Force
    $verification = & "$jdk/bin/jarsigner.exe" -verify $destination 2>&1
    if ($LASTEXITCODE -or !($verification -match 'jar verified')) {
        throw 'AAB imzası doğrulanamadı.'
    }
    $hash = (Get-FileHash -LiteralPath $destination -Algorithm SHA256).Hash
    "$hash  $(Split-Path $destination -Leaf)" |
        Set-Content -LiteralPath (Join-Path $output 'SHA256SUMS') -Encoding ascii
    & (Join-Path $PSScriptRoot 'Verify-Play.ps1') -Bundle $destination
    foreach ($license in 'SQLCIPHER-LICENSE.md', 'OPENSSL-LICENSE.txt') {
        Copy-Item -LiteralPath (Join-Path $PSScriptRoot $license) -Destination $output -Force
    }
    Write-Output "Dahili test için imzalı paket hazır: $destination"
}
finally {
    Remove-Item Env:KARALAMA_PLAY_SIGNING_PASSWORD -ErrorAction SilentlyContinue
    [Security.Cryptography.CryptographicOperations]::ZeroMemory($secret)
}
