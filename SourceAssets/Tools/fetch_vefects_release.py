"""Read the official release ZIP by HTTP ranges and extract only Wind URP + license."""
import hashlib
import io
import json
import urllib.request
import zipfile
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
DEST = ROOT / "SourceAssets/Vendor/VefectsWind"
DEST.mkdir(parents=True, exist_ok=True)
opener = urllib.request.build_opener(urllib.request.ProxyHandler({}))
opener.addheaders = [("User-Agent", "Codex-approved-Vefects-import")]
release = json.load(opener.open("https://api.github.com/repos/vefects/Free-Unity-VFX/releases/tags/v1.0.0", timeout=30))
asset = next(a for a in release["assets"] if a["name"].endswith(".zip"))
url = asset["browser_download_url"]

class RemoteZip(io.RawIOBase):
    def __init__(self): self.pos = 0
    def seekable(self): return True
    def readable(self): return True
    def tell(self): return self.pos
    def seek(self, offset, whence=0):
        self.pos = offset if whence == 0 else self.pos + offset if whence == 1 else asset["size"] + offset
        return self.pos
    def read(self, n=-1):
        n = min(asset["size"] - self.pos, n if n >= 0 else asset["size"] - self.pos)
        if n <= 0: return b""
        if n > 70 * 1024 * 1024: raise RuntimeError("Refuse a range larger than 70 MiB")
        req = urllib.request.Request(url, headers={"Range": f"bytes={self.pos}-{self.pos+n-1}"})
        with opener.open(req, timeout=60) as response:
            if response.status != 206: raise RuntimeError("Server did not honour the ZIP range request")
            data = response.read(n)
        self.pos += len(data)
        return data

with zipfile.ZipFile(RemoteZip()) as archive:
    candidates = [i for i in archive.infolist() if "wind" in i.filename.lower() and i.filename.endswith(".unitypackage")]
    print(json.dumps({"release": release["tag_name"], "collection_bytes": asset["size"],
                      "wind_candidates": [(i.filename, i.file_size) for i in candidates]}), flush=True)
    if len(candidates) != 1: raise RuntimeError("Expected one Wind package")
    entry = candidates[0]
    data = archive.read(entry)
    name = Path(entry.filename).name
    path = DEST / name
    if path.exists(): raise RuntimeError("Preserve the existing package instead of replacing it")
    path.write_bytes(data)
license_url = "https://raw.githubusercontent.com/vefects/Free-Unity-VFX/" + release["tag_name"] + "/LICENSE.txt"
(DEST / "LICENSE.txt").write_bytes(opener.open(license_url, timeout=30).read())
metadata = {"author": "Vefects", "source": release["html_url"], "release": release["tag_name"],
            "filename": name, "bytes": len(data), "sha256": hashlib.sha256(data).hexdigest(),
            "retrieved": "2026-11-08", "method": "Only Wind package extracted from official collection using HTTP byte ranges"}
(DEST / "source.json").write_text(json.dumps(metadata, indent=2) + "\n", encoding="utf-8")
print(json.dumps(metadata))
