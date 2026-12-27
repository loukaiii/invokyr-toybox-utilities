param([string[]] $Destination = @(
    "$PSScriptRoot\..\invokyr-gamemasters-toybox",
    "$PSScriptRoot\..\invokyr-henrys-toybox"
))
$ErrorActionPreference = 'Stop'
$files = @(Get-ChildItem -LiteralPath "$PSScriptRoot\Source" -File -Filter '*.cs')
foreach ($repo in $Destination) {
    if (!(Test-Path -LiteralPath "$repo\build.ps1" -PathType Leaf)) { throw "Missing mod build script in $repo" }
    $folder = (New-Item -ItemType Directory -Force -Path "$repo\ToyboxUtilities").FullName
    foreach ($file in $files) {
        Copy-Item -LiteralPath $file.FullName -Destination $folder
    }
    Write-Output "Copied $($files.Count) files to $folder"
}
