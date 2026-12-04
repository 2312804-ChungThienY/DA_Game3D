import json
import struct
from pathlib import Path

for path in Path('SourceAssets/Models/C2UserGLB_2026-11-11').glob('*.glb'):
    raw = path.read_bytes()
    size, kind = struct.unpack_from('<II', raw, 12)
    data = json.loads(raw[20:20 + size].decode('utf-8').rstrip('\x00 '))
    print(path.name)
    for material in data.get('materials', []):
        print(material.get('name'), json.dumps({key: value for key, value in material.items() if key != 'name'}, ensure_ascii=False)[:1000])
