"""Install the VFX-only source files with their original Unity GUIDs, excluding demos."""
from pathlib import Path
import json
import tarfile

root = Path(__file__).resolve().parents[2]
source = root / "SourceAssets/Vendor/VefectsWind"
paths = json.loads((source / "package_inventory.json").read_text())
keep = {g: p for g, p in paths.items() if p.startswith("Assets/Vefects/Wind VFX URP/VFX")}
written = 0
with tarfile.open(source / "Vefects_Wind_VFX_6000_URP.unitypackage", "r:gz") as archive:
    for guid, relative in keep.items():
        target = (root / relative).resolve()
        if not target.is_relative_to(root / "Assets/Vefects"):
            raise RuntimeError("Unexpected asset path")
        metadata = archive.extractfile(guid + "/asset.meta").read()
        if b"folderAsset: yes" in metadata:
            target.mkdir(parents=True, exist_ok=True)
        else:
            target.parent.mkdir(parents=True, exist_ok=True)
            data = archive.extractfile(guid + "/asset").read()
            if target.exists() and target.read_bytes() != data:
                raise RuntimeError("Preserve the differing existing asset: " + relative)
            target.write_bytes(data)
            written += 1
        meta_path = Path(str(target) + ".meta")
        if meta_path.exists() and meta_path.read_bytes() != metadata:
            raise RuntimeError("Preserve the differing existing metadata: " + relative)
        meta_path.write_bytes(metadata)
(root / "Assets/Vefects/Wind VFX URP/LICENSE.txt").write_bytes((source / "LICENSE.txt").read_bytes())
print("Installed VFX-only files with original GUIDs:", written)
