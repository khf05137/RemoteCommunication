$ErrorActionPreference = 'Stop'
$root = (Resolve-Path "$PSScriptRoot/../..").Path
$temp = Join-Path ([IO.Path]::GetTempPath()) ([guid]::NewGuid().ToString('N'))
function Build-ProbeProject([string]$project, [string]$output) {
    dotnet build $project -c Release --nologo -v quiet -o $output
    if ($LASTEXITCODE -ne 0) { throw "Build failed: $project" }
}
try {
    # Load the historical FTP implementation as an external plugin, without modifying Common.Net.
    $outDir = "$temp/probe"
    $plugin = "$temp/baseline"
    New-Item -ItemType Directory -Path $plugin -Force | Out-Null
    Build-ProbeProject "$PSScriptRoot/FtpKeepAliveProbe.csproj" $outDir
    @'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net48</TargetFramework>
    <LangVersion>7.3</LangVersion>
  </PropertyGroup>
  <ItemGroup>
    <Reference Include="Common.Net">
      <HintPath>../probe/Common.Net.dll</HintPath>
      <Private>false</Private>
    </Reference>
  </ItemGroup>
</Project>
'@ | Set-Content -Path "$plugin/FtpBaseline.csproj" -Encoding UTF8
    $source = [IO.File]::ReadAllText("$root/tests/FtpBaseline/FtpProvider.cs")
    $pattern = 'request\.KeepAlive = (true|false);'
    if ([regex]::Matches($source, $pattern).Count -ne 1) { throw 'Review the FTP provider before rerunning.' }
    foreach ($value in 'false','true') {
        [IO.File]::WriteAllText("$plugin/FtpProvider.cs", ($source -replace $pattern, "request.KeepAlive = $value;"))
        Build-ProbeProject "$plugin/FtpBaseline.csproj" "$outDir/Plugins"
        & "$outDir/FtpKeepAliveProbe.exe" $value
        if ($LASTEXITCODE -ne 0) { throw "Probe failed: $value" }
    }
}
finally {
    if (Test-Path $temp) { Remove-Item -LiteralPath $temp -Recurse -Force }
}
