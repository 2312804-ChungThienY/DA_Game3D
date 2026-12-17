# -*- coding: utf-8 -*-
"""LOD1 co trong so + manh vo (mat na, vong trong). sh run.sh lod_manh5.py"""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from c5 import *
sys.path.insert(0, HERE + "/../../C3C4/Folk"); import manh; manh.ART = ART
CFG = {"HacSuongVuong": (.452, ("HSV_Mask", 14, 3, "HSV_ManhMatNa")), "HacAnhHoTruc": (.48, ("HoTruc_Mask", 9, 4, "HoTruc_ManhMatNa")), "TanAnhKhacCo": (.48, ("TanAnh_Mask", 9, 5, "TanAnh_ManhMatNa")), "VuAnhLinhMach": (.5, ("VuAnh_Mask", 10, 6, "VuAnh_ManhMatNa"))}
for F, (rt, mn) in CFG.items():
    bpy.ops.wm.open_mainfile(filepath=f"{HERE}/{F}_anim.blend"); sc = bpy.context.scene; sc.frame_set(0); arm = next(o for o in sc.objects if o.type == 'ARMATURE'); obs = [o for o in sc.objects if o.type == 'MESH' and o.parent == arm and not o.name.endswith("_LOD1")]; L = []
    for o in [o for o in sc.objects if o.name.endswith("_LOD1")]: bpy.data.objects.remove(o)
    for o in obs:
        d = o.copy(); d.data = o.data.copy(); d.name = o.name + "_LOD1"; d.data.name = d.name; sc.collection.objects.link(d); m = d.modifiers.new("Giam", 'DECIMATE'); m.ratio = rt; m.use_collapse_triangulate = True; bpy.ops.object.select_all(action='DESELECT'); d.select_set(True); bpy.context.view_layer.objects.active = d
        while d.modifiers[0] != m: bpy.ops.object.modifier_move_up(modifier=m.name)
        bpy.ops.object.modifier_apply(modifier=m.name); L.append(d)
    acts = sorted([a for a in bpy.data.actions if a.use_fake_user], key=lambda a: a.name); print("[LOD]", F, sum(len(o.data.polygons) for o in obs), sum(len(o.data.polygons) for o in L), [a.name for a in acts], flush=True); export_rig(F, arm, obs + L, acts)
    arm.animation_data_clear()
    for p in arm.pose.bones: p.matrix_basis = Matrix()
    def flat(o):
        bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get(); me = bpy.data.meshes.new_from_object(o.evaluated_get(dg), preserve_all_data_layers=True, depsgraph=dg); me.transform(o.matrix_world); q = bpy.data.objects.new("Nguon", me); sc.collection.objects.link(q); return q
    n, k, s, f = mn; manh.shatter(flat(bpy.data.objects[n]), k, s, f)
    if F == "HacSuongVuong":          # 4 manh vong roi, goc tai tam khoi, de phong va vo
        g = bpy.data.objects["HSV_Ring"]; P = []
        for i in range(4):
            q = flat(g); q.name = q.data.name = f"HSV_ManhVong_{i + 1}"; gi = g.vertex_groups[f"Ring_{i + 1}"].index; bm = bmesh.new(); bm.from_mesh(q.data); keep = {v.index for v in g.data.vertices if any(w.group == gi and w.weight > .5 for w in v.groups)}; bm.verts.ensure_lookup_table(); bmesh.ops.delete(bm, geom=[v for v in bm.verts if v.index not in keep], context='VERTS'); bm.to_mesh(q.data); bm.free(); bpy.ops.object.select_all(action='DESELECT'); q.select_set(True); bpy.context.view_layer.objects.active = q; bpy.ops.object.origin_set(type='ORIGIN_GEOMETRY', center='BOUNDS'); P.append(q)
        bpy.ops.object.select_all(action='DESELECT'); [q.select_set(True) for q in P]
        bpy.ops.export_scene.fbx(filepath=f"{ART}/Models/HSV_ManhVong.fbx", use_selection=True, axis_forward='-Z', axis_up='Y', apply_unit_scale=True, apply_scale_options='FBX_SCALE_ALL', object_types={'MESH'}, mesh_smooth_type='OFF', bake_anim=False); print("[MANH] vong", [len(q.data.polygons) for q in P])
