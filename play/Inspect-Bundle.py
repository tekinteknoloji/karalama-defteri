"""AAB içindeki 64 bit ELF kütüphanelerinin LOAD ve RELRO hizalamasını denetler."""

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
    page_size = 16384
    segments = []
    relro_ends = []
    for index in range(count):
        segment = struct.unpack_from("<IIQQQQQQ", data, offset + index * entry_size)
        if segment[0] == 1:
            segments.append(segment[7])
        elif segment[0] == 0x6474E552:  # PT_GNU_RELRO
            relro_ends.append(segment[3] + segment[6])
    section_offset, section_size, section_count = header[6], header[11], header[12]
    writable_sections = []
    for index in range(section_count):
        section = struct.unpack_from("<IIQQQQIIQQ", data, section_offset + index * section_size)
        if section[2] & 3 == 3 and section[5]:  # SHF_WRITE | SHF_ALLOC
            writable_sections.append((section[3], section[3] + section[5]))
    relro_overlap = any(
        end % page_size and any(
            start < ((end // page_size) + 1) * page_size and stop > end
            for start, stop in writable_sections)
        for end in relro_ends)
    return {"load_alignments": segments,
            "supports_16kb_alignment": bool(segments) and all(value >= page_size for value in segments),
            "relro_end_addresses": relro_ends,
            "relro_shares_16kb_page_with_writable_data": relro_overlap}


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
result["all_64bit_libraries_relro_safe"] = bool(result["libraries"]) and not any(
    item["relro_shares_16kb_page_with_writable_data"] for item in result["libraries"].values())
output = args.bundle.parent / "native-alignment.json"
output.write_text(json.dumps(result, indent=2), encoding="utf-8")
print(f"Rapor: {output}")
print(f"64 bit kütüphane sayısı: {len(result['libraries'])}")
print(f"16 KB ELF hizalaması: {result['all_64bit_libraries_aligned']}")
print(f"16 KB RELRO: {result['all_64bit_libraries_relro_safe']}")
