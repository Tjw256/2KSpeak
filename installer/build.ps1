# Builds the Windows installer: publishes the app and both speech workers self-contained, then compiles
# installer\2kspeak.iss with Inno Setup. Output: installer-out\2KSpeak-<version>-Setup.exe and SHA256SUMS.
# Used by the Release workflow, and by CI so every PR proves the installer still builds.
param([Parameter(Mandatory)][string]$Version)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
Set-Location (Split-Path $PSScriptRoot)

# Both executables in one folder: a fresh Windows needs no .NET install. CUDA, cuDNN and the models are not in the
# installer; the app downloads them on first run. The DirectML worker (AMD and Intel GPUs) goes in its own folder,
# because its ONNX Runtime can't share one with the CUDA build.
Remove-Item publish, installer-out -Recurse -Force -ErrorAction SilentlyContinue
dotnet publish src/TwoKSpeak.App -c Release -r win-x64 --self-contained -p:Version=$Version -o publish
dotnet publish src/TwoKSpeak.Worker -c Release -r win-x64 --self-contained -p:Version=$Version -o publish
dotnet publish src/TwoKSpeak.Worker -c Release -r win-x64 --self-contained -p:OrtFlavor=DirectML -p:Version=$Version -o publish/dml
Remove-Item publish/dml/*.pdb, publish/dml/DirectML.Debug.dll, publish/dml/onnxruntime.lib

# Inno Setup 6.6 or newer draws the dark wizard. The VC++ runtime goes in for PCs that lack it.
choco upgrade innosetup -y --no-progress
$iscc = (Get-ChildItem "${env:ProgramFiles(x86)}\Inno Setup *\ISCC.exe" | Sort-Object FullName | Select-Object -Last 1).FullName
Invoke-WebRequest https://aka.ms/vs/17/release/vc_redist.x64.exe -OutFile vc_redist.x64.exe
& $iscc "/DAppVersion=$Version" "/DPublishDir=..\publish" "/DRedist=..\vc_redist.x64.exe" installer\2kspeak.iss

$name = "2KSpeak-$Version-Setup.exe"
$hash = (Get-FileHash "installer-out\$name" -Algorithm SHA256).Hash.ToLower()
[IO.File]::WriteAllText("$PWD\installer-out\SHA256SUMS", "$hash  $name`n")
