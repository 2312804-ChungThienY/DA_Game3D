"""Dau hieu o dat nang duoi nuoc: 4 chom nui da o goc + ke sang chu L sat mat nuoc.
blender -b --factory-startup --python tile_hint.py   (goc toa do = tam mat o, Z len, o 2 x 2 m)"""
import bpy, bmesh, math, os, random
from mathutils import Vector, noise
ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "../../.."))
OUT = ROOT + "/Assets/_Project/Art/Chapter03_04/Arrow/Models/TileHint_AnNui.fbx"
bpy.ops.wm.read_factory_settings(use_empty=True); R = random.Random(7)
bm = bmesh.new(); uv = bm.loops.layers.uv.new("UVMap")

def peak(cx, cy, r, h, lean):
    """chom nui nhieu mat; bang 1 vach sang thut vao giua than"""
    n = 7; rot = R.random() * 6.28
    prof = [(-.10, 1.12, 0), (.10, .98, 0), (.46, .66, 0), (.485, .56, 1), (.575, .50, 1), (.60, .53, 0), (.84, .24, 0)]
    rings = []
    for z, k, _ in prof:
        ring = []
        for i in range(n):
            a = rot + i / n * 6.283; j = 1 + .17 * noise.noise(Vector((cx * 5 + math.cos(a) * 1.3, cy * 5 + math.sin(a) * 1.3, z * 1.1)))
            zig = (.035 if i % 2 else -.035) * (h / .4) if .4 < z < .65 else 0
            ring.append(bm.verts.new((cx + lean[0] * max(z, 0) + math.cos(a) * r * k * j, cy + lean[1] * max(z, 0) + math.sin(a) * r * k * j, z * h + zig)))
        rings.append(ring)
    tip = bm.verts.new((cx + lean[0], cy + lean[1], h))
    for q in range(len(rings) - 1):
        for i in range(n):
            f = bm.faces.new((rings[q][i], rings[q][(i + 1) % n], rings[q + 1][(i + 1) % n], rings[q + 1][i])); f.material_index = 1 if prof[q][2] and prof[q + 1][2] else 0
    for i in range(n): bm.faces.new((rings[-1][i], rings[-1][(i + 1) % n], tip))

def bar(x0, y0, x1, y1, z0, z1, m):
    b = bmesh.ops.create_cube(bm, size=1)["verts"]
    for v in b: v.co = Vector(((x0 + x1) / 2 + v.co.x * (x1 - x0), (y0 + y1) / 2 + v.co.y * (y1 - y0), (z0 + z1) / 2 + v.co.z * (z1 - z0)))
    for f in {f for v in b for f in v.link_faces}: f.material_index = m if f.normal.z > .5 or f.calc_center_median().z > z1 - 1e-4 else 0

for sx in (-1, 1):
    for sy in (-1, 1):
        peak(.87 * sx, .87 * sy, .125, .46, (-.02 * sx, -.02 * sy))
        peak(.66 * sx, .90 * sy, .085, .31, (.02 * sx, 0))
        peak(.90 * sx, .66 * sy, .080, .28, (0, .02 * sy))
        for k in (0, 1):                                            # ke sang chu L, mat tren cao hon mat nuoc rut 3 cm
            a, b, c, d = sorted((.33 * sx, .57 * sx)) + sorted((.885 * sy, .925 * sy)) if k == 0 else sorted((.885 * sx, .925 * sx)) + sorted((.33 * sy, .57 * sy))
            bar(a - .02, c - .02, b + .02, d + .02, -.02, .118, 0); bar(a, c, b, d, .10, .132, 1)
bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
for f in bm.faces:
    f.smooth = False; a = max(range(3), key=lambda i: abs(f.normal[i]))
    for l in f.loops: c = l.vert.co; l[uv].uv = ((c.y, c.z), (c.x, c.z), (c.x, c.y))[a]
me = bpy.data.meshes.new("TileHint_AnNui"); bm.to_mesh(me); o = bpy.data.objects.new("TileHint_AnNui", me); bpy.context.collection.objects.link(o)
for n in ("Stone", "Glow"): me.materials.append(bpy.data.materials.new(n))
o.select_set(True); bpy.context.view_layer.objects.active = o
bpy.ops.export_scene.fbx(filepath=OUT, use_selection=True, axis_forward="-Z", axis_up="Y", apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
bpy.ops.wm.save_as_mainfile(filepath=os.path.dirname(os.path.abspath(__file__)) + "/TileHint.blend", compress=True)
print("[hint] tris", sum(len(p.vertices) - 2 for p in me.polygons), "dims", tuple(round(x, 2) for x in o.dimensions))
