import bpy
import hashlib
import json
import os
import sys
from mathutils import Vector

paths = sys.argv[sys.argv.index('--') + 1:]
results = []
for path in paths:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=path)
    objects = list(bpy.context.scene.objects)
    meshes = [obj for obj in objects if obj.type == 'MESH']
    points = [obj.matrix_world @ Vector(corner) for obj in meshes for corner in obj.bound_box]
    minimum = [min(p[i] for p in points) for i in range(3)] if points else [0, 0, 0]
    maximum = [max(p[i] for p in points) for i in range(3)] if points else [0, 0, 0]
    materials = []
    for material in bpy.data.materials:
        images = sorted({node.image.name for node in material.node_tree.nodes if node.type == 'TEX_IMAGE' and node.image}) if material.use_nodes else []
        materials.append({'name': material.name, 'base_color': list(material.diffuse_color), 'images': images})
    results.append({
        'file': path,
        'bytes': os.path.getsize(path),
        'sha256': hashlib.sha256(open(path, 'rb').read()).hexdigest(),
        'meshes': [{'name': obj.name, 'vertices': len(obj.data.vertices), 'triangles': sum(len(poly.vertices) - 2 for poly in obj.data.polygons), 'materials': [m.name for m in obj.data.materials if m]} for obj in meshes],
        'bounds_min': minimum,
        'bounds_max': maximum,
        'dimensions': [maximum[i] - minimum[i] for i in range(3)],
        'materials': materials,
        'images': [{'name': image.name, 'width': image.size[0], 'height': image.size[1], 'packed': bool(image.packed_file)} for image in bpy.data.images],
        'animations': list(bpy.data.actions.keys()),
    })
with open('docs/reports/C2_UserGLB_Inspect_2026-11-11.json', 'w', encoding='utf-8') as file:
    json.dump(results, file, ensure_ascii=False, indent=2)
print(json.dumps([{'file': os.path.basename(item['file']), 'meshes': len(item['meshes']), 'triangles': sum(mesh['triangles'] for mesh in item['meshes']), 'dimensions': item['dimensions'], 'images': len(item['images'])} for item in results], ensure_ascii=False))
