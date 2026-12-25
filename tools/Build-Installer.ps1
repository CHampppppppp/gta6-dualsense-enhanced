# SPDX-License-Identifier: GPL-3.0-or-later
# Build on the original Windows host. Never deploy to the installation passed here.
[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)] [string]$Official,
    [Parameter(Mandatory=$true)] [string]$Rebuilt,
    [string]$PreviousInstaller,
    [switch]$ReuseDeltas
)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
$base=(Resolve-Path -LiteralPath $Official).Path
$modified=(Resolve-Path -LiteralPath $Rebuilt).Path
$out=Join-Path $root 'out'
$gen=Join-Path $out 'parts'
$csc=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if(!(Test-Path $csc)){throw 'Install the Windows .NET Framework 4.8 developer tools.'}
New-Item -ItemType Directory -Force -Path $gen | Out-Null
if($ReuseDeltas){
    python.exe -I -B "$PSScriptRoot\make_delta.py" $base $modified $gen --check-cache
    if($LASTEXITCODE){throw 'Delta cache mismatch. Rebuild without -ReuseDeltas.'}
}else{
    python.exe -I -B "$PSScriptRoot\make_delta.py" $base $modified $gen
    if($LASTEXITCODE){throw 'Making patches failed.'}
}
$flags=@('/nologo','/platform:x64','/optimize+','/codepage:65001','/warnaserror+',
    "/resource:$gen\vodka.exe.delta,vodka.exe.delta",
    "/resource:$gen\vodka-launcher.exe.delta,vodka-launcher.exe.delta",
    "$gen\Hashes.cs","$root\installer\Package.cs")
& $csc '/target:exe' "/out:$out\RoundTrip.exe" @flags "$root\tests\RoundTrip.cs"
if($LASTEXITCODE){throw 'Unable to build the fixture.'}
$fixtureArgs=@($base)
if($PreviousInstaller){$fixtureArgs+=(Resolve-Path -LiteralPath $PreviousInstaller).Path}
& "$out\RoundTrip.exe" @fixtureArgs
if($LASTEXITCODE){throw 'Installer checks failed.'}
$name='gta6-dualsense-enhanced-0.9.2-win-x64.exe'
& $csc '/target:winexe' "/win32manifest:$root\installer\app.manifest" "/win32icon:$root\installer\app.ico" "/out:$out\$name" @flags "$root\installer\Setup.cs"
if($LASTEXITCODE){throw 'Installer compilation failed.'}
& $csc '/nologo' '/platform:x64' '/optimize+' '/warnaserror+' '/codepage:65001' '/target:exe' "/out:$out\VerifyRelease.exe" "$root\tests\VerifyRelease.cs"
if($LASTEXITCODE){throw 'Unable to compile the release checks.'}
& "$out\VerifyRelease.exe" "$out\$name" $base $modified
if($LASTEXITCODE){throw 'Distribution verification failed.'}
$sum=(Get-FileHash -LiteralPath "$out\$name" -Algorithm SHA256).Hash.ToLowerInvariant()
[IO.File]::WriteAllText("$out\SHA256SUMS.txt",("$sum  $name"+[char]10),[Text.Encoding]::ASCII)
Get-Item -LiteralPath "$out\$name" | Select-Object Name,Length
