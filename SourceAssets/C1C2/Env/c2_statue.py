# -*- coding: utf-8 -*-
"""Lay the dang canh (ChimLac_Purify khung 60) cua mo hinh Chim Lac, luu luoi tinh cho tuong dong (data/lac_statue.npz, toa do Unity)."""
import bpy, os, numpy as np
H = os.path.dirname(os.path.abspath(__file__)); bpy.ops.wm.open_mainfile(filepath=H + "/../Creatures/ChimLac_anim.blend")
arm = bpy.data.objects["Rig_ChimLac"]; ad = arm.animation_data; act = bpy.data.actions["ChimLac_Purify"]
for t in ad.nla_tracks: t.mute = True
ad.action = act
if hasattr(ad, "action_slot") and act.slots: ad.action_slot = act.slots[0]
bpy.context.scene.frame_set(60); bpy.context.view_layer.update(); V, T, U, P, n = [], [], [], [], 0
for k, nm in enumerate(("ChimLac_Body_LOD1", "ChimLac_Feathers_LOD1")):
    o = bpy.data.objects[nm]; o.hide_viewport = False; o.hide_set(False); bpy.context.view_layer.update(); e = o.evaluated_get(bpy.context.evaluated_depsgraph_get()); m = e.to_mesh(); m.calc_loop_triangles(); M = np.array(o.matrix_world)
    v = np.empty(len(m.vertices) * 3); m.vertices.foreach_get("co", v); v = v.reshape(-1, 3) @ M[:3, :3].T + M[:3, 3]; t = np.array([x.vertices[:] for x in m.loop_triangles]); V.append(v); T.append(t + n); n += len(v); P.append(np.full(len(t), k)); e.to_mesh_clear()
V = np.concatenate(V); T = np.concatenate(T); V = np.stack([V[:, 0], V[:, 2], V[:, 1]], 1); T = T[:, ::-1]; V[:, 1] -= V[:, 1].min()          # Blender (x,y,z) mat -y -> Unity mat -z
print("STATUE", len(T), V.min(0), V.max(0)); np.savez(H + "/data/lac_statue.npz", V=V, T=T, P=np.concatenate(P))
