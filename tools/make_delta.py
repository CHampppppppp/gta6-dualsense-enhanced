"""Build and round-trip two Windows MSDelta resources from locally supplied binaries."""
import argparse
import ctypes as c
import hashlib
import re
import struct
from pathlib import Path
from tempfile import TemporaryDirectory

BASE = {
    "vodka.exe": "286fd48de30c2ee1638cfd88cf37002e3e44a0b69317090cfb2f46845283426d",
    "vodka-launcher.exe": "8494b6703596cbd0fc3e9e8ff5f7e90700c17421b4f497ba488239847042328a",
}

class Input(c.Structure):
    _fields_ = [('data', c.c_void_p), ('size', c.c_size_t), ('editable', c.c_int)]

lib = c.WinDLL("msdelta.dll", winmode=0x800, use_last_error=True)
W, F = c.c_wchar_p, c.c_longlong
create = lib.CreateDeltaW
create.argtypes = [F, F, F, W, W, W, W, Input, c.c_void_p, c.c_uint, W]
apply = lib.ApplyDeltaW
apply.argtypes = [F, W, W, W]

def sha(path):
    with path.open("rb") as f:
        return hashlib.file_digest(f, "sha256").hexdigest()

def make(name, base, target, out):
    original, patched = base / name, target / name
    if sha(original) != BASE[name]:
        raise SystemExit(f"Official Windows x64 0.9.2 required: {name}")
    data = patched.read_bytes()
    for enc in ('utf8', 'utf-16le'):
        for path in (str(Path.home()), str(Path.home().as_posix()), str(Path.cwd())):
            if path.lower().encode(enc) in data.lower():
                raise SystemExit("Remap private source paths before packaging " + name)
    stamp = set(re.findall(rb'VODKA-BUILD-ID:([0-9a-f]{12}-[0-9]{14});', data))
    if len(stamp) != 1 or sha(patched) == BASE[name]:
        raise SystemExit("Expected a distinct tagged build for " + name)
    delta = out / (name + ".delta")
    with TemporaryDirectory(dir=out) as temp:
        base_data = original.read_bytes()
        chunk = 20 * 1024 * 1024
        margin = 2 * 1024 * 1024
        # Allow overlaps for functions relocated across a block boundary.
        bundle = Path(temp) / 'all.delta'
        with bundle.open('wb') as out_file:
            for pos in range(0, len(data), chunk):
                start = max(0, pos - margin)
                before = base_data[start:pos+chunk+margin]
                after = data[pos:pos+chunk]
                src, dst, patch, check = (Path(temp) / (str(pos) + ext)
                                          for ext in ('.src','.dst','.delta','.check'))
                src.write_bytes(before)
                dst.write_bytes(after)
                if not create(1, 0, 0, str(src), str(dst), None, None, Input(), None, 0, str(patch)):
                    raise c.WinError(c.get_last_error())
                if not apply(0, str(src), str(patch), str(check)):
                    raise c.WinError(c.get_last_error())
                if check.read_bytes() != after:
                    raise SystemExit("MSDelta verification failed")
                out_file.write(struct.pack('<4I',start,len(before),len(after),patch.stat().st_size))
                out_file.write(patch.read_bytes())
        bundle.replace(delta)
    print(name, delta.stat().st_size, 'bytes', 'target', sha(patched), flush=True)
    return stamp.pop(), sha(patched), sha(delta)

if __name__ == '__main__':
    args = argparse.ArgumentParser(description=__doc__)
    for k in ('official', 'rebuilt', 'output'):
        args.add_argument(k, type=Path)
    args.add_argument('--check-cache', action='store_true')
    ns = args.parse_args()
    if ns.check_cache:
        hashes = (ns.output/'Hashes.cs').read_text(encoding='ascii')
        for name, reference in BASE.items():
            if sha(ns.official/name) != reference or reference not in hashes:
                raise SystemExit('Wrong official version for ' + name)
            for file in (ns.rebuilt/name, ns.output/(name+'.delta')):
                if sha(file) not in hashes:
                    raise SystemExit('Stale artifact for ' + name)
        raise SystemExit(0)
    ns.output.mkdir(parents=True, exist_ok=True)
    pairs = [make(n, ns.official, ns.rebuilt, ns.output) for n in BASE]
    if pairs[0][0] != pairs[1][0]:
        raise SystemExit('Mismatched build IDs')
    def strings(arr):
        return ','.join('"'+s+'"' for s in arr)
    (ns.output/'Hashes.cs').write_text(
        'internal static class Hashes {\n' +
        'internal static readonly string[] Original = {' + strings(BASE.values()) + '};\n' +
        'internal static readonly string[] Patched = {' + strings(p[1] for p in pairs) + '};\n' +
        'internal static readonly string[] Delta = {' + strings(p[2] for p in pairs) + '};\n}\n',
        encoding='ascii')
