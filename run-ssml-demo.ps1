Param(
    [string]$SavePath = ""
)

$proj = Join-Path $PSScriptRoot 'OSCVRCWiz'
Write-Host "Building project..."

dotnet build "$proj\OSCVRCWiz.csproj" -c Debug

$exe = Join-Path $PSScriptRoot 'OSCVRCWiz\bin\Debug\net6.0-windows10.0.22000.0\TTSVoiceWizard.exe'
if (!(Test-Path $exe)) {
    Write-Error "Executable not found: $exe"
    exit 1
}

$args = @('--ssml-demo')
if ($SavePath -ne "") {
    $args += '--ssml-save'
    $args += $SavePath
}

Write-Host "Running demo..."
& $exe @args
Write-Host "Done."
