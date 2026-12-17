# -*- coding: utf-8 -*-
"""sh run.sh c5_cave.py [draft] : hang Chuong 5 - Truc Linh Mach (Hinh 3, Hinh 5 trong PDF). Huong tien +Z, dai 220 m (z -8..212).
Khu 1 Tien Sanh 32x24 (Y0) - Khu 2 Hanh Lang 65x28 (Y0 -> +3) - Khu 3 dau truong O36 (Y+3) - Khu 4 hai nhanh ket (+4,5 / -6,0 so voi san dau truong)."""
import sys, os; HERE5 = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, os.path.abspath(HERE5 + "/../../C1C2/Env"))
from base12 import *
OUT5 = ROOT + "/Assets/_Project/Art/Chapter05/Env/Models"; os.makedirs(OUT5, exist_ok=True); lib_cave.OUT = OUT5
DRAFT = "draft" in sys.argv; bpy.ops.wm.read_factory_settings(use_empty=True)
ROOMS = ["C5_K1", "C5_K2", "C5_K3", "C5_K4A", "C5_K4B"]; H = .60 if DRAFT else .55
lo, hi = np.array([-31., -15., -11.]), np.array([31., 30., 215.])
W = World("C5", ROOMS, 55); R = W.R; W.lo, W.H = lo, H
AZ = 131.0; G1 = (-13.0, 188.5); G2 = (13.0, 192.0); VX = (13.0, 206.5)      # tam dau truong, hai hang ket, vet nut


def rooms_of(C):
    C = np.atleast_2d(C); x, z = C[:, 0], C[:, 2]; return np.where(z < 36, 0, np.where(z < 109, 1, np.where(z < 153, 2, np.where(x < 0, 3, 4))))


W.rooms_of = rooms_of; W.room_of = lambda p: int(rooms_of(np.asarray(p)[None])[0])
e1 = lambda x: 53.2 + .9 * noise(x, x * 0, x * 0, .22, 81); e2 = lambda x: 65.8 + 1.0 * noise(x, x * 0, x * 0, .2, 82)
e3 = lambda x: 84.0 + .8 * noise(x, x * 0, x * 0, .25, 83); e4 = lambda x: 89.2 + .8 * noise(x, x * 0, x * 0, .25, 84)
PATH = [(8, 174.5), (8.6, 179), (11.0, 184), (11.6, 189), (14.0, 194), (13.2, 199.5)]           # loi da nut Ket 2


def seg_sd(x, z, pts, w):
    s = np.full(np.broadcast(x, z).shape, 99.0)
    for (a, b), (c, d) in zip(pts, pts[1:]): t = np.clip(((x - a) * (c - a) + (z - b) * (d - b)) / ((c - a) ** 2 + (d - b) ** 2), 0, 1); s = np.minimum(s, np.hypot(x - a - (c - a) * t, z - b - (d - b) * t))
    return s - w


def rbox(x, z, x0, x1, z0, z1, r=1.0):
    a, b = np.abs(x - (x0 + x1) / 2) - (x1 - x0) / 2 + r, np.abs(z - (z0 + z1) / 2) - (z1 - z0) / 2 + r
    return np.hypot(np.maximum(a, 0), np.maximum(b, 0)) + np.minimum(np.maximum(a, b), 0) - r


rampL = lambda z: 3 + 4.5 * np.clip((z - 166) / 6.9, 0, 1); rampR = lambda z: 3 - 6.0 * np.clip((z - 166) / 9.2, 0, 1)


def floor(x, z):
    """cao do san di duoc, -14 la vuc"""
    x, z = np.broadcast_arrays(np.asarray(x, float), np.asarray(z, float)); f = np.where(z < e1(x), 0., np.where(z < e2(x), -14., np.where(z < e3(x), 1.5, np.where(z < e4(x), -2.2, 3.0))))
    f = np.where((z > 166) & (x < 0), rampL(z), f); r = np.where((seg_sd(x, z, PATH, 2.0) < 0) | (np.hypot(x - 13.2, z - 200) < 3.4) | (z < 176.5), rampR(z), -14.); return np.where((z > 166) & (x >= 0), r, f)


W.floor_at = lambda P: floor(P[:, 0], P[:, 2])


def dome(x, y, z, d, hm, y0, top, sag=.55, k=1.6):
    """khoang trong vom: d = sdf mat bang, hm = nua be rong dac trung"""
    q = np.clip(1 + d / hm, 0, 1.3); return smax(d, (y - (y0 + (top - y0) * (1 - sag * q ** 2.4))) * .8, k)


def cavity(x, y, z):
    """am = khong khi"""
    nb = noise(x, y * .7, z, .13, 1); nl = noise(x, y * .3, z, .07, 4)
    k1 = np.maximum(dome(x, y, z, rbox(x, z, -12.6, 12.6, -.8, 32.8, 7) + nb * 1.4, 12, 0, 11.0), -1.2 - y)
    k2 = np.maximum(dome(x, y, z, rbox(x, z, -14.6, 14.6, 39.6, 105.6, 5) + nb * 1.8 + nl * .8, 14, 1.5, 15.5 + nl * 2.0, .5), -14.6 - y)
    k3 = np.maximum(dome(x, y, z, np.hypot(x, z - AZ) - 19.3 + nb * .9 * ss(4, 8, y), 19, 3, 20.5, .55, 2.4), 2 - y)
    fk = np.maximum(dome(x, y, z, rbox(x, z, -11.4, 11.4, 156.4, 167.0, 3.5) + nb * 1.0, 11, 3, 11.5), 2 - y)
    g1 = np.maximum(dome(x, y, z, np.hypot(x - G1[0], z - G1[1]) - 11.6 + nb * 1.5, 11.5, 7.5, 21.5, .6), 6 - y); g1 = smin(g1, np.maximum(np.hypot(x - G1[0], z - G1[1]) - 3.6 - .12 * np.maximum(0, y - 18) + nb * .7, 12 - y), 1.6)
    g2 = np.maximum(dome(x, y, z, np.hypot((x - G2[0]) / 10.6, (z - G2[1]) / 18.5) * 13 - 13 + nb * 1.8, 11, -3, 11.5, .5), -14.6 - y)
    s = smin(smin(k1, k2, .5), smin(k3, smin(fk, smin(g1, g2, .2), .5), .5), .5)
    arch = lambda x0, hw, z0, z1, y0, h: np.maximum(np.maximum(np.maximum(np.abs(x - x0) - hw, z0 - z), z - z1), np.maximum(y - y0 - h + .30 * (x - x0) ** 2 / hw, y0 - 1 - y)) + nb * .5
    for q in (arch(0, 2.6, -9.5, 2, 0, 4.6), arch(0, 2.8, 30, 42, 0, 5.0), arch(0, 2.8, 103, 115, 3, 5.2), arch(0, 2.8, 147, 158, 3, 5.2)): s = smin(s, q, .7)
    return smin(s, smin(np.maximum(rbox(x, z, -10.6, -5.4, 164, 180, 1) + nb * .5, np.maximum(y - rampL(z) - 5.4 + nb, rampL(z) - 1 - y)), np.maximum(rbox(x, z, 5.4, 10.6, 164, 180, 1) + nb * .5, np.maximum(y - rampR(z) - 5.6 + nb, -14 - y)), .4), .8)


def platforms(x, y, z):
    """am = da nen"""
    nb = noise(x, y * .7, z, .22, 2); st = noise(x * .25, y * 1.1, z * .25, 1.0, 3); rough = lambda t: ss(.4, 2.5, t - y) * (nb * .9 + st * .5 - .05 * np.maximum(0, t - y))
    L = [np.maximum(y, z - e1(x) + rough(0)), np.maximum(y - 1.5, np.maximum(e2(x) - z, z - e3(x)) + rough(1.5)), np.maximum(np.maximum(y - 3, e4(x) - z + rough(3)), z - 167.0), y + 14.0 - nb, np.maximum(np.maximum(y + 2.2, 83 - z), z - 90),
         np.maximum(np.maximum(y - rampL(z), 166 - z), x), np.maximum(np.maximum(y - rampR(z), 166 - z), np.maximum(z - 177, np.abs(x - 8) - 3.0)), np.maximum(y + 3.0, np.maximum(np.minimum(seg_sd(x, z, PATH, 2.0), np.hypot(x - 13.2, z - 200) - 3.4) + .35 * noise(x, x * 0, z, .9, 85) + rough(-3), 175 - z))]
    s = L[0]
    for q in L[1:]: s = np.minimum(s, q)
    return s


def walk_sd(x, y, z):
    """am = phai trong de di"""
    f = floor(x, z); v = np.maximum(f - y, y - f - 2.9); P = [rbox(x, z, -1.9, 1.9, -9.5, 214, .2) + np.where(z > 160, 9, 0), rbox(x, z, -10.8, 10.8, 1.6, 30.6, 5), rbox(x, z, -12.6, 12.6, 41.6, 103.6, 4), np.hypot(x, z - AZ) - 18.1, rbox(x, z, -9.9, 9.9, 157.8, 166, 2), rbox(x, z, -9.8, -6.2, 164, 179, .2), rbox(x, z, 6.2, 9.8, 164, 176, .2), np.hypot(x - G1[0], z - G1[1]) - 9.6,
         np.minimum(seg_sd(x, z, PATH, 1.8), np.hypot(x - 13.2, z - 200) - 3.2)]
    s = P[0]
    for q in P[1:]: s = np.minimum(s, q)
    big = np.where((np.hypot(x, z - AZ) < 17.8), np.maximum(3 - y, y - 10.5), v); big = np.where((z > 50) & (z < 92), np.maximum(f - y, y - 9.5), big); return np.maximum(s, big)


dim = np.ceil((hi - lo) / H).astype(int) + 1; gx, gy, gz = [(lo[e] + np.arange(dim[e]) * H).astype(F32) for e in range(3)]; F = np.empty(tuple(dim), F32)
for a in range(0, dim[0], 12):
    b = min(a + 12, dim[0]); x, y, z = np.broadcast_arrays(gx[a:b, None, None], gy[None, :, None], gz[None, None, :]); c = cavity(x, y, z).astype(F32); band = np.abs(c) < 3; X, Y, Z, e = x[band], y[band], z[band], c[band]
    d1, d2, v = cells(X, Y * 1.2, Z, .34, 5); c1, c2, u = cells(X, Y, Z, 1.0, 6); chunk = (v - .5) * 1.5 - .5 * (1 - ss(0, .18, d2 - d1)); chip = (u - .5) * .28 - .08 * (1 - ss(0, .13, c2 - c1)); fm = ss(.42, .64, noise(X, Y * .3, Z, .2, 71)); fl = noise(X * 1.5, Y * .2, Z * 1.5, 1, 12) * .8 + noise(X * 2.6, Y * .3, Z * 2.6, 1, 13) * .3
    c[band] = e + (chunk + chip) * (1 - .55 * fm) + fm * (.25 + .5 * fl); f = smax(c, -platforms(x, y, z).astype(F32), .3); F[a:b] = np.minimum(np.minimum(f, walk_sd(x, y + .09, z)), np.maximum(np.hypot(x, z - AZ) - 16.7, np.maximum(2.45 - y, y - 8)))
W.F = F; say("field", F.shape)

W.shell(.4 if DRAFT else .22, lambda V: V[:, 1] < -9.5, 200); W.moss_off = lambda P: np.where(walk_sd(P[:, 0], P[:, 1] + .45, P[:, 2]) < -.02, 3.0, 0) + np.where(P[:, 2] > 153, np.where(P[:, 0] > 0, .45, -.35), np.where(P[:, 2] > 109, .35, .05)); W.BO = [decimate(*tp[:2], .55) for tp in W.BO]; W.BL = [decimate(*tp[:2], .6) for tp in W.BL]; W.cave_moss(.10, .16)

_pick = W.pick; W.pick = lambda m, n, gap, tries=20000: _pick(m & (W.AR > 1e-5), n, gap, min(tries, max(1, int((m & (W.AR > 1e-5)).sum())))) if (m & (W.AR > 1e-5)).any() else []
# ------------------------------------------------------------------ vat can (giu cho dat do vat)
PROPS = [(0, 16, 4.4)] + [(sx * 5.6, 16 + sz * 5.4, 1.2) for sx in (-1, 1) for sz in (-1, 1)] + [(-9.2, 17.5, 1.8), (-7, 6, 1.6), (-5, 91.5, 1.6), (0, 55.8, 2), (0, 61.5, 2), (0, 85.2, 2), (0, 87.6, 2)] + [(-13.0, 188.5, 5.4), (13.2, 200, 1.8)]
PA = np.array(PROPS); W.clear = lambda x, z, r=.3, y=0.: bool((np.hypot(PA[:, 0] - x, PA[:, 1] - z) > PA[:, 2] + r).all())


def solid(x, z, t, e=.45): x, z = np.atleast_1d(x), np.atleast_1d(z); t = np.broadcast_to(t, x.shape); return (W.f(np.stack([x, t - e, z], -1).reshape(-1, 3)).reshape(x.shape) > .02) & (W.f(np.stack([x, t + .7, z], -1).reshape(-1, 3)).reshape(x.shape) < .35)


COL = Acc("Col")


def ground(a, b, c, d, t, moss, step=.55, hole=None, mat=MD, col=True):
    xs = np.arange(a, b + step, step); zs = np.arange(c, d + step, step); x, z = np.meshgrid(xs, zs, indexing="ij"); ok = solid(x, z, t); n0 = x * 0; vis = ok if hole is None else ok & ~hole(x, z)
    fh = t - .05 + .022 * noise(x, n0, z, .7, 61); s = moss + .6 * noise(x, n0, z, .20, 44) + .30 * noise(x, n0, z, .8, 45) + .10 * noise(x, n0, z, 2.1, 46); mh = fh + np.clip(s * .16, -.05, .085) + .004
    i = np.arange(x.size).reshape(x.shape); q = [i[:-1, :-1].ravel(), i[1:, :-1].ravel(), i[1:, 1:].ravel(), i[:-1, 1:].ravel()]; T = np.concatenate([np.stack([q[0], q[2], q[1]], 1), np.stack([q[0], q[3], q[2]], 1)])
    for Y, msk, mt, kind, tile in ((fh, vis, mat, "Floor", 2.2), (mh, vis & (mh > fh), MM, "Moss", 1.5)):
        P = np.stack([x, Y, z], -1).reshape(-1, 3); U = T[msk.ravel()[T].all(1) if kind == "Floor" else (msk.ravel()[T].any(1) & vis.ravel()[T].all(1))]
        if len(U):
            u = np.unique(U); r = np.full(len(P), -1); r[u] = np.arange(len(u)); V, U = P[u], r[U]
            if kind == "Floor": V, U = decimate(V, U, .16)
            else: V, U = decimate(V, U, .34)
            W.split(kind, V, U, mt, boxuv(V, U, tile))
    if col:                                            # luoi va cham phang: gop cac o lien nhau theo hang thanh hinh chu nhat
        okc = ok[:-1, :-1] & ok[1:, :-1] & ok[1:, 1:] & ok[:-1, 1:]
        for i_ in range(okc.shape[0]):
            j = 0
            while j < okc.shape[1]:
                if not okc[i_, j]: j += 1; continue
                k = j
                while k < okc.shape[1] and okc[i_, k]: k += 1
                x0, x1, z0, z1 = xs[i_], xs[i_ + 1], zs[j], zs[k]; V = np.array([(X, Y, Z) for X in (x0, x1) for Y in (t - .5, t) for Z in (z0, z1)]); COL.add(V, np.array([(2, 3, 7), (2, 7, 6), (0, 1, 3), (0, 3, 2), (4, 6, 7), (4, 7, 5), (0, 2, 6), (0, 6, 4), (1, 5, 7), (1, 7, 3)]), MD); j = k


def pave(a, b, c, d, t, sp, keep, drop=.12):
    for p in voronoi2(a - .5, b + .5, c - .5, d + .5, sp, R):
        q = centroid(p)
        if keep(q[0], q[1]) and R.random() >= drop and solid(q[0], q[1], t)[0]: W.slab(p, t, gap=.045)


def greens(a, b, c, d, t, n, bad=lambda x, z: False, big=1.0):
    for _ in range(n):
        x, z = R.uniform(a, b), R.uniform(c, d)
        if not W.clear(x, z, .35) or bad(x, z) or not solid(x, z, t)[0]: continue
        q = R.random(); y = t - .02
        if q < .70: W.grass((x, y, z), R.uniform(.4, .8) * big, R.uniform(.2, .42) * big)
        elif q < .80: W.fern((x, y, z), R.uniform(.4, .95) * big)
        else: W.boulder(x, y, z, R.uniform(.08, .2), moss=.2)


near = lambda pts, w: (lambda x, z: float(seg_sd(np.float64(x), np.float64(z), pts, w)) < 0)
# Khu 1: loi lat tu cua vao -> be trung tam -> cong ra; nhanh toi lua trai va tuong tho
k1 = lambda x, z: near([(0, -8), (0, 40)], 2.1)(x, z) or near([(-7, 6), (0, 8)], 1.0)(x, z) or near([(-9, 17), (9, 17)], 1.3)(x, z) or (max(abs(x), abs(z - 16)) < 7.0)
in1 = lambda x, z: np.maximum(np.abs(x), np.abs(z - 16)) < 3.2
ground(-13.5, 13.5, -9, 41, 0, .12, hole=in1); pave(-12, 12, -8.5, 40.5, 0, 1.15, lambda x, z: k1(x, z) and not in1(x, z), .10); greens(-12.5, 12.5, 0, 32, 0, 200, k1)
# Khu 2
ground(-14.6, 14.6, 40.2, 54.4, 0, .22); pave(-14, 14, 40, 54.2, 0, 1.2, near([(0, 39), (0, 54)], 2.2), .12); greens(-14, 14, 41, 53, 0, 90, near([(0, 39), (0, 54)], 2.4))
ground(-14.6, 14.6, 64.6, 85.2, 1.5, .18); kb = lambda x, z: near([(0, 65), (0, 85)], 2.2)(x, z) or math.hypot(x, z - 75) < 5.5; pave(-14, 14, 65, 85, 1.5, 1.2, kb, .14); greens(-14, 14, 66, 84, 1.5, 110, kb)
ground(-14.6, 14.6, 88.2, 114, 3, .0); kc = lambda x, z: near([(0, 88), (0, 114)], 2.2)(x, z) or near([(-5, 91.5), (0, 91.5)], 1.2)(x, z); pave(-14, 14, 88, 113.5, 3, 1.2, kc, .12); greens(-14, 14, 90, 104, 3, 80, kc)
# Khu 3: mat trong dong (dia), vanh da, 4 cung kenh nuoc
CH = [(28, 62), (118, 152), (208, 242), (298, 332)]; inCh = lambda a, r: 13.6 < r < 16.1 and any(u < a < v for u, v in CH)
n_ = 96; V = np.array([(0, 3.012, AZ)] + [(math.cos(6.28318 * i / n_) * 12.55, 3.012, AZ + math.sin(6.28318 * i / n_) * 12.55) for i in range(n_)]); T = np.array([(0, 1 + (i + 1) % n_, 1 + i) for i in range(n_)]); W.put("Floor", V, T, "M5_ArenaDrum", room=2, uv=((V[:, [0, 2]] - [0, AZ]) / 25.1 + .5)[T])
r0 = 12.58
for i, w in enumerate((1.0, 1.25, 1.25, 1.0, 1.0)):
    n = int(6.283 * (r0 + w / 2) / 1.55); n = n // 4 * 4 if i in (1, 2) else n; o = 0 if i in (1, 2) else R.random()
    for k in range(n):
        a0, a1 = 6.28318 * (k + o) / n, 6.28318 * (k + 1 + o) / n; am = math.degrees((a0 + a1) / 2) % 360
        if i in (1, 2) and any(u - 2 < am < v + 2 for u, v in CH): continue
        W.slab([(math.cos(a) * r, AZ + math.sin(a) * r) for r, a in ((r0, a0), (r0 + w, a0), (r0 + w, (a0 + a1) / 2), (r0 + w, a1), (r0, a1), (r0, (a0 + a1) / 2))], 3, gap=.02)
    r0 += w
for u, v in CH:                                           # kenh nuoc: long, hai thanh, mat nuoc
    A = np.radians(np.linspace(u, v, 15)); c, s = np.cos(A), np.sin(A); ring = lambda r, y: np.stack([c * r, np.full(15, y), AZ + s * r], 1)
    def strip(p, q, mat, kind="Floor", uv=None):
        V = np.concatenate([p, q]); T = np.array([f for i in range(14) for f in ((i, i + 1, i + 16), (i, i + 16, i + 15))]); N = fnormals(V, T)[0]; return V, T, N
    for p, q, up, mat, kind in ((ring(13.55, 2.72), ring(16.15, 2.72), 1, MS, "Floor"), (ring(13.55, 2.72), ring(13.55, 3.02), 2, MS, "Floor"), (ring(16.15, 2.72), ring(16.15, 3.02), 3, MS, "Floor"), (ring(13.5, 2.90), ring(16.2, 2.90), 1, MW, "Water")):
        V, T, N = strip(p, q, mat); d = {1: N[0] @ UP, 2: N[0] @ np.array([c[0], 0, s[0]]), 3: -N[0] @ np.array([c[0], 0, s[0]])}[up]; T = T if d > 0 else T[:, ::-1]; W.put(kind, V, T, mat, room=2)
    for a in (A[0], A[-1]): W.slab([(math.cos(a + k * .02) * r, AZ + math.sin(a + k * .02) * r) for k, r in ((-1, 13.4), (1, 13.4), (1, 16.3), (-1, 16.3))], 3, gap=0, h=.06)
inA = lambda x, z: np.hypot(x, z - AZ) < 17.6
ground(-20, 20, 112.5, 151.5, 3, -.2, hole=lambda x, z: np.hypot(x, z - AZ) < 17.3); pave(-3, 3, 109, 157, 3, 1.15, lambda x, z: abs(x) < 2.6 and not inA(x, z), .08)
for a in range(0, 360, 8):                                # vanh da xep quanh chan vach, chua hai cua
    if abs((a - 90) % 180) < 12 or abs((a - 90) % 180) > 168: continue
    t = math.radians(a + R.uniform(-2, 2)); s = R.uniform(.45, 1.15); r = 18.6 + s * .35; W.boulder(math.cos(t) * r, 2.95, AZ + math.sin(t) * r, s, s * R.uniform(.7, 1.3), moss=.5)
    if R.random() < .3: W.fern((math.cos(t) * 18.2, 2.98, AZ + math.sin(t) * 18.2), R.uniform(.5, 1.0))
A_ = np.linspace(0, 6.28318, 49)[:-1]; V = np.array([(math.cos(q) * 17.6, y, AZ + math.sin(q) * 17.6) for y in (3.0, 2.4) for q in A_] + [(0, 3.0, AZ)]); COL.add(V, np.array([f for i in range(48) for f in ((96, (i + 1) % 48, i), (i, (i + 1) % 48, 48 + (i + 1) % 48), (i, 48 + (i + 1) % 48, 48 + i))]), MD)
# Khu 4: nga re
ground(-12, 12, 150, 166.4, 3, .05); kf = lambda x, z: near([(0, 150), (0, 159), (-8, 164.5), (-8, 167)], 1.9)(x, z) or near([(0, 159), (8, 164.5), (8, 167)], 1.9)(x, z); pave(-11, 11, 150, 166.2, 3, 1.1, kf, .06); greens(-11, 0, 157, 166, 3, 60, kf)


def steps(xc, w, z0, n, rise, run, y0, crack=0.0):
    for i in range(n):
        x = xc - w / 2; y = y0 + rise * (i + 1); hgt = abs(rise) + .12
        if rise < 0: y = y0 + rise * i
        while x < xc + w / 2 - .05:
            L = min(R.uniform(.8, 1.4), xc + w / 2 - x); L = xc + w / 2 - x if xc + w / 2 - x - L < .4 else L; k = R.random() < crack
            W.slab([(x, z0 + run * i), (x + L, z0 + run * i), (x + L, z0 + run * (i + 1) + .06), (x, z0 + run * (i + 1) + .06)], y, t=hgt, gap=.012, h=-.06 if k else 0); x += L
    z1 = z0 + n * run; y1 = y0 + rise * n; V = np.array([(X, Y + d, Z) for X in (xc - w / 2, xc + w / 2) for d in (-.5, 0) for Y, Z in ((y0, z0), (y1, z1))]); COL.add(V, np.array([(2, 3, 7), (2, 7, 6), (0, 1, 3), (0, 3, 2), (4, 6, 7), (4, 7, 5), (0, 2, 6), (0, 6, 4), (1, 5, 7), (1, 7, 3)]), MD)
    for e in (-1, 1):                                      # da chan hai ben bac
        for i in range(0, n, 2): s = R.uniform(.35, .6); W.boulder(xc + e * (w / 2 + .35), min(y0 + rise * i, y0 + rise * (i + 1)) - .05, z0 + run * i, s, s * 1.1, moss=.7 if xc < 0 else .2)


steps(-8, 3.7, 166, 15, .30, .46, 3); steps(8, 3.7, 166, 20, -.30, .46, 3, .25)
# Ket 1: be bat giac giua ho ngoc
g1 = lambda x, z: math.hypot(x - G1[0], z - G1[1]); way = near([(-8, 172), (-8.6, 177), (-10.4, 181), (-11.4, 184)], 1.7); wayv = lambda x, z: (seg_sd(x, z, [(-8, 172), (-8.6, 177), (-10.4, 181), (-11.4, 184)], 2.2) < 0) | (np.hypot(x - G1[0], z - G1[1]) < 5.2)
shore = lambda x, z: np.hypot(x - G1[0], z - G1[1]) + .9 * noise(x, x * 0, z, .35, 88) > 9.2
ground(-25, -1, 172.6, 200.6, 7.5, .65, hole=lambda x, z: ~(shore(x, z) | wayv(x, z))); pave(-13.5, -5, 172.5, 186, 7.5, 1.1, way, .03)
xs = np.arange(-24.5, -1, .8); P = np.array([(x, 7.40, z) for x in np.arange(-23.4, -2, 1.2) for z in np.arange(178, 199.4, 1.2)]); m = len(np.arange(178, 199.4, 1.2)); k_ = len(P) // m
T = np.array([f for i in range(k_ - 1) for j in range(m - 1) for f in ((i * m + j, i * m + j + 1, (i + 1) * m + j + 1), (i * m + j, (i + 1) * m + j + 1, (i + 1) * m + j))]); c = P[T].mean(1); W.put("Water", P, T[np.hypot(c[:, 0] - G1[0], c[:, 2] - G1[1]) < 10.6], MW, room=3)
V, U = decimate(np.stack([P[:, 0], 7.05 + .06 * noise(P[:, 0], P[:, 0] * 0, P[:, 2], .6, 89), P[:, 2]], 1), T, .4); W.put("Floor", V, U, MD, room=3, tile=2.2)
wet = lambda x, z: bool(way(x, z)) or not bool(shore(np.float64(x), np.float64(z)))
greens(-24, -2, 173, 200, 7.5, 420, wet, 1.15)
for _ in range(26):
    a = R.uniform(0, 6.283); r = R.uniform(8.6, 10.4); x, z = G1[0] + math.cos(a) * r, G1[1] + math.sin(a) * r
    if not way(x, z) and not (x > -11.5 and z < 182): W.boulder(x, 7.2, z, R.uniform(.35, .95), moss=.95); W.fern((x + R.uniform(-.5, .5), 7.5, z + R.uniform(-.5, .5)), R.uniform(.9, 1.5))
# Ket 2: loi da nut, tam lat xo lech
ground(4, 18, 174.8, 204, -3, -.35); pave(4, 18, 174.6, 203.6, -3, 1.15, lambda x, z: near(PATH, 2.0)(x, z) or math.hypot(x - 13.2, z - 200) < 3.3, .06)
for _ in range(60):
    i = R.randrange(len(PATH) - 1); t = R.random(); (a, b), (c, d) = PATH[i], PATH[i + 1]; e = R.choice([-1, 1]); L = math.hypot(c - a, d - b); x, z = a + (c - a) * t + e * (d - b) / L * R.uniform(1.8, 2.4), b + (d - b) * t - e * (c - a) / L * R.uniform(1.8, 2.4); s = R.uniform(.2, .55); W.boulder(x, -3.1, z, s, s * R.uniform(.6, 1.3), moss=.15)
say("ground", W.tris("Floor"), W.tris("Moss"), W.tris("Leaves"), "col", COL.tris)

# ------------------------------------------------------------------ da chan vach
for a, b, c, d, t, n in ((-13, 13, 0, 32, 0, 26), (-15, 15, 41, 53, 0, 18), (-15, 15, 66, 84, 1.5, 20), (-15, 15, 90, 105, 3, 18), (-11.6, 11.6, 157, 166, 3, 14)):
    for _ in range(n * 8):
        if n <= 0: break
        x, z = R.uniform(a, b), R.uniform(c, d); w = float(W.f(np.array([[x, t + .5, z]]))[0])
        if not -.4 < w < .4 or not W.clear(x, z, .5): continue
        g = W.grad(np.array([[x, t + .6, z]]))[0]; s = R.choice([.4, .6, .9, 1.25]); W.boulder(x - g[0] * s * .5, t, z - g[2] * s * .5, s)
        if R.random() < .35: W.stalagmite(x - g[0] * .3 + R.uniform(-.5, .5), t, z - g[2] * .3 + R.uniform(-.5, .5), R.uniform(.5, 1.5))
        n -= 1
for x, z, t, h in ((-12, 48, 0, 2.6), (12.4, 46, 0, 2.0), (-12.6, 80, 1.5, 2.8), (12.8, 70, 1.5, 2.2), (11.5, 100, 3, 2.4), (-12, 102, 3, 1.8), (-10.6, 26, 0, 2.1), (10.8, 27.5, 0, 1.7), (10.9, 4.2, 0, 1.6)): W.stalagmite(x, t, z, h)


def fall(x0, z0, dx, dz, ytop, w, ybot, gain=.0):
    L = math.hypot(dx, dz); dx, dz = dx / L, dz / L; sx, sz = -dz, dx; rows, last = [], 1e9; ray = np.arange(0, 30, .2)
    for y in np.arange(ytop, ybot, -.7):
        v = W.f(np.stack([x0 + dx * ray, np.full(len(ray), y), z0 + dz * ray], 1)); h = np.nonzero(v > 0)[0]; last = min(last, (ray[h[0]] if len(h) else 30) - .35); rows.append((last, y))
    m = 6; V, U = [], []
    for k, (r, y) in enumerate(rows):
        ww = w * (.75 + .5 * k / len(rows))
        for i in range(m + 1): e = i / m * 2 - 1; V.append((x0 + dx * (r - .35 * (1 - e * e)) + sx * e * ww / 2, y, z0 + dz * (r - .35 * (1 - e * e)) + sz * e * ww / 2)); U.append((i / m, -k * .1 + 20))
    T = np.array([f for k in range(len(rows) - 1) for i in range(m) for f in ((k * (m + 1) + i, (k + 1) * (m + 1) + i, (k + 1) * (m + 1) + i + 1), (k * (m + 1) + i, (k + 1) * (m + 1) + i + 1, k * (m + 1) + i + 1))]); W.put("Water", np.array(V), T, "M12_Fall", uv=np.array(U)[T]); say("fall", rows[0], rows[-1])


fall(0, 86.6, -1, 0, 8.5, 3.4, -1.7); fall(G1[0], G1[1], -.75, .66, 17.5, 2.6, 7.35)
P = np.array([(x, -1.55 + .02 * math.sin(x * 2 + z), z) for x in np.arange(-16, 16.1, 1.6) for z in np.arange(82.4, 91, 1.2)]); m = len(np.arange(82.4, 91, 1.2)); k_ = len(P) // m; W.put("Water", P, np.array([f for i in range(k_ - 1) for j in range(m - 1) for f in ((i * m + j, i * m + j + 1, (i + 1) * m + j + 1), (i * m + j, (i + 1) * m + j + 1, (i + 1) * m + j))]), MW, room=1)

# ------------------------------------------------------------------ thach nhu, re, day leo
W.SL = [decimate(*tp[:2], .32) for tp in W.SL]; W.stalactites(78, 2.2, 1.7, 6); W.stalactites(95, 1.1, 1.0, 4.6)
left = (W.C[:, 2] > 153) & (W.C[:, 0] < 0); dry = (W.C[:, 2] > 153) & (W.C[:, 0] > 0); early = W.C[:, 2] < 109
W.wall_ferns(34, .8, 10); W.hang_vines(24, 4.2, (1.4, 4.5), early); W.hang_vines(26, 4.2, (2, 6), left); W.hang_vines(6, 5, (1.5, 4), dry); W.wall_roots(6, 3.4, 12, (3, 8), (.06, .16)); W.swags(8, 6)
for k in range(6):                                        # cay quanh mieng gieng troi
    t = 6.283 * k / 6 + R.uniform(-.2, .2); W.tree((G1[0] + math.cos(t) * 5.2, 25.5, G1[1] + math.sin(t) * 5.2), R.uniform(2.6, 3.8), R.uniform(1.3, 2.0), (-math.cos(t) * 1.4, -math.sin(t) * 1.4), 4, 1.0)
say("foliage", W.tris("Foliage"), W.tris("Leaves"), "roots", W.tris("Roots"), "trees", W.tris("Trees")); W.finish(); export("E_C5_Col", [COL.object()])
bpy.ops.wm.save_as_mainfile(filepath=HERE5 + "/C5_Env.blend", compress=True)
np.savez_compressed(HERE5 + "/c5_field.npz", F=F.astype(np.float16), lo=lo, H=H)
