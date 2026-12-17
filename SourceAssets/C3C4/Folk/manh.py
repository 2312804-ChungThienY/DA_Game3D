# -*- coding: utf-8 -*-
"""Manh da vo cua Nghe / Ho: cat Voronoi, mat cat go ghe + vat lieu da trong rieng. sh run.sh manh.py nghe|ho
Chay sau anim.py: doc va ghi lai *_anim.blend, chi xuat FBX manh (khong dung toi rig)."""
import bpy, bmesh, os, sys, numpy as np
from mathutils import Vector, noise
HERE = os.path.dirname(os.path.abspath(__file__)); ART = os.path.abspath(HERE + "/../../../Assets/_Project/Art/Chapter03_04/Folk")


def shatter(ob, n, seed, fname):
    rg = np.random.default_rng(seed); P = np.array([ob.matrix_world @ v.co for v in ob.data.vertices]); C = P[rg.choice(len(P), 1)]; sc = bpy.context.scene
    while len(C) < n: d = np.min(np.linalg.norm(P[:, None] - C[None], axis=2), 1); C = np.vstack([C, P[rg.choice(len(P), p=d ** 2 / (d ** 2).sum())] * .8 + P.mean(0) * .2])
    for _ in range(3): k = np.linalg.norm(P[:, None] - C[None], axis=2).argmin(1); C = np.array([P[k == i].mean(0) if (k == i).any() else C[i] for i in range(n)])
    inner = bpy.data.materials.get("DaTrong") or bpy.data.materials.new("DaTrong"); out = []
    for i in range(n):
        bm = bmesh.new(); bm.from_mesh(ob.data); uv = bm.loops.layers.uv.active
        for f in bm.faces: f.material_index = 0
        for j in range(n):
            if i == j or not bm.verts: continue
            m = Vector((C[i] + C[j]) / 2); nn = Vector(C[j] - C[i]).normalized()
            r = bmesh.ops.bisect_plane(bm, geom=list(bm.verts) + list(bm.edges) + list(bm.faces), dist=1e-5, plane_co=m, plane_no=nn, clear_outer=True); ed = [e for e in r['geom_cut'] if isinstance(e, bmesh.types.BMEdge)]
            if ed:
                f = bmesh.ops.triangle_fill(bm, edges=ed, use_dissolve=False, use_beauty=True)
                for q in f['geom']:
                    if isinstance(q, bmesh.types.BMFace): q.smooth = False; q.material_index = 1
        if len(bm.faces) < 6: bm.free(); continue
        # mat cat: chia nho canh dai roi xo lech nhu da gay
        for _ in range(3):
            e = [e for e in bm.edges if e.link_faces and all(f.material_index == 1 for f in e.link_faces) and e.calc_length() > .075]
            if not e: break
            bmesh.ops.subdivide_edges(bm, edges=e, cuts=1, use_grid_fill=False); bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 3])
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        mv = []
        for v in bm.verts:
            if v.link_faces and all(f.material_index == 1 for f in v.link_faces):
                nr = sum((f.normal for f in v.link_faces), Vector()).normalized(); p = v.co; mv.append((v, nr * (.030 * noise.noise(p * 9) + .020 * noise.cell(p * 21) - .022)))
        for v, d in mv: v.co += d
        bmesh.ops.triangulate(bm, faces=bm.faces)
        for f in bm.faces:   # UV hop theo truc lon nhat, 2.2 lan/m
            if f.material_index == 1:
                a = max(range(3), key=lambda t: abs(f.normal[t])); u, w = [t for t in range(3) if t != a]
                for l in f.loops: l[uv].uv = (l.vert.co[u] * 2.2, l.vert.co[w] * 2.2)
        bm.faces.sort(key=lambda f: f.material_index); bm.faces.index_update()   # Unity xep submesh theo mat gap truoc
        me = bpy.data.meshes.new(f"{fname}_{len(out):02d}"); bm.to_mesh(me); bm.free(); o = bpy.data.objects.new(me.name, me); sc.collection.objects.link(o); me.materials.append(ob.data.materials[0]); me.materials.append(inner)
        bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.object.origin_set(type='ORIGIN_GEOMETRY', center='BOUNDS'); out.append(o)
    bpy.ops.object.select_all(action='DESELECT'); [o.select_set(True) for o in out]; bpy.context.view_layer.objects.active = out[0]
    bpy.ops.export_scene.fbx(filepath=f"{ART}/Models/{fname}.fbx", use_selection=True, axis_forward='-Z', axis_up='Y', apply_unit_scale=True, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, object_types={'MESH'}, mesh_smooth_type='FACE', add_leaf_bones=False, bake_anim=False)
    print("[MANH]", fname, len(out), "manh", sum(len(o.data.polygons) for o in out), "tam giac,", [len(o.data.materials) for o in out][:3], flush=True)
    for o in out: o.hide_render = True; o.hide_set(True)


if __name__ == "__main__":
    W = sys.argv[sys.argv.index("--") + 1]; F, L, N = {"nghe": ("Nghe", "NgheDa", 13), "ho": ("Ho", "HoDa", 14)}[W]
    bpy.ops.wm.open_mainfile(filepath=f"{HERE}/{F}_anim.blend")
    for o in [o for o in bpy.data.objects if "_Manh" in o.name]: bpy.data.objects.remove(o)
    for m in [m for m in bpy.data.meshes if "_Manh" in m.name]: bpy.data.meshes.remove(m)
    lo = bpy.data.objects[L]; shatter(lo, N, 5, L + "_Manh"); bpy.ops.wm.save_as_mainfile(filepath=f"{HERE}/{F}_anim.blend")
