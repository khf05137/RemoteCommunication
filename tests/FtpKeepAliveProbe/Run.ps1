$ErrorActionPreference = 'Stop'
$root = (Resolve-Path "$PSScriptRoot/../..").Path
$temp = Join-Path ([IO.Path]::GetTempPath()) ([guid]::NewGuid().ToString('N'))
function Build-ProbeProject([string]$project) {
    dotnet build $project -c Release --nologo -v quiet
    if ($LASTEXITCODE -ne 0) { throw "Build failed: $project" }
}
try {
    # Isolate both builds and the plugin directory from production artifacts.
    foreach ($dir in @('src/RemoteFileTransfer', 'src/RemoteFileTransfer.Abstractions',
            'src/RemoteFileTransfer.Ftp', 'src/Common.Net.Transfers', 'src/Common.Net.Ftp', 'src/Shared', 'tests/FtpKeepAliveProbe')) {
        New-Item -ItemType Directory -Path "$temp/$dir" -Force | Out-Null
        Get-ChildItem "$root/$dir" -File | Where-Object { $_.Extension -in '.cs','.csproj' } |
            Copy-Item -Destination "$temp/$dir"
    }
    $probe = "$temp/tests/FtpKeepAliveProbe"
    $plugin = "$temp/src/RemoteFileTransfer.Ftp"
    $outDir = "$probe/bin/Release/net48"
    Build-ProbeProject "$probe/FtpKeepAliveProbe.csproj"
    New-Item -ItemType Directory -Path "$outDir/Plugins" -Force | Out-Null
    $source = [IO.File]::ReadAllText("$root/tests/FtpBaseline/FtpProvider.cs")
    $pattern = 'request\.KeepAlive = (true|false);'
    if ([regex]::Matches($source, $pattern).Count -ne 1) { throw 'Review the FTP provider before rerunning.' }
    foreach ($value in 'false','true') {
        [IO.File]::WriteAllText("$plugin/FtpProvider.cs", ($source -replace $pattern, "request.KeepAlive = $value;"))
        Build-ProbeProject "$plugin/RemoteFileTransfer.Ftp.csproj"
        Copy-Item "$plugin/bin/Release/net48/RemoteFileTransfer.Ftp.dll" "$outDir/Plugins/" -Force
        & "$outDir/FtpKeepAliveProbe.exe" $value
        if ($LASTEXITCODE -ne 0) { throw "Probe failed: $value" }
    }
}
finally {
    if (Test-Path $temp) { Remove-Item -LiteralPath $temp -Recurse -Force }
}
