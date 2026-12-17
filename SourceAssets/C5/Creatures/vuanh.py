# -*- coding: utf-8 -*-
"""Vu Anh Linh Mach: cao 1,1 m, 10 xuong, LOD0 ~2.200 tam giac: mat na cau nut vo + lua khoi. Hinh 6 PDF."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from c5 import *
SZ = 512 if DRAFT else 1024
bpy.ops.wm.read_factory_settings(use_empty=True)
MATS = {"skin": (lin("#241A36"), 0, .2), "gold": (lin("#B98A43"), .85, .52), "dark": (lin("#08060B"), 0, .15), "eye": (lin("#150C22"), 0, .3)}
CZ = .46; KB = dict(mat="skin")
s = Sculpt((-.50, -.36, .0), (.50, 1.02, 1.14), .0085 if DRAFT else .0056)
s.ell((0, .02, CZ), (.335, .30, .335), bone="Body", k=.03, **KB)
s.chain([(0, .12, CZ + .02), (0, .36, CZ + .05), (.02, .58, CZ + .10), (-.02, .78, CZ + .06), (.02, .97, CZ + .13)], [.27, .205, .130, .065, .005], bone=["Body", "Back_1", "Back_2", "Back_3"], k=.05, **KB)
for P, R_, b, mi in (([(.10, .06, CZ + .26), (.14, .10, CZ + .40), (.07, .15, CZ + .50), (.12, .19, CZ + .60)], [.115, .085, .045, .004], ["Body", "Top_1", "Top_2"], 0), ([(-.08, .06, CZ + .26), (-.15, .10, CZ + .37), (-.10, .16, CZ + .45), (-.17, .20, CZ + .53)], [.11, .075, .038, .004], ["Body", "Top_1", "Top_2"], 0), ([(.0, .10, CZ + .28), (-.02, .16, CZ + .44), (.03, .22, CZ + .55), (-.01, .26, CZ + .64)], [.12, .085, .04, .004], ["Body", "Top_1", "Top_2"], 0),
        ([(.24, .06, CZ + .10), (.35, .10, CZ + .18), (.37, .16, CZ + .29), (.44, .22, CZ + .36)], [.11, .075, .038, .004], ["Body", "Side*"], 1), ([(.24, .06, CZ - .10), (.35, .11, CZ - .08), (.40, .18, CZ + .02), (.46, .24, CZ + .06)], [.10, .070, .034, .004], ["Body", "Side*"], 1), ([(.12, .06, CZ - .24), (.20, .14, CZ - .30), (.18, .26, CZ - .33), (.25, .36, CZ - .30)], [.10, .070, .034, .004], ["Body", "Back_1"], 1),
        ([(.12, .30, CZ + .12), (.20, .48, CZ + .22), (.17, .64, CZ + .24), (.24, .80, CZ + .34)], [.11, .075, .036, .004], ["Back_1", "Back_2", "Back_3"], 1), ([(.06, .34, CZ - .08), (.12, .54, CZ - .12), (.07, .72, CZ - .08), (.12, .90, CZ - .12)], [.10, .065, .032, .004], ["Back_1", "Back_2", "Back_3"], 1)): s.chain(P, R_, bone=b, mir=mi, k=.045, **KB)
def disp(x, y, z): f = noise(x * 2, y * .8, z * 1.4 + .3 * noise(x, y, z, 3, 8), 8, 3); return -.011 * np.clip(np.abs(f) * 2.4 - .25, -.3, .6)
s.displace(disp)
def base(P, N, C, M, G):
    cv = s.convex(P, 4); fl = noise(P[:, 0] * 2, P[:, 1] * .8, P[:, 2] * 1.4, 9, 14); d = np.sqrt(P[:, 0] ** 2 + (P[:, 1] - .02) ** 2 + (P[:, 2] - CZ) ** 2); t = ss(.30, .62, d); f = np.clip(.75 * t + .35 * fl * t + cv, 0, .9)[:, None]; C[:] = C * (1 - f) + lin("#5B3A86") * f; G[:] = lin("#5B2E91") * .16 * t[:, None]
hi, body = finish("VuAnh_Body", s, 900, MATS, base, None, SZ, .04, symmetric=False); bpy.data.objects.remove(hi)
# ================================================================ mat na cau: mieng zic zac, mat hoc den, vet nut
m = Sculpt((-.38, -.42, .08), (.38, .06, .84), .0062 if DRAFT else .0040); B = dict(bone="Mask", mat="gold"); D_ = dict(bone="Mask", mat="dark", op=-1); R = .345
m.ell((0, .0, CZ), (R, R * .97, R), k=.01, **B); m.ell((0, .035, CZ), (R - .030,) * 3, k=.004, **D_); m.box((0, .32, CZ), (.6, .29, .6), k=.006, rd=.003, **D_)
yf = lambda x, z: -.97 * math.sqrt(max(1e-4, R * R - x * x - (z - CZ) ** 2))
m.chain([(.030, yf(.03, CZ + .085) - .004, CZ + .085), (.12, yf(.12, CZ + .15) - .006, CZ + .150), (.235, yf(.235, CZ + .155) - .002, CZ + .155)], [.014, .024, .010], mir=1, k=.012, **B)
m.ell((.130, -.30, CZ + .045), (.092, .10, .052), (0, 14, 0), k=.010, mir=1, **D_); m.ell((.130, -.215, CZ + .045), (.095, .045, .060), k=.001, mir=1, bone="Mask", mat="eye")
m.chain([(0, yf(0, CZ + .06), CZ + .06), (0, yf(0, CZ - .03) - .018, CZ - .03)], [.012, .026], k=.016, **B)
Z = [(-.215, -.075), (-.155, -.135), (-.105, -.085), (-.050, -.150), (0, -.095), (.050, -.150), (.105, -.085), (.155, -.135), (.215, -.075)]
m.fine = True; m.chain([(x, yf(x, CZ + z), CZ + z) for x, z in Z], [.010] + [.016] * 7 + [.010], smooth=False, k=.003, sq=(1, 2.4), **D_)
CR = [[(.02, .34, .012), (.035, .27, .010), (-.01, .22, .008), (.02, .165, .006), (.0, .12, .002)], [(.035, .27, .007), (.10, .245, .005), (.13, .20, .002)], [(-.30, .13, .010), (-.24, .11, .007), (-.225, .07, .002)], [(.335, -.02, .010), (.265, -.035, .008), (.245, -.09, .005), (.20, -.10, .002)], [(-.16, -.30, .010), (-.14, -.24, .008), (-.175, -.20, .005), (-.15, -.16, .002)], [(-.14, -.24, .006), (-.07, -.225, .002)], [(.08, -.33, .009), (.095, -.26, .006), (.07, -.205, .002)]]
for c in CR: m.chain([(x, yf(x, CZ + z), CZ + z) for x, z, w in c], [w * .75 for x, z, w in c], smooth=False, k=.002, sq=(1, 1.9), **D_)
m.ell((.30, -.06, CZ + .20), (.05, .12, .04), (0, 40, 0), k=.004, **D_); m.fine = False
m.displace(lambda x, y, z: -.0016 * noise(x, y, z, 14, 3) - .0008 * noise(x, y, z, 40, 4))
PT = [[(x, CZ + z, w) for x, z, w in l] for l in mirx([[(a, b - CZ, w) for a, b, w in sp2(.245, CZ - .02, .040, 1.5, 60, 1, .0045)], [(a, b - CZ, w) for a, b, w in sp2(.105, CZ + .225, .036, 1.5, 0, -1, .0042)], [(.045, .155, .004), (.14, .195, .005), (.25, .20, .004)], [(.04, -.21, .004), (.12, -.195, .005), (.20, -.17, .004)]])]
def mbase(P, N, C, M, G):
    g = M[:, 0] > .5; F = (P[:, 1] < -.05) * g; pt = (lines_xz(P, PT) * F)[:, None]; C[:] = C * (1 - .8 * pt) + lin("#33230E") * .8 * pt; cv = m.convex(P, 5); n = noise(P[:, 0], P[:, 1], P[:, 2], 10, 40) + .5 * noise(P[:, 0], P[:, 1], P[:, 2], 30, 41); w = np.clip(.55 * n - .12 - 1.1 * cv, 0, .5)[:, None] * g[:, None]; C[:] = C * (1 - w) + lin("#4F4A2E") * w
    ck = (lines_xz(P, [[(x, CZ + z, w * .8) for x, z, w in c] for c in CR]) * (P[:, 1] < -.05))[:, None]; C[:] = C * (1 - ck) + lin("#0B0710") * ck; G[:] = lin("#8A4FFF") * .25 * ck; r = np.hypot((np.abs(P[:, 0]) - .125) / .026, (P[:, 2] - CZ - .045) / .026); e = (r < 1.5) & (P[:, 1] < -.1) & ~g; G[e] = (lin("#B98CFF") * np.clip(1.6 - r, 0, 1)[:, None])[e]; C[e] = lin("#B98CFF") * .5
mhi, mask = finish("VuAnh_Mask", m, 780, MATS, mbase, None, SZ, .016, aodist=.12, symmetric=False); bpy.data.objects.remove(mhi)
BONES = mirror_bones([("Root", None, (0, 0, 0), (0, .15, 0)), ("Body", "Root", (0, .04, CZ), (0, .04, CZ + .2)), ("Mask", "Body", (0, -.05, CZ), (0, -.30, CZ)), ("Back_1", "Body", (0, .22, CZ + .03), (0, .46, CZ + .07)), ("Back_2", "Back_1", (0, .46, CZ + .07), (0, .70, CZ + .08)), ("Back_3", "Back_2", (0, .70, CZ + .08), (0, .95, CZ + .12)), ("Top_1", "Body", (0, .08, CZ + .28), (0, .14, CZ + .44)), ("Top_2", "Top_1", (0, .14, CZ + .44), (0, .22, CZ + .60)), ("Side*", "Body", (.26, .08, CZ), (.42, .18, CZ + .12))])
arm = rig("Rig_VuAnh", BONES); names = [b[0] for b in BONES]; print("[BONES]", len(names)); skinq(s, body, arm, names); skinq(m, mask, arm, names, 0)
smoke_tex(TEX + "/T_C5_VuAnh_D.png", "#2E1F47", "#5B3A86", "#A07CD0"); K_ = Smoke()
for p, d, L, r, b, ph, hk, u, mi, lg in (((.05, .12, CZ + .30), (.1, .6, 1), .36, .060, "Top_1", .5, -110, (0, 1, 0), 1, "Top_2"), ((.22, .12, CZ + .24), (.5, .6, .8), .30, .050, "Side*", 2.2, 120, (0, 1, 0), 1, None), ((.30, .12, CZ), (.8, .8, .2), .28, .046, "Side*", .6, -120, (0, 0, 1), 1, None), ((.18, .14, CZ - .24), (.4, 1, -.2), .38, .050, "Body", 2.4, 130, (0, 0, 1), 1, "Back_1"), ((.0, .45, CZ + .14), (.05, 1, .35), .46, .062, "Back_1", 3.4, 130, (0, 0, 1), 0, "Back_3"), ((.08, .50, CZ), (.25, 1, -.1), .44, .054, "Back_2", .6, -120, (0, 0, 1), 1, "Back_3")): K_.add(p, d, L, r * 1.3, b, up=u, ph=ph, hook=hk, mir=mi, lag=lg, seg=6)
K_.build("VuAnh_Smoke", TEX + "/T_C5_VuAnh_D.png", names, arm); rename_bones(arm)
OBS = [o for o in bpy.context.scene.objects if o.type == 'MESH' and o.parent == arm]; print("[TRIS]", sum(len(o.data.polygons) for o in OBS), [(o.name, len(o.data.polygons)) for o in OBS])
bpy.ops.wm.save_as_mainfile(filepath=HERE + "/VuAnhLinhMach_model.blend")
turn("vuanh", (0, .2, .55), 1.5, (560, 560), close=((0, -.1, .5), (.5, -1, .1), .95))
