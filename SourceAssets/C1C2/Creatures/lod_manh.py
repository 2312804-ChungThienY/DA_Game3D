# -*- coding: utf-8 -*-
"""LOD1 (50%) co trong so + manh vo (mat na Hac Anh, than Ho Ve). Chay sau *_anim.py: sh run.sh lod_manh.py"""
import os, sys; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from cl import *
sys.path.insert(0, HERE + "/../../C3C4/Folk"); import manh; manh.ART = ART
MANH = {"HacAnh": ("Mask", 9, 3, "HacAnh_ManhMatNa"), "HoVeDa": ("HoVe_Body", 18, 5, "HoVeDa_Manh")}
for F in (sys.argv[sys.argv.index("--") + 1].split(",") if sys.argv[-1] not in ("--", "") else ("HacAnh", "HoVeDa", "HacAnhNem", "ChimLac")):
    bpy.ops.wm.open_mainfile(filepath=f"{HERE}/{F}_anim.blend"); sc = bpy.context.scene; sc.frame_set(0); arm = next(o for o in sc.objects if o.type == 'ARMATURE')
    obs = [o for o in sc.objects if o.type == 'MESH' and (o.parent == arm) and not o.name.endswith("_LOD1")]
    for o in [o for o in sc.objects if o.name.endswith("_LOD1") or "Manh" in o.name]: bpy.data.objects.remove(o)
    L = []
    for o in obs:
        d = o.copy(); d.data = o.data.copy(); d.name = o.name + "_LOD1"; d.data.name = d.name; sc.collection.objects.link(d); d.hide_set(False); d.hide_viewport = d.hide_render = False
        m = d.modifiers.new("Giam", 'DECIMATE'); m.ratio = .5; m.use_collapse_triangulate = True; bpy.ops.object.select_all(action='DESELECT'); d.select_set(True); bpy.context.view_layer.objects.active = d
        while d.modifiers[0] != m: bpy.ops.object.modifier_move_up(modifier=m.name)
        bpy.ops.object.modifier_apply(modifier=m.name); L.append(d)
    acts = sorted([a for a in bpy.data.actions if not a.name.startswith("Rig")], key=lambda a: a.name); print("[LOD]", F, [(o.name, len(o.data.polygons)) for o in obs + L], len(acts), flush=True)
    export_rig(F, arm, obs + L, acts)
    for d in L: d.hide_set(True); d.hide_render = True
    bpy.ops.wm.save_as_mainfile(filepath=f"{HERE}/{F}_anim.blend")
    if F in MANH:     # khong luu: manh chi o FBX
        n, k, s, f = MANH[F]; o = bpy.data.objects[n]
        if F == "HoVeDa":     # manh lay tu dang guc o F44 cua HoVe_Death de khong bat ve dang dung
            for t in list(arm.animation_data.nla_tracks): arm.animation_data.nla_tracks.remove(t)
            a = bpy.data.actions["HoVe_Death"]; arm.animation_data.action = a; arm.animation_data.action_slot = a.slots[0]; sc.frame_set(44)
        else:
            arm.animation_data_clear()
            for p in arm.pose.bones: p.matrix_basis = Matrix()
        bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get(); me = bpy.data.meshes.new_from_object(o.evaluated_get(dg), preserve_all_data_layers=True, depsgraph=dg); me.transform(o.matrix_world); q = bpy.data.objects.new("Nguon", me); sc.collection.objects.link(q); o = q
        if F == "HoVeDa":
            m = o.modifiers.new("G", 'DECIMATE'); m.ratio = .28; bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.object.modifier_apply(modifier="G")
        bpy.context.view_layer.update(); print("[KHOI]", [tuple(round(c, 2) for c in Vector(b)) for b in (o.bound_box[0], o.bound_box[6])]); manh.shatter(o, k, s, f)
