# -*- coding: utf-8 -*-
"""blender -b --factory-startup --python c1_props.py : kien truc + dao cu Chuong 1 (H04-H12). Xuat K_*.fbx va C1_Kit.blend"""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit12 import *
bpy.ops.wm.read_factory_settings(use_empty=True)
MRo, MGl, MIr, MEm, MLa = "M12_Rope", "M12_MirrorGlass", "M12_Iron", "M12_Ember", "M12_LampGlow"


# ================================================================== cong vom
def arch_leaf(name, w, spring, seed, emblem, half=True):
    """Canh cua da hai la, dinh vom, khac hoi van; goc o chan giua."""
    p = Prop(name, seed); r = w + .03; gap = .022
    for e in (-1, 1):
        A = [(gap, 0), (r, 0), (r, spring + .1)] + [(math.cos(a) * r, spring + .1 + math.sin(a) * r) for a in np.linspace(.12, 1.5, 9)] + [(gap, spring + .1 + r)]; A = [(e * x, y) for x, y in A]; p.plate(A, -.14, .14, MS, 1.5)
        B = [(e * x, y) for x, y in [(gap + .16, .2), (r - .22, .2), (r - .22, spring + .05)] + [(math.cos(a) * (r - .22), spring + .1 + math.sin(a) * (r - .22)) for a in np.linspace(.12, 1.4, 8)]]
        p.tube([(x, y, -.15) for x, y in B + [B[0]]], .045, MS, 5)
        q = r * .44; y = .30 + q / 2
        while y + q / 2 < spring - .05: p.band((e * r * .52, y, -.145), (q * 1.25, q, .06), (0, 1)[int(y * 3) % 2], rep=1, sides=(0,)); y += q + .14
        p.torus((e * r * .22, spring * .52, -.22), .13, .022, MB, 14, 5); p.lathe([(.07, 0), (.05, .05), (.02, .08)], 8, MB, (e * r * .22, spring * .52 + .13, -.14), euler(-90))
    cy = spring + .25 if emblem != "seal" else spring * .86; R0 = w * (.50 if emblem != "seal" else .40)
    p.disc((0, cy, -.22), R0, "M12_DrumFaceGlow" if emblem == "seal" else "M12_DrumFace", 36, thick=.10, rim=MB); p.torus((0, cy, -.19), R0 * 1.06, .05, MB, 32, 5)
    if emblem == "seal":                               # an tron phat sang + tia anh sang (H08)
        p.torus((0, cy, -.17), R0 * 1.22, .028, "M12_WindGlow", 36, 5)
        for k in range(8): a = 6.28318 * k / 8; c, s = math.cos(a), math.sin(a); p.tube([(c * R0 * 1.22, cy + s * R0 * 1.22, -.165), (c * R0 * 1.75, cy + s * R0 * 1.75, -.16)], .022, "M12_WindGlow", 4)
    p.export()


arch_gate("Gate_Camp", 2.75, 3.0, 3); arch_leaf("Leaf_Camp", 2.75, 3.0, 4, "sun")
arch_gate("Gate_Mirror", 1.68, 2.45, 5, relief=False); arch_leaf("Leaf_Mirror", 1.68, 2.45, 6, "seal")
arch_gate("Gate_KimQuy", 2.25, 2.65, 7); arch_leaf("Leaf_KimQuy", 2.25, 2.65, 8, "sun")

# ------------------------------------------------------------------ cong trong dong Khu 3 (8,5 x 9,5)
p = Prop("Gate_Drum", 9); zf = -1.0
for e in (-1, 1): pilaster(p, e * 3.45, zf + .75, 1.15, 1.5, 5.9); p.band((e * 3.45, 6.05, zf + .75), (1.75, .42, 1.7), 0); p.box((e * 3.62, 6.36, zf + .75), (2.1, .24, 1.8), MS, .06)
p.ring((0, 6.1, zf), 2.55, 3.55, 1.5, 13, 0, 180, key=True); p.ring((0, 2.02, zf + .02), 2.12, 2.72, 1.3, 20, -38, 218)
for i in range(20):
    a = math.radians(-38 + 256 * (i + .5) / 20); p.push((math.cos(a) * 2.42, 2.02 + math.sin(a) * 2.42, zf - .01), euler(z=math.degrees(a) - 90)); p.band((0, 0, 0), (.42, .42, .03), 0, rep=1, sides=(0,)); p.pop()
p.wallblocks(-2.95, 2.95, 0, 6.3, zf + .35, .9, lambda a, b, c, d: math.hypot((a + b) / 2, (c + d) / 2 - 2.02) < 2.55 or min(math.hypot(x, y - 2.02) for x in (a, b) for y in (c, d)) < 2.2, .55)
p.wallblocks(-6.0, 6.0, 0, 7.4, zf + .55, .8, lambda a, b, c, d: abs((a + b) / 2) < 3.9 or (abs((a + b) / 2) > 5.2 and d > 5.2), .7); p.box((0, 6.9, zf + .9), (5.0, 4.4, .5), MS, .05)
p.disc((0, 6.15, zf - .28), 1.80, "M12_DrumFaceGlow", 56, thick=.42, rim=MB); p.torus((0, 6.15, zf - .24), 1.86, .085, MB, 48, 6); p.torus((0, 6.15, zf + .05), 2.05, .10, MP, 48, 6)
for e in (-1, 1):                                        # hoc hoi van cheo hai ben mat trong
    p.push((e * 2.2, 4.55, zf + .26), euler(z=e * 38)); p.band((0, 0, 0), (.95, .95, .06), 0, rep=1, sides=(0,)); p.pop()
p.box((0, .05, zf - .5), (7.2, .16, 1.6), MS, .05); p.export()
p = Prop("Leaf_Drum", 10); p.disc((0, 2.02, -.20), 2.10, "M12_SealDoor", 56, thick=.40, rim=MS); p.torus((0, 2.02, -.19), 2.0, .07, MS, 48, 5); p.disc((0, 2.02, -.28), .36, "M12_DrumFace", 28, thick=.08, rim=MB)
for e in (-1, 1): p.torus((e * .55, 1.75, -.27), .15, .025, MB, 14, 5)
p.export()

# ------------------------------------------------------------------ cong re cay Khu 2 (H05): long 4,0 m
p = Prop("Gate_Root", 11); w, sp = 1.95, 2.5
for e in (-1, 1): pilaster(p, e * (w + .42), 0, .8, 1.1, sp + .1)
p.ring((0, sp + .05, -.56), w, w + .78, 1.12, 9, 0, 180, key=True); p.box((0, .03, 0), (6.2, .12, 2.4), MS, .04)
R = p.R
for e in (-1, 1):
    for k in range(9):                                   # re om cot va vom, tu dinh toa xuong dat
        x1 = e * (w + .35 + .30 * k + R.uniform(-.1, .1)); zz = R.uniform(-.75, .75); t = np.linspace(0, 1, 13); yt = sp + w + 1.1 + R.uniform(-.2, .5)
        x = e * (.15 * k) * (1 - t) + x1 * ss(.05, .62, t) + .16 * np.sin(t * 9 + k) * t; y = yt * (1 - t ** 1.25) + .12 * np.sin(t * 7 + k * 2) * (1 - t); y = np.maximum(y, np.where(np.abs(x) < w + .9, np.sqrt(np.maximum((w + .95) ** 2 - x ** 2, 0)) + sp * (np.abs(x) < w + .8) * (1 - ss(.55, .8, t)), 0)) if k < 3 else y
        z = zz * (.5 + .5 * t) + .14 * np.sin(t * 8 + k * 1.7) - .25 * np.sin(t * 3.1); P = np.stack([x, np.maximum(y, -.08), z], 1); p.tube(P, np.interp(t, [0, .5, 1], [.20, .13, .05]) * R.uniform(.7, 1.25), "M12_RootBark", 7)
        if k % 2: q = P[6:]; s2 = q + np.stack([e * np.linspace(0, .7, 7), -np.linspace(0, .25, 7), np.linspace(0, R.uniform(-.8, .8), 7)], 1); s2[:, 1] = np.maximum(s2[:, 1], -.05); p.tube(s2, np.linspace(.08, .025, 7), "M12_RootBark", 5)
for k in range(4): t = np.linspace(-1, 1, 12); p.tube(np.stack([t * (w + 1.4), sp + w + .95 + .25 * k - t ** 2 * (1.4 + .3 * k) + .08 * np.sin(t * 9 + k), np.full(12, -.35 + .28 * k)], 1), .17 - .02 * k, "M12_RootBark", 7)
for e in (-1, 1):                                        # den treo hai ben
    x = e * (w + .42); p.tube([(x, 2.02, -.60), (x, 2.08, -.84), (x, 1.98, -.92)], .025, MIr, 5); p.lathe([(.05, 0), (.13, .03), (.10, .07)], 8, MB, (x, 1.56, -.92)); p.lathe([(.09, 0), (.12, .14), (.08, .28)], 8, MLa, (x, 1.63, -.92)); p.lathe([(.15, 0), (.09, .08), (.02, .14)], 8, MB, (x, 1.91, -.92))
p.export()

# ================================================================== cot
def pillar(name, w, h, seed, broken=0.0):
    p = Prop(name, seed); p.box((0, .14, 0), (w * 1.75, .28, w * 1.75), MS, .05); p.band((0, .46, 0), (w * 1.45, .38, w * 1.45), 2); p.box((0, .74, 0), (w * 1.5, .16, w * 1.5), MS, .04); y = .82; H = h * (1 - broken) - .95; n = max(3, round((H - .8) / .85)); s = (H - .82) / n
    for i in range(n):
        p.box((0, y + s / 2, 0), (w, s - .02, w), MS, .06, wear=.015)
        if i in (0, n - 1) or i % 3 == 1: p.band((0, y + s / 2, 0), (w + .03, min(s * .8, w * .86), w + .03), (1, 0, 0)[i % 3], rep=1)
        y += s
    if not broken: p.band((0, y + .17, 0), (w * 1.16, .34, w * 1.16), 0); p.lathe([(w * .62, 0), (w * .86, .20)], 4, MS, (0, y + .34, 0), phase=math.pi / 4); p.lathe([(w * .60, 0), (w * .92, .16), (w * .98, .24)], 16, MS, (0, y + .33, 0), lobes=(16, .10, 1)); p.box((0, y + .64, 0), (w * 1.66, .22, w * 1.66), MS, .05)
    else: p.box((.04, y + .12, 0), (w * .8, .34, w * .7), MS, .10, euler(8, 12, 14), wear=.08)
    p.export()


pillar("Pillar_A", .80, 5.2, 21); pillar("Pillar_B", .62, 5.2, 22); pillar("Pillar_Tall", .86, 7.5, 23); pillar("Pillar_Broken", .80, 5.2, 24, .42)

# ================================================================== be, bia, den
def pedestal(name, w, h, seed, top=True):
    p = Prop(name, seed); k = h; p.box((0, .07 * k, 0), (w, .14 * k, w), MS, .03); p.box((0, .19 * k, 0), (w * .86, .10 * k, w * .86), MS, .03); p.band((0, .50 * k, 0), (w * .70, .50 * k, w * .70), 0, rep=1); q = w * .74 / 2
    for sx in (-1, 1):
        for sz in (-1, 1): p.box((sx * q * .95, .50 * k, sz * q * .95), (.07, .52 * k, .07), MS, .015)
    p.box((0, .80 * k, 0), (w * .82, .10 * k, w * .82), MS, .025); p.band((0, .88 * k, 0), (w * .95, .10 * k, w * .95), 2); p.box((0, .965 * k, 0), (w * .98, .07 * k, w * .98), MS, .02); p.export()


pedestal("Pedestal", .86, .80, 31); pedestal("Pedestal_Tall", .90, 1.05, 32)
p = Prop("Pedestal_Relic", 33); p.box((0, .10, 0), (1.9, .24, 1.5), MS, .05, wear=.02); p.box((0, .30, 0), (1.5, .22, 1.15), MS, .05, wear=.015); p.band((0, .62, 0), (1.12, .44, .84), 0, rep=2); p.band((0, .62, 0), (1.14, .20, .10), 1) if 0 else None; p.box((0, .88, 0), (1.34, .14, 1.02), MS, .04); p.export()


def stele(name, w, h, d, seed, emblem=None, lines=True):
    """Bia vai cong, tran mat troi; than khac dai hoa van Dong Son (khong chu Han)."""
    p = Prop(name, seed); p.box((0, .09, 0), (w * 1.42, .18, d * 3.0), MS, .04, wear=.012); p.box((0, .24, 0), (w * 1.22, .14, d * 2.2), MS, .03); y0, ys = .30, h * .80; a = np.linspace(0, math.pi, 13); k = w / 2; A = [(-k, y0), (k, y0), (k, ys), (k * 1.10, ys + .02), (k * 1.10, ys + .10)] + [(math.cos(t) * k * .98, ys + .10 + math.sin(t) * (h - ys - .10)) for t in a[1:-1]] + [(-k * 1.10, ys + .10), (-k * 1.10, ys + .02), (-k, ys)]; p.plate(A, -d / 2, d / 2, MS, 1.4)
    f = -d / 2 - .012; q = k * .80; p.tube([(-q, y0 + .10, f), (q, y0 + .10, f), (q, ys - .06, f), (-q, ys - .06, f), (-q, y0 + .10, f)], .018 + w * .008, MS, 4); p.band((0, ys + .04, 0), (w * 1.14, .10, d * 1.10), 2)
    if emblem is None:
        p.disc((0, ys + .10 + (h - ys) * .42, f - .02), (h - ys) * .42, "M12_DrumFace", 28, thick=.04, rim=MB)
        if lines:
            for i in range(5): p.band((0, y0 + .28 + i * (ys - y0 - .5) / 4, f), (q * 1.6, .13 * (h / 2.2), .012), (2, 1, 0, 1, 2)[i], sides=(0,))
    else:
        cy = (y0 + ys) / 2 + .05; c = (0, cy, f - .012); r = q * .42; p.plate([(-q * .86, y0 + .15), (q * .86, y0 + .15), (q * .86, ys - .10), (-q * .86, ys - .10)], f - .004, f + .01, MP)
        if emblem == "sun":
            p.lathe([(r * .9, 0), (r * .8, .025), (r * .3, .035)], 20, MG, (0, cy + .05, f - .005), euler(-90)); [p.plate([(math.cos(a - .11) * r * 1.12, cy + .05 + math.sin(a - .11) * r * 1.12), (math.cos(a) * r * 1.75, cy + .05 + math.sin(a) * r * 1.75), (math.cos(a + .11) * r * 1.12, cy + .05 + math.sin(a + .11) * r * 1.12)], f - .03, f, MG) for a in np.arange(12) * 6.28318 / 12]
        if emblem == "wave":
            for j in range(3):
                t = np.linspace(-1, 1, 25); p.tube(np.stack([t * q * .72, cy + .13 - j * .13 + .045 * np.sin(t * 9.4 + j * 1.5), np.full(25, f - .02)], 1), .017, MG, 5)
            for e in (-1, 0, 1): t = np.linspace(.4, 8.5, 22); p.tube(np.stack([e * q * .5 + np.cos(t) * t * .0075, y0 + .24 + np.sin(t) * t * .0075, np.full(22, f - .02)], 1), .010, MG, 4)
        if emblem == "bird": bird(p, (0, cy + .06, f - .03), q * .70, -1, MG, .03); [p.tube([(x - .06, y0 + .20, f - .02), (x, y0 + .27, f - .02), (x + .06, y0 + .20, f - .02)], .010, MG, 4) for x in (-.14, 0, .14)]
    p.export()


stele("Stele_Big", 1.16, 2.2, .26, 41); stele("Stele_Sun", .52, .95, .16, 42, "sun"); stele("Stele_Wave", .52, .95, .16, 43, "wave"); stele("Stele_Bird", .52, .95, .16, 44, "bird")
# be bat giac hai bac cho trong Khu 3
p = Prop("DrumDais", 45)
for r, y, h in ((1.36, .0, .09), (1.02, .06, .075)): p.lathe([(r, y - .1), (r, y + h - .02), (r - .03, y + h)], 8, MS, phase=math.pi / 8, tile=.8)
for k in range(4): p.box((math.cos(k * 1.5708) * 1.28, .06, math.sin(k * 1.5708) * 1.28), (.42, .16, .42), MS, .03, rotY(-k * 1.5708))
p.export()
# den da cot (kieu Viet: tru vuong, mai bup sen - khong dung toro Nhat)
p = Prop("StoneLamp", 46); p.box((0, .08, 0), (.62, .16, .62), MS, .04); p.band((0, .30, 0), (.40, .30, .40), 2); p.box((0, .78, 0), (.26, .70, .26), MS, .03); p.box((0, 1.16, 0), (.46, .10, .46), MS, .03); p.box((0, 1.38, 0), (.24, .32, .24), MLa, .02)
for sx in (-1, 1):
    for sz in (-1, 1): p.box((sx * .16, 1.38, sz * .16), (.065, .34, .065), MS, .012)
p.lathe([(.36, 1.54), (.33, 1.60), (.20, 1.70), (.13, 1.74), (.15, 1.80), (.11, 1.90), (.02, 1.99)], 12, MS, lobes=(8, .07, 2)); p.export()
# duoc va lu dong
p = Prop("Torch", 47); p.tube([(0, 0, .0), (0, .02, -.16), (0, .12, -.24)], .03, MIr, 6); p.lathe([(.035, 0), (.045, .30), (.09, .42), (.11, .46)], 9, MWD, (0, -.10, -.24)); p.torus((0, .28, -.24), .085, .015, MIr, 14, 5, euler(90)); p.lathe([(.08, 0), (.05, .08)], 8, MEm, (0, .34, -.24)); p.export()
p = Prop("Brazier", 48); p.box((0, .22, 0), (.80, .44, .80), MS, .05); p.band((0, .30, 0), (.82, .26, .82), 0, rep=2); p.lathe([(.12, .44), (.16, .50), (.34, .58), (.50, .74), (.53, .80), (.47, .80), (.34, .68), (.05, .66)], 16, MB)
for k in range(3): a = k * 2.094; p.cyl((math.cos(a) * .20, .42, math.sin(a) * .20), (math.cos(a) * .34, .62, math.sin(a) * .34), .035, .05, MB, 6)
for k in range(9): p.box((math.cos(k * 2.4) * .22 * (k / 9), .74, math.sin(k * 2.4) * .26), (.16, .10, .12), MEm if k % 2 else "M12_Root", .03, euler(k * 20, k * 47, 10))
p.export()
# lu huong ba chan
p = Prop("Censer", 49); p.lathe([(.10, .18), (.22, .24), (.27, .36), (.25, .48), (.20, .54), (.26, .58), (.22, .58), (.17, .50)], 16, MB)
for k in range(3): a = k * 2.094; p.cyl((math.cos(a) * .20, 0, math.sin(a) * .20), (math.cos(a) * .16, .28, math.sin(a) * .16), .03, .055, MB, 6)
for e in (-1, 1): p.torus((e * .27, .56, 0), .07, .018, MB, 12, 5)
for k in range(3): p.cyl((-.05 + .05 * k, .5, 0), (-.07 + .06 * k, .86, .02), .006, .005, "M12_WoodRed", 4)
p.export()

# ================================================================== Khu 4: de guong, khung guong, may chieu, be tinh the
def gear(p, c, r, M=None):
    M = np.eye(3) if M is None else M; n = 12; P = []
    for k in range(n): a = 6.28318 * k / n; P += [(math.cos(a + d) * q, math.sin(a + d) * q) for d, q in ((-.18, r), (-.11, r * 1.2), (.11, r * 1.2), (.18, r))]
    p.push(c, M); p.plate(P, -.03, .03, MB); p.torus((0, 0, -.035), r * .62, r * .10, MP, 20, 5); p.lathe([(r * .28, 0), (r * .2, .04)], 10, MG, (0, 0, -.03), euler(-90)); p.pop()


p = Prop("MirrorBase", 51); p.box((0, .06, 0), (1.22, .14, 1.22), MS, .04); p.lathe([(.80, .12), (.62, .46)], 4, MS, phase=math.pi / 4, tile=.9); p.box((0, .52, 0), (1.06, .14, 1.06), MS, .03); p.band((0, .52, 0), (1.08, .10, 1.08), 0)
for k in range(4): gear(p, rotY(k * 1.5708) @ np.array([0, .29, -.515]), .13, rotY(k * 1.5708) @ euler(19))
p.lathe([(.34, .59), (.34, .63), (.16, .66), (.10, .74)], 16, MB); p.push((0, .64, 0), euler(90)); gear(p, (0, 0, 0), .30); p.pop(); p.export()
p = Prop("MirrorFrame", 52); p.disc((0, 0, .035), .56, MGl, 40, M=rotY(math.pi)); p.disc((0, 0, -.045), .56, "M12_DrumFace", 40); p.torus((0, 0, 0), .60, .062, MB, 40, 8); p.torus((0, 0, .04), .53, .022, MG, 40, 5); p.torus((0, 0, 0), .74, .030, MB, 36, 6)        # goc tai tam guong
for k in range(16): a = 6.28318 * k / 16; p.lathe([(.035, 0), (.025, .03), (.0, .045)], 7, MG, (math.cos(a) * .60, math.sin(a) * .60, .05), euler(90))
for e in (-1, 1): p.lathe([(.06, -.02), (.06, .10), (.035, .15)], 9, MG, (e * .66, 0, 0), euler(z=-90 * e)); p.tube([(e * .74, 0, 0), (e * .72, -.42, 0), (e * .40, -.76, 0), (0, -.86, 0)], .035, MB, 6)
p.plate([(math.cos(a) * r, .66 + math.sin(a) * r) for a, r in [(0, .20), (.5, .13), (.9, .22), (1.25, .13), (1.57, .30), (1.9, .13), (2.24, .22), (2.64, .13), (3.14, .20)]], -.03, .03, MG); p.lathe([(.10, -.92), (.07, -.84), (.05, -.78)], 10, MB); p.export()
p = Prop("LotusEmitter", 53); p.lathe([(.26, 0), (.28, .04), (.20, .09), (.09, .13), (.08, .22)], 16, MB)      # goc = mat be; truc phat +z tai cao .44
c = np.array([0, .46, 0.]); p.lathe([(.06, -.24), (.17, -.20), (.21, -.06), (.22, .10), (.24, .16), (.19, .17)], 18, MB, c, euler(90)); p.lathe([(.17, .0), (.15, .02)], 18, MLa, c + [0, 0, .155], euler(90)); p.lathe([(.12, 0), (.07, .12), (.015, .22)], 12, MG, c + [0, 0, -.22], euler(-90)); [p.torus(c + [0, 0, z], .225, .018, MG, 24, 5) for z in (-.08, .04)]
for ring_, (n, r, L) in enumerate(((8, .22, .30), (8, .20, .22))):
    for k in range(n):
        a = 6.28318 * (k + .5 * ring_) / n; V = []
        for i, t in enumerate(np.linspace(0, 1, 6)):
            rr = r + L * .55 * t ** 1.2; ww = .095 * math.sin(math.pi * min(1, t * .86 + .14) ** .8) + .004
            for e in (-1, 0, 1): d = np.array([math.cos(a), math.sin(a), 0]); q = np.array([-math.sin(a), math.cos(a), 0]); V.append(c + d * (rr + .02 * (e == 0)) + q * ww * e + [0, 0, .08 - .04 * ring_ + L * .75 * t])
        T = [f for i in range(5) for e in range(2) for f in ((i * 3 + e, i * 3 + e + 1, i * 3 + e + 4), (i * 3 + e, i * 3 + e + 4, i * 3 + e + 3))]; T = np.array(T); V = np.array(V); p.raw(np.concatenate([V, V]), np.concatenate([T, T[:, ::-1] + len(V)]), MG)
p.export()
W2 = World("X", ["x"], 61); W2.rooms_of = lambda C: np.zeros(len(np.atleast_2d(C)), int); W2.room_of = lambda q: 0


def crystal_into(p, o, size, mat, n=7, up=(0, 1, 0)):
    W2.A["Crystals"][0] = Acc("t"); W2.crystal(o, up, size, mat, n); a = W2.A["Crystals"][0]
    for V, T, uv in zip(a.V, a.T, a.UV): p.raw(V, T - T.min(), mat, uv=uv)


p = Prop("Receiver", 54); p.lathe([(.62, 0), (.62, .16), (.54, .20)], 8, MS, phase=math.pi / 8); p.lathe([(.44, .20), (.40, .80)], 8, MS, phase=math.pi / 8); p.lathe([(.46, .80), (.56, .92), (.56, 1.04), (.50, 1.06)], 8, MS, phase=math.pi / 8); p.torus((0, .98, 0), .56, .02, "M12_WindGlow", 24, 4, euler(90))
p.push((0, .52, -.42), euler(z=45)); p.box((0, 0, 0), (.22, .22, .06), "M12_CrystalTeal", .03); p.pop(); crystal_into(p, (0, 1.06, 0), .85, "M12_CrystalBlue", 8); p.export()

# ------------------------------------------------------------------ ban tho tinh the Khu 3 (H07 trai)
p = Prop("CrystalAltar", 55); p.box((0, .10, .1), (2.5, .22, 1.9), MS, .05); p.box((0, .36, .1), (1.9, .34, 1.1), MS, .05); p.band((0, .58, .1), (1.7, .42, .95), 0); p.box((0, .83, .1), (2.0, .12, 1.15), MS, .04)
A = [(-.80, .85), (.80, .85), (.80, 1.5), (1.02, 1.55), (1.02, 1.95), (.74, 1.95), (.74, 2.25), (.45, 2.38), (.22, 2.62), (-.22, 2.62), (-.45, 2.38), (-.74, 2.25), (-.74, 1.95), (-1.02, 1.95), (-1.02, 1.55), (-.80, 1.5)]; p.plate(A, .50, .74, MS); p.disc((0, 2.02, .46), .30, "M12_DrumFace", 30, thick=.05, rim=MB); p.band((0, 1.28, .50), (.95, .62, .05), 0, rep=2, sides=(0,)); p.band((0, 2.36, .50), (.62, .16, .05), 1, sides=(0,))
for e in (-1, 1): p.box((e * 1.12, .55, .35), (.34, 1.0, .5), MS, .04); p.band((e * 1.12, .80, .35), (.36, .34, .52), 1, rep=1)
p.lathe([(.26, .89), (.22, .95), (.14, .97)], 8, MB); crystal_into(p, (0, .95, 0), .62, "M12_CrystalTeal", 6); p.export()

# ================================================================== Khu 5: den hai tang mai, be hoan nguyen
H0 = 1.8                                                     # goc tai (0,0,311): dinh nen +1,8
p = Prop("TempleTerrace", 71); p.wallblocks(-7.6, -3.3, 0, 1.50, -7.5, .7, None, .5); p.wallblocks(3.3, 7.6, 0, 1.50, -7.5, .7, None, .5); p.band((-5.4, .95, -7.46), (3.4, .46, .12), 0, sides=(0,)); p.band((5.4, .95, -7.46), (3.4, .46, .12), 0, sides=(0,))
for e in (-1, 1): p.push((e * 7.6, 0, -1.6), rotY(-e * math.pi / 2)); p.wallblocks(-5.9, 5.9, 0, 1.50, -.02, .7, None, .5); p.pop()
p.box((0, .75, -1.4), (14.9, 1.45, 11.6), MS, .05)
for q in voronoi2(-7.7, 7.7, -7.6, 4.0, 1.15, p.R):
    q = inset(q, .015); b = inset(q, .03) if len(q) > 2 else []
    if len(b) > 2: p.solid([(x, H0, z) for x, z in b] + [(x, H0 - .03, z) for x, z in q] + [(x, H0 - .32, z) for x, z in q], MS, 0)
p.stairs((0, 0, -9.9), 6.0, 6, .30, .40); p.export()
p = Prop("Temple", 72); Y = H0; px, zf_, zb = 4.15, -4.9, 2.7; hp = 4.4
for x in (-px, px):
    for z in (zf_, zb): p.push((x, Y, z)); p.box((0, .14, 0), (.98, .28, .98), "M12_StoneGreen", .05); p.box((0, .38, 0), (.80, .22, .80), "M12_StoneGreen", .04); p.box((0, hp / 2 + .2, 0), (.56, hp - .5, .56), "M12_StoneGreen", .05); [p.band((0, y, 0), (.60, .60, .60), r, rep=1) for y, r in ((1.0, 0), (2.2, 1), (3.4, 0))]; p.box((0, hp - .02, 0), (.86, .18, .86), "M12_StoneGreen", .04); p.pop()
zc = (zf_ + zb) / 2; hz = (zb - zf_) / 2; yb = Y + hp + .20
for z in (zf_, zb): p.box((0, yb, z), (px * 2 + 1.5, .34, .30), MWR, .03); p.box((0, yb - .42, z), (px * 2, .20, .18), MWR, .02); [p.band((x, yb - .21, z), (.46, .20, .10), 1, mat=MT, sides=(0, 2)) for x in np.linspace(-3.2, 3.2, 8)]
for x in (-px, px): p.box((x, yb + .05, zc), (.30, .34, hz * 2 + 1.5), MWR, .03); p.box((x, yb - .42, zc), (.18, .20, hz * 2), MWR, .02)
for x in (-px, px):
    for z in (zf_, zb):                                      # dau bay do mai
        for d in ((1, 0), (0, 1)):
            sx, sz = (math.copysign(1, x), math.copysign(1, z - zc)); p.tube([(x, yb - .35, z), (x + d[0] * sx * .55, yb - .05, z + d[1] * sz * .55), (x + d[0] * sx * 1.05, yb + .10, z + d[1] * sz * 1.05)], [.10, .08, .05], MWR, 6)
roof_tier(p, 0, zc, yb + .10, px + 1.75, hz + 1.65, 2.9, 2.35, 1.75, .62)
y2 = yb + 1.80; p.box((0, y2 + .40, zc), (5.5, .86, 4.4), MWR, .03)                                # co diem: chan song go
for z in (zc - 2.23, zc + 2.23): [p.box((x, y2 + .42, z), (.10, .56, .08), MWD, .015) for x in np.linspace(-2.4, 2.4, 15)]; p.box((0, y2 + .08, z), (5.6, .14, .14), MWD, .02)
roof_tier(p, 0, zc, y2 + .78, 4.25, 3.65, 1.95, .16, 2.05, .58); yt = y2 + .78 + 2.05
p.box((0, yt + .12, zc), (4.1, .34, .30), MTI, .05); p.disc((0, yt + .62, zc - .10), .36, "M12_DrumFace", 28, thick=.20, rim=MB)          # bo noc + mat troi Dong Son (khong rong, khong cau duyen)
for e in (-1, 1): p.tube([(e * 1.9, yt + .18, zc), (e * 2.25, yt + .30, zc), (e * 2.42, yt + .58, zc), (e * 2.28, yt + .86, zc), (e * 2.08, yt + .84, zc)], [.15, .14, .11, .07, .03], MTI, 7)
p.box((0, yb - .62, zf_ - .02), (3.2, .62, .10), MWR, .03); p.disc((0, yb - .62, zf_ - .09), .26, "M12_DrumFaceGlow", 24, thick=.04, rim=MB); [bird(p, (e * .85, yb - .66, zf_ - .10), .42, e, MG, .03) for e in (-1, 1)]
p.export()
p = Prop("StatuePlinth", 73); p.box((0, .14, 0), (4.5, .28, 5.5), MS, .06); p.band((0, .42, 0), (4.1, .34, 5.1), 1); p.box((0, .62, 0), (4.3, .12, 5.3), MS, .04); p.export()
p = Prop("AltarRound", 74); p.lathe([(1.42, 0), (1.42, .14), (1.30, .18)], 32, MS); p.lathe([(1.16, .18), (1.10, .30), (1.10, .72), (1.20, .84)], 32, MS); p.lathe([(1.30, .84), (1.34, .92), (1.28, 1.0)], 32, MS); p.disc((0, 1.005, 0), 1.26, "M12_DrumFace", 48, euler(90))
for k in range(12): p.push((0, .50, 0), rotY(k * .5236)); p.band((0, 0, -1.11), (.46, .36, .05), k % 2, rep=1, sides=(0,)); p.pop()
p.export()

# ================================================================== trai tham hiem Khu 1 (H04)
def cloth(p, A, B, C, D, sag, mat="M12_Cloth", n=8, m=6, tile=1.2):
    """Tam vai hai mat tu 4 goc A(0,0) B(1,0) C(1,1) D(0,1), vong xuong `sag`."""
    A, B, C, D = [np.asarray(q, float) for q in (A, B, C, D)]; u, v = np.meshgrid(np.linspace(0, 1, n + 1), np.linspace(0, 1, m + 1), indexing="ij"); u, v = u[..., None], v[..., None]; G = (A * (1 - u) + B * u) * (1 - v) + (D * (1 - u) + C * u) * v; N = np.cross(B - A, D - A); N = N / np.linalg.norm(N); s = np.sin(math.pi * u) * np.sin(math.pi * v); G = G - UP * sag * s + N * (.03 * np.sin(u * 19) * np.sin(v * math.pi))
    V = G.reshape(-1, 3); i = np.arange((n + 1) * (m + 1)).reshape(n + 1, m + 1); a, b, c, d = i[:-1, :-1].ravel(), i[1:, :-1].ravel(), i[1:, 1:].ravel(), i[:-1, 1:].ravel(); T = np.concatenate([np.stack([a, b, c], 1), np.stack([a, c, d], 1)]); U = np.concatenate([u * np.linalg.norm(B - A), v * np.linalg.norm(D - A)], -1).reshape(-1, 2) / tile; p.raw(np.concatenate([V, V - N * .012]), np.concatenate([T, T[:, ::-1] + len(V)]), mat, uv=np.concatenate([U, U])[np.concatenate([T, T[:, ::-1] + len(V)])])


def tent(name, w, h, L, seed):
    p = Prop(name, seed); hw, hl = w / 2, L / 2; wall = .48
    for e in (-1, 1):
        cloth(p, (0, h, -hl), (0, h, hl), (e * hw, wall, hl), (e * hw, wall, -hl), .10); cloth(p, (e * hw, wall, -hl), (e * hw, wall, hl), (e * (hw + .02), .02, hl), (e * (hw + .02), .02, -hl), .0, n=6, m=2)
        for z in np.linspace(-hl, hl, 4): p.tube([(e * hw, wall, z), (e * (hw + .55), .03, z)], .010, MRo, 4); p.cyl((e * (hw + .55), -.05, z), (e * (hw + .50), .16, z), .02, .025, MWD, 5)
        cloth(p, (e * .10, h - .10, -hl), (e * hw, wall, -hl), (e * (hw + .05), .03, -hl - .03), (e * hw * .62, .03, -hl - .12), .05, n=5, m=5)                 # vat cua ve sang ben
        for z in (-hl, hl): p.tube([(e * .02, h + .22, z), (-e * .14, h - .1, z)], .028, MWD, 6)
    p.plate([(-hw, .02), (hw, .02), (hw, wall), (0, h), (-hw, wall)], hl - .01, hl + .01, "M12_Cloth", 1.2); p.tube([(0, h, -hl - .12), (0, h, hl + .12)], .035, MWD, 7)
    for z in (-hl + .03, hl): p.cyl((0, 0, z), (0, h + .10, z), .035, .03, MWD, 7)
    p.box((-.1, .10, .35), (w * .55, .16, L * .55), "M12_Cloth", .05)
    p.box((.2, .28, hl * .4), (.6, .34, .4), MWD, .03)
    p.export()


tent("Tent_Main", 3.6, 2.35, 4.0, 81); tent("Tent_Small", 2.5, 1.65, 2.7, 82)


def crate(name, d, seed, rope=False, open_=False):
    p = Prop(name, seed); w, h, l = d; p.box((0, h / 2, 0), (w - .05, h - .04, l - .05), MWD, .01)
    for y in np.linspace(.08, h - .08, 4): [p.box((0, y, e * l / 2), (w - .02, h / 4 - .02, .035), MWD, .008) for e in (-1, 1)]; [p.box((e * w / 2, y, 0), (.035, h / 4 - .02, l - .02), MWD, .008) for e in (-1, 1)]
    for sx in (-1, 1):
        for sz in (-1, 1): p.box((sx * w / 2, h / 2, sz * l / 2), (.09, h, .09), MWD, .015)
    for e in (-1, 1): p.tube([(-w / 2 + .05, .08, e * (l / 2 + .02)), (w / 2 - .05, h - .08, e * (l / 2 + .02))], .032, MWD, 4)
    for x in np.linspace(-w / 2 + w / 8, w / 2 - w / 8, 4): p.box((x, h, 0), (w / 4 - .012, .04, l + .04), MWD, .008)
    if rope: [p.tube([(x, .0, -l / 2 - .04), (x, h + .03, -l / 2 - .04), (x, h + .03, l / 2 + .04), (x, 0, l / 2 + .04)], .016, MRo, 5) for x in (-w * .25, w * .25)]; p.tube([(-w / 2 - .04, h * .55, -l / 2 - .04), (w / 2 + .04, h * .55, -l / 2 - .04), (w / 2 + .04, h * .55, l / 2 + .04), (-w / 2 - .04, h * .55, l / 2 + .04), (-w / 2 - .04, h * .55, -l / 2 - .04)], .016, MRo, 5)
    p.export()


crate("Crate", (.80, .78, .80), 83); crate("Crate_Rope", (1.15, .66, .80), 84, True)
p = Prop("Scrolls", 85)
for k, (x, y, a) in enumerate(((0, .06, 12), (.16, .06, -8), (.07, .165, 25), (-.2, .05, 60))): M = euler(0, a, 0); p.cyl(np.array([x, y, 0]) - M[:, 2] * .34, np.array([x, y, 0]) + M[:, 2] * .34, .055, .055, "M12_Paper", 10); p.torus(np.array([x, y, 0]), .058, .009, "M12_WoodRed", 10, 4, M)
p.export()
p = Prop("Log", 86); t = np.linspace(-1, 1, 9); R = p.R; p.tube(np.stack([t * .86, .21 + .015 * np.sin(t * 5), .03 * np.sin(t * 3)], 1), .205 + .012 * np.cos(t * 9), "M12_RootBark", 11)
for e in (-1, 1): p.lathe([(.195, 0), (.19, .012), (.06, .014)], 11, MWD, (e * .86, .21 + .015 * math.sin(e * 5), .03 * math.sin(e * 3)), euler(z=-90 * e))
p.tube([(.3, .35, 0), (.42, .52, .06), (.46, .62, .05)], [.07, .05, .03], "M12_RootBark", 6); p.export()
p = Prop("Barrel", 87); p.lathe([(.30, 0), (.36, .25), (.38, .50), (.36, .75), (.30, 1.0)], 16, MWD, tile=.5); [p.torus((0, y, 0), r, .016, MIr, 20, 4, euler(90)) for y, r in ((.14, .338), (.36, .378), (.66, .376), (.88, .335))]; p.lathe([(.29, .96), (.29, .97)], 16, MWD); p.export()
p = Prop("Firewood", 88)
for i in range(3):
    for k in range(5 - i): p.cyl((-.62 + k * .28 + i * .14, .12 + i * .22, -.65), (-.60 + k * .28 + i * .14, .12 + i * .22, .65), .115, .105, "M12_RootBark", 8)
p.export()
p = Prop("FireRing", 89)
for k in range(11): a = 6.28318 * k / 11; s = p.R.uniform(.17, .24); V, T = low_rock(k); p.raw(V * [s, s * .8, s * .9] @ rotY(a * 3).T + [math.cos(a) * .88, .09, math.sin(a) * .88], T, "M12_Karst")
p.lathe([(.74, .0), (.6, .035), (.2, .06)], 18, "M12_Dirt")
for k in range(6): a = k * 1.047 + .2; p.cyl((math.cos(a) * .52, .08, math.sin(a) * .52), (math.cos(a + 2.8) * .10, .40, math.sin(a + 2.8) * .10), .065, .05, "M12_RootBark", 7)
for k in range(8): p.box((math.cos(k * 2.4) * .04 * k, .07, math.sin(k * 2.4) * .04 * k), (.14, .09, .12), MEm, .03, euler(k * 30, k * 50))
p.export()
p = Prop("Cart", 90); p.box((0, .78, 0), (1.3, .08, 1.0), MWD, .02); [p.box((0, .98, e * .48), (1.3, .34, .05), MWD, .02) for e in (-1, 1)]; p.box((.63, .98, 0), (.05, .34, .95), MWD, .02); [p.tube([(-.6, .74, e * .36), (-1.25, .42, e * .30)], .035, MWD, 6) for e in (-1, 1)]
for e in (-1, 1):
    p.torus((.1, .42, e * .60), .40, .04, MWD, 22, 6); p.lathe([(.08, -.06), (.08, .06)], 9, MIr, (.1, .42, e * .60), euler(90)); [p.cyl((.1, .42, e * .60), (.1 + math.cos(k * .785) * .39, .42 + math.sin(k * .785) * .39, e * .60), .022, .02, MWD, 5) for k in range(8)]
p.box((.2, 1.05, 0), (.7, .42, .6), "M12_Cloth", .14); p.export()
# ba manh trong dong A (rang cua), B (chim lac), C (mat troi)
for nm, a0, a1 in (("Frag_A", 200, 318), ("Frag_B", 322, 440), ("Frag_C", 82, 198)):
    p = Prop(nm, 95); R0 = .34; am = math.radians((a0 + a1) / 2); cx, cy = math.cos(am) * R0 * .55, math.sin(am) * R0 * .55; jag = [(.02, .0)]
    out = [(math.cos(math.radians(a)) * R0, math.sin(math.radians(a)) * R0) for a in np.linspace(a0, a1, 15)]; e0 = [(math.cos(math.radians(a1 + (7 if i % 2 else -6))) * R0 * k, math.sin(math.radians(a1 + (7 if i % 2 else -6))) * R0 * k) for i, k in enumerate((.82, .62, .42, .24))]; e1 = [(math.cos(math.radians(a0 + (7 if i % 2 else -6))) * R0 * k, math.sin(math.radians(a0 + (7 if i % 2 else -6))) * R0 * k) for i, k in enumerate((.24, .42, .62, .82))]; poly = out + e0 + e1; V = np.array([(x - cx, y - cy, -.035) for x, y in poly]); from mathutils.geometry import tessellate_polygon
    T = np.array([tuple(f) for f in tessellate_polygon([[Vector((x, y, 0)) for x, y in poly]])]); N = fnormals(V, T)[0]; T[N[:, 2] > 0] = T[N[:, 2] > 0][:, ::-1]; uv = np.array([(.5 + x / R0 * .5, .5 + y / R0 * .5) for x, y in poly]); p.raw(V, T, "M12_DrumFaceGlow", uv=uv[T]); p.plate([(x - cx, y - cy) for x, y in poly], -.034, .035, MB); p.tube([(x - cx, y - cy, -.02) for x, y in out], .022, MB, 6); p.export(lod=0)
p = Prop("Gate_Exit", 97)                                 # cua sang chuong sau: vom nho, man gio phat sang
for e in (-1, 1): pilaster(p, e * 1.08, 0, .42, .6, 2.0)
p.ring((0, 2.0, -.3), .86, 1.30, .6, 7, 0, 180, key=True); p.plate([(-.86, .02), (.86, .02), (.86, 2.0)] + [(math.cos(a) * .86, 2.0 + math.sin(a) * .86) for a in np.linspace(.2, 2.94, 12)] + [(-.86, 2.0)], -.02, .02, "M12_WindVeil"); p.box((0, .05, 0), (3.1, .12, 1.4), MS, .03); p.export()
finish_kit("C1_Kit.blend", "c1_kit.json")
