# -*- coding: utf-8 -*-
"""blender -b --factory-startup --python c1_cave.py -- [draft] [blend]
Lop hinh hang Chuong 1 (Khu 1-5 + 4 duong noi) bam sat collider cu: nguoi choi van di dung cac loi truoc day."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from base12 import *
import base12
DRAFT = "draft" in sys.argv
bpy.ops.wm.read_factory_settings(use_empty=True)
D = HERE + "/data/"; g = json.load(open(D + "c1_grid.json")); SC = json.load(open(D + "c1_scene.json", encoding="utf8"))
gh, nx, nz, ys = g["h"], g["nx"], g["nz"], g["ys"]; glo = np.array(g["lo"]); S = np.fromfile(D + "c1_grid.bin", np.uint8).reshape(len(ys), nx, nz)
CAV = [(0, 0, 18, 18, 22), (18, 70, 24, 24, 25), (-14, 145, 20, 19, 16), (25, 215, 24, 21, 19), (0, 290, 23, 22, 21)]
SKY = [(0, 1.5, 6.0, 1), (16, 72, 4.6, 1), (-13, 134, 1.1, .5), (25, 212, 1.5, .5), (5, 297, 4.2, 1)]          # x, z, ban kinh gieng troi
ROOMS = ["C1_K1", "C1_L1", "C1_K2", "C1_L2", "C1_K3", "C1_L3", "C1_K4", "C1_L4", "C1_K5"]; CUT = np.array([24, 46.5, 95.5, 125, 164.5, 195, 235, 265.5])
H = .42 if DRAFT else .30
lo, hi = np.array([-42, -1.5, -24.]), np.array([54, 33., 326.])
W = World("C1", ROOMS, 12); R = W.R; W.lo, W.H = lo, H
W.rooms_of = lambda C: np.searchsorted(CUT, np.atleast_2d(C)[:, 2]); W.room_of = lambda p: int(np.searchsorted(CUT, p[2]))
W.floor_at = lambda P: np.zeros(len(P))

# ------------------------------------------------------------------ mat bang di duoc theo tung lat cat
big = []
for c in SC["colliders"]:
    n = c["p"].split("/")[-1]
    if c["t"] == "Box" and n.startswith("Collision_") and c["p"].startswith("World_Geometry"): big.append(c["b"])
gx2 = glo[0] + np.arange(nx) * gh; gz2 = glo[2] + np.arange(nz) * gh; free, sd = [], []
for j, y in enumerate(ys):
    sol = (S[j] & 1) > 0
    for b in big:
        if b[1] <= y <= b[4]: sol |= ((gx2[:, None] >= b[0]) & (gx2[:, None] <= b[3]) & (gz2[None] >= b[2]) & (gz2[None] <= b[5]))
    seed = np.zeros(sol.shape, bool)
    if j == 0: seed[int((0 - glo[0]) / gh), int((-5 - glo[2]) / gh)] = True
    else: seed = free[0] & ~sol
    fr = flood(~sol, seed)
    if j: fr &= edt(free[0], gh, 5) < .9 + .25 * max(0, ys[j] - 2)           # lat cao khong duoc loang ra ngoai vo hang
    free.append(fr); sd.append(edt(fr, gh) - edt(~fr, gh)); say("slice", y, int(fr.sum() * gh * gh), "m2")
outer = flood(~free[0], np.pad(np.zeros((nx - 2, nz - 2), bool), 1, constant_values=True)); di = edt(outer, gh)      # bo qua da dao ben trong
sdo = edt(~outer, gh) - di
X2, Z2 = np.meshgrid(gx2, gz2, indexing="ij")


def ceil2():
    c = 5.4 + 2.4 * np.sqrt(np.clip(1 - (1 - np.clip(di / 5.2, 0, 1)) ** 2, 0, 1)); sk = np.zeros_like(c)
    for (cx, cz, rx, rz, top) in CAV:
        e = np.hypot((X2 - cx) / (rx + 3), (Z2 - cz) / (rz + 3)); w = 1 - ss(.82, 1.12, e); t = np.clip(di / (min(rx, rz) * .82), 0, 1); c = c + w * (6.2 + (top - 6.2) * np.sqrt(np.clip(1 - (1 - t) ** 2.2, 0, 1)) - c)
    return c


CE = ceil2(); CE = CE + 1.3 * noise(X2, X2 * 0, Z2, .11, 3) + .6 * noise(X2, X2 * 0, Z2, .27, 4)
# hoc sau: vach phia tren 1,5 m lui vao tao bac da va chieu sau; khong lui o vach cua nhan tao
gate = np.minimum.reduce([np.abs(Z2 - z) for z in (20, 148, 223, 270)]); AL = 5.2 * ss(-.05, .42, noise(X2, X2 * 0, Z2, .075, 8)) * (1 - .0 * Z2)
cave_w = np.zeros_like(CE)
for (cx, cz, rx, rz, top) in CAV: cave_w = np.maximum(cave_w, 1 - ss(.95, 1.35, np.hypot((X2 - cx) / (rx + 2), (Z2 - cz) / (rz + 2))))
AL = AL * (.22 + .78 * cave_w) * ss(1.2, 4, gate)
gg = np.gradient(CE, gh); slope = np.sqrt(1 + gg[0] ** 2 + gg[1] ** 2)


def up2(A, x, z):
    """noi suy luoi 2D -> luoi truong"""
    fx = np.clip((x - glo[0]) / gh, 0, nx - 1.001); fz = np.clip((z - glo[2]) / gh, 0, nz - 1.001); i, k = fx.astype(int), fz.astype(int); u, v = fx - i, fz - k
    return (A[i, k] * (1 - u) + A[i + 1, k] * u) * (1 - v) + (A[i, k + 1] * (1 - u) + A[i + 1, k + 1] * u) * v


dim = np.ceil((hi - lo) / H).astype(int) + 1; gx, gy, gz = [(lo[e] + np.arange(dim[e]) * H).astype(F32) for e in range(3)]
X, Z = np.meshgrid(gx, gz, indexing="ij"); SDU = [up2(a, X, Z).astype(F32) for a in sd]; SO, CEU, ALU, SLU = [up2(a, X, Z).astype(F32) for a in (sdo, CE, AL, slope)]
F = np.empty(tuple(dim), F32)
for j, y in enumerate(gy):
    i = int(np.clip(np.searchsorted(ys, y) - 1, 0, len(ys) - 2)); t = float(np.clip((y - ys[i]) / (ys[i + 1] - ys[i]), 0, 1)); d = SDU[i] * (1 - t) + SDU[i + 1] * t
    d = d * (1 - ss(5, 8, y)) + SO * ss(5, 8, y)
    d = d - ALU * float(ss(1.3, 2.6, y) * (1 - .55 * ss(5, 12, y)))
    F[:, j] = d
y3 = gy[None, :, None]
for a in range(0, dim[0], 16):
    b = min(a + 16, dim[0]); x, y, z = np.broadcast_arrays(gx[a:b, None, None], y3, gz[None, None, :]); d = F[a:b]; c = (y - CEU[a:b, None]) / SLU[a:b, None]; d = smax(d, c, 2.6)
    for (sx, sz, r, k) in SKY:                      # gieng troi: ong loe, mieng lom chom
        q = np.hypot(x - sx - .05 * (y - 14), z - sz) - r - (.9 * noise(x, y * .5, z, .35, 31) + .35 * noise(x, y, z, .9, 32)) * k - .10 * np.maximum(y - 22, 0); d = np.where(q < 3, smin(d, np.maximum(q, 12 - y).astype(F32), 1.4), d)
    band = np.abs(d) < 3.0; f = d.copy(); x, y, z, e = x[band], y[band], z[band], d[band]
    d1, d2, v = cells(x, y * 1.2, z, .42, 5); c1, c2, u = cells(x, y, z, 1.25, 6); low = 1 - ss(2.2, 4.4, y)
    chunk = (v - .5) * 1.7 - .55 * (1 - ss(0, .18, d2 - d1)); chip = (u - .5) * .42 - .14 * (1 - ss(0, .13, c2 - c1)); big_ = noise(x, y * .8, z, .13, 1) * 1.7 + noise(x, y, z, .45, 2) * .35
    fm = ss(.36, .58, noise(x, y * .3, z, .22, 71)); flute = noise(x * 1.5, y * .2, z * 1.5, 1, 12) * .8 + noise(x * 2.6, y * .3, z * 2.6, 1, 13) * .3
    full = (big_ + chunk + chip) * (1 - .55 * fm) + fm * (.35 + .5 * flute)
    lowv = np.minimum(.10 + .40 * chunk + .5 * chip + .3 * big_ * .5, .22)                    # sat loi di: loi ra toi da 0,22 m
    f[band] = e + full * (1 - low) + lowv * low; F[a:b] = f
for e in range(3):
    q = np.pad(F, [(1, 1) if k == e else (0, 0) for k in range(3)], mode="edge"); F = (.11 * np.take(q, range(0, dim[e]), e) + .78 * F + .11 * np.take(q, range(2, dim[e] + 2), e)).astype(F32)
# duong ong cho cua cung: giu trong long cong
for (x0, x1, z0, z1, top) in ((-2.75, 2.75, 18.6, 21.4, 5.2), (-15.7, -12.3, 146.5, 149.5, 4.4), (23.3, 26.7, 221.5, 224.5, 4.4), (-2.4, 2.4, 268.5, 271.5, 4.8)):
    s = np.maximum(np.maximum(np.abs(gx - (x0 + x1) / 2) - (x1 - x0) / 2, 0)[:, None, None], 0) + 0; s = np.maximum(np.maximum(np.abs(gx - (x0 + x1) / 2)[:, None, None] - (x1 - x0) / 2, np.abs(gz - (z0 + z1) / 2)[None, None, :] - (z1 - z0) / 2), gy[None, :, None] - top); np.minimum(F, s.astype(F32), out=F)
# cot nhu + khoi da chan vach: dung ngoai loi di, trong cac hoc sau
cand = np.argwhere((sd[0] > .9) & (sd[0] < 3.2) & (up2(sdo, X2, Z2) > .5) & (cave_w > .8) & (gate > 4)); R.shuffle(cand); COL = []
for i, k in cand:
    x, z = gx2[i], gz2[k]
    if len(COL) >= 34: break
    if any(math.hypot(x - a, z - b) < 7.5 for a, b, _, _ in COL): continue
    COL.append((x, z, min(float(sd[0][i, k]) + .05, R.uniform(1.0, 2.1)), R.random()))
for x0, z0, r, q in COL:
    i0, i1 = [int(np.clip((x0 - lo[0] + e * 4.5) / H, 0, dim[0])) for e in (-1, 1)]; k0, k1 = [int(np.clip((z0 - lo[2] + e * 4.5) / H, 0, dim[2])) for e in (-1, 1)]; x, y, z = np.broadcast_arrays(gx[i0:i1, None, None], y3, gz[None, None, k0:k1]); a = np.arctan2(z - z0, x - x0)
    h = 14 + 8 * q; tier = np.abs(((y + 3 * q + .5 * noise(x, y, z, .5, 33)) * .42) % 1 - .5) * 2; rr = r * (.62 + .30 * ss(4, 0, y) + .55 * ss(.55 * h, h, y) + .26 * tier ** 2 * ss(9, 3, y)) * (1 + .10 * np.sin(a * 7 + q * 9) + .06 * np.sin(a * 13)); rr = np.where(y < 2.2, np.minimum(rr, r), rr); s = rr - np.hypot(x - x0, z - z0) + .25 * noise(x, y, z, 1.1, 34)
    F[i0:i1, :, k0:k1] = smax(F[i0:i1, :, k0:k1], s.astype(F32), .5)
# khoet cho mat tien cong va den (mat tien xep da lo ra, ria an vao vach)
for (x0, x1, z0, z1, top) in ((-5.0, 5.0, 17.0, 19.55, 10.2), (-19.9, -8.1, 145.6, 147.75, 10.0), (21.6, 28.4, 220.6, 222.6, 6.6), (-4.8, 4.8, 267.4, 269.55, 9.6), (-7.0, 7.0, 299, 315.2, 14.2), (14.6, 22.4, 92.2, 96.6, 7.2)):
    q = np.maximum(np.maximum(np.abs(gx - (x0 + x1) / 2)[:, None, None] - (x1 - x0) / 2, np.abs(gz - (z0 + z1) / 2)[None, None, :] - (z1 - z0) / 2), gy[None, :, None] - top); k0, k1 = np.searchsorted(gz, (z0 - 2, z1 + 2)); xx, yy, zz = np.broadcast_arrays(gx[:, None, None], gy[None, :, None], gz[None, None, k0:k1]); q = q[:, :, k0:k1] + .45 * noise(xx, yy, zz, .8, 35); F[:, :, k0:k1] = smin(F[:, :, k0:k1], q.astype(F32), .4)
F[:, 0] = np.maximum(F[:, 0], .5); W.F = F; say("field", F.shape)

# kiem tra loi di: tam than nguoi (cach vach collider >= 0,35 m) phai nam trong khong khi cua lop hinh
bad = 0; tot = 0
m = sd[0] < -.45; P0 = np.stack([X2[m], X2[m] * 0, Z2[m]], 1)
for y, j in ((.6, 0), (1.2, 1), (1.8, 2)): v = W.f(P0 + [0, y, 0]); k = (v > .02) & (np.stack([s[m] for s in sd])[j] < -.45); bad += int(k.sum()); tot += len(k)
say("LAN LOI DI", bad, "/", tot)

sdn = up2(np.minimum(sd[0], 9), X, Z)
W.shell(.17 if not DRAFT else .4, lambda V: (V[:, 1] < -.35) | ((V[:, 1] < .12) & (up2(sd[0], V[:, 0], V[:, 2]) < -.2)))
W.cave_moss(.10, .28)

# ------------------------------------------------------------------ vat can canh, loi di lat da
PROPS = [(c["c"][0], c["c"][2], max(c["s"][0], c["s"][2]) / 2) for c in SC["colliders"] if not c["trig"] and (c["p"].startswith("Gameplay") or any(k in c["p"] for k in ("Pillar", "Tent", "Supply", "Barrel", "Timber", "Log", "Clue", "Guide", "Mirror_Stand"))) and max(c["s"][0], c["s"][2]) < 6]
PROPS += [(0, 2, 1.2), (-4, 0, 2.6), (18, 68, 1.8), (-14, 144, 5.5), (0, 307, 3), (0, 311, 5)]; PA = np.array(PROPS)
W.clear = lambda x, z, r=.3: bool((np.hypot(PA[:, 0] - x, PA[:, 1] - z) > PA[:, 2] + r).all())
WAY = [[(0, -13), (0, -5), (2.2, 2), (1, 10), (0, 20), (9, 62), (15.5, 67), (22, 74), (14, 84), (-14, 133), (-14, 148), (-14, 160), (25, 206), (25, 223), (0, 258), (0, 270), (0, 279)]]
gs = 2; cost = 1 / np.maximum(di[::gs, ::gs], .25) ** 2 + .06; cost[sd[0][::gs, ::gs] > -1.2] = 1e5


def route(a, b):
    q = lambda p: (int(round((p[0] - glo[0]) / gh / gs)), int(round((p[1] - glo[2]) / gh / gs))); A, B = q(a), q(b); best = {A: 0}; prev = {}; hp = [(0, A)]
    while hp:
        d, u = heapq.heappop(hp)
        if u == B: break
        if d > best[u]: continue
        for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (1, -1), (-1, 1), (-1, -1), (2, 1), (1, 2), (-2, 1), (-1, 2), (2, -1), (1, -2), (-2, -1), (-1, -2)):
            v = (u[0] + i, u[1] + j)
            if 0 <= v[0] < cost.shape[0] and 0 <= v[1] < cost.shape[1]:
                n = d + cost[v] * math.hypot(i, j)
                if n < best.get(v, 1e18): best[v] = n; prev[v] = u; heapq.heappush(hp, (n, v))
    o = [B]
    while o[-1] != A: o.append(prev[o[-1]])
    return [(glo[0] + u * gh * gs, glo[2] + v * gh * gs) for u, v in o[::-1]]


PT = []
for w in WAY:
    for a, b in zip(w, w[1:]): PT += route(a, b)
PT = np.array(PT)
for _ in range(10): PT[1:-1] = (PT[:-2] + 2 * PT[1:-1] + PT[2:]) / 4
pathm = np.zeros((nx, nz), bool); seg = np.concatenate([PT[:-1] + (PT[1:] - PT[:-1]) * t for t in np.linspace(0, 1, 5)]); pathm[np.clip(((seg[:, 0] - glo[0]) / gh).round().astype(int), 0, nx - 1), np.clip(((seg[:, 1] - glo[2]) / gh).round().astype(int), 0, nz - 1)] = True
PD = edt(pathm, gh, 14); json.dump(PT.round(2).tolist(), open(D + "c1_path.json", "w"))
PLAZA = lambda x, z: np.maximum(np.abs(x - 27) - 6.2, np.abs(z - 214) - 9.4)                        # san giai do Khu 4
platf = lambda x, z: np.minimum(up2(PD, x, z) - 2.5, PLAZA(x, z)); K4 = lambda z: (z > 197) & (z < 222.6)
ARC = (0, 290)


def pave_r(x, z):
    """<0: co lat da"""
    pd = up2(PD, x, z) - 1.65; o = np.minimum(pd, np.hypot(x + 14, z - 143.5) - 7.4); o = np.minimum(o, np.where(K4(z), platf(x, z) + .15, 9)); o = np.minimum(o, np.hypot(x, z - 290) - 16.4); return np.minimum(o, np.maximum(np.abs(x) - 5.2, np.abs(z - 305) - 4.5))


def fh(x, z):
    """cao do nen hien thi (dat); vung nuoc Khu 4 ha thap"""
    h = -.050 + .022 * noise(x, x * 0, z, .7, 61); s = np.where(K4(z) & (up2(sd[0], x, z) < 1), ss(.05, .9, platf(x, z)), 0); h = h - .55 * s
    for px, pz, pr in PUD: h = h - .07 * (1 - ss(.5, 1.15, np.hypot(x - px, z - pz) / pr))
    return h


PUD = []
for _ in range(900):
    if len(PUD) > 16: break
    x, z = R.uniform(-34, 46), R.uniform(30, 280); d = float(up2(sd[0], np.array([x]), np.array([z]))[0])
    if d < -1.6 and W.clear(x, z, 1) and all(math.hypot(x - a, z - b) > 11 for a, b, _ in PUD) and not (197 < z < 224) and float(pave_r(np.array([x]), np.array([z]))[0]) > .5: PUD.append((x, z, R.uniform(.7, 1.4)))


def sheet(step, hf, keep, mat, kind, tile, zlim=(-24, 322)):
    xs = np.arange(-38, 48, step); zs = np.arange(*zlim, step); x, z = np.meshgrid(xs, zs, indexing="ij"); P = np.stack([x, hf(x, z), z], -1).reshape(-1, 3); ok = keep(x, z).ravel(); i = np.arange(x.size).reshape(x.shape); a, b, c, d = i[:-1, :-1].ravel(), i[1:, :-1].ravel(), i[1:, 1:].ravel(), i[:-1, 1:].ravel()
    T = np.concatenate([np.stack([a, c, b], 1), np.stack([a, d, c], 1)]); T = T[ok[T].any(1)]; u = np.unique(T); r = np.full(len(P), -1); r[u] = np.arange(len(u)); V, T = P[u], r[T]; W.split(kind, V, T, mat, boxuv(V, T, tile))


ins = lambda x, z: up2(sd[0], x, z) < 1.1
sheet(.6, fh, ins, MD, "Floor", 2.2)


def mh(x, z):
    """tham reu nen: nhieu o Khu 1-2, it dan ve sau; tranh loi lat da, san bep lua, dau truong"""
    q = np.interp(z, [-24, 24, 46, 96, 125, 165, 197, 235, 265, 320], [.50, .40, .22, .62, .05, .0, -.12, -.05, .0, .12]); n = .55 * noise(x, x * 0, z, .24, 44) + .30 * noise(x, x * 0, z, .8, 45) + .10 * noise(x, x * 0, z, 2.1, 46)
    s = q + n + .35 * ss(-2.2, -.2, up2(sd[0], x, z)) - 1.1 * (1 - ss(-.5, .75, pave_r(x, z))) - 1.2 * (1 - ss(1.6, 3.4, np.hypot(x + 4, z))) - .8 * np.where(K4(z), ss(0, .5, platf(x, z)), 0)
    for px, pz, pr in PUD: s = s - 1.2 * (1 - ss(.9, 1.4, np.hypot(x - px, z - pz) / pr))
    return fh(x, z) + np.clip(s * .16, -.05, .085) * (1 + .5 * noise(x, x * 0, z, 2.6, 47)) + .004


sheet(.42, mh, lambda x, z: ins(x, z) & (mh(x, z) - fh(x, z) > 0), MM, "Moss", 1.5); say("ground", W.tris("Floor"), W.tris("Moss"))

# phien da: loi di va san lat
cells_ = voronoi2(-38, 48, -20, 284, .98, R); nsl = 0
for p in cells_:
    c = centroid(p); x, z = np.array([c[0]]), np.array([c[1]]); pr = float(pave_r(x, z)[0])
    if pr > .35 + .3 * R.random() or math.hypot(c[0], c[1] - 290) < 16.4: continue
    if float(up2(sd[0], x, z)[0]) > .35: continue
    if pr > -.5 and R.random() < .34: continue
    if R.random() < .05: continue
    if area(p) > .7 and R.random() < .22:
        th = R.uniform(0, 3.14); n = (math.cos(th), math.sin(th)); k = n[0] * c[0] + n[1] * c[1]
        for h in (clip(p, n, k), clip(p, (-n[0], -n[1]), -k)): W.slab(h, .0, gap=.035)
    else: W.slab(p, .0, gap=.045)
    nsl += 1
# dau truong Khu 5: phien xep vong tron dong tam quanh mat tron khac 10 m
r0 = 10.05
for i, w in enumerate((1.05, 1.15, 1.0, 1.1, 1.05, 1.0)):
    n = int(6.283 * (r0 + w / 2) / 1.35); o = R.random()
    for k in range(n):
        a0, a1 = 6.28318 * (k + o) / n, 6.28318 * (k + 1 + o) / n; poly = [(math.cos(a) * r, 290 + math.sin(a) * r) for r, a in ((r0, a0), (r0 + w, a0), (r0 + w, (a0 + a1) / 2), (r0 + w, a1), (r0, a1), (r0, (a0 + a1) / 2))]
        c = centroid(poly)
        if float(up2(sd[0], np.array([c[0]]), np.array([c[1]]))[0]) > .3 or R.random() < .02 + .03 * i: continue
        W.slab(poly, .0, gap=.02)
    r0 += w
for p in voronoi2(-5, 5, 300.6, 313, 1.05, R):
    if math.hypot(centroid(p)[0], centroid(p)[1] - 290) > 16.5: W.slab(p, 0, gap=.04)
say("slabs", nsl, W.tris("Floor"))

# Khu 4: go da hai ben san, mat nuoc
nd = 0
for x in np.arange(0, 48, .25):
    for z in np.arange(197.5, 222.4, .25): pass
cx, cz = np.meshgrid(np.arange(0, 48, .2), np.arange(197.5, 222.4, .2), indexing="ij"); pf = platf(cx, cz); edge = np.argwhere((np.abs(pf) < .12) & (up2(sd[0], cx, cz) < -.1)); R.shuffle(edge); put = np.zeros((0, 2))
for i, j in edge:
    q = np.array([cx[i, j], cz[i, j]])
    if len(put) and (np.hypot(*(put - q).T) < .78).any(): continue
    put = np.vstack([put, q]); e = .2; gxv = float((platf(q[:1] + e, q[1:]) - platf(q[:1] - e, q[1:]))[0]); gzv = float((platf(q[:1], q[1:] + e) - platf(q[:1], q[1:] - e))[0]); a = math.atan2(gxv, gzv)
    tp = stone_tpl(R.randrange(99)); loc = tp[0] * [.84, .62, .46]; P = loc @ rotY(a).T + [q[0], -.20 + R.uniform(-.03, .05), q[1]]; W.put("Floor", P, tp[1], MS, uv=boxuv(loc, tp[1], 1.6, off=(R.random(), R.random()))); nd += 1
    if R.random() < .4: W.moss((q[0], .09, q[1]), R.uniform(.15, .3), .05)
xs = np.arange(-2, 49, 3.0); V = []; T = []
for x in xs:
    for z in np.arange(197, 222.5, 3.0): b = len(V); V += [(x, -.16, z), (x + 3, -.16, z), (x + 3, -.16, min(z + 3, 222.6)), (x, -.16, min(z + 3, 222.6))]; T += [(b, b + 2, b + 1), (b, b + 3, b + 2)]
W.put("Water", np.array(V), np.array(T), MW, room=6, tile=6.0)
for px, pz, pr in PUD:
    n = 22; q = [pr * (1 + .22 * math.sin(2 * 6.28318 * i / n + px) + .13 * math.sin(3 * 6.28318 * i / n + pz)) for i in range(n)]; P = np.array([(px, -.052, pz)] + [(px + math.cos(6.28318 * i / n) * q[i], -.052, pz + math.sin(6.28318 * i / n) * q[i] * .8) for i in range(n)]); W.put("Water", P, np.array([(0, 1 + (i + 1) % n, 1 + i) for i in range(n)]), MW, tile=6.0)

# ------------------------------------------------------------------ da tang, cay, co
ed = np.argwhere((np.abs(sd[0]) < .45)); R.shuffle(ed); gp = np.zeros((0, 2)); nb = 0
for i, j in ed:
    x, z = gx2[i] + R.uniform(-.2, .2), gz2[j] + R.uniform(-.2, .2)
    if nb > 620: break
    if (gate[i, j] < 2.2 and di[i, j] < 3) or PD[i, j] < 1.9 or not W.clear(x, z, .4): continue
    s = R.choice([.35, .45, .6, .8, 1.1, 1.5]) * R.uniform(.8, 1.2)
    if len(gp) and (np.hypot(gp[:, 0] - x, gp[:, 1] - z) < .75 + s * .5).any(): continue
    gp = np.vstack([gp, (x, z)]); gi = [np.gradient(sd[0][max(0, i - 2):i + 3, max(0, j - 2):j + 3], axis=a).mean() for a in (0, 1)]; L = math.hypot(*gi) + 1e-6; k = s * .55 - .05; W.boulder(x + gi[0] / L * k, s * .18, z + gi[1] / L * k, s); nb += 1
    for _ in range(3):
        u, v = x - gi[0] / L * R.uniform(.1, 1.2) + R.uniform(-.5, .5), z - gi[1] / L * R.uniform(.1, 1.2) + R.uniform(-.5, .5); q = R.random()
        if not W.clear(u, v, .2) or float(pave_r(np.array([u]), np.array([v]))[0]) < .1: continue
        yb = float(fh(np.array([u]), np.array([v]))[0]); lush = np.interp(z, [-24, 96, 130, 270, 320], [1, 1, .45, .45, .7])
        if yb < -.3: continue
        if q < .24 * lush: W.fern((u, yb, v), R.uniform(.55, 1.15))
        elif q < .33 * lush: W.broadleaf((u, yb, v), R.uniform(.5, 1.1))
        elif q < .62 * lush: W.grass((u, yb, v), R.uniform(.45, .8), R.uniform(.28, .5))
        else: W.boulder(u, yb, v, R.uniform(.06, .16), moss=.15)
say("boulders", nb, W.tris("Boulders"))
for _ in range(5200):      # co va duong xi moc tren nen reu
    x, z = R.uniform(-22, 42), R.uniform(-20, 96) if R.random() < .8 else R.uniform(96, 312); a, b = np.array([x]), np.array([z])
    if float(up2(sd[0], a, b)[0]) > -.2 or not W.clear(x, z, .25) or float((mh(a, b) - fh(a, b))[0]) < .045 or float(pave_r(a, b)[0]) < .15: continue
    q = R.random(); y = float(mh(a, b)[0]) - .02
    if q < .86: W.grass((x, y, z), R.uniform(.4, .8), R.uniform(.16, .36))
    elif q < .95: W.fern((x, y, z), R.uniform(.35, .8))
    else: W.broadleaf((x, y, z), R.uniform(.35, .65))
for k in range(0, len(PT) - 1):       # hon da reu, duong xi vien hai mep loi
    if R.random() > .62: continue
    t = PT[k + 1] - PT[k]; L = math.hypot(*t) + 1e-6; sg = R.choice((-1, 1)); o = R.uniform(1.95, 3.2); x, z = PT[k][0] - t[1] / L * sg * o, PT[k][1] + t[0] / L * sg * o; a, b = np.array([x]), np.array([z])
    if float(up2(sd[0], a, b)[0]) > -.2 or not W.clear(x, z, .3) or float(pave_r(a, b)[0]) < .15 or (K4(z) and float(platf(a, b)[0]) > .1) or math.hypot(x, z - 290) < 17: continue
    q = R.random(); y = float(fh(a, b)[0])
    if q < .42: W.boulder(x, y + .02, z, R.uniform(.22, .42)); W.boulder(x + R.uniform(-.5, .5), y, z + R.uniform(-.5, .5), R.uniform(.12, .22))
    elif q < .68: W.fern((x, y, z), R.uniform(.6, 1.0))
    elif q < .8: W.broadleaf((x, y, z), R.uniform(.5, .9))
    else: W.grass((x, y, z), R.uniform(.6, .9), R.uniform(.35, .5))
trees = [c["c"] for c in SC["colliders"] if c["p"].split("/")[-1].startswith("Canopy_")]
for i, c in enumerate(trees): W.tree((c[0], -.05, c[2]), R.uniform(5.2, 7.4), R.uniform(2.3, 3.2), (R.uniform(-.7, .7), R.uniform(-.7, .7)), 7)
say("trees", len(trees), W.tris("Trees"), W.tris("Leaves"))
for x, z in [(-9.5, -9), (-12.5, 6.5), (10, 12), (9, -10)]: W.broadleaf((x, 0, z), R.uniform(1.3, 1.9))      # bui chuoi rung quanh trai

W.stalactites(120, 2.0, 2.0, 7); W.stalactites(260, .8, 1.0); n = 0
for i, j in ed[::-1]:
    if n > 46: break
    x, z = gx2[i], gz2[j]
    if PD[i, j] < 2.4 or not W.clear(x, z, .8) or R.random() < .5: continue
    W.stalagmite(x, 0, z, R.uniform(.7, 2.6)); n += 1
W.wall_ferns(150); sky = np.min([np.hypot(W.C[:, 0] - a, W.C[:, 2] - b) - r for a, b, r, _ in SKY[:2] + SKY[4:]], 0)
W.hang_vines(150); W.hang_vines(90, 9, (2.5, 7.5), sky < 2.2)
W.wall_roots(34); W.wall_roots(26, 9, 24, (5, 11), (.10, .20), sky < 2.4); W.swags(44)
for a, b, r, _ in (SKY[0], SKY[1], SKY[4]):            # cay moc quanh mieng gieng troi
    for k in range(9 if r > 5 else 7):
        t = 6.283 * k / (9 if r > 5 else 7) + R.uniform(-.2, .2); rr = r + R.uniform(1.4, 2.8); y0 = 26.5; x, z = a + math.cos(t) * rr, b + math.sin(t) * rr
        W.tree((x, y0, z), R.uniform(4, 6), R.uniform(2.2, 3.2), (-math.cos(t) * 1.8, -math.sin(t) * 1.8), 5, 1.5); W.broadleaf((a + math.cos(t + .3) * (r + .6), y0 - 1.2, b + math.sin(t + .3) * (r + .6)), 2.0); W.fern((a + math.cos(t - .3) * (r + .5), y0 - 1.5, b + math.sin(t - .3) * (r + .5)), 2.0)
say("foliage", W.tris("Foliage"), W.tris("Leaves"), "roots", W.tris("Roots"))

# ------------------------------------------------------------------ tinh the Khu 4 (xanh + tim), Khu 5 (xanh), vai cum o duong noi 3
def clusters(zr, lohf, hihf, n, size, mats, gap, up):
    m = (W.C[:, 2] > zr[0]) & (W.C[:, 2] < zr[1]) & (W.HF > lohf) & (W.HF < hihf) & ((W.N[:, 1] < -.3) if up < 0 else (W.N[:, 1] > -.35))
    for k, i in enumerate(W.pick(m, n, gap)): W.crystal(W.C[i], W.N[i] + (np.array([0, .8, 0]) if up > 0 else np.array([0, -.6, 0])), R.uniform(*size), mats[k % len(mats)], R.randint(6, 9))


P, t = [], []
n = 96; V = np.array([(0, .012, 290)] + [(math.cos(6.28318 * i / n) * 10.04, .012, 290 + math.sin(6.28318 * i / n) * 10.04) for i in range(n)]); t = np.array([(0, 1 + (i + 1) % n, 1 + i) for i in range(n)]); W.put("Floor", V, t, "M12_ArenaC1", room=8, uv=((V[:, [0, 2]] - [0, 290]) / 20.08 + .5)[t])
BV = ["M12_CrystalBlue", "M12_CrystalViolet"]
# cum lon sat san giai do (Hinh H08): moc tren go da trong nuoc, co collider rieng ben Unity (C12CaveProps.Islets)
ISL = [(17.6, 207.2, 2.9, 0), (17.2, 213.4, 2.2, 1), (18.0, 219.0, 2.6, 0), (36.2, 206.4, 2.4, 1), (36.8, 212.2, 3.2, 0), (36.0, 218.2, 2.5, 1)]
for x, z, q, k in ISL:
    v = float(up2(sd[0], np.array([x]), np.array([z]))[0]); say("islet", x, z, round(v, 2))
    W.boulder(x, -.25, z, 1.15, .62, moss=1); W.boulder(x + .9, -.25, z + .5, .7, .4); W.boulder(x - .7, -.25, z - .7, .6, .36); sg = 1 if x > 27 else -1
    W.crystal((x, .12, z), (sg * -.12, 1, .05), q, BV[k], 9); W.crystal((x + .75, .0, z - .7), (.35, 1, -.3), q * .45, BV[1 - k], 6); W.crystal((x - .8, .0, z + .6), (-.35, 1, .3), q * .38, BV[k], 5)
clusters((197, 234), .1, 3.6, 12, (1.6, 3.2), BV, 4.2, 1); clusters((197, 234), 4.6, 12, 12, (1.8, 3.4), BV, 4.5, -1); clusters((170, 195), .4, 3, 4, (.6, 1.1), BV, 6, 1); clusters((237, 264), .4, 3, 3, (.6, 1.0), BV[:1], 6, 1); clusters((272, 313), .2, 2.6, 8, (1.3, 2.5), ["M12_CrystalTeal"], 6, 1)
say("crystals", W.tris("Crystals"))
W.finish()
if "blend" in sys.argv: bpy.ops.wm.save_as_mainfile(filepath=HERE + "/C1_Env.blend", compress=True)
