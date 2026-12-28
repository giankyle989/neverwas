"""Compare local Windows PNG captures without starting Unity or installing packages."""
import math
import os
import struct
import subprocess

# WPF handles PNG filters, colour conversion and interlacing. Keep paths out of shell code.
DECODE = r"""
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName PresentationCore
$out = [Console]::OpenStandardOutput()
foreach ($path in $env:NW_CAPTURE_A, $env:NW_CAPTURE_B) {
    $file = [IO.File]::OpenRead($path)
    try {
        $decoder = [Windows.Media.Imaging.PngBitmapDecoder]::new($file, 'None', 'OnLoad')
        $image = [Windows.Media.Imaging.FormatConvertedBitmap]::new(
            $decoder.Frames[0], [Windows.Media.PixelFormats]::Bgra32, $null, 0)
        $stride = $image.PixelWidth * 4
        $bytes = [byte[]]::new($stride * $image.PixelHeight)
        $image.CopyPixels($bytes, $stride, 0)
        $out.Write($bytes, 0, $bytes.Length)
    } finally { $file.Dispose() }
}
"""


def dimensions(file):
    with file.open("rb") as stream:
        header = stream.read(24)
    if len(header) != 24 or header[:16] != b"\x89PNG\r\n\x1a\n\0\0\0\rIHDR":
        raise ValueError(f"Invalid PNG: {file}")
    width, height = struct.unpack(">II", header[16:])
    if not 0 < width * height <= 16_777_216:
        raise ValueError(f"Invalid or oversized frame: {file}")
    return width, height


def different(a, b, tolerance):
    if a == b:
        return 0
    return sum(any(abs(x - y) > tolerance for x, y in zip(left, right))
               for left, right in zip(struct.iter_unpack("4B", a), struct.iter_unpack("4B", b))
               if left != right)


def compare(left, right, tolerance, max_percent):
    if not 0 <= tolerance <= 254 or not 0 <= max_percent < 100:
        raise ValueError("Use channel tolerance 0-254 and a changed percentage below 100.")
    if left.is_dir() and right.is_dir():
        names = {p.name for p in left.glob("*.png")}
        other = {p.name for p in right.glob("*.png")}
        if not names or names != other:
            raise ValueError(f"Require matching nonempty PNG sets. Unmatched: {sorted(names ^ other)}")
        pairs = [(left / name, right / name) for name in sorted(names)]
    else:
        pairs = [(left, right)]
    failures = []
    for base, candidate in pairs:
        if base.samefile(candidate):
            raise ValueError("Choose distinct baseline and candidate captures")
        size = dimensions(base)
        if size != dimensions(candidate):
            raise ValueError(f"Frame size changed: {candidate}")
        count = math.prod(size)
        raw = subprocess.run(
            ["powershell.exe", "-NoProfile", "-NonInteractive", "-Command", DECODE],
            env={**os.environ, "NW_CAPTURE_A": str(base.resolve()), "NW_CAPTURE_B": str(candidate.resolve())},
            stdout=subprocess.PIPE, check=True, timeout=30,
        ).stdout
        if len(raw) != count * 8:
            raise ValueError("Incomplete frame decode")
        a, b = raw[:count * 4], raw[count * 4:]
        for data in (a, b):
            if data.count(data[:4]) == count or not any(data[3::4]):
                raise ValueError(f"Blank capture in pair {base.name}, {candidate.name}")
        changed = different(a, b, tolerance)
        percent = changed * 100 / count
        print(f"{base.name} -> {candidate.name}  {changed}/{count} pixels changed ({percent:.5f}%)")
        if percent > max_percent:
            failures.append(candidate.name)
    if failures:
        raise ValueError(f"Visual threshold exceeded: {', '.join(failures)}")
