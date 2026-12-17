# -*- coding: utf-8 -*-
"""blender -b --factory-startup --python c2_props.py : kien truc + dao cu Chuong 2 (H17-H25). Xuat K_*.fbx va C2_Kit.blend"""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit12 import *
bpy.ops.wm.read_factory_settings(use_empty=True)
MW_, MGG, MWG, MWV = MWD, "M12_GoldGlow", "M12_WindGlow", "M12_WindVeil"


def feather_poly(L, W, cut=True, n=9):
    """long vu huong +y, goc (0,0); hai mep co khia"""
    a = [(math.sin(math.pi * min(1, (t * .93 + .07)) ** .72) * W / 2 * (1 - .12 * (i % 3 == 2 and cut)), t * L) for i, t in enumerate(np.linspace(.10, 1, n))]; a[-1] = (0, L); return [(.012 * L, 0)] + a[:-1] + [(0, L)] + [(-x, y) for x, y in a[:-1][::-1]] + [(-.012 * L, 0)]


def feather(p, c, ang, L, W, mat, spine=None, z0=0., t=.03, n=9):
    ca, sa = math.cos(ang), math.sin(ang); f = lambda q: (c[0] + q[0] * ca - q[1] * sa, c[1] + q[0] * sa + q[1] * ca); p.plate([f(q) for q in feather_poly(L, W, n=n)], z0, z0 + t, mat)
    if spine: p.tube([f((0, -.05 * L)) + (z0 - .01,), f((0, .5 * L)) + (z0 - .016,), f((0, .93 * L)) + (z0 - .006,)], [.030 * L ** .5 * .6, .022 * L ** .5 * .6, .005], spine, 5)


# ================================================================== co vat
def relic(name, L, W, seed, tassel=False):
    """Long Chim Lac 3D: hai phien vay cong, song long noi, la long to tach nhanh; goc o giua than"""
    p = Prop(name, seed); n = 15; cv = lambda t: np.array([.10 * L * math.sin(t * 2.6), L * (t - .5), .05 * L * math.sin(t * 3.1)])
    for e in (-1, 1):
        for i in range(n):
            t0 = .16 + .80 * i / n; b = cv(t0); w = W / 2 * math.sin(math.pi * min(1, t0 * .95 + .06) ** .75) * (1 - .22 * (i in (4, 9))); l = L * .17; d = np.array([e * .82, .62, .0]); d /= np.linalg.norm(d); V = []
            for k, s in enumerate(np.linspace(0, 1, 5)):
                q = b + d * (w / .82) * s + np.array([0, l * .30 * s * s, -.05 * L * s * s]); h = l * .62 * (1 - s ** 3 * .92); V += [q + [0, h * .5, 0], q + [0, 0, -.014], q - [0, h * .5, 0]]
            V = np.array(V); T = np.array([f for k in range(4) for j in (0, 1) for f in ((k * 3 + j, k * 3 + j + 1, k * 3 + j + 4), (k * 3 + j, k * 3 + j + 4, k * 3 + j + 3))]); p.raw(np.concatenate([V, V + [0, 0, .012]]), np.concatenate([T, T[:, ::-1] + len(V)]), MGG if i % 3 else MG)
    ts = np.linspace(-.04, 1, 14); p.tube([cv(t) for t in ts], .022 * L * (1 - .85 * np.linspace(0, 1, 14)), MG, 7); p.lathe([(.030 * L, 0), (.036 * L, .05 * L), (.028 * L, .10 * L)], 9, MB, cv(.06), euler(z=-12))
    if tassel:
        o = cv(-.02); p.lathe([(.01, 0), (.055, .02), (.06, .05), (.02, .08)], 10, "M12_Jade", o - [0, .09, 0]); p.torus(o - [0, .16, 0], .05, .014, "M12_Jade", 16, 5); [p.tube([o - [0, .20, 0], o + [x, -.34, z], o + [x * 1.3, -.50, z]], [.010, .009, .004], "M12_WoodRed", 4) for x, z in ((0, 0), (.03, .01), (-.03, .01), (.015, -.03), (-.015, -.03))]
    p.export()


relic("Feather", 1.10, .45, 101); relic("Feather_Big", 1.50, .60, 102, True)


def bell():
    """Chuong dong Dong Son .85 x 1.15; goc tai moc treo (y=0), than buong xuong."""
    p = Prop("Bell", 103); Y = -1.32; prof = [(.425, 0), (.43, .05), (.395, .10), (.345, .26), (.315, .50), (.295, .74), (.26, .92), (.17, 1.04), (.05, 1.10)]; p.lathe([(r, y + Y) for r, y in prof], 28, MP, caps=False, tile=.5); p.lathe([(r * .9, y + Y + .01) for r, y in prof[:-1]][::-1], 20, MP, caps=False)
    p.lathe([(.425, Y), (.385, Y + .005)], 28, MB, caps=False)
    for r, y, w in ((.433, .035, .022), (.400, .105, .012), (.340, .31, .013), (.330, .40, .010), (.300, .74, .014), (.272, .88, .012)): p.torus((0, Y + y, 0), r, w, MB, 32, 5, euler(90))
    for k in range(4):
        a = k * math.pi / 2 + .785; p.push((0, 0, 0), rotY(a)); p.tube([(0, Y + .12, -.385), (0, Y + .30, -.342), (0, Y + .72, -.302)], .011, MB, 4); p.pop(); p.push((0, Y + .56, 0), rotY(k * math.pi / 2)); bird(p, (0, 0, -.335), .15, 1, MB, .03); p.pop()
        p.push((0, Y + .23, 0), rotY(k * math.pi / 2)); p.lathe([(.055, 0), (.050, .02), (.02, .03)], 14, MG, (0, 0, -.350), euler(-97)); [p.box((math.cos(j * .785) * .085, math.sin(j * .785) * .085, -.352), (.014, .05, .012), MB, .003, euler(z=math.degrees(j * .785) - 90)) for j in range(8)]; p.pop()
    p.tube([(-.11, Y + 1.06, 0), (-.12, Y + 1.20, 0), (0, Y + 1.29, 0), (.12, Y + 1.20, 0), (.11, Y + 1.06, 0)], .032, MB, 7); p.torus((0, -.05, 0), .055, .016, "M12_Iron", 12, 5, rotY(math.pi / 2)); p.cyl((0, Y + .9, 0), (0, Y + .05, 0), .012, .014, "M12_Iron", 5); p.lathe([(.02, 0), (.07, .05), (.05, .12)], 9, "M12_Iron", (0, Y - .02, 0)); p.export()


bell()
p = Prop("BellFrame", 104)                                  # gia go 1,8 x 2,2 (H25.2), moc treo tai (0,2.0,0)
for e in (-1, 1):
    p.box((e * .80, 1.08, 0), (.15, 2.14, .15), MW_, .025); p.box((e * .80, .07, 0), (.20, .14, .92), MW_, .03); [p.tube([(e * .80, .16, z), (e * .80, .62, z * .12)], .045, MW_, 5) for z in (-.38, .38)]; p.tube([(e * .76, 1.62, 0), (e * .42, 2.0, 0)], .045, MW_, 5); p.band((e * .80, 1.30, 0), (.165, .20, .165), 2, rep=1)
p.box((0, 2.10, 0), (2.02, .17, .17), MW_, .03); p.box((0, .22, 0), (1.55, .09, .09), MW_, .02); p.torus((0, 2.02, 0), .05, .016, "M12_Iron", 12, 5); [p.lathe([(.05, 0), (.10, .05), (.02, .10)], 8, MB, (e * 1.01, 2.10, 0), euler(z=-90 * e)) for e in (-1, 1)]; p.export()

p = Prop("PerchColumn", 105); R = p.R                        # tru da dau Chim Lac; cao 6,0 theo collider cu
p.box((0, .16, 0), (1.46, .32, 1.46), MS, .07, wear=.03); p.lathe([(.70, .32), (.72, .42), (.64, .52), (.58, .58)], 20, MS); y = .58
for k in range(5):
    h = .88; r = .56 - .012 * k; p.lathe([(r, y), (r + .015, y + .04), (r + .012, y + h - .05), (r - .01, y + h)], 20, MS, (R.uniform(-.012, .012), 0, R.uniform(-.012, .012)), phase=k * .13)
    if k % 2 == 0:
        for j in range(8): p.push((0, y + h / 2, 0), rotY(j * .7854)); p.band((0, 0, -r - .004), (r * .80, .44, .05), (0, 1, 2)[k // 2], rep=1, sides=(0,)); p.pop()
    else:
        for j in range(3): p.push((0, y + h / 2 - .05, 0), rotY(j * 2.094 + k)); bird(p, (0, 0, -r - .045), .30, 1, MS, .07); p.pop()
        [p.torus((0, y + q, 0), r + .015, .022, MS, 24, 5, euler(90)) for q in (.10, h - .12)]
    y += h
p.lathe([(.54, y), (.60, y + .06), (.60, y + .12), (.52, y + .18), (.66, y + .30), (.74, y + .44)], 20, MS, lobes=(16, .06, 4)); p.box((0, y + .56, 0), (1.34, .24, 1.34), MS, .10, rotY(.3), wear=.07)
t = np.linspace(0, 1, 26); p.tube(np.stack([np.cos(t * 11) * (.62 + .05 * np.sin(t * 20)), t * 4.4, np.sin(t * 11) * (.62 + .05 * np.sin(t * 20))], 1), .035 * (1 - .6 * t), "M12_RootBark", 5); p.export(); say("   cot cao", y + .68)

p = Prop("LotusPedestal", 106)                               # be sen cho long vang (H17, H25.1)
p.box((0, .07, 0), (1.06, .16, 1.06), MS, .04); p.box((0, .20, 0), (.90, .12, .90), MS, .03); p.lathe([(.36, .26), (.33, .34)], 16, MS)
for rr, y0, L, n_, ph in ((.30, .30, .22, 12, 0), (.30, .40, .16, 12, .5)):
    for k in range(n_):
        a = 6.28318 * (k + ph) / n_; d = np.array([math.cos(a), 0, math.sin(a)]); q = np.array([-d[2], 0, d[0]]); V = []
        for s in np.linspace(0, 1, 5): w = .105 * math.sin(math.pi * min(1, s * .8 + .2) ** .9) + .004; o = d * (rr + .18 * math.sin(s * 1.9)) + UP * (y0 + L * s); V += [o - q * w, o + d * .025, o + q * w]
        V = np.array(V); T = np.array([f for i in range(4) for j in (0, 1) for f in ((i * 3 + j, i * 3 + j + 1, i * 3 + j + 4), (i * 3 + j, i * 3 + j + 4, i * 3 + j + 3))]); p.raw(np.concatenate([V, V * [.94, 1, .94]]), np.concatenate([T, T[:, ::-1] + len(V)]), MS)
p.lathe([(.34, .34), (.42, .50), (.40, .56), (.34, .55)], 20, MS); p.torus((0, .555, 0), .30, .014, MGG, 24, 4, euler(90)); p.export()


def wing(p, e, o, S, mat, z=0., rows=((7, .95, .20), (6, .62, .17), (5, .36, .14)), a0=8, a1=96, t=.06, spine=None):
    """canh da/dong: 3 lop long xoe quat tu vai o, huong ra ben e"""
    for j, (n_, L, W) in enumerate(rows):
        for k in range(n_): a = math.radians(a0 + (a1 - a0) * k / (n_ - 1)); feather(p, (o[0] + e * .05 * S * k / n_, o[1]), -e * a, L * S * (1 - .30 * k / n_), W * S, mat, spine, z - .035 * S * j - .004 * k, t, 6)
    p.lathe([(.14 * S, 0), (.11 * S, .05 * S), (.04 * S, .08 * S)], 12, mat, (o[0], o[1], z - .09 * S), euler(-90))


p = Prop("SunAltar", 107)                                    # ban tho Long Chim - Mat Troi 2,4 x 1,6 x 1,6
p.box((0, .12, .05), (2.4, .24, 1.6), MS, .05); p.box((0, .34, .12), (2.0, .20, 1.25), MS, .04); p.band((0, .62, .15), (1.70, .40, 1.0), 0); p.box((0, .88, .15), (2.06, .14, 1.22), MS, .04); p.disc((0, .62, -.365), .15, "M12_DrumFaceGlow", 24, thick=.03, rim=MB)
p.stairs((0, 0, -.98), .80, 2, .12, .16, side=False); p.ring((0, 1.16, .02), .24, .42, .30, 7, 0, 180); [p.box((e * .33, 1.06, .17), (.18, .24, .30), MS, .03) for e in (-1, 1)]; p.plate([(-.24, .95), (.24, .95), (.24, 1.16)] + [(math.cos(a) * .24, 1.16 + math.sin(a) * .24) for a in np.linspace(.2, 2.94, 10)] + [(-.24, 1.16)], .20, .24, MGG); p.lathe([(.16, .95), (.20, .99), (.12, 1.02)], 14, MB, (0, 0, -.12))
for e in (-1, 1): wing(p, e, (e * .46, 1.02), .80, MS, .30, a0=6, a1=84)
p.export()

p = Prop("SealGate", 108); h = 3.1; w = 1.10                 # cong phong an da xanh 4,0 x 4,6 x 1,0 (H25.5)
for e in (-1, 1): pilaster(p, e * 1.55, 0, .78, .9, h); p.box((e * 1.55, .10, 0), (1.10, .22, 1.25), MS, .05); p.ring((e * 1.55, h + .25, -.50), .0 + .04, .20, .10, 8, 0, 360, gap=.004)
p.box((0, h + .18, 0), (4.0, .42, .95), MS, .06); p.band((0, h + .58, 0), (3.5, .40, .86), 0); p.box((0, h + .88, 0), (3.95, .24, 1.0), MS, .06); p.solid([(x, y, z) for z in (-.40, .40) for x, y in ((-1.45, h + 1.0), (1.45, h + 1.0), (.80, h + 1.42), (-.80, h + 1.42))], MS, .05); p.box((0, h + .30, -.48), (.62, .86, .14), MS, .04); p.plate([(0, h + .0), (.20, h + .30), (0, h + .60), (-.20, h + .30)], -.60, -.54, MWG)
p.box((0, .06, 0), (3.6, .14, 1.6), MS, .04); p.export()
p = Prop("SealVeil", 112); p.plate([(-w - .04, .05), (w + .04, .05), (w + .04, h), (-w - .04, h)], -.02, .02, MWV); p.export()
p = Prop("SealSlab", 109); p.plate([(-.60, .10), (.60, .10), (.60, 2.30)] + [(math.cos(a) * .60, 2.30 + math.sin(a) * .45) for a in np.linspace(.2, 2.94, 10)] + [(-.60, 2.30)], -.10, .10, "M12_StoneBlue", 1.2); p.tube([(-.48, .24, -.11), (.48, .24, -.11), (.48, 2.26, -.11), (0, 2.60, -.11), (-.48, 2.26, -.11), (-.48, .24, -.11)], .022, MWG, 4)
for s, q in ((1, 0), (-1, math.pi)): t = np.linspace(.6, 7.4, 30); p.tube(np.stack([np.cos(t + q) * t * .040, 1.42 + np.sin(t + q) * t * .060, np.full(30, -.115)], 1), np.linspace(.03, .016, 30), MWG, 5)
p.export()

# ---- tuong Chim Lac Than 1,6 x 3,2 x 2,1
d = np.load(HERE + "/data/lac_statue.npz"); V, T, P = d["V"], d["T"], d["P"]; k = 2.35 / (V[:, 1].max()); V = V * k; V[:, 0] -= (V[:, 0].min() + V[:, 0].max()) / 2; p = Prop("LacStatue", 110)
p.box((0, .14, 0), (1.9, .28, 1.9), MS, .05); p.band((0, .46, 0), (1.5, .38, 1.5), 0); p.box((0, .72, 0), (1.7, .16, 1.7), MS, .04); p.lathe([(.62, .80), (.66, .86), (.50, .92)], 20, MB); V = V + [0, .90, 0]
for q, m in ((0, "M12_StatueBronze"), (1, "M12_StatueGold")): t = T[P == q]; u = np.unique(t); r = np.full(len(V), -1); r[u] = np.arange(len(u)); p.raw(V[u], r[t], m, tile=.8)
p.export()
p = Prop("ArenaTerrace", 111); p.wallblocks(-3.6, -1.75, -.6, .95, 0, .7, None, .5); p.wallblocks(1.75, 3.6, -.6, .95, 0, .7, None, .5)                 # them +1,2 m, 4 bac x 0,3; mat truoc -z
for e in (-1, 1): p.push((e * 3.6, 0, 2.5), rotY(-e * math.pi / 2)); p.wallblocks(-2.5, 2.5, -2.5, .95, 0, .7, None, .55); p.pop(); p.band((e * 2.7, .55, .0), (1.5, .40, .10), 0, sides=(0,)); p.box((e * 3.3, 1.45, .45), (.42, .60, .42), MS, .05); p.lathe([(.14, 1.75), (.26, 1.86), (.24, 1.98), (.06, 2.06)], 12, MS, (e * 3.3, 0, .45), lobes=(8, .08, 1))
p.box((0, -.2, 2.6), (7.0, 2.3, 4.9), MS, .05)
for q in voronoi2(-3.7, 3.7, -.1, 5.2, 1.0, p.R):
    q = inset(q, .015); b = inset(q, .03) if len(q) > 2 else []
    if len(b) > 2: p.solid([(x, 1.2, z) for x, z in b] + [(x, 1.17, z) for x, z in q] + [(x, .92, z) for x, z in q], MS, 0)
p.stairs((0, 0, -1.28), 3.1, 4, .30, .34, side=True); p.export()


# ================================================================== P3: nha san da treo 4,5 x 4,5, mai hai tang ngoi reu (khong rong)
def house(name, seed, n_feather):
    """goc o mat them, mat truoc -z; san y 1.2-1.5 trung collider; dau long khac tren xa ngang"""
    p = Prop(name, seed); Y = 1.5; q = 1.78
    for sx in (-1, 1):
        for sz in (-1, 1):
            p.box((sx * q, .12, sz * q), (.74, .28, .74), MS, .05); p.lathe([(.27, .22), (.24, .7), (.24, 1.2)], 10, MS, (sx * q, 0, sz * q)); p.lathe([(.28, 1.2), (.30, 1.34), (.22, 1.5)], 10, MS, (sx * q, 0, sz * q)); p.lathe([(.17, 1.5), (.18, 2.6), (.155, 4.35)], 10, MWR, (sx * q, 0, sz * q), tile=.7); p.torus((sx * q, 1.74, sz * q), .18, .03, MB, 14, 5, euler(90)); p.torus((sx * q, 3.6, sz * q), .17, .02, MB, 14, 5, euler(90))
            for dx, dz in ((-sx, 0), (0, -sz)): p.tube([(sx * q + dx * .08, 3.55, sz * q + dz * .08), (sx * q + dx * .45, 3.72, sz * q + dz * .45), (sx * q + dx * .78, 4.04, sz * q + dz * .78)], [.06, .07, .045], MWR, 5)
    for e in (-1, 1): p.box((0, 1.10, e * q), (2 * q + .5, .18, .20), MW_, .02); p.box((e * q, 1.10, 0), (.20, .18, 2 * q + .5), MW_, .02); p.box((0, 4.14, e * q), (2 * q + .9, .26, .20), MWR, .02); p.box((e * q, 4.14, 0), (.20, .26, 2 * q + .9), MWR, .02); p.box((e * q, 2.02, 0), (.08, .08, 2 * q - .3), MW_, .012); [p.box((e * q, 1.76, z), (.05, .52, .05), MW_, .01) for z in np.linspace(-1.4, 1.4, 8)]
    p.box((0, 2.02, q), (2 * q - .3, .08, .08), MW_, .012); [p.box((x, 1.76, q), (.05, .52, .05), MW_, .01) for x in np.linspace(-1.4, 1.4, 8)]
    for i in range(10): p.box((-1.62 + .36 * i, 1.36, 0), (.35, .26, 3.36 + (p.R.random() < .3) * .06), MW_, .015, wear=.006)          # san van
    p.stairs((0, 0, -3.02), 1.5, 4, .30, .30, side=False); [p.box((e * .92, .55, -2.45), (.22, .22, 1.62), MS, .03, euler(-42)) for e in (-1, 1)]
    p.box((0, 3.74, -q - .10), (1.46, .50, .10), MWR, .02); p.box((0, 3.74, -q - .14), (1.32, .38, .05), "M12_WoodDark", .015); [feather(p, ((i - (n_feather - 1) / 2) * .34, 3.60), 0, .30, .15, MGG, MG, -q - .19, .03, 7) for i in range(n_feather)]
    p.box((0, 4.18, 0), (.24, .22, 2 * q), MWR, .02)                                                       # xa treo chuong
    roof_tier(p, 0, 0, 4.26, q + .95, q + .95, 1.30, 1.30, .95, .50, .42, MTI); p.box((0, 5.42, 0), (2.36, .52, 2.36), MWR, .02); [p.box((math.cos(a) * 1.19 if k % 2 == 0 else x, 5.42, math.sin(a) * 1.19 if k % 2 else x), (.05, .40, .05), MW_, .01) for k, a in enumerate((0, 1.5708, 3.14159, 4.71239)) for x in np.linspace(-.95, .95, 7)]
    roof_tier(p, 0, 0, 5.62, 1.95, 1.95, 1.05, .12, 1.10, .46, .42, MTI); yt = 6.72; p.box((0, yt + .06, 0), (2.2, .22, .22), MTI, .04); p.lathe([(.06, 0), (.15, .06), (.17, .18), (.08, .30), (.02, .46)], 12, MB, (0, yt + .16, 0)); [p.tube([(e * 1.0, yt + .10, 0), (e * 1.22, yt + .20, 0), (e * 1.30, yt + .40, 0), (e * 1.18, yt + .56, 0)], [.10, .09, .06, .02], MTI, 6) for e in (-1, 1)]
    for e in (-1, 1): p.tube([(e * q, 3.95, -q - .2), (e * q, 3.70, -q - .2)], .012, "M12_Iron", 4); p.lathe([(.03, -.26), (.10, -.22), (.11, -.10), (.04, 0)], 8, "M12_LampGlow", (e * q, 3.68, -q - .2)); p.lathe([(.13, -.06), (.04, .02)], 8, MB, (e * q, 3.68, -q - .2))
    p.export()


for i in (1, 2, 3): house(f"House_{i}", 120 + i, i)

# ---- phu dieu Chim Lac 10 m tren vach (H19): goc giua than, mat -z
p = Prop("Relief", 130); M = "M12_ReliefStone"; D = -.10
p.ring((0, .35, -.10), 2.35, 2.75, .5, 30, 0, 360, gap=.004); p.ring((0, .35, -.02), 1.55, 1.72, .3, 24, 0, 360, gap=.004)
for k in range(24): a = 6.28318 * k / 24; p.plate([(math.cos(a - .05) * 1.75, .35 + math.sin(a - .05) * 1.75), (math.cos(a) * 2.28, .35 + math.sin(a) * 2.28), (math.cos(a + .05) * 1.75, .35 + math.sin(a + .05) * 1.75)], -.04, .3, M)
for e in (-1, 1):                                        # canh: 3 lop long vu, long ngoai dai
    for j, (n_, L0, L1, W, r, a0, a1) in enumerate(((11, 2.2, 3.0, .50, 1.75, 128, 42), (9, 1.35, 1.7, .42, 1.35, 124, 44), (8, .8, .95, .36, 1.0, 120, 46))):
        for k in range(n_):
            u = k / (n_ - 1); a = math.radians(a0 + (a1 - a0) * u); s = np.array([e * (.55 + 1.75 * u), .55 + 1.15 * u ** .8]); d = np.array([e * math.sin(a), math.cos(a)]); o = s + d * (.12 + .10 * j * 0); feather(p, (o[0], o[1]), -e * a, (L0 + (L1 - L0) * u) * (1.0 if j else 1), W, M, M, -.16 - .11 * j - .006 * k, .30, 7)
    t = np.linspace(0, 1, 9); p.tube(np.stack([e * (.45 + 1.95 * t), .50 + 1.30 * t ** .8, np.full(9, -.42)], 1), .24 * (1 - .45 * t), M, 8)
p.solid([(x * .62, y, z) for x, y, z in ((-1, .1, -.1), (1, .1, -.1), (-.8, 1.2, -.1), (.8, 1.2, -.1), (-.7, -1.3, -.1), (.7, -1.3, -.1), (0, .3, -.72), (0, 1.0, -.62), (0, -.8, -.55), (-.6, .4, -.55), (.6, .4, -.55))], M, .08)
for j in range(4): [feather(p, ((i - 1.5 + .5 * (j % 2)) * .26, .95 - .42 * j), math.pi, .46, .28, M, None, -.74 + .05 * abs(j - 1), .18, 6) for i in range(4)]
t = np.linspace(0, 1, 11); p.tube(np.stack([.25 * np.sin(t * 3.0), 1.05 + 1.75 * t, -.45 + 0 * t], 1), .34 - .17 * t, M, 9); hx, hy = .10, 2.95; p.solid([(hx + x, hy + y, -.45 + z) for x, y, z in ((-.30, -.05, 0), (-.18, .24, 0), (.16, .26, 0), (.34, .02, 0), (.12, -.24, 0), (0, 0, -.26), (0, 0, .2))], M, .05); p.plate([(hx + .22, hy + .16), (hx + 1.75, hy + .34), (hx + .26, hy - .12)], -.58, -.28, M); p.lathe([(.075, 0), (.05, .04)], 12, MG, (hx + .08, hy + .05, -.66), euler(-90))
for k in range(4): t = np.linspace(0, 1, 9); p.tube(np.stack([hx - .12 - t * (.75 + .28 * k), hy + .16 + np.sin(t * 2.4) * (.85 - .20 * k), np.full(9, -.42)], 1), .075 * (1 - .75 * t), M, 5)
for k in range(7): a = math.radians(180 + (k - 3) * 13); feather(p, ((k - 3) * .10, -1.05), a, 2.4 - .16 * abs(k - 3), .42, M, M, -.22 - .03 * (3 - abs(k - 3)), .30, 7)
for e in (-1, 1): p.tube([(e * .30, -1.0, -.5), (e * .62, -1.55, -.6), (e * .50, -2.05, -.5)], [.17, .12, .08], M, 7); [p.tube([(e * .50, -2.05, -.5), (e * .50 + x, -2.40, -.55)], [.07, .025], M, 5) for x in (-.24, 0, .24)]
for e in (-1, 1): [p.torus((e * 3.6, -1.6 + .0 * k, -.02), .34 + .20 * k, .05, M, 24, 5) for k in range(2)]; p.tube([(e * 1.4, -2.6, -.02), (e * 3.0, -2.7, -.02), (e * 4.7, -2.2, -.02)], .07, M, 5)
p.export()

# ================================================================== P4: cau da vom gay, lan can gay, cua go vom
def bridge(name, L, piers, ends, seed):
    """mat cau y=0 (phien lat nam o C2_P4), rong 4,0, doc x tam 0; piers: vi tri tru; ends: (trai, phai) co tua vach hay gay"""
    p = Prop(name, seed); R = p.R; hw = 1.97; x0, x1 = -L / 2, L / 2
    x = x0
    while x < x1 - .05:                                  # khoi ria hai ben + than mat cau
        w = min(R.uniform(.8, 1.3), x1 - x); w = x1 - x if x1 - x - w < .35 else w
        for e in (-1, 1): p.box((x + w / 2, -.28, e * (hw - .22)), (w - .015, .52, .50), MS, .05, wear=.02)
        x += w
    p.box((0, -.36, 0), (L - .06, .44, 3.2), MS, .04); [p.band((0, -.66, e * 1.90), (L - .1, .22, .12), 0, sides=(0, 2)) for e in (-1, 1)]
    lim = [x0] + [q for q in piers] + [x1]
    for q in piers:                                      # tru cau thon dan, cat nuoc hai dau
        y = -.8
        while y > -17: h = R.uniform(.75, 1.05); k = 1 + .022 * (-y); p.box((q, y - h / 2, 0), (1.7 * k, h - .02, 3.5 * k), MS, .09, wear=.05); y -= h
        p.box((q, -2.5, 0), (2.1, .30, 3.9), MS, .06); p.band((q, -2.15, 0), (1.84, .34, 3.64), 2)
    for a, b in zip(lim, lim[1:]):                       # vom: cung phan tu tu tru len dau nhip, hoac nua cung giua hai tru
        la, lb = a in piers, b in piers; a_, b_ = a + .85 * la, b - .85 * lb; S = b_ - a_
        if S < .5: continue
        if la and lb: ring_ = ((a_ + b_) / 2, S / 2, 0, 180)
        elif la: ring_ = (b_, S, 92, 180)
        elif lb: ring_ = (a_, S, 0, 88)
        else: continue
        cx, r, g0, g1 = ring_; r = min(r, 4.2) if not (la and lb) else r; ky = 1.0; cy = -1.28 - r; n_ = max(5, int(r * math.radians(g1 - g0) / .62)); off = (b_ - r) if 0 else cx
        if not (la and lb) and r < S: cx = (a_ + r) if la else (b_ - r); p.box(((cx + (b_ if la else a_)) / 2, -.98, 0), (abs((b_ if la else a_) - cx), .56, 3.5), MS, .06)
        p.ring((cx, cy, -1.86), r, r + .52, 3.72, n_, g0, g1, gap=.01, jitter=.04)
        u = a_                                           # gach lap giua vom va mat cau
        while u < b_:
            w = .55; m = u + w / 2; dy = math.sqrt(max(0, (r + .5) ** 2 - min(abs(m - cx), r + .5) ** 2)); top = -.78; bot = cy + dy
            if top - bot > .18 and ((la and m < cx) or (lb and m > cx)): p.box((m, (top + bot) / 2, 0), (w - .01, top - bot, 3.46), MS, .04, wear=.02)
            u += w
    for s, e in ((x0, ends[0]), (x1, ends[1])):          # dau gay: da long lech, re bam
        if e: continue
        sg = 1 if s > 0 else -1
        for k in range(9): p.box((s + sg * R.uniform(-.18, .10), R.uniform(-1.15, -.22), -1.75 + k * .44), (R.uniform(.3, .5), R.uniform(.22, .42), R.uniform(.34, .5)), MS, .05, euler(R.uniform(-16, 16), R.uniform(-20, 20), R.uniform(-16, 16)), wear=.05)
        for k in range(5): z = R.uniform(-1.8, 1.8); t = np.linspace(0, 1, 8); p.tube(np.stack([s + sg * (.10 + .25 * np.sin(t * 3 + k)), -.15 - t * R.uniform(1.2, 3.0), z + .25 * np.sin(t * 5 + k)], 1), .05 * (1 - .75 * t), "M12_RootBark", 5)
    for e in (-1, 1):                                    # lan can .85 vo nhieu doan
        xs = np.arange(x0 + .25, x1 - .1, 1.62); alive = [R.random() > .18 for _ in xs]
        for i, x in enumerate(xs):
            h = .95 if alive[i] else R.uniform(.35, .6); p.box((x, h / 2, e * 1.80), (.30, h, .30), MS, .04, wear=.02)
            if alive[i]: p.box((x, .99, e * 1.80), (.38, .12, .38), MS, .03); p.lathe([(.10, 1.04), (.16, 1.11), (.13, 1.20), (.02, 1.26)], 10, MS, (x, 0, e * 1.80)); p.band((x, .60, e * 1.80), (.315, .30, .315), 0, rep=1)
            if i + 1 < len(xs) and alive[i] and alive[i + 1] and R.random() < .78: m = x + .81; p.box((m, .78, e * 1.80), (1.34, .14, .20), MS, .03); p.band((m, .42, e * 1.80), (1.32, .40, .12), 0); p.box((m, .14, e * 1.80), (1.34, .16, .20), MS, .03)
            elif i + 1 < len(xs): p.box((x + .62, .10, e * 1.74), (.62, .20, .26), MS, .05, euler(R.uniform(-8, 8), R.uniform(-25, 25), R.uniform(-8, 8)), wear=.04)
    p.export()


bridge("Bridge_1", 10.0, (-2.6,), (0, 1), 141); bridge("Bridge_2", 6.4, (0,), (0, 0), 142); bridge("Bridge_3", 6.4, (.9,), (1, 0), 143)
arch_gate("Gate_Arena", 1.56, 2.35, 145, True, True, depth=1.5)
for e, nm in ((-1, "ArenaLeaf_L"), (1, "ArenaLeaf_R")):     # canh go vom 3,0 x 3,6: goc tai chan ban le
    p = Prop(nm, 146); r = 1.55; s0 = 2.35; f = lambda x: -e * (r - x) if 0 else e * x
    top = lambda x: s0 + .1 + math.sqrt(max(0, r * r - x * x)); xs = np.linspace(.02, r, 6)
    for a, b in zip(xs, xs[1:]): p.plate([(e * q, y) for q, y in ((a + .008, .03), (b - .008, .03), (b - .008, top(b - .008)), ((a + b) / 2, top((a + b) / 2)), (a + .008, top(a + .008)))], -.07, .07, MW_, .9)
    for y in (.45, 1.35, 2.25): p.box((e * .80, y, 0), (1.46, .16, .20), "M12_Iron", .02); [p.lathe([(.035, 0), (.02, .03)], 7, MB, (e * x, y, -.10), euler(-90)) for x in np.linspace(.2, 1.4, 5)]
    for y in (.90, 1.80): p.band((e * .80, y, 0), (1.10, .50, .17), 0, rep=2, mat=MT)
    p.torus((e * .20, 1.35, -.17), .12, .02, MB, 14, 5); p.lathe([(.06, 0), (.04, .06)], 8, MB, (e * .20, 1.47, -.09), euler(-90)); p.disc((e * .78, 2.95, -.10), .30, "M12_DrumFace", 24, thick=.06, rim=MB); p.export()

# ================================================================== P5: lan can tron, loi gio trung tam
def ring_rail(name, r, gaps, seed, h=.75, broken=.14):
    p = Prop(name, seed); R = p.R; n_ = 36
    for k in range(n_):
        a0, a1 = 360 * k / n_, 360 * (k + 1) / n_; m = (a0 + a1) / 2
        if any(abs((m - g + 180) % 360 - 180) < w for g, w in gaps): continue
        L = 2 * r * math.sin(math.radians(5)); post = h + .16 if R.random() > broken else h * R.uniform(.4, .7); q = math.radians(a0); M = rotY(-q); c = np.array([math.cos(q) * r, 0, math.sin(q) * r]); p.push(c, M); p.box((0, post / 2, 0), (.30, post, .30), MS, .04, wear=.02)
        if post > h: p.box((0, post + .03, 0), (.38, .10, .38), MS, .03); p.lathe([(.09, post + .08), (.14, post + .14), (.02, post + .25)], 9, MS); p.band((0, post * .55, 0), (.312, .28, .312), 0, rep=1)
        p.pop(); q = math.radians(m); c = np.array([math.cos(q) * r * math.cos(math.radians(5)), 0, math.sin(q) * r * math.cos(math.radians(5))]); p.push(c, rotY(-q + math.pi / 2))
        if R.random() > broken: p.box((0, h - .06, 0), (L - .28, .13, .20), MS, .03); p.band((0, h * .48, 0), (L - .30, .36, .13), 0); p.box((0, .09, 0), (L - .28, .18, .22), MS, .03)
        else: p.box((R.uniform(-.2, .2), .12, .05), (L * .5, .22, .26), MS, .05, euler(0, R.uniform(-14, 14), R.uniform(-6, 6)), wear=.04)
        p.pop()
    p.export()


ring_rail("ArenaRail", 9.62, ((0, 11), (180, 21), (270, 14)), 151)
for nm, r, sd_ in (("WindVent", 1.25, 152), ("WindVent_Big", 1.75, 153)):
    p = Prop(nm, sd_); p.lathe([(r, 0), (r, .05), (r - .06, .07), (r * .80, .07), (r * .78, .035), (.02, .035)], 36, MS, caps=False)
    for k in range(12): a = 6.28318 * k / 12; p.push((0, 0, 0), rotY(a)); p.plate([(-r * .10, -r * .95), (r * .10, -r * .95), (0, -r * .84)], 0, .01, MB) if 0 else p.box((0, .075, -r * .90), (.05, .012, r * .10), MWG, .003); p.pop()
    for k in range(4): t = np.linspace(.12, .76, 16); a = k * 1.5708 + t * 4.2; p.tube(np.stack([np.cos(a) * t * r, np.full(16, .048), np.sin(a) * t * r], 1), np.linspace(.015, .032, 16), MWG, 4)
    p.torus((0, .07, 0), r * .80, .018, MWG, 36, 4, euler(90)); p.export()
p = Prop("WindFunnel", 156)                                  # loc gio ngoc: dai xoan loe dan, cao 1 (keo theo tung cot)
for k in range(9):
    t = np.linspace(0, 1, 30); n_ = 1.15 + .25 * (k % 3); a0 = k * .698; y0 = .03 * (k % 3); ln = (.95, .7, .5)[k % 3]; y = y0 + .10 * (k % 4) + (t * ln) * (1 - .10 * (k % 4)); r = (.38 + .62 * np.clip(y, 0, 1) ** 1.5) * (1 + .05 * (k % 2)); a = a0 + t * 6.28318 * n_; w = .085 * np.sin(math.pi * t) ** .6 + .004
    A = np.stack([np.cos(a) * r, y - w, np.sin(a) * r], 1); B = np.stack([np.cos(a) * (r + .06), y + w, np.sin(a) * (r + .06)], 1); V = np.empty((60, 3)); V[0::2] = A; V[1::2] = B; U = np.empty((60, 2)); U[0::2] = np.stack([0 * t + .02, t * 2], 1); U[1::2] = np.stack([0 * t + .98, t * 2], 1); T = np.array([f for i in range(29) for f in ((2 * i, 2 * i + 1, 2 * i + 3), (2 * i, 2 * i + 3, 2 * i + 2))]); p.raw(V, T, "M12_WindRibbon", uv=U[T])
for k in range(3): t = np.linspace(0, 1, 26); a = k * 2.1 + t * 4.6; r = 1.02 + .20 * t; A = np.stack([np.cos(a) * r, .93 + .03 * k + 0 * t, np.sin(a) * r], 1); B = np.stack([np.cos(a) * (r + .16 * np.sin(math.pi * t)), .95 + .03 * k + 0 * t, np.sin(a) * (r + .16 * np.sin(math.pi * t))], 1); V = np.empty((52, 3)); V[0::2] = A; V[1::2] = B; U = np.empty((52, 2)); U[0::2] = np.stack([0 * t + .02, t * 2], 1); U[1::2] = np.stack([0 * t + .98, t * 2], 1); T = np.array([f for i in range(25) for f in ((2 * i, 2 * i + 1, 2 * i + 3), (2 * i, 2 * i + 3, 2 * i + 2))]); p.raw(V, T, "M12_WindRibbon", uv=U[T])
p.export(lod=0)
# ---- khung bia goi y o vach P3: tam da khac khong chu (chu hien cua gameplay nam phia truoc)
p = Prop("OrderSlab", 154); p.plate([(-2.1, -1.05), (2.1, -1.05), (2.1, .85), (1.8, 1.1), (-1.8, 1.1), (-2.1, .85)], .0, .16, MS, 1.4); p.tube([(-1.95, -.92, -.01), (1.95, -.92, -.01), (1.95, .78, -.01), (1.72, .97, -.01), (-1.72, .97, -.01), (-1.95, .78, -.01), (-1.95, -.92, -.01)], .035, MS, 5); [p.band((e * 1.72, 0, .02), (.30, 1.35, .08), 1, rep=.25, sides=(0,)) for e in (-1, 1)]; p.export()
p = Prop("Shrine", 155); p.box((0, .15, 0), (1.3, .30, 1.2), MS, .05); p.band((0, .48, 0), (1.0, .36, .9), 0); p.box((0, .72, 0), (1.16, .12, 1.06), MS, .03)                  # mieu nho (H18)
for sx in (-1, 1):
    for sz in (-1, 1): p.box((sx * .40, 1.14, sz * .36), (.12, .74, .12), MS, .02)
p.box((0, 1.14, .34), (.78, .74, .06), MS, .02); p.box((0, 1.54, 0), (1.06, .10, .98), MS, .02); roof_tier(p, 0, 0, 1.56, .78, .72, .36, .04, .52, .22, .22, MTI); p.box((0, 2.12, 0), (.80, .12, .12), MTI, .03); p.lathe([(.10, .78), (.13, .92), (.07, 1.04)], 10, "M12_LampGlow"); p.lathe([(.15, 1.04), (.03, 1.16)], 10, MB); p.export()
finish_kit("C2_Kit.blend", "c2_kit.json")
