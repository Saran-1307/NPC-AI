param([Parameter(Mandatory=$true)][string]$Editor)
$ErrorActionPreference = "Stop"
Set-Location (Join-Path $PSScriptRoot "..")
New-Item -ItemType Directory -Force -Path Builds | Out-Null
$data = Join-Path (Split-Path $Editor) "Data"
$managed = Join-Path $data "Managed/UnityEngine"
$framework = Join-Path $data "MonoBleedingEdge/lib/mono/unityjit-win32"
$mono = Join-Path $data "MonoBleedingEdge/bin/mono.exe"
$csc = Join-Path $data "DotNetSdkRoslyn/csc.dll"
$base = @("-nologo", "-noconfig", "-nostdlib", "-langversion:9",
    "-r:$framework/mscorlib.dll", "-r:$framework/System.dll", "-r:$framework/System.Core.dll",
    "-r:$framework/Facades/netstandard.dll")
$unity = @("UnityEngine.CoreModule", "UnityEngine.IMGUIModule", "UnityEngine.TextRenderingModule",
    "UnityEngine.JSONSerializeModule") | ForEach-Object { "-r:$managed/$_.dll" }
$runtime = "Packages/com.reinforce.townfolk2d/Runtime"
$inspector = "Packages/com.reinforce.townfolk2d/Editor"
function Invoke-Compiler([string[]]$CompilerArgs) {
    & dotnet --roll-forward Major $csc @base @CompilerArgs
    if ($LASTEXITCODE -ne 0) {throw "Compile failed"}
}
Invoke-Compiler ($unity + @("-target:library", "-out:Builds/Townfolk.Runtime.dll", "$runtime/*.cs"))
Invoke-Compiler ($unity + @("-target:library", "-r:Builds/Townfolk.Runtime.dll",
    "-r:$managed/UnityEditor.CoreModule.dll", "-out:Builds/Townfolk.Editor.dll", "$inspector/*.cs"))
Invoke-Compiler ($unity + @("-target:library", "-r:Builds/Townfolk.Runtime.dll", "-out:Builds/Demo.dll", "Assets/Demo/*.cs"))
Write-Output "Compiled runtime, inspector and demo against Unity assemblies."
Invoke-Compiler @("-out:Builds/Tests.exe", "-r:$data/Managed/Newtonsoft.Json.dll", "$runtime/Village.cs", "$runtime/NpcBrain.cs", "Tests/BrainTests.cs")
$oldMonoPath = $env:MONO_PATH
try {
    $env:MONO_PATH = "$data/Managed"
    & $mono Builds/Tests.exe
    if ($LASTEXITCODE -ne 0) {throw "Brain tests failed"}
} finally {
    $env:MONO_PATH = $oldMonoPath
}
& node Tests/preview.cjs --compare
if ($LASTEXITCODE -ne 0) {throw "Browser parity tests failed"}
