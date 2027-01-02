$ErrorActionPreference = 'Stop'
$version = '4.12.0'
$archive = Join-Path $PSScriptRoot "tools/sqlcipher-$version.aar"
$expectedHash = 'EA42D3A4B0018DA795E637B869D06D0B91F1A9151BA74A192903517C4F443DAC'
if (!(Test-Path -LiteralPath $archive)) {
    New-Item -ItemType Directory -Force -Path (Split-Path $archive) | Out-Null
    Invoke-WebRequest "https://repo.maven.apache.org/maven2/net/zetetic/sqlcipher-android/$version/sqlcipher-android-$version.aar" -OutFile $archive
}
if ((Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash -ne $expectedHash) {
    throw "Beklenmeyen SQLCipher arşiv özeti: $archive"
}

# Keep the library name expected by SQLitePCLRaw's existing e_sqlcipher provider.
$zip = [IO.Compression.ZipFile]::OpenRead($archive)
try {
    $root = Join-Path $PSScriptRoot 'tools/sqlcipher'
    New-Item -ItemType Directory -Force -Path $root | Out-Null
    [IO.Compression.ZipFileExtensions]::ExtractToFile(
        $zip.GetEntry('classes.jar'), (Join-Path $root 'sqlcipher-jni.jar'), $true)
    foreach ($abi in 'arm64-v8a', 'x86_64') {
        $directory = Join-Path $root $abi
        New-Item -ItemType Directory -Force -Path $directory | Out-Null
        $entry = $zip.GetEntry("jni/$abi/libsqlcipher.so")
        [IO.Compression.ZipFileExtensions]::ExtractToFile($entry, (Join-Path $directory 'libe_sqlcipher.so'), $true)
    }
}
finally {
    $zip.Dispose()
}
