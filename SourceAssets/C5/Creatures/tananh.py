# -*- coding: utf-8 -*-
"""Tan Anh Khac Co: cao 1,8 m, 20 xuong (gom 3 manh dong co bay quanh), LOD0 ~4.200 tam giac. Hinh 6 PDF."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from c5 import *
SZ = 512 if DRAFT else 1024
bpy.ops.wm.read_factory_settings(use_empty=True)
K = "skin"
MATS = {"skin": (lin("#231C33"), 0, .36), "bronze": (lin("#3F7668"), .45, .48), "gold": (lin("#B98A43"), .85, .52), "dark": (lin("#08060B"), 0, .15), "eye": (lin("#0B0710"), 0, .3)}
SK = ["Spine_02", "Spine_01", "Pelvis", "Tail_01", "Tail_02"]
s = Sculpt((-.62, -.46, -.02), (.62, .50, 1.66), .0085 if DRAFT else .0056)
TP = [(0, .05, 1.06), (0, .06, .94), (0, .06, .80), (.0, .05, .66), (.03, .03, .52), (.07, .0, .38), (.05, .02, .25), (-.06, .08, .15), (-.17, .14, .10), (-.22, .12, .04), (-.14, .06, .0)]
s.chain(TP, [.095, .118, .092, .092, .112, .104, .080, .056, .036, .018, .004], n=44, bone=SK, k=.03, mat=K, sq=(1, .82))
for q, ph, ax, r, w in ((1, 0, .10, .032, 1), (-1, .6, .105, .032, 1), (1, 1.9, .08, .025, 1.6)):
    C0 = spline(TP, 40)[12:37]; C1 = [c + np.array([q * ax * (.75 + .55 * math.sin(i * .27 * w + ph)) * (1 - (i / 25) ** 2.2), .03 * math.cos(i * .3 + ph) + .02, 0]) for i, c in enumerate(C0)]; s.chain(C1, list(np.interp(np.linspace(0, 5, 25), range(6), [r * .8, r * 1.15, r, r * .95, r * .6, .004])), n=25, bone=SK[2:], k=.014, mat=K, smooth=False)
s.ell((.060, -.035, 1.005), (.085, .045, .060), (8, 10, -8), bone="Spine_02", mir=1, k=.025, mat=K)
for i in range(3): s.ell((.066, -.020 + .012 * i, .925 - .048 * i), (.042, .036, .014), (0, 26, 20), bone="Spine_01", mir=1, k=.009, mat=K)
s.chain([(0, .05, 1.08), (0, .0, 1.16), (0, -.02, 1.24)], [.060, .052, .075], bone=["Spine_02", "Neck", "Head"], k=.03, mat=K); s.ell((0, .0, 1.30), (.165, .150, .235), bone="Head", k=.03, mat=K)
s.chain([(.04, .05, 1.075), (.13, .045, 1.08), (.205, .03, 1.055)], [.048, .050, .054], bone=["Spine_02", "Shoulder*"], mir=1, k=.03, mat=K)
s.ell((.225, .025, 1.035), (.060, .060, .066), bone="UpperArm*", mir=1, k=.022, mat=K); s.chain([(.225, .025, 1.035), (.275, .035, .93), (.315, .04, .825)], [.048, .041, .031], bone="UpperArm*", mir=1, k=.018, mat=K)
s.chain([(.315, .04, .825), (.340, .005, .74), (.355, -.045, .64), (.358, -.065, .585)], [.032, .038, .026, .021], bone="ForeArm*", mir=1, k=.018, mat=K); s.ell((.360, -.078, .550), (.031, .021, .038), (18, 0, 0), bone="Hand*", mir=1, k=.012, mat=K)
for (a, b, c, d), r in ((((.345, -.092, .545), (.334, -.124, .490), (.330, -.126, .432), (.326, -.100, .372)), .0135), (((.358, -.090, .538), (.356, -.128, .478), (.356, -.130, .412), (.352, -.102, .345)), .0140), (((.373, -.084, .538), (.378, -.116, .482), (.381, -.116, .416), (.376, -.088, .355)), .0132), (((.384, -.074, .545), (.397, -.098, .497), (.402, -.098, .445), (.396, -.074, .392)), .0120)): s.chain([a, b, c, d], [r, r * .95, r * .85, .0022], bone="Hand*", mir=1, k=.005, mat=K)
s.chain([(.338, -.080, .562), (.306, -.104, .526), (.293, -.120, .480), (.302, -.120, .436)], [.016, .014, .0115, .0022], bone="Hand*", mir=1, k=.006, mat=K)
def disp(x, y, z): f = noise(x * 2.2, y * 2.2, z * .7 + .25 * noise(x, y, z, 3, 8), 8, 3); return -(.004 + .005 * ss(.7, .5, z)) * np.clip(np.abs(f) * 2.4 - .25, -.25, .6) - .0012 * noise(x, y, z, 22, 4)
s.displace(disp)
def base(P, N, C, M, G):
    cv = s.convex(P, 4); fl = noise(P[:, 0] * 2, P[:, 1] * 2, P[:, 2] * .6, 9, 14); f = np.clip(cv * 2.2 - .15 + .25 * np.clip(fl, 0, 1), 0, .8)[:, None]; C[:] = C * (1 - f) + lin("#4E3D70") * f
    v = np.clip(fl * 1.2, 0, .5)[:, None] * (P[:, 2:] < .75); C[:] = C * (1 - v) + lin("#5B2E91") * .5 * v
    h = (P[:, 0] > .28) * ss(.70, .50, P[:, 2]); G[:] = lin("#8A4FFF") * (.75 * h)[:, None] * np.clip(.55 + cv * 1.5, .2, 1)[:, None]; C[:] = C * (1 - .7 * h[:, None]) + lin("#8A5FE0") * .7 * h[:, None]      # ban tay trai phat sang tim
hi, body = finish("TanAnh_Body", s, 2000, MATS, base, None, SZ, .03, symmetric=False); bpy.data.objects.remove(hi)
# ================================================================ mat na trai xoan lon, nhan, xoan oc tran
O = np.array((0, -.10, 1.27)); q = lambda x, y, z: (x, O[1] + y, O[2] + z)
m = Sculpt((-.26, -.36, .90), (.26, .08, 1.64), .0056 if DRAFT else .0036); B = dict(bone="Head", mat="bronze"); D_ = dict(bone="Head", mat="dark", op=-1)
m.ell(q(0, .01, .045), (.205, .155, .270), k=.01, **B); m.chain([q(0, .0, -.08), q(0, -.02, -.205), q(0, -.02, -.262)], [.165, .096, .045], k=.05, sq=(0, 1), **B)
m.ell(q(0, .055, .04), (.186, .155, .256), k=.005, **D_); m.chain([q(0, .05, -.08), q(0, .03, -.22)], [.146, .075], k=.005, **D_); m.box(q(0, .235, 0), (.4, .185, .5), k=.005, rd=.002, **D_)
m.chain([q(0, -.140, .075), q(0, -.150, .010), q(0, -.185, -.065), q(0, -.165, -.085)], [.010, .014, .023, .009], k=.012, **B); m.ell(q(.018, -.158, -.072), (.016, .017, .011), mir=1, k=.008, **B)
m.chain([q(.012, -.144, .085), q(.068, -.135, .118), q(.142, -.080, .098)], [.008, .010, .004], mir=1, k=.008, **B)
m.ell(q(.083, -.135, .035), (.064, .060, .0215), (0, -10, 0), k=.005, mir=1, **D_); m.ell(q(.083, -.072, .035), (.066, .03, .026), k=.001, mir=1, bone="Head", mat="eye")
m.chain([q(.024, -.146, .022), q(.083, -.137, .004), q(.150, -.072, .038)], [.003, .0055, .003], mir=1, k=.004, **B); m.chain([q(.024, -.146, .046), q(.083, -.138, .066), q(.150, -.072, .058)], [.003, .005, .003], mir=1, k=.004, **B)
m.ell(q(0, -.130, -.150), (.044, .035, .0080), k=.003, **D_); m.ell(q(0, -.132, -.138), (.046, .020, .0115), k=.008, **B); m.ell(q(0, -.130, -.164), (.036, .020, .0125), k=.008, **B)
m.displace(lambda x, y, z: -.0011 * noise(x, y, z, 22, 3) - .0005 * noise(x, y, z, 60, 4))
z0 = O[2]; PT = mirx([sp2(.052, z0 + .205, .038, 1.7, 180, 1, .0032), sp2(.112, z0 + .150, .030, 1.6, 90, -1, .0030), sp2(.135, z0 - .055, .026, 1.5, 100, 1, .0028), [(.016, z0 + .11, .003), (.03, z0 + .155, .003), (.012, z0 + .24, .003), (.0, z0 + .285, .003)], [(.105, z0 - .005, .0028), (.118, z0 - .10, .0032), (.085, z0 - .17, .0028), (.045, z0 - .215, .0024)], [(.172, z0 + .10, .0028), (.178, z0 + .0, .0032), (.150, z0 - .11, .0028), (.085, z0 - .205, .0026)]])
CR = [[(-.175, z0 + .16, .006), (-.135, z0 + .145, .0045), (-.145, z0 + .115, .003), (-.110, z0 + .095, .0015)], [(.07, z0 - .25, .006), (.062, z0 - .205, .004), (.078, z0 - .18, .0015)]]
def mbase(P, N, C, M, G):
    g = M[:, 0] > .3; F = (P[:, 1] < -.14) * g; pt = (lines_xz(P, PT) * F)[:, None]; cv = m.convex(P, 5); n = noise(P[:, 0], P[:, 1], P[:, 2], 14, 40) + .5 * noise(P[:, 0], P[:, 1], P[:, 2], 44, 41)
    w = np.clip(.5 * n - .05 - cv, 0, .5)[:, None] * g[:, None]; C[:] = C * (1 - w) + lin("#28503F") * w; e = np.clip(cv * 1.6 - .25 - .2 * n, 0, .5)[:, None] * g[:, None]; C[:] = C * (1 - e) + lin("#86AE92") * e; C[:] = C * (1 - .85 * pt) + lin("#17342B") * .85 * pt
    rm = (g & (P[:, 1] > -.115) & (np.abs(N[:, 1]) < .9))[:, None] * .8; C[:] = C * (1 - rm) + lin("#A67C3C") * rm; ck = (lines_xz(P, CR) * F)[:, None]; C[:] = C * (1 - ck) + lin("#0A0A0A") * ck
    x = np.abs(P[:, 0]) - .083; r = np.hypot(x / .016, (P[:, 2] - z0 - .035) / .016); e = (r < 1.4) & ~g & (P[:, 1] < -.13) & (P[:, 1] > -.21); G[e] = (lin("#8A4FFF") * np.clip(1.6 - r, 0, 1)[:, None])[e]
mhi, mask = finish("TanAnh_Mask", m, 820, MATS, mbase, None, SZ, .016, aodist=.08, symmetric=False); bpy.data.objects.remove(mhi)
# ================================================================ 3 manh dong co hinh thoi xeo
RO = np.array((0, .10, 1.02)); RR = .66; AN = (35, 155, 275); g = Sculpt((-.80, -.02, .20), (.80, .22, 1.84), .0085 if DRAFT else .0050); SHP = []
for i, a in enumerate(AN):
    a_ = math.radians(a); c = RO + RR * np.array((math.sin(a_), 0, math.cos(a_))); t = a_ + .35; A = np.array((math.cos(t), -math.sin(t))); Bv = np.array((math.sin(t), math.cos(t))); SHP.append((c, A, Bv))
    def f(X, Y, Z, c=c, A=A, Bv=Bv):
        u = (X - c[0]) * A[0] + (Z - c[2]) * A[1]; v = (X - c[0]) * Bv[0] + (Z - c[2]) * Bv[1]; u = u - v * .18; d = (np.abs(u) / .085 + np.abs(v) / .150 - 1) * .074; d = np.maximum(d, np.abs(u) - .070); return np.maximum(d, np.abs(Y - c[1]) - (.020 + .012 * np.clip(-d / .04, 0, 1))).astype(F32)
    g._add(f, c - .17, c + .17, .002, "bronze", f"Shard_{i + 1}")
g.displace(lambda x, y, z: .0030 * noise(x, y, z, 10, 3) + .0012 * noise(x, y, z, 34, 4))
def gbase(P, N, C, M, G):
    n = noise(P[:, 0], P[:, 1], P[:, 2], 14, 40); w = np.clip(.7 * n - .05, 0, .5)[:, None]; C[:] = C * (1 - w) + lin("#28503F") * w; cv = g.convex(P, 4); e = np.clip(cv * 1.8 - .2, 0, .8)[:, None]; C[:] = C * (1 - e) + lin("#B98A43") * e
    for c, A, Bv in SHP:
        u = (P[:, 0] - c[0]) * A[0] + (P[:, 2] - c[2]) * A[1]; v = (P[:, 0] - c[0]) * Bv[0] + (P[:, 2] - c[2]) * Bv[1]; k = np.hypot(u, v) < .16; r = np.hypot(u - v * .18, v * .62); a = np.arctan2(v * .62, u - v * .18) / (2 * np.pi); sw = np.clip(1.5 - np.abs(((r / .020 - a) % 1) - .5) * .020 / .0040, 0, 1) * (r < .050) * k * (np.abs(N[:, 1]) > .5); C[:] = C * (1 - .85 * sw[:, None]) + lin("#D9B468") * .85 * sw[:, None]; G[:] += lin("#F2B84B") * .30 * sw[:, None]
gh, shard = finish("TanAnh_Manh", g, 330, MATS, gbase, None, SZ // 2, .014, aodist=.05, symmetric=False); bpy.data.objects.remove(gh)
BONES = mirror_bones([("Root", None, (0, 0, 0), (0, .15, 0)), ("Pelvis", "Root", (0, .05, .62), (0, .06, .74)), ("Spine_01", "Pelvis", (0, .06, .74), (0, .06, .90)), ("Spine_02", "Spine_01", (0, .06, .90), (0, .05, 1.08)), ("Neck", "Spine_02", (0, .05, 1.08), (0, -.01, 1.18)), ("Head", "Neck", (0, -.01, 1.18), (0, -.03, 1.50)),
    ("Shoulder*", "Spine_02", (.04, .05, 1.075), (.205, .03, 1.055)), ("UpperArm*", "Shoulder*", (.218, .027, 1.045), (.315, .04, .825)), ("ForeArm*", "UpperArm*", (.315, .04, .825), (.358, -.066, .583)), ("Hand*", "ForeArm*", (.358, -.066, .583), (.358, -.12, .47)), ("Tail_01", "Pelvis", (.01, .045, .58), (.06, .01, .33)), ("Tail_02", "Tail_01", (.06, .01, .33), (-.17, .13, .08)), ("Orbit", "Root", tuple(RO), (RO[0], RO[1] + .2, RO[2]))] + [(f"Shard_{i + 1}", "Orbit", tuple(c), tuple(c + np.array((0, 0, .12)))) for i, (c, A, Bv) in enumerate(SHP)])
arm = rig("Rig_TanAnh", BONES); names = [b[0] for b in BONES]; print("[BONES]", len(names)); skinq(s, body, arm, names); skinq(m, mask, arm, names, 0); skinq(g, shard, arm, names, 0, .002)
smoke_tex(TEX + "/T_C5_HacAnh_D.png", "#211C2E", "#453A5C", "#7D7396"); K_ = Smoke()
for p, d, L, r, ph, hk, mi in (((0, .05, 1.50), (0, .5, .9), .26, .050, .5, -110, 0), ((.08, .05, 1.48), (.3, .7, .8), .34, .048, 2.2, 130, 1), ((0, .10, 1.42), (.05, 1, .45), .46, .062, 3.4, 140, 0), ((.12, .06, 1.36), (.35, .9, .35), .40, .050, .6, -120, 1), ((.12, .08, 1.22), (.3, 1, .1), .36, .044, 2.8, 130, 1)): K_.add(p, d, L, r * 1.35, "Head", ph=ph, hook=hk, mir=mi, lag="Spine_02", lagw=.45, seg=7)
for p, d, L, r, b, ph, hk in (((.20, .06, 1.08), (.4, .5, .8), .26, .032, "Shoulder*", .6, 130), ((.27, .05, .95), (.5, .5, .7), .20, .022, "UpperArm*", 2.4, -110), ((.33, .03, .78), (.4, .6, .6), .22, .024, "ForeArm*", .6, 120), ((.08, .12, 1.02), (.1, 1, .3), .34, .042, "Spine_02", 3.2, 120)): K_.add(p, d, L, r * 1.35, b, ph=ph, hook=hk, mir=1, up=(.3, .2, 1) if abs(d[2]) < .7 else (1, .2, 0), seg=6)
for p, d, L, r, b, ph, hk, u in (((.10, .04, .60), (.5, .1, -1), .26, .030, "Pelvis", .6, 150, (1, 0, 0)), ((-.09, .04, .58), (-.5, .1, -1), .26, .030, "Pelvis", .6, 150, (-1, 0, 0)), ((.10, .0, .36), (.8, .1, -.5), .28, .032, "Tail_01", 2.6, -130, (0, 0, 1)), ((-.02, .06, .20), (-.4, .8, .2), .28, .034, "Tail_02", .8, 140, (0, 0, 1)), ((-.14, .12, .12), (-.9, .3, .1), .24, .028, "Tail_02", 2.6, -150, (0, 0, 1))): K_.add(p, d, L, r * 1.35, b, ph=ph, hook=hk, up=u, seg=6)
K_.build("TanAnh_Smoke", TEX + "/T_C5_HacAnh_D.png", names, arm); rename_bones(arm)
OBS = [o for o in bpy.context.scene.objects if o.type == 'MESH' and o.parent == arm]; print("[TRIS]", sum(len(o.data.polygons) for o in OBS), [(o.name, len(o.data.polygons)) for o in OBS])
bpy.ops.wm.save_as_mainfile(filepath=HERE + "/TanAnhKhacCo_model.blend")
turn("tananh", (0, 0, .92), 2.05, (640, 640), close=((0, -.1, 1.2), (.4, -1, .05), .95))
