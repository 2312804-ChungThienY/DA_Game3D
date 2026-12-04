import bpy
import json
import os
import struct
import sys
from mathutils import Matrix, Vector

source_dir = os.path.abspath('SourceAssets/Models/C2UserGLB_2026-11-11')
asset_dir = os.path.abspath('Assets/_Project/Art/Chapter02Approved/UserGLB')
model_dir = os.path.join(asset_dir, 'Models')
texture_dir = os.path.join(asset_dir, 'Textures')
os.makedirs(model_dir, exist_ok=True)
os.makedirs(texture_dir, exist_ok=True)

def glb_data(path):
    raw = open(path, 'rb').read()
    if raw[:4] != b'glTF':
        raise ValueError('Not a GLB: ' + path)
    cursor = 12
    chunks = []
    while cursor < len(raw):
        size, kind = struct.unpack_from('<II', raw, cursor)
        chunks.append((kind, raw[cursor + 8:cursor + 8 + size]))
        cursor += 8 + size
    data = json.loads(next(blob for kind, blob in chunks if kind == 0x4E4F534A).decode('utf-8').rstrip('\x00 '))
    binary = next(blob for kind, blob in chunks if kind == 0x004E4942)
    return data, binary

def extract_textures(name, data, binary):
    paths = []
    for index, image in enumerate(data.get('images', [])):
        view = data['bufferViews'][image['bufferView']]
        start = view.get('byteOffset', 0)
        payload = binary[start:start + view['byteLength']]
        mime = image.get('mimeType', 'image/png')
        extension = '.jpg' if mime == 'image/jpeg' else '.png'
        target = os.path.join(texture_dir, f'{name}_image_{index}{extension}')
        with open(target, 'wb') as out:
            out.write(payload)
        paths.append('Assets/_Project/Art/Chapter02Approved/UserGLB/Textures/' + os.path.basename(target))
    return paths

def material_data(data, textures):
    def image_of(texture):
        if not texture:
            return None
        index = data['textures'][texture['index']]['source']
        return textures[index]
    result = []
    for material in data.get('materials', []):
        pbr = material.get('pbrMetallicRoughness', {})
        specular = material.get('extensions', {}).get('KHR_materials_pbrSpecularGlossiness', {})
        result.append({
            'name': material.get('name', 'material'),
            'base_color_texture': image_of(pbr.get('baseColorTexture') or specular.get('diffuseTexture')),
            'normal_texture': image_of(material.get('normalTexture')),
            'metallic_roughness_texture': image_of(pbr.get('metallicRoughnessTexture')),
            'base_color_factor': pbr.get('baseColorFactor', specular.get('diffuseFactor', [1, 1, 1, 1])),
            'metallic_factor': pbr.get('metallicFactor', 1),
            'roughness_factor': pbr.get('roughnessFactor', 1 - specular.get('glossinessFactor', 0)),
            'alpha_mode': material.get('alphaMode', 'OPAQUE'),
            'alpha_cutoff': material.get('alphaCutoff', .5),
            'double_sided': material.get('doubleSided', False),
        })
    return result

def bounds(objects):
    points = [obj.matrix_world @ Vector(corner) for obj in objects for corner in obj.bound_box]
    lo = Vector([min(p[i] for p in points) for i in range(3)])
    hi = Vector([max(p[i] for p in points) for i in range(3)])
    return lo, hi

def export(objects, name):
    lo, hi = bounds(objects)
    shift = Matrix.Translation(Vector((-(lo.x + hi.x) * .5, -(lo.y + hi.y) * .5, -lo.z)))
    saved = {obj: obj.matrix_world.copy() for obj in objects}
    for obj in objects:
        obj.matrix_world = shift @ obj.matrix_world
    bpy.ops.object.select_all(action='DESELECT')
    for obj in objects:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = objects[0]
    path = os.path.join(model_dir, name + '.fbx')
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, object_types={'MESH'}, axis_forward='-Z', axis_up='Y', add_leaf_bones=False, bake_anim=False, path_mode='AUTO', use_mesh_modifiers=True)
    for obj, matrix in saved.items():
        obj.matrix_world = matrix
    return 'Assets/_Project/Art/Chapter02Approved/UserGLB/Models/' + os.path.basename(path)

sources = [
    ('bell', 'chinese_bell_optimized.glb'),
    ('altar', 'abstract_peacock_feather.glb'),
    ('floor', '3_great_feathers_pack.glb'),
]
manifest = {}
for name, filename in sources:
    path = os.path.join(source_dir, filename)
    data, binary = glb_data(path)
    texture_paths = extract_textures(name, data, binary)
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=path)
    meshes = [obj for obj in bpy.context.scene.objects if obj.type == 'MESH']
    if name == 'altar':
        for obj in meshes:
            modifier = obj.modifiers.new('C2_Altar_Feather_Decimate', 'DECIMATE')
            modifier.ratio = .28
            bpy.context.view_layer.objects.active = obj
            bpy.ops.object.modifier_apply(modifier=modifier.name)
    if name == 'floor':
        models = {}
        for obj in meshes:
            material = next((slot.material.name for slot in obj.material_slots if slot.material), obj.name).lower()
            models[material] = export([obj], 'C2_Floor_Feather_' + material.title())
    else:
        models = {name: export(meshes, 'C2_User_' + ('BronzeBell' if name == 'bell' else 'AltarFeather'))}
    manifest[name] = {
        'source': 'SourceAssets/Models/C2UserGLB_2026-11-11/' + filename,
        'models': models,
        'textures': texture_paths,
        'materials': material_data(data, texture_paths),
        'triangle_count_after': sum(sum(len(poly.vertices) - 2 for poly in obj.data.polygons) for obj in meshes),
    }
with open('docs/reports/C2_UserGLB_Prepared_2026-11-11.json', 'w', encoding='utf-8') as out:
    json.dump(manifest, out, ensure_ascii=False, indent=2)
print(json.dumps({key: {'models': value['models'], 'triangles': value['triangle_count_after']} for key, value in manifest.items()}, ensure_ascii=False))
