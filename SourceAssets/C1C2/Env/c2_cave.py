# -*- coding: utf-8 -*-
"""blender -b --factory-startup --python c2_cave.py -- [draft] [blend]
Chuong 2: mot gieng troi khong lo. Dao P1 (day gieng), vach P2, them P3, tru cau P4, dao P5 la cac khoi da voi doc lap moc tu vuc may.
Giu nguyen cao do collider cu (0/5/9/13/18/21 m)."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from base12 import *
DRAFT = "draft" in sys.argv
bpy.ops.wm.read_factory_settings(use_empty=True)
D = HERE + "/data/"; SC = json.load(open(D + "c2_scene.json", encoding="utf8"))
ROOMS = ["C2_P1", "C2_P2", "C2_P3", "C2_P4", "C2_P5"]; H = .55 if DRAFT else .36
lo, hi = np.array([-27, -14., -21.]), np.array([55, 43., 49.])
W = World("C2", ROOMS, 22); R = W.R; W.lo, W.H = lo, H
# Vung cam dat vat treo: cot da chong len them quai nem ben phai (che tam nhin) va day leo vat truoc cua san Chim Lac. Van rut so ngau nhien nen phan con lai khong doi.
_put0 = W.put; CUT = [((21.8, 19.0, 30.0), (27.6, 36, 36.4), ("Stalactites", "Leaves", "Roots", "Foliage")), ((2.0, 18.2, 27.2), (6.6, 22.6, 30.8), ("Leaves", "Roots", "Foliage"))]
def _put(kind, V, T, mat, room=None, **k):
    if len(T):
        c = np.asarray(V).mean(0)
        if any(kind in ks and (c > a).all() and (c < b).all() for a, b, ks in CUT): return
        if kind in ("Stalactites", "Leaves", "Roots") and np.hypot(c[0] + 6.2, c[2] - 29) < 11.2 and 21.5 < np.asarray(V)[:, 1].min() < 30.2: return          # khoang bay cua Chim Lac: R 12 m, tu +4 den +12 m
        if kind == "Stalactites" and np.abs(c - [24.5, 25, 32.5]).max() < 5: print("[TREO]", c.round(1), np.asarray(V).min(0).round(1), np.asarray(V).max(0).round(1))
    return _put0(kind, V, T, mat, room, **k)
W.put = _put


def rooms_of(C):
    C = np.atleast_2d(C); x, z = C[:, 0], C[:, 2]; r = np.full(len(C), 3); r[(x < 2.6) & (z >= 13)] = 4; r[(x < 13.5) & (z < 13)] = 0; r[(x >= 13.5) & (x < 30) & (z < 13)] = 1; r[(x >= 30) & (z < 25.5)] = 2; return r


W.rooms_of = rooms_of; W.room_of = lambda p: int(rooms_of(np.asarray(p)[None])[0])
# ten, x0, x1, z0, z1, cao do, tran trong (m)
PL = [("P1", -8, 8, -8, 8, 0, 11), ("L1", 5, 8.2, -8, -2, 5, 5), ("S12", 7.9, 16.2, -6.7, -3.3, 5, 4.4), ("P2", 16, 28, -11, 1, 5, 14), ("A", 18, 23, -6, -1, 9, 9), ("B", 21, 25, -11, -7, 13, 6), ("S23", 25, 42.2, -10.9, -7.5, 13, 5.5), ("S3", 40.3, 43.7, -10.9, 12.7, 13, 5.5),
      ("P3", 30.8, 44.8, 11, 25, 13, 10), ("L3", 34.8, 40.8, 22, 25, 18, 6), ("T34", 35.8, 39.8, 24.8, 29.2, 18, 6), ("PL", 22.8, 25.8, 22, 25, 21, 4.5), ("PR", 22.8, 25.8, 33, 36, 21, 4.5), ("YD", 2.2, 11.8, 25, 33, 18, 7)]
BR = [("B1", 27.8, 37.8, 27, 31, 18, 6), ("B2", 19.8, 26.2, 27, 31, 18, 6), ("B3", 11.8, 18.2, 27, 31, 18, 6)]
PC, PRD = (-6.2, 29.0), 9.6


def top_at(x, z, y=1e9):
    """san cao nhat khong vuot y+0.6"""
    x, z = np.asarray(x, float), np.asarray(z, float); o = np.full(np.broadcast(x, z).shape, -10.0); y = np.broadcast_to(y, o.shape)
    for n, a, b, c, d, t, _ in PL + BR: m = (x >= a - .3) & (x <= b + .3) & (z >= c - .3) & (z <= d + .3) & (t <= y + .6); o = np.where(m, np.maximum(o, t), o)
    return np.where((np.hypot(x - PC[0], z - PC[1]) < 10.6) & (18 <= y + .6), 18.0, o)


W.floor_at = lambda P: top_at(P[:, 0], P[:, 2], P[:, 1])


def rbox(x, z, x0, x1, z0, z1, r=1.0):
    a, b = np.abs(x - (x0 + x1) / 2) - (x1 - x0) / 2 + r, np.abs(z - (z0 + z1) / 2) - (z1 - z0) / 2 + r
    return np.hypot(np.maximum(a, 0), np.maximum(b, 0)) + np.minimum(np.maximum(a, b), 0) - r


def box3(x, y, z, p, e=0.0, top=None):
    """sdf hop di duoc (am = trong)"""
    n, a, b, c, d, t, h = p; return np.maximum(rbox(x, z, a - e, b + e, c - e, d + e, .25), np.maximum(t - y, y - (t + (top or h))))


# khoi da: x0 x1 z0 z1 cao, he so thon (m rong them / thu lai theo do sau), bo goc
MASS = [("P1", -19, 13.2, -21, 12.6, None, 0, 5), ("S12", 7, 18, -9.2, -2.2, 5, .2, 1.2), ("P2", 14.2, 29.6, -21, 2.0, 5, .1, 1.6), ("A", 17.8, 23.2, -6.2, -.8, 9, .0, .5), ("B", 20.8, 25.2, -21, -6.8, 13, .0, .5), ("S23", 24.8, 47, -21, -6.4, 13, -.12, 1.5), ("S3", 39.2, 60, -14, 13, 13, -.12, 1.5),
        ("P3", 29.9, 60, 9.9, 26.2, 13, -.10, 2.0), ("L3", 34.3, 41.3, 21.95, 29.6, 18, .0, .6), ("PL", 22.0, 26.5, 20.6, 25.5, 21, .06, 1.5), ("PR", 22.0, 26.6, 32.5, 52, 21, .06, 1.5), ("YD", .5, 12.2, 24.0, 34.0, 18, -.10, 2.0), ("TR", -23, -14.2, 25.0, 33.0, 17.9, .02, 1.5)]


def field(x, y, z):
    """duong = da. Toan bo hinh: vo gieng ngoai + cac khoi da - khoang di lai"""
    nb = noise(x, y * .7, z, .10, 1); nm = noise(x, y, z, .30, 2); st = noise(x * .25, y * 1.1, z * .25, 1.0, 3)          # tang da vach ngang
    # vo gieng: sieu ellipse, vom khep dan len mieng gieng
    rx, rz = 33.5, 28.0; q = (np.abs((x - 14.3) / rx) ** 4 + np.abs((z - 14) / rz) ** 4) ** .25; q2 = np.hypot((x - 12) / rx, (z - 15) / rz); k = ss(19, 33, y); rho = q * (1 - k) + q2 * k; lim = 1 - .60 * ss(17, 35, y) ** 1.25
    out = (rho - lim) * 29 + nb * 3.2 * (1 - .4 * k) + st * .7
    # vanh gieng P1: ho khuyet, thap dan phia +z de nhin thay dao P5
    f = out
    for n, a, b, c, d, t, tp, r in MASS:
        if t is None:
            tp1 = 9.6 + 2.6 * noise(x, x * 0, z, .16, 9) - 6.6 * ss(5.5, 10, z) * ss(13, 7, np.abs(x + 1)); g = np.maximum(rbox(x, z, a, b, c, d, r) + nb * 1.2 - .12 * np.maximum(0, tp1 - y), (y - tp1) * .8)
            f = smax(f, -g, 1.0); continue
        dep = np.maximum(0, t - y); sk = tp * dep * (1 + .35 * np.sin(dep * .35 + a)); g = rbox(x, z, a, b, c, d, r) - sk + np.where(dep > 1.2, nb * 1.1 + st * .5, 0) * ss(.6, 3, dep); f = smax(f, -np.maximum(g, y - t), .35)
    dep = np.maximum(0, 18 - y); g = np.hypot(x - PC[0], z - PC[1]) - 10.9 + 3.6 * ss(1, 9, dep) - 4.2 * ss(13, 28, dep) + (nb * 1.6 + st * .8) * ss(.6, 3, dep); f = smax(f, -np.maximum(g, y - 18), .35)
    # vach da giua P1-P2 va vay da canh P2
    for a, b, c, d, t in ((13.6, 15.7, -12, 2.2, 10.6), (28.4, 30.2, -7.4, 1.4, 9.4)): f = smax(f, -np.maximum(rbox(x, z, a, b, c, d, .8) + nb * .8, y - t - nm * 2.4 - nb * 2), .6)
    return smax(f, (-12.6 + nb * 2 - y), 1.0)


WALK = [p for p in PL + BR]


def walk_sd(x, y, z):
    """am = khoang cho nguoi di (phai trong)"""
    s = np.full(np.broadcast(x, y, z).shape, 9.0, F32)
    plat = lambda p, e: np.maximum(rbox(x, z, p[1] - e, p[2] + e, p[3] - e, p[4] + e, .2), y - p[5])
    for p in WALK:
        q = box3(x, y, z, p)
        if p[0] == "P2": q = np.maximum(q, -np.minimum(plat(PL[4], .14), plat(PL[5], .14)))
        if p[0] == "P1": q = np.maximum(q, -plat(PL[1], .14))
        if p[0] == "P3": q = np.maximum(q, -plat(PL[9], .12))
        s = np.minimum(s, q)
    return np.minimum(s, np.maximum(np.hypot(x - PC[0], z - PC[1]) - PRD, np.maximum(18 - y, y - 32)))


dim = np.ceil((hi - lo) / H).astype(int) + 1; gx, gy, gz = [(lo[e] + np.arange(dim[e]) * H).astype(F32) for e in range(3)]; F = np.empty(tuple(dim), F32)
for a in range(0, dim[0], 16):
    b = min(a + 16, dim[0]); x, y, z = np.broadcast_arrays(gx[a:b, None, None], gy[None, :, None], gz[None, None, :]); f = field(x, y, z).astype(F32)
    band = np.abs(f) < 3.2; X, Y, Z, e = x[band], y[band], z[band], f[band]
    d1, d2, v = cells(X, Y * 1.25, Z, .36, 5); c1, c2, u = cells(X, Y, Z, 1.1, 6); hf = Y - top_at(X, Z, Y)
    chunk = (v - .5) * 1.9 - .6 * (1 - ss(0, .18, d2 - d1)); chip = (u - .5) * .5 - .16 * (1 - ss(0, .13, c2 - c1)); fm = ss(.40, .62, noise(X, Y * .3, Z, .2, 71)); fl = noise(X * 1.5, Y * .2, Z * 1.5, 1, 12) * .8 + noise(X * 2.6, Y * .3, Z * 2.6, 1, 13) * .3
    full = (chunk + chip) * (1 - .55 * fm) + fm * (.25 + .5 * fl); f[band] = e + full
    for q in PL + BR[:0]:                                  # than ban luon day toi mep (bia, be khong bi ho chan)
        if q[0] != "P1": f = np.maximum(f, -np.maximum(rbox(x, z, q[1] - .10, q[2] + .10, q[3] - .10, q[4] + .10, .45) + (.35 + .5 * noise(x, y * .5, z, .5, 31) + .3 * noise(x, y, z, 1.3, 32)) * ss(.25, .9, q[5] - y), np.maximum(y - q[5], q[5] - 1.5 - y)).astype(F32))
    w = walk_sd(x, y + .09, z); f = np.minimum(f, w); f = np.minimum(f, np.maximum(rbox(x, z, 38, 44.9, 12.6, 26.2, 1.2) , np.maximum(18.5 - y, y - 26 + 1.4 * noise(x, y * 0, z, .4, 23))) + .25 * noise(x, y, z, .9, 24) * (x < 44).astype(F32)); f = np.minimum(f, np.maximum((np.sqrt(((x + 16.2) / 5.4) ** 2 + ((z - 29) / 4.9) ** 2 + (np.maximum(y - 19.5, 0) / 6.4) ** 2) - 1) * 4.6 + .9 * noise(x, y, z, .55, 21) + .35 * noise(x, y, z, 1.4, 22), 18.1 - y).astype(F32))          # san ha 9 cm; hoc cho them tuong, phien/dat phu len
    f = np.minimum(f, np.maximum(rbox(x, z, 21.6, 30.5, 31.2, 36.3, 1.0), np.maximum(20.7 - y, y - 27)).astype(F32) + (.22 * noise(x, y, z, .9, 25)).astype(F32))          # go phai cau may: ha phan da nho cao che than quai nem
    f = smax(f, -np.maximum(rbox(x, z, 44.95, 60, 12.4, 26.6, .5), y - 27).astype(F32), .4)       # vach phang cho phu dieu Chim Lac
    F[a:b] = f
F[:, 0] = np.maximum(F[:, 0], .5); W.F = F; say("field", F.shape)

# kiem loi di
bad = tot = 0
for n, a, b, c, d, t, h in PL + BR:
    X, Z = np.meshgrid(np.arange(a + .4, b - .3, .25), np.arange(c + .4, d - .3, .25), indexing="ij")
    for yy in (.5, 1.2, 1.8):
        P = np.stack([X.ravel(), np.full(X.size, t + yy), Z.ravel()], 1); up = top_at(P[:, 0], P[:, 2], 1e9 * 0 + t + 30.0) > t + .3; v = (W.f(P) > .03) & ~up; bad += int(v.sum()); tot += len(v)
        if v.any(): say("  chan", n, yy, int(v.sum()), P[v][:3].round(1).tolist())
say("LAN LOI DI", bad, "/", tot)

W.novg = lambda C: ((C[:, 0] > 41.5) & (C[:, 2] > 11.8) & (C[:, 2] < 26.5) & (C[:, 1] > 15) & (C[:, 1] < 28)) | ((C[:, 0] < -12.5) & (C[:, 2] > 24.6) & (C[:, 2] < 33.4) & (C[:, 1] > 17) & (C[:, 1] < 27.5)) | ((C[:, 0] > 20.5) & (C[:, 0] < 28.5) & (C[:, 2] > 31) & (C[:, 2] < 38) & (C[:, 1] > 9) & (C[:, 1] < 21.5))
W.moss_off = lambda P: np.where(walk_sd(P[:, 0], P[:, 1] + .45, P[:, 2]) < -.02, 3.0, 0)
W.shell(.24 if not DRAFT else .5, None, 160); W.cave_moss(.16, .30)

# ------------------------------------------------------------------ san
PROPS = [(c["c"][0], c["c"][1], c["c"][2], max(c["s"][0], c["s"][2]) / 2) for c in SC["colliders"] if not c["trig"] and c["p"].startswith("Gameplay") and max(c["s"][0], c["s"][2]) < 4 and "Enem" not in c["p"] and "Boss" not in c["p"]]
PROPS += [(33.3, 13, 16, 2.1), (42.3, 13, 16.5, 2.1), (33.3, 13, 21.5, 2.1), (-5, 0, 5, 1.6), (39, 13, 12.4, 1.3), (-2.3, 0, -1.6, 1.2)] + [((c["b"][0] + c["b"][3]) / 2, c["b"][1], (c["b"][2] + c["b"][5]) / 2, 1.3) for c in SC["colliders"] if c["trig"] and "WindColumn" in c["p"]]
PA = np.array(PROPS); W.clear = lambda x, z, r=.3, y=0.: bool((np.hypot(np.hypot(PA[:, 0] - x, PA[:, 2] - z), 3 * np.maximum(np.abs(PA[:, 1] - y) - 2.4, 0)) > PA[:, 3] + r).all())


def solid(x, z, t, e=.45): return W.f(np.stack([x, np.full(x.shape, t - e), z], -1).reshape(-1, 3)).reshape(x.shape) > .02


def ground(n, a, b, c, d, t, m, moss, step=.42, hole=None, room=None):
    xs = np.arange(a - m, b + m + step, step); zs = np.arange(c - m, d + m + step, step); x, z = np.meshgrid(xs, zs, indexing="ij"); ok = solid(x, z, t); air = W.f(np.stack([x, np.full(x.shape, t + .7), z], -1).reshape(-1, 3)).reshape(x.shape) < .5; ok &= air
    if hole is not None: ok &= ~hole(x, z)
    fh = t - .05 + .022 * noise(x, x * 0, z, .7, 61); ins = np.minimum.reduce([x - a, b - x, z - c, d - z])
    s = moss + .55 * noise(x, x * 0, z, .24, 44) + .30 * noise(x, x * 0, z, .8, 45) + .10 * noise(x, x * 0, z, 2.1, 46) + .5 * ss(1.4, -.2, ins); mh = fh + np.clip(s * .16, -.05, .085) + .004
    i = np.arange(x.size).reshape(x.shape); q = [i[:-1, :-1].ravel(), i[1:, :-1].ravel(), i[1:, 1:].ravel(), i[:-1, 1:].ravel()]; T = np.concatenate([np.stack([q[0], q[2], q[1]], 1), np.stack([q[0], q[3], q[2]], 1)])
    for Y, msk, mat, kind, tile in ((fh, ok, MD, "Floor", 2.2), (mh, ok & (mh > fh), MM, "Moss", 1.5)):
        P = np.stack([x, Y, z], -1).reshape(-1, 3); U = T[msk.ravel()[T].all(1) if kind == "Floor" else (msk.ravel()[T].any(1) & ok.ravel()[T].all(1))]
        if len(U): u = np.unique(U); r = np.full(len(P), -1); r[u] = np.arange(len(u)); V, U = P[u], r[U]; W.split(kind, V, U, mat, boxuv(V, U, tile))
    return lambda px, pz: float(np.interp(0, [0, 1], [0, 0])) + t


def pave(a, b, c, d, t, sp, keep, drop=.12):
    n = 0
    for p in voronoi2(a - .5, b + .5, c - .5, d + .5, sp, R):
        q = centroid(p)
        if not keep(q[0], q[1]) or R.random() < drop: continue
        if not solid(np.array([q[0]]), np.array([q[1]]), t)[0]: continue
        W.slab(p, t, gap=.045); n += 1
    return n


def greens(a, b, c, d, t, n, bad=lambda x, z: False, rim=.0):
    for _ in range(n):
        x, z = R.uniform(a, b), R.uniform(c, d)
        if not W.clear(x, z, .35, t) or bad(x, z) or not solid(np.array([x]), np.array([z]), t)[0]: continue
        q = R.random(); y = t - .02
        if q < .70: W.grass((x, y, z), R.uniform(.4, .8), R.uniform(.2, .42))
        elif q < .88: W.fern((x, y, z), R.uniform(.4, .95))
        elif q < .95: W.broadleaf((x, y, z), R.uniform(.4, .8))
        else: W.boulder(x, y, z, R.uniform(.08, .18), moss=.2)


def rim(pts, t, gap=.62, h=(.32, .75), out=.0, skip=lambda x, z: False):
    """hang da dinh mep them: cho tuong vo hinh cu mot ly do nhin thay duoc"""
    for (x0, z0), (x1, z1) in zip(pts, pts[1:]):
        L = math.hypot(x1 - x0, z1 - z0); nx_, nz_ = (z1 - z0) / L, -(x1 - x0) / L; k = 0.0
        while k < L:
            s = R.uniform(*h); x, z = x0 + (x1 - x0) * k / L + nx_ * (out + s * .45), z0 + (z1 - z0) * k / L + nz_ * (out + s * .45); k += gap * R.uniform(.8, 1.5) * (s / .5) ** .6
            if skip(x, z): continue
            W.boulder(x, t - .05, z, s, s * R.uniform(.7, 1.25), moss=.75)
            if R.random() < .4: W.fern((x + R.uniform(-.2, .2), t + s * .5, z + R.uniform(-.2, .2)), R.uniform(.5, .9))
            if R.random() < .35: W.vine((x + nx_ * .7, t + .05, z + nz_ * .7), R.uniform(1.2, 3.8), R.uniform(.4, .7))


disc1 = lambda x, z: math.hypot(x, z) < 7.2; inP = lambda n: next(p for p in PL if p[0] == n)
ground("P1", -8, 8, -8, 8, 0, 1.6, .25, hole=lambda x, z: np.hypot(x, z) < 6.6); pave(-8, 8, -8, 8, 0, .95, lambda x, z: 7.3 < math.hypot(x, z) < 9.6 and not (5 < x and z < -2), .30); greens(-8.6, 8.6, -8.6, 8.6, 0, 420, lambda x, z: math.hypot(x, z) < 7.5)
PP = lambda x, z: not (18 < x < 23 and -6 < z < -1) and not (21 < x < 25 and z < -7)
way2 = [(16, -5), (17.2, -7.6), (18.6, -7.8), (20, -8.6)]; near = lambda pts, w: (lambda x, z: min(math.hypot(x - a - (c - a) * t, z - b - (d - b) * t) for (a, b), (c, d) in zip(pts, pts[1:]) for t in (0, .25, .5, .75, 1)) < w)
ground("P2", 16, 28, -11, 1, 5, 1.2, .30); pave(16, 28, -11, 1, 5, 1.0, lambda x, z: PP(x, z) and near(way2 + [(24, -3.5), (26.5, -1)], 1.7)(x, z), .10); greens(15.6, 28.4, -11, 1.4, 5, 420, lambda x, z: not PP(x, z) or near(way2, 1.2)(x, z))
for n, mo, mg in (("L1", .1, .2), ("S12", .05, .7), ("A", .12, .1), ("B", .08, .1), ("S23", .12, .8), ("S3", .12, .8), ("P3", .22, .9), ("L3", .0, .4), ("T34", .0, .4), ("PL", .25, .6), ("PR", .25, .6), ("YD", .05, 1.0)):
    _, a, b, c, d, t, _h = inP(n); ground(n, a, b, c, d, t, mg, mo); hp = .96 if n not in ("A", "B", "L1") else .85
    if n == "P3": kp = lambda x, z: near([(42, 12), (38.5, 14.5), (37.5, 19), (37.7, 21)], 2.3)(x, z) or near([(38, 16.3), (33.5, 16.3)], 1.4)(x, z) or near([(38, 21), (33.5, 21.4)], 1.4)(x, z) or near([(38, 16.5), (42.3, 16.5)], 1.4)(x, z)
    elif n in ("PL", "PR"): kp = lambda x, z: R.random() < .5
    elif n == "B": kp = lambda x, z: z > -11 and a <= x <= b
    else: kp = lambda x, z, a=a, b=b, c=c, d=d: a - .1 < x < b + .1 and c - .1 < z < d + .1
    pave(a, b, c, d, t, hp, kp, .08 if n not in ("PL", "PR") else .3)
    greens(a - .2, b + .2, c - .2, d + .2, t, int((b - a) * (d - c) * (2.2 if n == "P3" else 1.0)), (lambda x, z: kp(x, z) and R.random() < .9))
# mat cau P4: phien lat tren than cau (than cau nam trong bo dao cu)
for n, a, b, c, d, t, _h in BR:
    for p in voronoi2(a, b, c + .25, d - .25, .92, R):
        q = centroid(p)
        if a + .1 < q[0] < b - .1 and c + .35 < q[1] < d - .35: W.slab([(min(max(u, a + .03), b - .03), min(max(v, c + .3), d - .3)) for u, v in p], t, t=.14, gap=.03)
    for _ in range(26):
        x, z = R.uniform(a + .2, b - .2), c + .42 if R.random() < .5 else d - .42
        if W.clear(x, z, .2, t): W.grass((x, t, z), R.uniform(.35, .6), R.uniform(.15, .3)) if R.random() < .7 else W.moss((x, t + .01, z), R.uniform(.2, .4), .05)
# san dau truong P5 + vong phien ngoai
n_ = 96; V = np.array([(PC[0], 18.012, PC[1])] + [(PC[0] + math.cos(6.28318 * i / n_) * 8.35, 18.012, PC[1] + math.sin(6.28318 * i / n_) * 8.35) for i in range(n_)]); T = np.array([(0, 1 + (i + 1) % n_, 1 + i) for i in range(n_)]); W.put("Floor", V, T, "M12_ArenaC2", room=4, uv=((V[:, [0, 2]] - PC) / 16.7 + .5)[T])
V = np.array([(0, .012, 0)] + [(math.cos(6.28318 * i / n_) * 7.0, .012, math.sin(6.28318 * i / n_) * 7.0) for i in range(n_)]); W.put("Floor", V, T, "M12_ArenaP1", room=0, uv=(V[:, [0, 2]] / 14.0 + .5)[T])


def rings(cx, cz, t, r0, ws, keep=lambda x, z: True):
    for i, w in enumerate(ws):
        n = int(6.283 * (r0 + w / 2) / 1.15); o = R.random()
        for k in range(n):
            a0, a1 = 6.28318 * (k + o) / n, 6.28318 * (k + 1 + o) / n; poly = [(cx + math.cos(a) * r, cz + math.sin(a) * r) for r, a in ((r0, a0), (r0 + w, a0), (r0 + w, (a0 + a1) / 2), (r0 + w, a1), (r0, a1), (r0, (a0 + a1) / 2))]; c = centroid(poly)
            if keep(*c) and R.random() > .02 + .04 * i: W.slab(poly, t, gap=.02)
        r0 += w


rings(0, 0, 0, 7.02, (.55,), lambda x, z: not (x > 4.8 and z < -1.8)); rings(PC[0], PC[1], 18, 8.37, (.9, .95))
ground("P5", PC[0] - 10, PC[0] + 10, PC[1] - 10, PC[1] + 10, 18, .9, .0, hole=lambda x, z: np.hypot(x - PC[0], z - PC[1]) < 8.2)
for _ in range(260):
    a, r = R.uniform(0, 6.283), R.uniform(9.9, 11); x, z = PC[0] + math.cos(a) * r, PC[1] + math.sin(a) * r
    if solid(np.array([x]), np.array([z]), 18)[0] and not (x > 2 and abs(z - 29) < 2.4): (W.grass((x, 17.97, z), .7, .35) if R.random() < .6 else W.fern((x, 17.97, z), R.uniform(.5, 1.0)))
say("ground", W.tris("Floor"), W.tris("Moss"), W.tris("Leaves"))

# ------------------------------------------------------------------ mep them
rim([(16.1, -3.25), (9.8, -3.25)], 5); rim([(9.8, -6.75), (16.1, -6.75)], 5); rim([(28, 1.1), (16, 1.1)], 5, h=(.5, 1.1)); rim([(8, 8.1), (-8, 8.1)], 0, h=(.6, 1.2))
rim([(40.2, -7.4), (30.4, -7.4)], 13); rim([(40.2, 11), (40.2, -7.4)], 13); rim([(30.6, 11), (30.6, 25)], 13, skip=lambda x, z: False); rim([(30.8, 10.8), (40.3, 10.8)], 13); rim([(34.5, 25.2), (30.8, 25.2)], 13); rim([(35.7, 25), (35.7, 27)], 18, h=(.3, .55)); rim([(39.95, 31), (39.95, 24.8)], 18, h=(.3, .6)); rim([(36, 31.2), (39.9, 31.2)][::-1], 18, h=(.3, .6))
rim([(22.6, 22), (22.6, 25)], 21, h=(.25, .45)); rim([(26, 25), (26, 22)], 21, h=(.25, .45)); rim([(22.6, 33), (22.6, 36)], 21, h=(.25, .45)); rim([(26, 36), (26, 33)], 21, h=(.25, .45)); rim([(2.6, 33.2), (11.8, 33.2)], 18, h=(.4, .9)); rim([(11.8, 24.8), (2.6, 24.8)], 18, h=(.4, .9), skip=lambda x, z: 7.6 < x < 10)
# da tang chan vach P1, P2
for (a, b, c, d, t, n) in ((-9, 9, -9, 9, 0, 70), (15.4, 28.6, -11.8, 1.6, 5, 60), (30, 45.2, 11, 25, 13, 46), (40.5, 44.6, -11.4, 12, 13, 26), (25, 43, -11.6, -10.6, 13, 24)):
    for _ in range(n * 6):
        if n <= 0: break
        x, z = R.uniform(a, b), R.uniform(c, d); w = float(W.f(np.array([[x, t + .5, z]]))[0])
        if not -.25 < w < .35 or not W.clear(x, z, .5, t): continue
        g = W.grad(np.array([[x, t + .6, z]]))[0]; s = R.choice([.35, .5, .7, .95]); W.boulder(x - g[0] * s * .5, t + .02, z - g[2] * s * .5, s); n -= 1

# ------------------------------------------------------------------ thac nuoc, cay, thach nhu, re, day leo
def fall(x0, z0, dx, dz, ytop, w, ybot=-11):
    """dai nuoc om vach: tim mat vach doc tia tu trong ra, do roi don dieu"""
    L = math.hypot(dx, dz); dx, dz = dx / L, dz / L; sx, sz = -dz, dx; rows = []; last = 1e9
    ray = np.arange(0, 60, .25)
    for y in np.arange(ytop, ybot, -.8):
        P = np.stack([x0 + dx * ray, np.full(len(ray), y), z0 + dz * ray], 1); v = W.f(P); h = np.nonzero(v > 0)[0]; r = ray[h[0]] if len(h) else 60; last = min(last, r - .35); rows.append((last, y))
    nseg = 6; V, U = [], []
    for k, (r, y) in enumerate(rows):
        ww = w * (.75 + .5 * k / len(rows))
        for i in range(nseg + 1): e = i / nseg * 2 - 1; V.append((x0 + dx * (r - .35 * (1 - e * e)) + sx * e * ww / 2, y, z0 + dz * (r - .35 * (1 - e * e)) + sz * e * ww / 2)); U.append((i / nseg, -k * .8 / 7))
    T = [f for k in range(len(rows) - 1) for i in range(nseg) for f in ((k * (nseg + 1) + i, (k + 1) * (nseg + 1) + i, (k + 1) * (nseg + 1) + i + 1), (k * (nseg + 1) + i, (k + 1) * (nseg + 1) + i + 1, k * (nseg + 1) + i + 1))]; T = np.array(T); U = np.array(U) + [0, 20]
    W.put("Water", np.array(V), T, "M12_Fall", uv=U[T]); say("fall", rows[0], rows[-1])


fall(13, 36.5, .05, 1, 29, 2.6); fall(27, 8, 1, .02, 27, 2.2); fall(10, 16, -1, -.15, 28, 2.4); fall(33, 33.5, .35, 1, 27, 2.2)

W.stalactites(110, 2.2, 2.6, 7); W.stalactites(200, .9, 1.2, 5)
wk = lambda i: float(walk_sd(*[np.array([v]) for v in W.C[i] + [0, .6, 0]])[0])
m = (W.N[:, 1] > .72) & (W.C[:, 1] > 1) & (W.C[:, 1] < 36); n = 0
for i in W.pick(m, 260, 2.6):
    if wk(i) < 2.2 or n >= 34: continue
    c = W.C[i]
    if top_at(c[0:1], c[2:3], c[1:2])[0] > c[1] - 1.5: continue
    if float(W.f(c[None] + [0, 3.5, 0])[0]) > -1.0: continue
    h = R.uniform(2.6, 4.8); g = W.grad((c + [0, 1.0, 0])[None])[0]; cr = h * .42 + .5
    if min(float(walk_sd(*[np.array([v]) for v in c + np.array([g[0] * 1.2, q, g[2] * 1.2])])[0]) for q in (h * .5, h * .75)) < cr: continue
    W.tree(c - [0, .1, 0], h, h * R.uniform(.36, .46), (g[0] * 1.2, g[2] * 1.2), 6, .5); n += 1
say("trees", n)
for x, z, y in ((14.9, 2.6, 9.4), (17.0, 1.9, 4.9), (29.4, 1.8, 8.4), (-9.6, 7.6, 1.5), (9.8, 9.4, 4.0), (32, 26.0, 12.9), (-.5, 36.6, 17.8), (27.0, 37.5, 20.9), (21.9, 37.6, 20.9)):
    P = np.array([[x, q, z] for q in np.arange(y + 4, y - 5, -.1)]); v = W.f(P); k = np.nonzero(v > 0)[0]
    if len(k) and k[0] > 3: h = R.uniform(3.0, 4.6); W.tree((x, P[k[0], 1] - .1, z), h, h * .42, (R.uniform(-.5, .5), R.uniform(-.5, .5)), 6, .6)
for k in range(15):                                   # vanh rung quanh mieng gieng
    t = 6.283 * k / 15 + R.uniform(-.15, .15); a, b = 12 + math.cos(t) * 17, 15 + math.sin(t) * 14.5
    W.tree((a, 38.5 + R.uniform(-1, 1), b), R.uniform(4.5, 7), R.uniform(2.6, 3.8), (-math.cos(t) * 2.2, -math.sin(t) * 2.2), 5, 1.5)
W.wall_ferns(330, .8, 14); up = (W.C[:, 1] > 20)
W.hang_vines(150, 3.2, (1.6, 5)); W.hang_vines(130, 6, (3, 9), up); W.wall_roots(46, 2.6, 14); W.wall_roots(30, 10, 34, (5, 12), (.09, .2), up); W.swags(26, 6)
# mep dao P5 + bau duc: day leo ru xuong vuc
for k in range(64):
    a = 6.283 * k / 64 + R.uniform(-.04, .04); r = 11.0
    if abs(math.sin(a)) < .25 and math.cos(a) > 0: continue
    if math.cos(a) < -.9: continue
    W.vine((PC[0] + math.cos(a) * r, 18.05, PC[1] + math.sin(a) * r), R.uniform(1.5, 5), R.uniform(.5, .9))
say("foliage", W.tris("Foliage"), W.tris("Leaves"), "roots", W.tris("Roots"))
W.finish()
if "blend" in sys.argv: bpy.ops.wm.save_as_mainfile(filepath=HERE + "/C2_Env.blend", compress=True)
