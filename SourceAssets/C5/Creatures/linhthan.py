# -*- coding: utf-8 -*-
"""Tuong/linh than: Son Tinh, Thuy Tinh (ban than, Hinh 5), tuong da ngoi Tien Sanh (Hinh 3), Kim Quy va Chim Lac dang linh than. sh run.sh linhthan.py [draft]"""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from c5 import *
ENV = E.ROOT + "/Assets/_Project/Art/Chapter05/Env"; os.makedirs(ENV + "/Models", exist_ok=True); SZ = 512 if DRAFT else 1024
bpy.ops.wm.read_factory_settings(use_empty=True)
MATS = {"skin": (lin("#C9974A"), .9, .55), "gold": (lin("#E0B25C"), .95, .62), "dark": (lin("#5A3A16"), .6, .3), "patina": (lin("#3F7668"), .4, .35), "stone": (lin("#7E7B6E"), 0, .22)}
K = dict(bone="Root", k=.03)
def face(s, z, w, m="skin", fem=0):
    """dau: mat -Y, tam dau z"""
    s.ell((0, .0, z), (.118 * w, .145 * w, .160 * w), k=.02, bone="Root", mat=m); s.ell((0, -.045, z - .085), (.078 * w, .085 * w, .075 * w), k=.04, bone="Root", mat=m)
    s.chain([(.014, -.138 * w, z + .045), (.055, -.134 * w, z + .060), (.095, -.095 * w, z + .046)], [.012, .016, .008], mir=1, k=.012, bone="Root", mat=m)
    s.chain([(0, -.140 * w, z + .035), (0, -.172 * w, z - .035)], [.013, .022 - .006 * fem], k=.014, bone="Root", mat=m); s.ell((.047, -.134 * w, z + .020), (.026, .020, .013), k=.006, mir=1, op=-1, bone="Root", mat="dark"); s.ell((.047, -.124 * w, z + .018), (.020, .016, .010), k=.004, mir=1, bone="Root", mat=m)
    s.ell((0, -.140 * w, z - .072), (.034, .020, .009), k=.008, bone="Root", mat=m); s.ell((0, -.136 * w, z - .090), (.028, .020, .011), k=.008, bone="Root", mat=m)
def simple(f=.35, c="#4A3010"):
    def base(P, N, C, M, G, s=None): cv = base.s.convex(P, 4); n = noise(P[:, 0], P[:, 1], P[:, 2], 12, 5); w = np.clip(-cv * 1.6 + .18 * n - .05, 0, f)[:, None]; C[:] = C * (1 - w) + lin(c) * w; h = np.clip(cv * 1.4, 0, .4)[:, None]; C[:] = C * (1 + h)
    return base
def out(s, name, tris, base, aod=.1, sym=False):
    base.s = s; hi, lo = finish(name, s, tris, MATS, base, None, SZ, .03, aodist=aod, symmetric=sym); bpy.data.objects.remove(hi); return lo

# ================================================================ SON TINH: vuong mien dinh nui, rau dai, giap vai hinh nui, than co bap
s = Sculpt((-.78, -.48, .0), (.78, .46, 2.12), .016 if DRAFT else .0088); B = dict(mat="skin", **K)
s.ell((0, .02, 1.26), (.34, .205, .25), **B); s.ell((.15, -.10, 1.30), (.155, .10, .115), mir=1, bone="Root", k=.04, mat="skin"); s.ell((0, .01, .92), (.25, .165, .26), bone="Root", k=.08, mat="skin")
for i in range(3): s.ell((.062, -.135 + .006 * i, 1.06 - .105 * i), (.058, .042, .048), mir=1, bone="Root", k=.014, mat="skin")
s.chain([(.36, .02, 1.42), (.53, .03, 1.14), (.50, -.14, .86)], [.125, .10, .075], mir=1, bone="Root", k=.05, mat="skin"); s.ell((.505, -.03, 1.20), (.10, .10, .13), mir=1, bone="Root", k=.04, mat="skin"); s.chain([(.50, -.14, .86), (.47, -.23, .74)], [.085, .070], mir=1, bone="Root", k=.03, mat="skin")
s.lathe((.515, -.10, .93), [(-.10, .105), (-.04, .118), (.05, .122), (.11, .112)], rot=(28, 0, 0), bone="Root", mat="gold", k=.004, mir=1) if hasattr(s, "lathe") else s.ell((.515, -.085, .95), (.115, .115, .12), mir=1, bone="Root", k=.006, mat="gold")
for i in range(4): a = i * .42; s.chain([(.47, -.24, .74), (.43 + .02 * i, -.30, .72 - .02 * i), (.40 + .02 * i, -.26, .66 - .02 * i)], [.030, .028, .022], mir=1, bone="Root", k=.01, mat="skin")
s.chain([(0, .02, 1.42), (0, -.02, 1.60)], [.105, .095], bone="Root", k=.04, mat="skin"); face(s, 1.72, 1.12)
# giap vai ba lop dinh nui
for i, (x, z, r, h) in enumerate(((.40, 1.50, .170, .16), (.50, 1.42, .150, .13), (.57, 1.32, .12, .10))): s.ell((x, .01, z), (r, r * 1.05, r * .52), (0, 32, 0), bone="Root", k=.008, mir=1, mat="gold"); s.chain([(x + .02, .01, z + .03), (x + .10, .02, z + .05 + h)], [.06, .004], mir=1, bone="Root", k=.02, mat="gold"); s.chain([(x - .02, -.11, z + .01), (x + .03, -.16, z + .02 + h * .7)], [.045, .004], mir=1, bone="Root", k=.02, mat="gold")
# rau, toc
for x, y, l, r in ((0, -.14, .42, .052), (.045, -.13, .38, .044), (.085, -.10, .32, .038)): s.chain([(x, y, 1.62), (x * 1.15, y - .04, 1.62 - l * .5), (x * .5, y - .01, 1.62 - l)], [r, r * .85, .004], mir=0 if x == 0 else 1, bone="Root", k=.016, mat="skin")
s.chain([(.03, -.165, 1.665), (.085, -.145, 1.645), (.12, -.125, 1.585)], [.016, .020, .005], mir=1, bone="Root", k=.008, mat="skin")
for x, y, b in ((.12, .04, .30), (.10, .12, .42), (.0, .15, .46)): s.chain([(x, y, 1.80), (x * 1.5, y + .05, 1.60), (x * 1.9, y + .03, 1.60 - b)], [.07, .065, .006], mir=0 if x == 0 else 1, bone="Root", k=.02, mat="skin")
# mien dinh nui
for i in range(9): a = math.radians(-100 + 25 * i); h = (.12, .15, .17, .22, .29, .22, .17, .15, .12)[i]; x, y = math.sin(a) * .135, -math.cos(a) * .150; s.chain([(x, y, 1.80), (x * 1.12, y * 1.12, 1.80 + h)], [.046, .004], bone="Root", k=.012, mat="gold")
s.ell((0, -.168, 1.83), (.03, .02, .04), bone="Root", k=.004, mat="patina")
# dai lung, hoa van nguc, tan thanh khoi mem o duoi
s.ell((0, .01, .76), (.255, .175, .075), bone="Root", k=.006, mat="gold"); s.ell((0, -.17, .76), (.085, .04, .085), bone="Root", k=.004, mat="gold"); s.ell((0, -.20, .76), (.045, .03, .045), bone="Root", k=.004, mat="patina")
s.chain([(0, .02, .70), (.05, .04, .42), (-.04, .02, .20), (.03, .02, .03)], [.24, .19, .10, .004], bone="Root", k=.05, mat="skin")
for a in range(6): t = a * 1.047; s.chain([(math.cos(t) * .20, math.sin(t) * .13, .70), (math.cos(t + .5) * .24, math.sin(t + .5) * .18, .46), (math.cos(t + 1.1) * .20, math.sin(t + 1.1) * .16, .24), (math.cos(t + 1.9) * .24, math.sin(t + 1.9) * .18, .10)], [.07, .062, .035, .003], bone="Root", k=.03, mat="skin")
st = out(s, "SonTinh", 3600, simple())

# ================================================================ THUY TINH: mien vo oc, toc song dai, giap vay, vay song nuoc
s = Sculpt((-.80, -.50, .0), (.80, .50, 2.12), .016 if DRAFT else .0088); B = dict(mat="skin", **K)
s.ell((0, .02, 1.30), (.235, .145, .20), **B); s.ell((0, .02, 1.02), (.165, .125, .20), bone="Root", k=.07, mat="skin"); s.ell((0, .02, .80), (.235, .170, .15), bone="Root", k=.07, mat="skin"); s.ell((0, -.065, 1.27), (.175, .110, .105), bone="Root", k=.05, mat="gold")
s.chain([(.235, .03, 1.42), (.37, .05, 1.17), (.47, -.10, 1.02)], [.072, .056, .044], mir=1, bone="Root", k=.04, mat="skin"); s.chain([(.47, -.10, 1.02), (.53, -.20, 1.06), (.56, -.25, 1.10)], [.044, .036, .010], mir=1, bone="Root", k=.02, mat="skin")
for i in range(3): s.chain([(.53, -.19, 1.05 + .012 * i), (.575 + .01 * i, -.25 - .012 * i, 1.09 + .025 * i)], [.018, .006], mir=1, bone="Root", k=.008, mat="skin")
s.chain([(0, .02, 1.44), (0, -.01, 1.60)], [.066, .060], bone="Root", k=.035, mat="skin"); face(s, 1.72, 1.0, fem=1)
# giap vay: co cao, vai vo so, vay xep hang
s.ell((0, .02, 1.475), (.135, .115, .06), bone="Root", k=.02, mat="gold")
for i in range(5): a = -50 + 25 * i; r = math.radians(a); s.chain([(.23, .02, 1.45), (.30 + .10 * math.cos(r), .02 - .13 * math.sin(r), 1.50 + .055 * math.cos(r * 1.5))], [.055, .024], mir=1, bone="Root", k=.012, mat="gold")
s.fine = True
for j in range(5):
    z = 1.20 - j * .075; w = (.165, .155, .150, .165, .190)[j]
    for i in range(6): a = math.radians(-62 + 124 * (i + .5 * (j % 2)) / 5.5); s.ell((math.sin(a) * w, .02 - math.cos(a) * (w * .78 + .012), z), (.036, .020, .046), (0, 0, math.degrees(a)), bone="Root", k=.005, mat="gold")
s.fine = False
# toc dai song
for x, y, sx, L, ph in ((.09, .06, .55, 1.15, 0), (.11, .00, .62, .95, 1.2), (.05, .12, .30, 1.25, 2.2), (.13, .05, .70, .72, 3.0)):
    t = np.linspace(0, 1, 8); s.chain([(x + sx * q ** 1.2 * .75 + .06 * math.sin(q * 8 + ph), y + .12 * q + .05 * math.cos(q * 7 + ph), 1.80 - L * q) for q in t], [.085 * (1 - q) ** .6 + .004 for q in t], mir=1, bone="Root", k=.02, mat="skin")
s.ell((0, .05, 1.78), (.135, .135, .13), bone="Root", k=.03, mat="skin")
# mien vo oc + sung san ho
for i in range(7): a = math.radians(-84 + 28 * i); h = (.11, .16, .20, .27, .20, .16, .11)[i]; x, y = math.sin(a) * .120, -math.cos(a) * .135; s.chain([(x, y, 1.80), (x * 1.25, y * 1.10, 1.80 + h * .6), (x * 1.22 + .02 * (i - 3) / 3, y * .95, 1.80 + h)], [.036, .026, .003], bone="Root", k=.010, mat="gold")
s.ell((0, -.150, 1.83), (.026, .018, .036), bone="Root", k=.004, mat="patina")
# vay song nuoc cuon
s.ell((0, .02, .72), (.245, .175, .05), bone="Root", k=.008, mat="gold"); s.chain([(0, .02, .74), (0, .03, .45), (0, .03, .18), (0, .02, .06)], [.24, .25, .22, .10], bone="Root", k=.05, mat="skin")
for a in range(9): t = a * .698; s.chain([(math.cos(t) * .22, math.sin(t) * .16, .70), (math.cos(t + .35) * .30, math.sin(t + .35) * .25, .42), (math.cos(t + .8) * .42, math.sin(t + .8) * .34, .20), (math.cos(t + 1.15) * .50, math.sin(t + 1.15) * .38, .22), (math.cos(t + 1.25) * .46, math.sin(t + 1.25) * .35, .31), (math.cos(t + 1.15) * .42, math.sin(t + 1.15) * .32, .28)], [.06, .062, .055, .040, .022, .004], bone="Root", k=.02, mat="skin")
tt = out(s, "ThuyTinh", 3600, simple())

# ================================================================ tuong da ngoi (mat -Y), da mon
s = Sculpt((-.62, -.60, .0), (.62, .46, 1.50), .016 if DRAFT else .0090); B = dict(mat="stone", bone="Root")
s.ell((0, .06, .78), (.25, .17, .30), k=.05, **B); s.ell((0, .04, .46), (.28, .22, .18), k=.07, **B); s.chain([(.12, .02, .40), (.44, -.22, .30), (.10, -.40, .22)], [.14, .115, .075], mir=1, k=.05, **B)
s.chain([(.24, .06, .98), (.38, .02, .70), (.30, -.22, .52), (.10, -.34, .48)], [.095, .078, .062, .050], mir=1, k=.04, **B); s.ell((0, -.36, .47), (.10, .055, .05), k=.03, **B); s.chain([(0, .05, 1.02), (0, .02, 1.16)], [.085, .080], k=.04, **B); face(s, 1.26, 1.0, "stone")
s.ell((0, .03, 1.31), (.130, .150, .12), k=.02, **B); s.ell((0, .05, 1.44), (.055, .055, .06), k=.02, **B); s.box((0, -.04, .08), (.54, .46, .08), k=.02, rd=.04, **B)
for j in range(5): s.chain([(-.22 + .02 * j, -.10, .92 - .07 * j), (0, -.16, .84 - .08 * j), (.22 - .02 * j, -.10, .92 - .07 * j)], [.012, .016, .012], k=.012, **B)
s.displace(lambda x, y, z: .010 * noise(x, y, z, 6, 3) + .005 * noise(x, y, z, 22, 4))
def stb(P, N, C, M, G): cv = s.convex(P, 4); n = noise(P[:, 0], P[:, 1], P[:, 2], 5, 5) + .5 * noise(P[:, 0], P[:, 1], P[:, 2], 17, 6); m = np.clip(N[:, 2] * .7 + n * .8 - .25, 0, .85)[:, None]; C[:] = C * (1 + .18 * n[:, None] - np.clip(-cv, 0, .5)[:, None]); C[:] = C * (1 - m) + lin("#4C5F33") * m; M[:] = M * (1 - m * 0)
stb.s = s; tg = out(s, "TuongDa", 1900, stb, .15)

# ================================================================ Kim Quy + Chim Lac dang linh than
def take(path, filt, name, tris, act=None, fr=0):
    with bpy.data.libraries.load(path) as (a, b): b.objects = list(a.objects); b.actions = [x for x in a.actions if x == act] if act else []
    L = []
    for o in b.objects:
        if o: bpy.context.scene.collection.objects.link(o)
    if act:
        r = next(o for o in b.objects if o and o.type == 'ARMATURE'); r.animation_data_clear(); r.animation_data_create().action = b.actions[0]
        if getattr(b.actions[0], "slots", None): r.animation_data.action_slot = b.actions[0].slots[0]
        bpy.context.scene.frame_set(fr)
    bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get()
    for o in b.objects:
        if o and o.type == 'MESH' and filt(o.name): me = bpy.data.meshes.new_from_object(o.evaluated_get(dg), preserve_all_data_layers=True, depsgraph=dg); me.transform(o.matrix_world); q = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(q); L.append(q)
    print("[LAY]", path.split("/")[-1], [(o.name, o.type) for o in b.objects if o][:14]); [bpy.data.objects.remove(o) for o in b.objects if o]
    o = join(L, name); n = len(o.data.polygons)
    if n > tris: m = o.modifiers.new("d", 'DECIMATE'); m.ratio = tris / n; bpy.context.view_layer.objects.active = o; bpy.ops.object.modifier_apply(modifier="d")
    return o
C12 = E.ROOT + "/SourceAssets/C1C2"
kq = take(C12 + "/Env/KimQuy2.blend", lambda n: n in ("Carapace_LOD0", "Body_LOD0"), "KimQuy", 99999)
kq.data.transform(__import__("mathutils").Matrix.Scale(.84, 4) @ __import__("mathutils").Matrix.Translation((0, 0, -1.1))); m_ = kq.modifiers.new("d", "DECIMATE"); m_.ratio = min(1, 4200 / len(kq.data.polygons)); bpy.context.view_layer.objects.active = kq; bpy.ops.object.modifier_apply(modifier="d")          # ban 2: bo de, co bang linh cu
cl_ = take(C12 + "/Creatures/ChimLac_anim.blend", lambda n: n.endswith("_LOD1") or "LOD" not in n, "ChimLac", 4200, "ChimLac_Fly", 6)
for o, n in ((st, "SonTinh"), (tt, "ThuyTinh"), (tg, "TuongDa"), (kq, "KimQuy"), (cl_, "ChimLac")):
    P = np.array([o.matrix_world @ v.co for v in o.data.vertices]); print("[LINH]", n, len(o.data.polygons), P.min(0).round(2), P.max(0).round(2), [m.name if m else None for m in o.data.materials])
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
    bpy.ops.export_scene.fbx(filepath=f"{ENV}/Models/L_{n}.fbx", use_selection=True, axis_forward='-Z', axis_up='Y', apply_unit_scale=True, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, object_types={'MESH'}, mesh_smooth_type='OFF', add_leaf_bones=False, bake_anim=False)
for i, o in enumerate((st, tt, tg, kq, cl_)): o.location.x += i * 2.6 - 5.2
bpy.ops.wm.save_as_mainfile(filepath=HERE + "/LinhThan.blend"); studio((2000, 700)); shot(QA + "/linhthan_sheet.png", (0, 0, 1.1), (.15, -1, .10), 13.5)
