"""Create the original, stylized Chim Lac guardian visual in a separate Blender collection.

This is a fictional game creature inspired by the approved C2 concept, not an
archaeological reconstruction. Mesh parts are separate for the existing Unity
boss presentation pivots. Run from Blender 5.x with bpy.
"""

import bpy
import math
from mathutils import Vector
from pathlib import Path

ROOT = Path(r"E:\DoAnGame3D\Doan_Game3D")
SOURCE = ROOT / "SourceAssets/Models/C2_ChimLac"
DEST = ROOT / "Assets/_Project/Art/Chapter02Approved/Models"
SOURCE.mkdir(parents=True, exist_ok=True)
DEST.mkdir(parents=True, exist_ok=True)

old_collection = bpy.data.collections.get("C2_ChimLac_Guardian_v01")
if old_collection:
    for old_object in tuple(old_collection.objects):
        bpy.data.objects.remove(old_object, do_unlink=True)
    bpy.data.collections.remove(old_collection)
collection = bpy.data.collections.new("C2_ChimLac_Guardian_v01")
bpy.context.scene.collection.children.link(collection)


def material(name, color, metal=0.0, rough=0.55):
    m = bpy.data.materials.new(name)
    m.diffuse_color = (*color, 1)
    m.use_nodes = True
    bsdf = next(n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    bsdf.inputs["Base Color"].default_value = (*color, 1)
    bsdf.inputs["Metallic"].default_value = metal
    bsdf.inputs["Roughness"].default_value = rough
    return m


jade = material("C2_Jade_Dark", (0.045, 0.22, 0.20), 0.06)
jade_light = material("C2_Jade_Feather", (0.13, 0.38, 0.32), 0.04)
bronze = material("C2_Bronze_Aged", (0.54, 0.34, 0.12), 0.55, 0.38)
gold = material("C2_Bronze_Highlight", (0.82, 0.61, 0.26), 0.62, 0.30)
ivory = material("C2_Ivory_Beak", (0.78, 0.73, 0.54), 0.08)
dark = material("C2_Eye_Dark", (0.012, 0.025, 0.024), 0.1, 0.2)


def in_collection(obj):
    for c in tuple(obj.users_collection):
        c.objects.unlink(obj)
    collection.objects.link(obj)
    return obj


def ico(name, position, scale, mat, subdivisions=2):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=subdivisions, radius=1, location=position)
    o = in_collection(bpy.context.object)
    o.name = name
    o.scale = scale
    o.data.materials.append(mat)
    return o


def tapered(name, points, radii, mat, sides=8):
    verts, faces = [], []
    for i, p in enumerate(points):
        d = Vector(points[min(i + 1, len(points) - 1)]) - Vector(points[max(i - 1, 0)])
        d.normalize()
        side = d.cross(Vector((0, 0, 1)))
        if side.length < 0.1:
            side = d.cross(Vector((0, 1, 0)))
        side.normalize()
        up = d.cross(side).normalized()
        for j in range(sides):
            a = 2 * math.pi * j / sides
            verts.append(Vector(p) + radii[i] * (math.cos(a) * side + math.sin(a) * up))
    for i in range(len(points) - 1):
        for j in range(sides):
            a, b = i * sides + j, i * sides + (j + 1) % sides
            faces.append((a, b, b + sides, a + sides))
    faces.extend([tuple(reversed(range(sides))), tuple((len(points) - 1) * sides + j for j in range(sides))])
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(verts, [], faces)
    mesh.update()
    o = bpy.data.objects.new(name, mesh)
    collection.objects.link(o)
    o.data.materials.append(mat)
    return o


def blade(name, root, tip, width, mat, bend=0.0):
    """Double sided, raised midrib feather with a tapered ceremonial tip."""
    a, b = Vector(root), Vector(tip)
    direction = (b - a).normalized()
    # The flight feathers must show their broad face to the third-person camera.
    side = direction.cross(Vector((0, 1, 0)) if name.startswith("C2_Wing") else Vector((0, 0, 1))).normalized()
    if side.length < 0.1:
        side = direction.cross(Vector((0, 1, 0))).normalized()
    p = [a + (b - a) * t + Vector((0, 0, bend * math.sin(math.pi * t))) for t in (0, .24, .54, .78, 1)]
    widths = (.11, .82, 1, .55, .02)
    verts = []
    for center, w in zip(p, widths):
        verts += [center - side * width * w * .5, center + Vector((0, 0, .045)), center + side * width * w * .5]
    faces = []
    for i in range(4):
        n = i * 3
        faces += [(n, n + 3, n + 4, n + 1), (n + 1, n + 4, n + 5, n + 2)]
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(verts, [], faces)
    mesh.update()
    o = bpy.data.objects.new(name, mesh)
    collection.objects.link(o)
    o.data.materials.append(mat)
    return o


def wing_panel(name, side, mat):
    outline = [(.43, 1.45), (.91, 1.80), (1.42, 2.35),
               (1.95, 3.04), (2.75, 4.17), (2.52, 3.18),
               (2.35, 2.49), (1.79, 1.72), (.83, 1.21)]
    vertices = [(side * x, -.08, z) for x, z in outline]
    faces = [(0, i, i + 1) for i in range(1, len(vertices) - 1)]
    faces += [tuple(reversed(face)) for face in faces]
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(vertices, [], faces)
    mesh.update()
    obj = bpy.data.objects.new(name, mesh)
    collection.objects.link(obj)
    mesh.materials.append(mat)
    return obj


body = ico("C2_Body", (0, 0, 1.05), (.57, .98, .53), jade, 3)
ico("C2_Breast_Plate", (0, .72, 1.12), (.43, .22, .46), bronze, 2)
ico("C2_Chest_Sun", (0, .91, 1.18), (.22, .075, .22), gold, 2)
for i in range(10):
    a = i * math.tau / 10
    blade("C2_Sun_Ray_%02d" % i,
          (.17 * math.sin(a), .96, 1.18 + .17 * math.cos(a)),
          (.27 * math.sin(a), .97, 1.18 + .27 * math.cos(a)), .035, gold)

tapered("C2_Neck", [(0, .64, 1.18), (0, .89, 1.64), (0, 1.16, 2.04), (0, 1.30, 2.34)],
        [.27, .20, .15, .13], jade, 10)
ico("C2_Head", (0, 1.35, 2.36), (.23, .33, .22), jade, 2)
tapered("C2_Beak_Long", [(0, 1.55, 2.31), (0, 1.96, 2.28), (0, 2.34, 2.20)],
        [.11, .07, .008], ivory, 6)
for s in (-1, 1):
    ico("C2_Eye_%s" % s, (s * .205, 1.48, 2.41), (.036, .045, .037), dark, 1)
    blade("C2_Eye_Brow_%s" % s, (s * .16, 1.46, 2.53), (s * .29, 1.27, 2.57), .075, gold)

for i, (dx, height) in enumerate(((-.16, .53), (0, .73), (.16, .53))):
    blade("C2_Crest_%02d" % i, (dx, 1.30, 2.53),
          (dx * 1.6, 1.15 - .11 * i, 2.53 + height), .15, gold, .08)

for s, label in ((-1, "L"), (1, "R")):
    wing_root = Vector((s * .46, -.05, 1.43))
    wing_panel("C2_Wing_%s_Mantle" % label, s, jade)
    for i in range(13):
        t = i / 12
        blade("C2_Wing_%s_Primary_%02d" % (label, i),
              wing_root + Vector((s * (.08 + t * 1.24), -.02 - .10 * t, .03 + .71 * t)),
              wing_root + Vector((s * (.64 + t * 2.15), -.52 + .22 * t, -.12 + 2.23 * t)),
              .47 - .13 * t, gold if i % 4 == 0 else jade_light, .10)
    for i in range(11):
        t = i / 10
        blade("C2_Wing_%s_Covert_%02d" % (label, i),
              wing_root + Vector((s * (.06 + t * 1.27), .05, .12 + .52 * t)),
              wing_root + Vector((s * (.39 + t * 1.53), -.27, .18 + 1.19 * t)),
              .38, bronze if i % 3 == 0 else jade, .05)
    blade("C2_Wing_%s_Bronze_Spine" % label,
          (s * .50, .04, 1.51), (s * 2.57, .05, 3.54), .09, gold, .04)
    tapered("C2_Leg_%s" % label,
            [(s * .31, -.45, .69), (s * .36, -.50, .28), (s * .38, -.37, .04)],
            [.13, .085, .06], bronze, 6)
    for j in range(3):
        x = s * (.30 + (j - 1) * .11)
        tapered("C2_Talon_%s_%d" % (label, j),
                [(x, -.35, .08), (x, -.17, -.01), (x, -.06, -.08)],
                [.055, .036, .004], gold, 5)

for i in range(7):
    spread = (i - 3) / 3
    blade("C2_Tail_Long_%02d" % i,
          (spread * .21, -.73, .88),
          (spread * .66, -2.8 - .28 * (1 - abs(spread)), .13 + .18 * abs(spread)),
          .36, gold if i in (0, 3, 6) else jade_light, -.09)
    blade("C2_Tail_Inlay_%02d" % i,
          (spread * .27, -1.25, .75),
          (spread * .55, -2.05, .33), .045, gold)


def join_parts(name, predicate, pivot):
    parts = [o for o in collection.objects if o.type == "MESH" and predicate(o.name)]
    bpy.ops.object.select_all(action="DESELECT")
    for o in parts:
        o.select_set(True)
    bpy.context.view_layer.objects.active = parts[0]
    bpy.ops.object.join()
    result = bpy.context.object
    result.name = name
    bpy.context.scene.cursor.location = pivot
    bpy.ops.object.origin_set(type="ORIGIN_CURSOR")
    return result


left = join_parts("C2_Wing_L", lambda n: n.startswith("C2_Wing_L_"), (-.46, -.05, 1.43))
right = join_parts("C2_Wing_R", lambda n: n.startswith("C2_Wing_R_"), (.46, -.05, 1.43))
neck = join_parts("C2_Neck_Animated", lambda n: n.startswith(("C2_Neck", "C2_Head", "C2_Beak", "C2_Eye", "C2_Crest")), (0, .64, 1.18))
body = join_parts("C2_Body_Static", lambda n: n.startswith(("C2_Body", "C2_Breast", "C2_Chest", "C2_Sun", "C2_Leg", "C2_Talon", "C2_Tail")), (0, 0, 0))
root = bpy.data.objects.new("C2_ChimLac_Root", None)
collection.objects.link(root)
for part in (body, neck, left, right):
    world = part.matrix_world.copy()
    part.parent = root
    part.matrix_world = world

# Preserve the user's current Blender file. Save a standalone source copy.
bpy.ops.wm.save_as_mainfile(filepath=str(SOURCE / "C2_ChimLac_Guardian_v01.blend"), copy=True)
bpy.ops.object.select_all(action="DESELECT")
for obj in collection.objects:
    obj.select_set(True)
bpy.context.view_layer.objects.active = root
bpy.ops.export_scene.fbx(filepath=str(DEST / "C2_ChimLac_Guardian_v01.fbx"),
                         use_selection=True, apply_unit_scale=True,
                         add_leaf_bones=False, path_mode="AUTO")
print("Saved", len(collection.objects), "visual parts; source and FBX exported.")
