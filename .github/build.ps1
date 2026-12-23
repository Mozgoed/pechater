param(
    [ValidateSet('Debug', 'Release')]
    [string] $Configuration = 'Release',
    [ValidatePattern('^\d+\.\d+\.\d+$')]
    [string] $Version
)

$ErrorActionPreference = 'Stop'
$zip = Join-Path $env:RUNNER_TEMP 'net48.zip'
$url = 'https://api.nuget.org/v3-flatcontainer/microsoft.netframework.referenceassemblies.net48/1.0.3/microsoft.netframework.referenceassemblies.net48.1.0.3.nupkg'
Invoke-WebRequest $url -OutFile $zip -MaximumRetryCount 3
if ((Get-FileHash $zip -Algorithm SHA256).Hash -ne '8A7E348538E7EB91351696911689F49E3D4F63F8BAB517432BBE159B8B1104A2') {
    throw 'Unexpected .NET reference package checksum'
}
Expand-Archive $zip (Join-Path $env:RUNNER_TEMP 'net48') -Force
$root = Join-Path $env:RUNNER_TEMP 'net48/build'
$refs = Join-Path $root '.NETFramework/v4.8'

if ($Version) {
    $file = 'Properties/AssemblyInfo.cs'
    $source = Get-Content $file -Raw
    $source = $source -replace '(?m)^(\[assembly: Assembly(?:File)?Version\(")[\d.]+', ('${1}' + $Version + '.0')
    Set-Content $file $source -Encoding utf8BOM -NoNewline
}

msbuild pechater.sln "/p:Configuration=$Configuration" "/p:TargetFrameworkRootPath=$root/" "/p:FrameworkPathOverride=$refs"
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
$exe = Get-Item "bin/$Configuration/pechater.exe"
if ($Version -and [Reflection.AssemblyName]::GetAssemblyName($exe.FullName).Version.ToString(3) -ne $Version) {
    throw 'Unexpected executable version'
}
& "./pechater.Tests/bin/$Configuration/pechater.Tests.exe"
if ($LASTEXITCODE -ne 0) { throw 'Tests failed' }
