param(
    [Parameter(Mandatory)][string]$Bundle
)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$java = Join-Path $root '.sdk/java17-compatible/bin/java.exe'
$sdk = Join-Path $PSScriptRoot 'tools/dotnet/packs/Microsoft.Android.Sdk.Windows'
$bundletool = Get-ChildItem -LiteralPath $sdk -Filter bundletool.jar -Recurse |
    Sort-Object LastWriteTime -Descending | Select-Object -First 1
if (!$bundletool) { throw 'bundletool bulunamadı.' }
$directory = Split-Path (Resolve-Path -LiteralPath $Bundle) -Parent
& $java -jar $bundletool.FullName validate "--bundle=$Bundle" |
    Set-Content -LiteralPath (Join-Path $directory 'bundle-validation.txt') -Encoding utf8
if ($LASTEXITCODE) { throw 'AAB yapısı doğrulanamadı.' }
$manifestPath = Join-Path $directory 'manifest.xml'
& $java -jar $bundletool.FullName dump manifest "--bundle=$Bundle" --module=base |
    Set-Content -LiteralPath $manifestPath -Encoding utf8
if ($LASTEXITCODE) { throw 'AAB manifesti okunamadı.' }
[xml]$manifest = Get-Content -LiteralPath $manifestPath -Raw
$android = 'http://schemas.android.com/apk/res/android'
$targetApi = [int]$manifest.manifest.'uses-sdk'.GetAttribute('targetSdkVersion', $android)
$minimumApi = [int]$manifest.manifest.'uses-sdk'.GetAttribute('minSdkVersion', $android)
$installPermission = [bool]($manifest.manifest.'uses-permission' |
    Where-Object { $_.GetAttribute('name', $android) -eq 'android.permission.REQUEST_INSTALL_PACKAGES' })
& python (Join-Path $PSScriptRoot 'Inspect-Bundle.py') $Bundle
if ($LASTEXITCODE) { throw 'Yerel kütüphane kontrolü tamamlanamadı.' }
$native = Get-Content -LiteralPath (Join-Path $directory 'native-alignment.json') -Raw | ConvertFrom-Json
$signatureOutput = & (Join-Path (Split-Path $java) 'jarsigner.exe') -verify $Bundle 2>&1
$signed = $LASTEXITCODE -eq 0 -and [bool]($signatureOutput -match 'jar verified')
$passed = $targetApi -ge 36 -and $minimumApi -ge 24 -and !$installPermission -and $signed -and
    $native.all_64bit_libraries_aligned -and $native.all_64bit_libraries_relro_safe
[ordered]@{
    version = $manifest.manifest.GetAttribute('versionName', $android)
    versionCode = $manifest.manifest.GetAttribute('versionCode', $android)
    package = $manifest.manifest.package
    targetApi = $targetApi
    minimumApi = $minimumApi
    signed = $signed
    bundletoolValidation = $true
    installPackagesPermission = $installPermission
    native16kbAligned = $native.all_64bit_libraries_aligned
    native16kbRelroSafe = $native.all_64bit_libraries_relro_safe
    technicalPrechecksPassed = $passed
    playConsoleAcceptance = 'Bekliyor'
    sha256 = (Get-FileHash -LiteralPath $Bundle -Algorithm SHA256).Hash
} | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $directory 'yayin-durumu.json') -Encoding utf8
if (!$passed) { throw 'Paket teknik yayın ön kontrollerini geçemedi. yayin-durumu.json dosyasına bakın.' }
Write-Output 'İmza, AAB yapısı, hedef API, izin, 64 bit ELF ve RELRO kontrolleri geçti.'
