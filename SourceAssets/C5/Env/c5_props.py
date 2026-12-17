# -*- coding: utf-8 -*-
"""sh run.sh c5_props.py : kien truc + dao cu Chuong 5 (Hinh 3, Hinh 5). Xuat K_*.fbx (LOD0 + LOD1) vao Art/Chapter05/Env/Models; pivot tam day, mat truoc -z."""
import sys, os; HERE5 = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, os.path.abspath(HERE5 + "/../../C1C2/Env"))
from kit12 import *
OUT5 = ROOT + "/Assets/_Project/Art/Chapter05/Env/Models"; os.makedirs(OUT5, exist_ok=True); lib_cave.OUT = OUT5
bpy.ops.wm.read_factory_settings(use_empty=True); MGl = "M12_GoldGlow"


def quad(p, P, mat, uv=((0, 0), (1, 0), (1, 1), (0, 1))):
    """tu giac P nhin tu phia truoc, nguoc chieu kim dong ho (trai duoi, phai duoi, phai tren, trai tren)"""
    P = np.array(P, float); t = np.array([(0, 1, 2), (0, 2, 3)]); c = np.cross(P[1] - P[0], P[3] - P[0]); p.raw(P, t, mat, uv=np.array(uv, float)[t]); return c


def moss(p, c, r, h=.07, seed=0): V, T = moss_tpl(seed)[:2]; p.raw(np.asarray(V, float) * [r, h, r] + np.asarray(c), T, MM, tile=.7)


# ------------------------------------------------------------------ be trung tam 6,4 x 6,4, hai bac 0,17 m, mat khac mat trong
p = Prop("Platform", 501); R = p.R
for i, (h, y) in enumerate(((3.55, .085), (3.20, .255))):
    for e in range(4):
        p.push((0, 0, 0), rotY(e * math.pi / 2)); x = -h
        while x < h - .7 - .05: L = min(R.uniform(1.0, 1.7), h - .7 - x); L = h - .7 - x if h - .7 - x - L < .5 else L; p.box((x + L / 2, y - .02, -h + .35), (L - .015, .21, .70), MS, .03, wear=.008); x += L
        p.pop()
q = 2.52; P = np.array([(-q, .338, -q), (q, .338, -q), (q, .338, q), (-q, .338, q)]); t = np.array([(0, 2, 1), (0, 3, 2)]); p.raw(P, t, "M5_PlatformSun", uv=np.array([(0, 0), (1, 0), (1, 1), (0, 1)], float)[t])
for e in range(4):
    p.push((0, 0, 0), rotY(e * math.pi / 2)); p.box((0, .10, -3.85), (2.2, .20, .62), MS, .03, wear=.01); p.box((-3.2, .42, -3.2), (.62, .34, .62), MS, .05); p.band((-3.2, .47, -3.2), (.64, .18, .64), 0, rep=2); p.lathe([(.30, .58), (.24, .66), (.10, .72), (.02, .80)], 8, MS, (-3.2, 0, -3.2)); p.pop()
p.export()

# ------------------------------------------------------------------ tru di vat: de 1,30 m (tuong linh than dat tren dinh)
p = Prop("RelicPillar", 502); p.box((0, .09, 0), (1.30, .18, 1.30), MS, .04, wear=.01); p.box((0, .25, 0), (1.08, .16, 1.08), MS, .04); p.band((0, .70, 0), (.80, .76, .80), 0, rep=1)
for sx in (-1, 1):
    for sz in (-1, 1): p.box((sx * .385, .70, sz * .385), (.12, .76, .12), MS, .02)
p.band((0, .42, 0), (.86, .10, .86), 2); p.band((0, 1.00, 0), (.86, .10, .86), 2); p.lathe([(.58, 1.06), (.80, 1.18)], 4, MS, phase=math.pi / 4); p.box((0, 1.24, 0), (1.14, .12, 1.14), MS, .03); p.lathe([(.46, 1.30), (.50, 1.335), (.46, 1.36)], 20, MB)
for k in range(12): a = k * .5236; p.push((0, 1.365, 0), rotY(a)); p.plate([(-.06, .30), (0, .47), (.06, .30)], -.0, .012, MGl) if False else None; p.pop()
p.torus((0, 1.365, 0), .36, .022, MGl, 28, 5, euler(90)); p.export()

# ------------------------------------------------------------------ khoi rune An Nui 2 x 2 x 2 (goc o DINH, than di xuong), vat canh, 4 mat rune
p = Prop("RuneBlock", 503); R = p.R; p.solid([(x * (1.0 - .03 * (y == 0)), -y, z * (1.0 - .03 * (y == 0))) for x in (-1, 1) for y in (0, 2.0) for z in (-1, 1)], MS, .09)
for e in range(4): p.push((0, 0, 0), rotY(e * math.pi / 2)); quad(p, [(-.84, -1.86, -1.004), (-.84, -.16, -.980), (.84, -.16, -.980), (.84, -1.86, -1.004)], "M5_Rune", ((0, 0), (0, 1), (1, 1), (1, 0))); p.pop()
P = np.array([(-.80, .003, -.80), (.80, .003, -.80), (.80, .003, .80), (-.80, .003, .80)]); p.raw(P, t, "M5_Rune", uv=np.array([(0, 0), (1, 0), (1, 1), (0, 1)], float)[t]); p.export()
p = Prop("RuneSocket", 504)
for e in range(4): p.push((0, 0, 0), rotY(e * math.pi / 2)); p.box((-.12, .03, -1.20), (2.42, .12, .30), MS, .03, wear=.01); p.box((1.20, .06, -1.20), (.36, .18, .36), MS, .04); p.pop()
p.export()

# ------------------------------------------------------------------ be nuoc Thuy Tinh: tru bat giac + vo song ngoc (Hinh 5 o 4)
p = Prop("WaterShrine5", 505); p.lathe([(.62, 0), (.62, .12), (.54, .18)], 8, MS, phase=math.pi / 8); p.lathe([(.44, .18), (.36, .30), (.34, .74), (.42, .86)], 8, MS, phase=math.pi / 8); p.lathe([(.50, .86), (.62, .94), (.64, 1.02), (.56, 1.06)], 16, MS)
for k in range(8): p.push((0, .52, 0), rotY(k * math.pi / 4)); p.band((0, 0, -.325), (.20, .30, .02), k % 2, rep=1, sides=(0,)); p.pop()
p.lathe([(.46, 1.06), (.50, 1.07)], 16, MB)
t_ = np.linspace(0, 1, 9)
for k in range(7):                                       # canh vo so xoe hinh quat, mep cuon ve truoc
    a = math.radians(-66 + 22 * k); d = np.array([math.sin(a), 0, .25]); P = np.stack([np.sin(a) * (.10 + .55 * t_), 1.06 + .62 * t_ * math.cos(a * .8) + .06 * t_, .22 * t_ - .34 * np.maximum(0, t_ - .62) ** 1.3 * 2.2], 1); p.tube(P, .085 * (1 - .25 * t_) * np.where(t_ > .9, .7, 1), "M5_Jade", 6)
p.lathe([(.14, 1.04), (.34, 1.12), (.42, 1.20), (.36, 1.18), (.04, 1.14)], 14, "M5_Jade"); p.disc((0, 1.165, 0), .34, MW, 18, euler(90)); p.export()

# ------------------------------------------------------------------ chan cot gio: vong da khac xoan, khe ho
p = Prop("WindBase", 506); p.ring((0, .06, 0), 1.02, 1.62, .18, 16, 0, 360, M=euler(-90) if False else np.array([[1., 0, 0], [0, 0, 1], [0, -1, 0]]) @ np.eye(3)) if False else None
for k in range(14):
    a0, a1 = 6.28318 * k / 14 + .012, 6.28318 * (k + 1) / 14 - .012; p.solid([(math.cos(a) * r, y, math.sin(a) * r) for a in (a0, (a0 + a1) / 2, a1) for r in (1.08, 1.66) for y in (-.12, .10)], MS, .025); am = (a0 + a1) / 2
    p.push((math.cos(am) * 1.37, .104, math.sin(am) * 1.37), rotY(-am - math.pi / 2) @ euler(90)); p.band((0, 0, 0), (.40, .40, .012), 1, rep=1, sides=(0,)); p.pop()
for r in (.95, .62, .30): p.torus((0, .03, 0), r, .028, MB, 30, 5, euler(90))
for k in range(8): a = k * .7854; p.box((math.cos(a) * .62, .015, math.sin(a) * .62), (.72, .05, .05), MB, .01, rotY(-a))
p.disc((0, -.05, 0), 1.06, "M12_Iron", 24, euler(90)); p.export()

# ------------------------------------------------------------------ cong dau truong: vom + canh cua dong truot len; cua thong duong 3,6 x 4,4
top = arch_gate("ArenaGate", 1.80, 2.60, 507, facade=False, relief=False, depth=1.5)
p = Prop("ArenaGateLeaf", 508); w = 1.84; p.plate([(-w, 0), (w, 0), (w, 2.7)] + [(math.cos(a) * w, 2.7 + math.sin(a) * w) for a in np.linspace(.15, 3.0, 12)] + [(-w, 2.7)], -.13, .13, MB, 1.4)
for e in (-1, 1):
    M_ = np.eye(3) if e > 0 else rotY(math.pi); p.push((0, 0, 0), M_); p.disc((0, 2.35, -.16), 1.18, "M12_DrumFaceGlow", 44, thick=.06, rim=MB); p.torus((0, 2.35, -.16), 1.26, .05, MG, 36, 5)
    for y in (.38, .84): p.band((0, y, -.145), (3.3, .36, .05), 0, sides=(0,), mat=MT)
    for x in (-1.5, 1.5):
        for y in (1.3, 2.0, 2.7, 3.4): p.lathe([(.09, 0), (.07, .05), (.02, .08)], 8, MG, (x, y, -.13), euler(-90))
    p.pop()
p.export(); arch_gate("GateHall", 1.90, 2.55, 509, facade=False, relief=False, depth=1.6)

# ------------------------------------------------------------------ TRONG DONG khong lo O2,2 cao 1,5 (Hinh 5): mat loe, tang phinh, eo thon, chan choai, 4 quai, 4 cap coc
p = Prop("BigDrum", 510); pr = [(1.02, .0), (1.04, .05), (.98, .10), (.90, .30), (.84, .52), (.83, .70), (.88, .80), (1.02, .90), (1.10, 1.02), (1.11, 1.16), (1.05, 1.30), (1.06, 1.36), (1.13, 1.40), (1.13, 1.46), (1.10, 1.48)]; p.lathe(pr, 40, "M5_DrumGold", tile=1.2, caps=False)
for r, y in ((.99, .10), (.88, .34), (.84, .66), (.90, .80), (1.11, 1.00), (1.115, 1.20), (1.06, 1.30)): p.torus((0, y, 0), r, .016, MG, 40, 4, euler(90))
p.disc((0, 1.482, 0), 1.10, "M12_DrumFaceGlow", 48, euler(90)); p.torus((0, 1.475, 0), 1.10, .028, MG, 44, 5, euler(90))
for k in range(16):
    p.push((0, 0, 0), rotY(k * .3927)); p.band((0, .50, -.862), (.30, .24, .02), 1, rep=1, sides=(0,), mat="M5_DrumGold") if 0 else None
    bird(p, (0, 1.10, -1.135), .17, 1, MG, .03); p.pop()
for k in range(4):
    p.push((0, 0, 0), rotY(k * math.pi / 2 + math.pi / 4)); a = np.linspace(-.1, 3.25, 10)
    for x in (-.10, .10): p.tube(np.stack([np.full(10, x), .86 + .17 * np.cos(a) * 1.15, -.90 - .24 * np.sin(a)], 1), .035, MG, 6)
    p.box((0, 1.53, -.86), (.15, .08, .20), MG, .03); p.box((0, 1.585, -.93), (.11, .07, .09), MG, .025); [p.box((sx * .085, 1.51, -.80 + .0), (.05, .07, .13), MG, .02) for sx in (-1, 1)]; p.pop()       # coc
p.export()

# ------------------------------------------------------------------ dan bat giac R4,2 cao 0,9; bac 6 x 0,15 phia -z, mat phien xep vong
p = Prop("DawnDais", 511); R = p.R; H_ = .90; ap = 4.2 * math.cos(math.pi / 8)
for k in range(8):
    a = k * math.pi / 4; p.push((0, 0, 0), rotY(a))
    w = 4.2 * math.sin(math.pi / 8)
    for j in range(2):
        x = -w
        while x < w - .05: L = min(R.uniform(.9, 1.5), w - x); L = w - x if w - x - L < .45 else L; p.box((x + L / 2, .20 + .40 * j, -ap + .28 - .04 * (1 - j)), (L - .015, .385, .6), MS, .04, wear=.012); x += L
    p.box((0, .84, -ap + .22), (w * 2 + .10, .12, .66), MS, .03, wear=.006); p.box((-w, .46, -ap), (.40, .94, .40), MS, .05, rotY(math.pi / 8)); p.band((0, .40, -ap - .045), (w * 1.1, .34, .03), 0, sides=(0,)); p.pop()
for r0, r1, n in ((1.25, 2.25, 14), (2.25, 3.65, 18)):
    for k in range(n):
        a0, a1 = 6.28318 * k / n + .006, 6.28318 * (k + 1) / n - .006; f = lambda a, r: min(r, 3.62 / max(.1, math.cos((a - math.pi / 2 + math.pi / 8) % (math.pi / 4) - math.pi / 8))) if r > 3 else r; y = H_ - R.uniform(0, .012); p.solid([(math.cos(a) * f(a, r), yy, math.sin(a) * f(a, r)) for a in (a0, (a0 + a1) / 2, a1) for r in (r0 + .008, r1 - .008) for yy in (y - .16, y)], MS, .018)
p.lathe([(1.26, .70), (1.26, .93), (1.20, .95)], 8, MS, phase=math.pi / 8); p.stairs((0, 0, -ap - 1.62), 2.6, 6, .15, .30, side=False)
for e in (-1, 1): p.solid([(e * x, y, -ap - 1.75 + z) for x in (1.32, 1.80) for y, z in ((0, 0), (.42, 0), (1.06, 1.75), (0, 1.75))], MS, .05); p.box((e * 1.56, .34, -ap - 1.85), (.62, .68, .62), MS, .06); p.band((e * 1.56, .38, -ap - 1.85), (.64, .28, .64), 0, rep=2); p.lathe([(.26, .68), (.20, .76), (.03, .90)], 8, MS, (e * 1.56, 0, -ap - 1.85))
for k in range(9): a = R.uniform(0, 6.28); moss(p, (math.cos(a) * 3.75, .90, math.sin(a) * 3.75), R.uniform(.25, .5), .05, k % 6)
p.export()

# ------------------------------------------------------------------ vom da gay (Ket 2): hai nhip, nhip phai do
def arcade(name, seed, full):
    p = Prop(name, seed); R = p.R; w, sp, pw, dp = 1.45, 2.55, .72, .95; X = (-(w + pw / 2) * 2, 0, (w + pw / 2) * 2) if full else (-(w + pw / 2), w + pw / 2)
    for i, x in enumerate(X):
        h = sp if not (full and i == 2) else 1.55; p.box((x, .16, 0), (pw * 1.5, .32, dp * 1.3), MS, .06, wear=.02); y = .32
        while y < h - .1: q = min(R.uniform(.45, .62), h - y); p.box((x + R.uniform(-.02, .02), y + q / 2, R.uniform(-.02, .02)), (pw, q - .015, dp), MS, .07, euler(0, R.uniform(-2, 2), 0), wear=.025); y += q
        if h == sp: p.band((x, h - .14, 0), (pw * 1.14, .18, dp * 1.10), 2); p.box((x, h + .06, 0), (pw * 1.34, .20, dp * 1.22), MS, .05)
        else: p.box((x, h + .12, .05), (pw * .8, .34, dp * .7), MS, .10, euler(10, 14, 12), wear=.08)
    for j in range(len(X) - 1):
        cx = (X[j] + X[j + 1]) / 2; br = full and j == 1; p.ring((cx, sp + .14, -dp / 2), w, w + .66, dp, 13, 92 if br else 0, 180, jitter=.04)
        if not br: p.wallblocks(cx - w - .72, cx + w + .72, sp + .2, sp + w + 1.25, -dp / 2 + .1, dp - .2, lambda a, b, c, d, cx=cx: min(math.hypot(x - cx, y - sp - .14) for x in (a, b, (a + b) / 2) for y in (c, d)) < w + .50 or (abs((a + b) / 2 - cx) > w * .5 and d > sp + w + .8 and R.random() < .5), .5)
    for k in range(5 if full else 3): s = R.uniform(.25, .5); p.box((R.uniform(1.0, 4.6) if full else R.uniform(-2.6, 2.6), s * .35, R.choice([-1, 1]) * R.uniform(.8, 1.4)), (s * 1.4, s * .8, s), MS, .07, euler(R.uniform(-20, 20), R.uniform(0, 90), R.uniform(-20, 20)), wear=.05)
    for k in range(5): x = R.choice(X[:2]); moss(p, (x + R.uniform(-.3, .3), sp + .17, R.uniform(-.4, .4)), R.uniform(.25, .45), .07, k)
    p.export()


arcade("BrokenArch", 512, True); arcade("SingleArch", 513, False)
for i in range(3):                                       # da tang lo lung
    p = Prop("FloatRock_" + "ABC"[i], 520 + i); V, T = boulder_tpl(40 + i, .9); V = V * [(.8, 1.0, .7), (.55, .8, .6), (.40, .5, .45)][i]; V[:, 1] -= np.maximum(0, -V[:, 1]) * .5; p.raw(V, T, MK, tile=2.0); p.export()

# ------------------------------------------------------------------ VET NUT: ba lop xoay + tua tim; VONG AN; AN TRONG; XICH
p = Prop("RiftDisc", 530); n = 40; V = np.array([(0, 0, .55)] + [(math.cos(6.28318 * i / n) * r, math.sin(6.28318 * i / n) * r, .55 * (1 - r / 3.0) ** 1.5) for r in (.9, 1.8, 3.0) for i in range(n)]); T = [(0, 1 + (i + 1) % n, 1 + i) for i in range(n)]
for k in range(2):
    for i in range(n): a, b = 1 + k * n + i, 1 + k * n + (i + 1) % n; T += [(a, b, b + n), (a, b + n, a + n)]
T = np.array(T); T = T[:, ::-1] if fnormals(V, T)[0][0][2] > 0 else T; p.raw(V, T, "M5_Rift", uv=(V[:, :2] / 6.0 + .5)[T]); p.export(lod=0)
p = Prop("RiftTendrils", 531); R = p.R
for k in range(9):                                       # tua nut den tim toa ra tu tam, uon khuc va chia nhanh
    a = 6.28318 * k / 9 + R.uniform(-.25, .25); L = R.uniform(3.2, 5.6); t1 = np.linspace(0, 1, 12); w = R.uniform(.4, .9); ph = R.uniform(0, 6); rr = .7 + L * t1; aa = a + w * t1 * .8 + .16 * np.sin(t1 * 9 + ph); P = np.stack([np.cos(aa) * rr, np.sin(aa) * rr, -.15 - .8 * t1 * R.uniform(-.3, 1) + .12 * np.sin(t1 * 7 + ph)], 1); p.tube(P, .17 * (1 - t1) ** .8 + .006, "M5_RiftCore", 6)
    for j in (4, 7): b = P[j]; d = P[j + 1] - P[j]; d /= np.linalg.norm(d); s = np.array([-d[1], d[0], 0]) * R.choice([-1, 1]); t2 = np.linspace(0, 1, 7); Q = b + np.outer(t2 * L * .34, d) + np.outer(t2 ** 1.4 * L * .20, s); p.tube(Q, .075 * (1 - t2) + .004, "M5_RiftCore", 5)
p.export(lod=0)
p = Prop("SealRing", 532); n = 72; r0, r1 = 3.02, 3.52; V = np.array([(math.cos(6.28318 * i / n) * r, math.sin(6.28318 * i / n) * r, 0) for i in range(n + 1) for r in (r0, r1)]); T = np.array([f for i in range(n) for f in ((2 * i, 2 * i + 1, 2 * i + 3), (2 * i, 2 * i + 3, 2 * i + 2))]); U = np.array([(i / n, v) for i in range(n + 1) for v in (0, 1)]); T = T[:, ::-1] if fnormals(V, T)[0][0][2] > 0 else T; p.raw(V, T, "M5_SealRing", uv=U[T])
for r in (2.98, 3.56): p.torus((0, 0, 0), r, .030, "M5_SealGold", 72, 5)
p.export(lod=0)
p = Prop("SealMedal", 533); p.disc((0, 0, -.06), .86, "M5_Seal", 40, thick=0); p.lathe([(.90, 0), (.92, .05), (.90, .10)], 36, "M5_SealGold", (0, 0, -.05), euler(90), caps=False); p.torus((0, 0, -.05), .91, .045, "M5_SealGold", 40, 6); p.export(lod=0)
p = Prop("SealChain", 534)                                # 12 mat xich dai 4,8 m doc +y, goc o dau gan vong
for k in range(12): M_ = rotY(math.pi / 2 * (k % 2)); a = np.linspace(0, 6.28318, 13); p.tube(np.array([(math.cos(u) * .13, .2 + .4 * k + math.sin(u) * .27, 0) for u in a]) @ M_.T, .042, "M5_SealGold", 5)
p.export(lod=0)
bpy.ops.wm.save_as_mainfile(filepath=HERE5 + "/C5_Kit.blend", compress=True); print("[TONG]", sum(i[1] for i in INV))
