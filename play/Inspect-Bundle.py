"""AAB içindeki 64 bit ELF kütüphanelerinin LOAD hizalamasını raporlar."""

import argparse
import json
import struct
import zipfile
from pathlib import Path


def inspect_library(data):
    if data[:4] != b"\x7fELF" or data[4] != 2 or data[5] != 1:
        raise ValueError("Beklenen little-endian ELF64 dosyası bulunamadı")
    header = struct.unpack_from("<16sHHIQQQIHHHHHH", data)
    offset, entry_size, count = header[5], header[9], header[10]
    segments = []
    for index in range(count):
        segment = struct.unpack_from("<IIQQQQQQ", data, offset + index * entry_size)
        if segment[0] == 1:
            segments.append(segment[7])
    return {"load_alignments": segments,
            "supports_16kb_alignment": bool(segments) and all(value >= 16384 for value in segments)}


parser = argparse.ArgumentParser()
parser.add_argument("bundle", type=Path)
args = parser.parse_args()
result = {"bundle": args.bundle.name, "libraries": {}}
with zipfile.ZipFile(args.bundle) as archive:
    for name in archive.namelist():
        if name.endswith(".so") and ("/arm64-v8a/" in name or "/x86_64/" in name):
            result["libraries"][name] = inspect_library(archive.read(name))
result["all_64bit_libraries_aligned"] = bool(result["libraries"]) and all(
    item["supports_16kb_alignment"] for item in result["libraries"].values())
output = args.bundle.parent / "native-alignment.json"
output.write_text(json.dumps(result, indent=2), encoding="utf-8")
print(f"Rapor: {output}")
print(f"64 bit kütüphane sayısı: {len(result['libraries'])}")
print(f"16 KB ELF hizalaması: {result['all_64bit_libraries_aligned']}")
