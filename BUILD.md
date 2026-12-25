# Build and verify on Windows x64

Use your existing official VODKA v0.9.2 Windows x64 build. The verified archive SHA-256 is `8661734d7297ecf32f295c882f81f193d0ed5b208aa2a840608133d46a92fb3c`.

The release consists of a .NET Framework installer and two sets of MSDelta differences. It requires the official Windows x64 0.9.2 launcher and runtime locally. No game files are needed to build or test it.

## Apply the source patch

Start at this repository's root in PowerShell. Use a fresh official VODKA source checkout at the revision in [CREDITS.md](CREDITS.md). Keep all build outputs and test copies outside any game installation.

```powershell
$project = (Get-Location).Path
$source = 'D:\build\vodka'
$official = 'D:\build\official-0.9.2'
$rebuilt = 'D:\build\enhanced'
$patch = Join-Path $project 'patches\dualsense-0.9.2.patch'

if ((git -C $source rev-parse HEAD) -ne '330ec3044bb28214297d22537148ecd81efd78fd') { throw 'Wrong source revision' }
if (git -C $source status --porcelain) { throw 'Start with a clean checkout' }
git -C $source apply --check $patch
if ($LASTEXITCODE) { throw 'Source mismatch' }
git -C $source apply --index $patch
if ($LASTEXITCODE) { throw 'Patch failed' }
```

## Compile the pair

Use the upstream Windows prerequisites, Rust 1.98.1 MSVC, Windows SDK with DXC, Node.js, pnpm 12 and Python 3.11 or later. Build outside your user profile. If you use vendored dependencies, also remap their root with `--remap-path-prefix` to keep private paths out of diagnostics. Both programs must carry the same build ID. Set `VODKA_SOURCE_COMMIT` to your own integration commit.

```powershell
Set-Location $source
git commit -m "Apply DualSense integration"
$env:VODKA_SOURCE_COMMIT = (git rev-parse HEAD).Trim()
$env:VODKA_BUILD_ID = $env:VODKA_SOURCE_COMMIT.Substring(0,12) + '-' + (Get-Date).ToUniversalTime().ToString('yyyyMMddHHmmss')
$env:CARGO_PROFILE_RELEASE_DEBUG = '0'
$env:CARGO_TARGET_DIR = Join-Path $source 'target'
$map = "--remap-path-prefix=$HOME=/build" + [char]31 + "--remap-path-prefix=$($HOME.Replace('\','/'))=/build"
if ($env:CARGO_HOME) { $map += [char]31 + "--remap-path-prefix=$env:CARGO_HOME=/deps" }
$env:CARGO_ENCODED_RUSTFLAGS = $map + [char]31 + '-C' + [char]31 + 'target-cpu=x86-64-v3'
$env:CARGO_PROFILE_RELEASE_LTO = 'fat'
$env:CARGO_PROFILE_RELEASE_CODEGEN_UNITS = '1'
cargo build --release --locked -p larp --target x86_64-pc-windows-msvc
if ($LASTEXITCODE) { throw 'Runtime build failed' }
New-Item -ItemType Directory -Force -Path $rebuilt | Out-Null
Copy-Item 'target\x86_64-pc-windows-msvc\release\vodka.exe' $rebuilt
$env:CARGO_PROFILE_RELEASE_LTO = $null
$env:CARGO_PROFILE_RELEASE_CODEGEN_UNITS = $null
cargo test --locked -p larp-hle -p larp-game -p larp-loader --lib -- gameinput:: settings:: vehicle_notch:: --test-threads=1
if ($LASTEXITCODE) { throw 'Input tests failed' }

Set-Location "$source\launcher"
pnpm install --frozen-lockfile
if ($LASTEXITCODE) { throw 'Launcher dependencies failed' }
pnpm run build
if ($LASTEXITCODE) { throw 'Frontend build failed' }
pnpm test
if ($LASTEXITCODE) { throw 'Frontend tests failed' }
Set-Location src-tauri
$env:CARGO_ENCODED_RUSTFLAGS = $map
$env:CARGO_TARGET_DIR = Join-Path $source 'launcher\src-tauri\target'
cargo build --locked --release
if ($LASTEXITCODE) { throw 'Launcher build failed' }
Copy-Item 'target\release\larp-launcher.exe' "$rebuilt\vodka-launcher.exe"
Set-Location $project
.\tools\Build-Installer.ps1 -Official $official -Rebuilt $rebuilt
```

The build script uses Windows' MSDelta library and the .NET Framework 4.8 C# compiler. It verifies the hashes of the official inputs, checks the build IDs, then reconstructs each block to verify the differences. The tests use a temporary game folder. They cover directory detection, interruption, modified inputs, a locked file, preservation of existing scripts and shortcuts, and rollback. The packaged EXE is then checked independently. Only the two original program names and the backup directory may remain in a fresh fixture. Both reconstructed files must match the local build and both restored programs must match the official originals. No game is launched.

To exercise the direct upgrade path, add `-PreviousInstaller 'D:\build\previous\gta6-dualsense-enhanced-0.9.2-win-x64.exe'` to the build command. The fixture verifies the [v0.9.2.1 installer](https://github.com/CHampppppppp/gta6-dualsense-enhanced/releases/tag/v0.9.2.1) by SHA-256 before loading it. It checks missing and corrupt backups, interruption after the first replacement, rollback, successful upgrade and restoration of both original programs.

The launcher UI uses upstream sources unchanged. It is rebuilt alongside the runtime so the two programs share a build ID. The 0.9.2.2 release uses local integration ID `ae073d9d7b58-20261225134817`. You can reproduce the source tree by applying this repository's patch to the upstream revision. Build IDs depend on your own commit and build time.

Only publish `out/gta6-dualsense-enhanced-0.9.2-win-x64.exe` and `out/SHA256SUMS.txt`. Build timestamps and toolchains can affect hashes. Never package the development folders, a personal installation or a test tree.

## Verify an existing download

Compare the output with the checksum on the release page before running the installer.

```powershell
Get-FileHash .\gta6-dualsense-enhanced-0.9.2-win-x64.exe -Algorithm SHA256
```

The installer checks both original hashes in [make_delta.py](tools/make_delta.py) and embeds each expected result hash. Official updates may change either executable. Restore first and wait for a matching patch.
