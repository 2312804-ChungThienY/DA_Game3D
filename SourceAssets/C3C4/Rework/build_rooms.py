# -*- coding: utf-8 -*-
"""blender -b --factory-startup --python build_rooms.py -- c3|c4 [--blend]
Sinh lop hinh hang dong cho ca chuong: vach + vom karst (surface nets), da xep co, phien san, reu, thach nhu, re, duong xi, vung nuoc, muoi khoi.
Khong sinh collider. Toa do Unity tuyet doi."""
import sys, os, json, math, random, time
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from lib_cave import *
import layout

CH = sys.argv[sys.argv.index("--") + 1]
L = getattr(layout, CH.upper()); WET = L["wet"]; T0 = time.time()


def say(*a): print("[%5.1fs]" % (time.time() - T0), *a, flush=True)


bpy.ops.wm.read_factory_settings(use_empty=True)
SC = json.load(open(f"{ROOT}/SourceAssets/C3C4/Rework/{CH}_scene.json", encoding="utf8"))
R = random.Random(34 + WET); H = .25
MK, MF, MS, MM, MD = "M34R_Karst", "M34R_Flowstone", "M34R_Masonry", "M34R_Moss", "M34R_Dirt"
if WET: MK, MS = "M34R_KarstWet", "M34R_MasonryWet"
MFO, MPU, MSO = "M34R_Foliage", "M34R_Puddle", "M34R_Soot"
leaf_of = lambda q: q["p"].split("/")[-1]
ARROWS = json.load(open(f"{ROOT}/SourceAssets/C3C4/Arrow/placement.json", encoding="utf8"))[CH]      # phien mui ten: khoet san, khong phu reu/soi

# ================================================================== vat can giu khoang trong
KEEP_WORLD = ("Arch", "SunEmblem", "Relief", "Stairs", "Column", "FireBasin", "Dais", "Balustrade", "Roof_Curved", "Bridge_Walk", "DrainGrate", "Drum")
keep = []
for q in SC["renderers"]:
    b, leaf, world = q["b"], leaf_of(q), "World/" in q["p"]
    if "_LOD1" in q["m"] or q["m"] == "TextMeshPro Mesh" or "Lights" in q["p"] or "LaneMarks" in q["m"] or "Stun" in q["m"]: continue
    if world and not any(k in q["m"] for k in KEEP_WORLD) and not leaf.startswith(("Hole_", "ExitVoid", "Niche_Back", "Upper_Deck", "Ramp_")): continue
    if not world and (("Boulder" in q["m"] and "Chute" not in q["m"]) or "ThuongLuong" in q["m"] or q["m"] == "Capsule"): continue
    keep.append((np.array(b[:3]), np.array(b[3:]), leaf))
say("keep", len(keep))

# ================================================================== truong khoang cach
lo, hi = np.array(L["lo"], float), np.array(L["hi"], float); dim = np.ceil((hi - lo) / H).astype(int) + 1
gx, gy, gz = [(lo[e] + np.arange(dim[e]) * H).astype(F32) for e in range(3)]
X, Z = np.meshgrid(gx, gz, indexing="ij")


def rd(x, z, r): return np.hypot(np.maximum(np.maximum(r[0] - x, x - r[1]), 0), np.maximum(np.maximum(r[2] - z, z - r[3]), 0))


bodytop = np.full(X.shape, -99., F32); floorY = np.full(X.shape, 99., F32); seen = np.zeros(X.shape, bool); near = np.full(X.shape, 9e9, F32)
regs = list(L["reg"])
if L["ring"]: regs.append((-10, 10, 76, 96, 0, "r", (0,) * 4))
for r in regs:
    d = rd(X, Z, r)
    # vuc: giu mep thoang tu san tren, khong tao go da gia trong co the dung duoc
    bodytop = np.where(d < 1.0, np.maximum(bodytop, (L["rim"][0] if r[2] < 40 else L["rim"][1]) + 4.6 if r[5] == "v" else r[4] + 2.7), bodytop)
    inside = d < .01
    floorY = np.where(inside, np.where(seen, np.minimum(floorY, r[4]), r[4]), np.where(~seen & (d < near), r[4], floorY))
    seen |= inside; near = np.minimum(near, d)
for q in SC["renderers"]:
    if "RuneTile" in q["m"]:
        b = q["b"]; bodytop = np.where(rd(X, Z, (b[0], b[3], b[2], b[5])) < .9, np.maximum(bodytop, q["pos"][1] + 4.8), bodytop)


def cave_void(x, y, z):
    """(d_tron, d_cung): am = ben trong khong gian phong"""
    D = np.full(np.broadcast(x, y, z).shape, 99, F32); E = D.copy()
    for (x0, y0, z0, x1, y1, z1, kw, kc) in L["void"]:
        a = np.maximum(x0 - x, x - x1); b = np.maximum(z0 - z, z - z1); fl = y0 - .34 - y
        D = smin(D, np.maximum(smax(smax(a, b, kw), y - y1, kc), fl), .35); E = np.minimum(E, np.maximum(np.maximum(a, b), np.maximum(y - y1, fl)))
    if L["octagon"]:
        cx, cz, h, dg, y0, y1 = L["octagon"]; a, b = np.abs(x - cx) - h, np.abs(z - cz) - h; g = (np.abs(x - cx) + np.abs(z - cz) - dg) / 1.41421; fl = y0 - .34 - y
        D = smin(D, np.maximum(smax(smax(smax(a, b, .8), g, 1.0), y - y1, 4.2), fl), .35); E = np.minimum(E, np.maximum(np.maximum(np.maximum(a, b), g), np.maximum(y - y1, fl)))
    if L["cyl"]:
        cx, cz, r, y0, y1 = L["cyl"]; w = np.hypot(x - cx, z - cz) - r; fl = y0 - .34 - y
        D = smin(D, np.maximum(smax(w, y - y1, 4.6), fl), .35); E = np.minimum(E, np.maximum(w, np.maximum(y - y1, fl)))
    return D, E


def flow_mask(x, y, z): return ss(.34, .56, noise(x, y * .3, z, .24, 71))


def field(x, y, z, bt, fy):
    D, E = cave_void(x, y, z); band = np.abs(D) < 2.4; F = D.copy()
    if not band.any(): return F
    x, y, z, d, e, bt, fy = [np.broadcast_to(a, D.shape)[band] for a in (x, y, z, D, E, bt, fy)]
    d1, d2, v = cells(x, y * 1.25, z, .62, 5); c1, c2, u = cells(x, y, z, 1.75, 6)
    chunk = (v - .5) * 1.15 - .42 * (1 - ss(0, .20, d2 - d1)); chip = (u - .5) * .30 - .11 * (1 - ss(0, .14, c2 - c1))
    full = .42 + noise(x, y, z, .2, 1) * .55 + noise(x, y, z, .55, 2) * .22 + chunk + chip - .30 * ss(.45, .75, noise(x, y, z, 1.1, 9))
    t = np.maximum(ss(bt - .1, bt + 1.9, y), ss(-.6, -1.8, y - fy))
    fm = flow_mask(x, y, z); flute = noise(x * 1.5, y * .22, z * 1.5, 1, 12) * .75 + noise(x * 2.4, y * .3, z * 2.4, 1, 13) * .25
    full = full * (1 - .55 * fm) + fm * (.40 + .16 * flute + .25 * chip)
    off = smin(full, .24 + .35 * chip, .16) * (1 - t) + (full * 1.25 + .28) * t
    # khoang ho tuong co: da tu nhien lui lai de lo hang da xep
    rn = noise(x, y * .5, z, .23, 21) + .30 * noise(x, y, z, .8, 22); hf = y - fy
    rev = ss(-.16, .04, rn) * (1 - ss(2.9, 4.6, hf + 1.5 * noise(x, y, z, .45, 23))) * (1 - ss(.02, .16, d - e)) * ss(-1.2, -.2, hf)
    F[band] = d + off * (1 - rev) + (-.26 + .25 * chip) * rev
    return F


F = np.empty(tuple(dim), F32)
for i0 in range(0, dim[0], 16):
    i1 = min(i0 + 16, dim[0])
    F[i0:i1] = field(gx[i0:i1, None, None], gy[None, :, None], gz[None, None, :], bodytop[i0:i1, None, :], floorY[i0:i1, None, :])
for e in range(3):                                                  # lam min nhe, bo rang cua do luoi 0,25 m
    q = np.pad(F, [(1, 1) if k == e else (0, 0) for k in range(3)], mode="edge"); F = .11 * np.take(q, range(0, dim[e]), e) + .78 * F + .11 * np.take(q, range(2, dim[e] + 2), e)
F = F.astype(F32); say("field", F.shape)


def region(a, b, pad=.6):
    return np.clip(((np.asarray(a) - pad - lo) / H).astype(int), 0, dim - 1), np.clip(((np.asarray(b) + pad - lo) / H).astype(int) + 2, 1, dim)


def sub(i, j): return F[i[0]:j[0], i[1]:j[1], i[2]:j[2]], gx[i[0]:j[0], None, None], gy[None, i[1]:j[1], None], gz[None, None, i[2]:j[2]]


for a, b, n in keep:
    c, h = (a + b) / 2, np.maximum((b - a) / 2 + .07, .22); w, x, y, z = sub(*region(a, b))
    s = np.maximum(np.maximum(np.abs(x - c[0]) - h[0], np.abs(y - c[1]) - h[1]), np.abs(z - c[2]) - h[2]); np.minimum(w, s, out=w)
for sx, sz, r, y0 in L["sky"]:
    w, x, y, z = sub(*region((sx - 3, y0 - 2, sz - 3), (sx + 3, hi[1], sz + 3), 0))
    s = np.hypot(x - sx - .08 * (y - y0), z - sz) - r - .35 * noise(x, y, z, .9, 31) - .16 * noise(x, y, z, 2.0, 32) - .05 * np.maximum(y - y0, 0)
    w[:] = smin(w, np.maximum(s, y0 - 1.5 - y).astype(F32), .9)


def f_at(P): return trilin(F, lo, H, P)
def f1(x, y, z): return float(f_at(np.array([[x, y, z]]))[0])


def grad(P, e=.12):
    P = np.asarray(P, float); I3 = np.eye(3)
    g = np.stack([f_at(P + I3[k] * e) - f_at(P - I3[k] * e) for k in range(3)], 1); return -g / np.maximum(np.linalg.norm(g, axis=1, keepdims=True), 1e-6)


def grid2(G, x, z):
    return G[np.clip(((np.asarray(x) - lo[0]) / H).round().astype(int), 0, dim[0] - 1), np.clip(((np.asarray(z) - lo[2]) / H).round().astype(int), 0, dim[2] - 1)]


# kiem lan loi di: da hien thi nam trong vung di duoc, cach collider dac > 0,30 m
SOL = np.array([c["b"] for c in SC["colliders"] if not c["trig"]]); bad = []
for r in L["reg"]:
    if r[5] in "vl": continue
    for x in np.arange(r[0] + .35, r[1] - .3, .3):
        for z in np.arange(r[2] + .35, r[3] - .3, .3):
            for h in (.35, 1.0, 1.75):
                y = r[4] + h; v = f1(x, y, z)
                if v > .10 and not np.any((SOL[:, 0] - .30 < x) & (SOL[:, 3] + .30 > x) & (SOL[:, 1] < y) & (SOL[:, 4] > y) & (SOL[:, 2] - .30 < z) & (SOL[:, 5] + .30 > z)): bad.append((round(float(x), 1), round(float(y), 1), round(float(z), 1), round(v, 2)))
say("LAN LOI DI:", len(bad), bad[:40])
V, T = nets(F, lo, H); say("nets", len(V), len(T))
hid = (V[:, 1] < grid2(floorY, V[:, 0], V[:, 2]) - .13) & (grid2(near, V[:, 0], V[:, 2]) < .02)
T = T[~hid[T].all(1)]
par = np.arange(len(V))
for _ in range(200):     # bo dao da nho
    old = par.copy(); m = par[T].min(1)
    for e in range(3): np.minimum.at(par, T[:, e], m)
    par = par[par]
    if (par == old).all(): break
T = T[np.bincount(par[T[:, 0]], minlength=len(V))[par[T[:, 0]]] > 60]


def compact(V, T):
    u = np.unique(T); r = np.full(len(V), -1); r[u] = np.arange(len(u)); return V[u], r[T]


V, T = compact(V, T); VF, TF = V, T
V, T = decimate(V, T, .46); say("shell", len(V), len(T))

# ================================================================== gom theo phong
names = [r[0] for r in L["rooms"]]; cutz = [r[1] for r in L["rooms"]]
KINDS = ("Cave_Karst", "Ruin_Masonry", "Floor_CrackedSlabs", "Moss_Velvet", "Stalactites", "Boulder_Scatter", "Roots", "Foliage", "Puddles", "Soot")
A = {k: [Acc(f"{k}_{CH.upper()}_{n}") for n in names] for k in KINDS}


def room(z): return next(i for i, c in enumerate(cutz) if z < c)
def put(kind, V, T, mat, z=None, **k): A[kind][room(np.mean(V[:, 2]) if z is None else z)].add(V, T, mat, **k)
def tris(kind): return sum(a.tris for a in A[kind])


def split(kind, V, T, mat, uv):
    c = V[T][..., 2].mean(1); last = -1e9
    for i, e in enumerate(cutz):
        m = (c >= last) & (c < e); last = e
        if m.any(): v, t = compact(V, T[m]); A[kind][i].add(v, t, mat, uv=uv[m])


N, AR = fnormals(V, T); C = V[T].mean(1); uv = boxuv(V, T, 3.0, N)
fl = (flow_mask(C[:, 0], C[:, 1], C[:, 2]) > .5) & (C[:, 1] > grid2(floorY, C[:, 0], C[:, 2]) - 2)
split("Cave_Karst", V, T[~fl], MK, uv[~fl]); split("Cave_Karst", V, T[fl], MF, uv[fl] * .8)


def cave_moss():
    """Tham reu day bam mat huong len, chan vach va khe lom; mep chim vao da."""
    P, N = VF, vnormals(VF, TF); x, y, z = P.T; hf = y - grid2(floorY, x, z)
    n = noise(x, y, z, .42, 41) + .5 * noise(x, y, z, 1.3, 42); cav = np.clip(f_at(P + N * .45) + .45, 0, .5); up = ss(.15, .75, N[:, 1])
    sc = up * 1.15 + .85 * (1 - ss(.1, 1.5 + WET * .5, hf)) * ss(-.6, .1, hf) + .9 * cav + n * .75 - .80 + .08 * WET - .55 * ss(.2, .7, -N[:, 1]) - .25 * ss(5, 9, hf) * (1 - up)
    th = np.clip(sc * .30, -.07, .10) * (1 + .35 * noise(x, y, z, 2.6, 43)); th = np.where(grid2(bodytop, x, z) > y, np.minimum(th, .05), th)
    q, t = compact(P + N * th[:, None], TF[(th > 0)[TF].any(1) & (hf[TF].min(1) > -6)])
    q, t = decimate(q, t, .6); split("Moss_Velvet", q, t, MM, boxuv(q, t, 1.3))


cave_moss(); say("cave moss", tris("Moss_Velvet"))

# ================================================================== da xep tuong co
ST = [stone_tpl(i) for i in range(14)]


def relief_tpl(w, h, sd, seed, dep=.07):
    """Vien da co hoa van khac lom that o mat truoc. sd(u, v): khoang cach toi net khac (m)."""
    s = .022; nx, ny = int(w / s), int(h / s); u, v = np.meshgrid(np.linspace(-w / 2, w / 2, nx), np.linspace(-h / 2, h / 2, ny), indexing="ij")
    e = np.minimum(w / 2 - np.abs(u), h / 2 - np.abs(v)); rough = noise(u, v, u * 0 + seed, 3.2, 51)
    z = -np.maximum(.055 + .03 * rough - e, 0) * .9 + .018 * rough + .012 * noise(u, v, u * 0 + seed, 9, 52) - dep * (1 - ss(.016, .036, sd(u, v)))
    P = np.stack([u, v, z], -1).reshape(-1, 3); i = np.arange(nx * ny).reshape(nx, ny); a, b, c, d = i[:-1, :-1].ravel(), i[1:, :-1].ravel(), i[1:, 1:].ravel(), i[:-1, 1:].ravel()
    P, t = decimate(P, np.concatenate([np.stack([a, b, c], 1), np.stack([a, c, d], 1)]), .22)
    bx = [(-w / 2, -h / 2), (w / 2, -h / 2), (w / 2, h / 2), (-w / 2, h / 2)]; q = np.array([(x, y, -.04) for x, y in bx] + [(x, y, -.4) for x, y in bx])
    tt = np.array([f for k in range(4) for f in ((k, k + 4, (k + 1) % 4 + 4), (k, (k + 1) % 4 + 4, (k + 1) % 4))]); nn, _ = fnormals(q, tt)
    if (nn * q[tt].mean(1) * [1, 1, 0]).sum() < 0: tt = tt[:, ::-1]
    return np.concatenate([P, q]), np.concatenate([t, tt + len(P)])


def zig(u, v):       # rang nui long nhau (Hinh 2) - C3
    p = .34; q = np.abs((u + p / 2) % p - p / 2); d = np.minimum(np.abs(v + .135), np.abs(v - .135))
    for k in (0, .10): d = np.minimum(d, np.where(v > -.125, np.abs(v + 1.35 * q - .10 + k) / 1.68, 9))
    return d


def wave(u, v):      # song nuoc long nhau - C4
    p = .36; d = np.minimum(np.abs(v + .135), np.abs(v - .145))
    for o, y in ((0, -.10), (p / 2, .03)):
        r = np.hypot((u + o + p / 2) % p - p / 2, v - y)
        for R0 in (.145, .08): d = np.minimum(d, np.where(v > y - .01, np.abs(r - R0), 9))
    return d


def spiral(u, v):    # xoay nuoc - C4
    r = np.hypot(u, v); a = np.arctan2(v, u); d = np.abs(r - .47)
    for k in range(-1, 4): d = np.minimum(d, np.where((r < .42) & (r > .05), np.abs(r - (.02 + .105 * (k + a / 6.28318))), 9))
    return d


BAND = [(w,) + relief_tpl(w, .36, wave if WET else zig, int(w * 100)) for w in (.68, 1.02)]
PLQ = relief_tpl(1.12, 1.12, spiral if WET else mount_sd, 9); say("stone templates")


def place(P, M, o, s=(1, 1, 1)): loc = P * np.asarray(s); return loc @ np.asarray(M).T + o, loc


COURSE = [.46, .42, .42, .36, .48, .42, .46, .40, .48, .44]      # hang 4 la dai hoa van


def rows(y0, y1):
    y, k = y0, 0
    while y < y1 - .12: h = COURSE[k % 10]; yield k, y, min(h, y1 - y); y += h; k += 1


def tilt(M, a): c, s = math.cos(a), math.sin(a); return np.stack([M[:, 0] * c + M[:, 1] * s, M[:, 1] * c - M[:, 0] * s, M[:, 2]], 1)


moss_spots, stone_fronts = [], []


def lay(M, o, u0, u1, y0, y1, front, seed, depth=.42, band=True, miss=.05):
    """Xep da doc truc M[0], mat truoc cach o mot doan front theo M[2]. Bo vien nam trong da tu nhien."""
    r = random.Random(seed); UP = np.array([0, 1., 0])
    for k, y, h in rows(y0, y1):
        u = u0 - r.uniform(0, .5); isb = band and k == 3
        while u < u1 - .05:
            bt = r.choice(BAND); w = bt[0] if isb else r.uniform(.55, 1.15) * (1.15 if h > .45 else 1); a, b = max(u, u0), min(u + w, u1); u += w
            if b - a < .14: continue
            c = o + M[:, 0] * (a + b) / 2 + UP * (y + h / 2); fr = c + M[:, 2] * front; q = f_at(np.array([fr + M[:, 2] * .05, fr + M[:, 2] * .3]))
            if q[0] > .10 or q[1] > 0: continue
            if not isb and r.random() < miss: moss_spots.append((fr - M[:, 2] * .15, M, .3, 0)); continue
            j = r.uniform(-.045, .035)
            if isb and b - a > w * .98:
                P, loc = place(bt[1], M, c + M[:, 2] * (front + j * .4), ((b - a - .02) / w, h / .36 * .97, 1)); t = bt[2]
            else:
                tp = r.choice(ST); t = tp[1]; P, loc = place(tp[0], tilt(M, r.gauss(0, .012)), c + M[:, 2] * (front - depth / 2 + j), (b - a - r.uniform(.018, .045), h - r.uniform(.014, .038), depth))
                if min(b - a, h) > .3: stone_fronts.append((c + M[:, 2] * (front + j + .035), M, b - a, h))
            put("Ruin_Masonry", P, t, MS, uv=boxuv(loc, t, 1.4, off=(r.random(), r.random())))
            if r.random() < .34: moss_spots.append((c + M[:, 2] * (front - .03) - UP * h / 2 + M[:, 0] * r.uniform(-.3, .3), M, (b - a) * .42, y - y0))


pl = {}
for q in SC["renderers"]:
    if "Wall_" in q["m"] and "2x4" in q["m"]:
        f, rt, p = np.array(q["f"]), np.array(q["r"]), np.array(q["pos"])
        pl.setdefault((round(q["yaw"]) % 360, round(float(p @ f), 1)), []).append((float(p @ rt), abs(q["s"][0]) * 2, p[1], 4 * q["s"][1], f, rt, p))
for n, (key, ms) in enumerate(sorted(pl.items())):
    cols = {}
    for u, w, y, h, f, rt, p in ms: cols.setdefault((round(y, 2), round(h, 2)), []).append((u - w / 2, u + w / 2))
    f, rt, p = ms[0][4:7]; M = np.stack([rt, [0, 1, 0], f], 1); o = p - rt * (p @ rt); o = np.array([o[0], 0, o[2]]); ys = sorted(cols)
    for (y, h) in ys:
        runs = []
        for a, b in sorted(cols[(y, h)]):
            if runs and a < runs[-1][1] + .05: runs[-1][1] = max(runs[-1][1], b)
            else: runs.append([a, b])
        lower = y <= ys[0][0] + .01 or h < 3
        for k, (a, b) in enumerate(runs):
            lay(M, o, a, b, y, y + h, .30, n * 131 + k * 17 + int(y * 10), band=lower and h > 1.7, miss=.04 if lower else .10)
            if not (lower and h > 3): continue
            r = random.Random(n * 91 + k); u = a + 1.2 + r.uniform(0, 1)      # phu dieu nui / xoay nuoc khac lom
            while u < b - .9:
                c = o + rt * u + np.array([0, y + 2.30, 0]) + f * .40; q4 = np.array([c + f * .06 + rt * dx + np.array([0, dy, 0]) for dx in (-.5, .5) for dy in (-.5, .5)])
                if (f_at(q4) < -.02).all() and not any((c > ka - .65).all() and (c < kb + .65).all() for ka, kb, _ in keep):
                    P, loc = place(PLQ[0], M, c); put("Ruin_Masonry", P, PLQ[1], MS, uv=boxuv(loc, PLQ[1], 1.4)); moss_spots.append((c + np.array([0, .56, 0]) - f * .03, M, .5, 2)); u += r.uniform(2.6, 4.2)
                else: u += .7
say("walls", tris("Ruin_Masonry"))

BOXV = np.array([(x, y, z) for x in (-.5, .5) for y in (-.5, .5) for z in (-.5, .5)])
BOXT = np.array([(0, 1, 3), (0, 3, 2), (4, 6, 7), (4, 7, 5), (0, 4, 5), (0, 5, 1), (2, 3, 7), (2, 7, 6), (0, 2, 6), (0, 6, 4), (1, 5, 7), (1, 7, 3)])
hidden_cubes = set()
for q in SC["renderers"]:
    leaf = leaf_of(q)
    if q["m"] != "Cube" or not any(leaf.startswith(c) for c in L["clad"]): continue
    hidden_cubes.add(leaf); c = np.array(q["pos"]); s = np.abs(np.array(q["s"])); seed = sum(map(ord, leaf)) * 7 + int(abs(c[2]) * 10)
    v = BOXV * np.maximum(s - np.array([.18, .10 if s[1] < 1 else .16, .18]), .05); put("Ruin_Masonry", v + c, BOXT, MS, tile=1.4)
    o = np.array([c[0], 0, c[2]]); full = leaf.startswith(("StairWall", "Alcove", "LinkWall", "Temple_Front", "Niche_L", "Cliff", "Parapet", "Causeway_Pier"))
    for f in ((1., 0, 0), (-1., 0, 0), (0, 0, 1.), (0, 0, -1.)):
        f = np.array(f); rt = np.cross([0, 1., 0], f); hw, fd = abs(rt @ s) / 2, abs(f @ s) / 2
        lay(np.stack([rt, [0, 1, 0], f], 1), o, -hw, hw, c[1] - s[1] / 2, c[1] + s[1] / 2 - (0 if full else .06), fd - .015, seed + int(f[0] * 3 + f[2] * 5) + 50, depth=min(.34, fd), band=False, miss=0 if s[1] < 1.5 else .02)
for q in SC["renderers"]:                                           # loi dac duoi san (thay Slab_* bi tat)
    if q["m"] == "Cube" and (leaf_of(q).startswith("Slab_") or leaf_of(q).endswith(("_Slab", "LinkSlab"))):
        b = q["b"]; a0, a1 = np.array(b[:3]), np.array(b[3:]); a1 = a1 - [0, .19, 0]; a0[1] = min(a0[1], a1[1] - .1) - .1; put("Ruin_Masonry", BOXV * (a1 - a0) + (a0 + a1) / 2, BOXT, MS, tile=1.4)
say("clad", tris("Ruin_Masonry"))

# ================================================================== san phien da
cuts = [(b[0] - .03, b[3] + .03, b[2] - .03, b[5] + .03, b[1], b[4]) for q in SC["renderers"] for b in [q["b"]] if "LOD1" not in q["m"] and any(leaf_of(q).startswith(c) or ("/" + c) in q["p"] for c in L["cut"])]
def minus_arrow(p, a, h=.50):
    """tru hinh vuong xoay (phien mui ten) khoi phien san"""
    t = math.radians(a["yaw"]); o, rest = [], p
    for k in range(4):
        n = (math.sin(t + k * math.pi / 2), math.cos(t + k * math.pi / 2)); c = n[0] * a["x"] + n[1] * a["z"] + h
        if len(rest) < 3: break
        q = clip(rest, (-n[0], -n[1]), -c)
        if area(q) > .02: o.append(q)
        rest = clip(rest, n, c)
    return o


def near_arrow(x, y, z, r): return any(abs(a["y"] - y) < .5 and math.hypot(a["x"] - x, a["z"] - z) < .56 + r for a in ARROWS)
def cut_at(y): return [c for c in cuts if c[4] - .5 < y < c[5] + .5]


PB = np.array([q["b"] for q in SC["renderers"] if "LOD1" not in q["m"] and ((("Props" in q["p"] or "Gameplay/" in q["p"]) and q["on"] and "Tile_" not in q["p"]) or any(k in q["m"] for k in ("Column", "FireBasin", "Arch", "Gate", "Stairs", "Dais", "Relief", "DrainGrate", "Balustrade")))])
def clear_prop(x, y, z, pad): return not near_arrow(x, y, z, pad) and not np.any((PB[:, 0] - pad < x) & (PB[:, 3] + pad > x) & (PB[:, 2] - pad < z) & (PB[:, 5] + pad > z) & (PB[:, 1] - 1.0 < y) & (PB[:, 4] + .2 > y))


MT = [moss_tpl(i) for i in range(8)]; BO = [boulder_tpl(i, flat=R.uniform(.6, .95)) for i in range(12)]; PE = [boulder_tpl(40 + i) for i in range(4)]
PS = [hull([tuple(p) for p in PE[i][0][::7]]) for i in range(4)]      # soi nho, it tam giac
def rotY(a): c, n = math.cos(a), math.sin(a); return np.array([[c, 0, n], [0, 1, 0], [-n, 0, c]])


def pebble(x, y, z, s, kind="Floor_CrackedSlabs"):
    if near_arrow(x, y, z, s * .6): return
    tp = (PS if s < .09 else PE)[R.randrange(4)]; P, loc = place(tp[0], rotY(R.uniform(0, 6.28)), np.array([x, y, z]), (s, s * R.uniform(.5, .8), s * R.uniform(.7, 1))); put(kind, P, tp[1], MK, uv=boxuv(P, tp[1], 2, off=(R.random(), R.random())))


def moss(p, rad, h, M=None):
    if M is None and near_arrow(*p, rad * .85): return
    tp = MT[R.randrange(8)]; P, _ = place(tp[0], rotY(R.uniform(0, 6.28)) if M is None else M, np.asarray(p, float), (rad, h, rad)); put("Moss_Velvet", P, tp[1], MM, uv=boxuv(P, tp[1], 1.3))


def wall_near(x, y, z):
    a = np.arange(8) * .7854
    for d in (.25, .5, .8, 1.2, 1.8):
        if (f_at(np.stack([x + np.cos(a) * d, np.full(8, y + .5), z + np.sin(a) * d], 1)) > -.02).any(): return d
    return 9


puds = L["pud"]; ident = lambda u, v: (u, v)


def slab(poly, y, mp=ident, low=0.0):
    p = inset(poly, R.uniform(.018, .05))
    if len(p) < 3 or area(p) < .045: return
    q, n = [], len(p); cc = centroid(p)
    for i in range(n):                                              # sut goc + me canh
        a, b, c = p[i - 1], p[i], p[(i + 1) % n]; la, lc = math.dist(a, b), math.dist(b, c); k = R.choice([.03, .05, .08, .16]) * R.uniform(.7, 1.2); ta, tc = min(.45, k / max(la, .01)), min(.45, k * R.uniform(.6, 1.4) / max(lc, .01))
        q.append((b[0] + (a[0] - b[0]) * ta, b[1] + (a[1] - b[1]) * ta)); q.append((b[0] + (c[0] - b[0]) * tc, b[1] + (c[1] - b[1]) * tc))
        if lc > .5: t = R.uniform(.35, .65); m = (b[0] + (c[0] - b[0]) * t, b[1] + (c[1] - b[1]) * t); w = R.uniform(0, .045) / max(.2, math.dist(m, cc)); q.append((m[0] + (cc[0] - m[0]) * w, m[1] + (cc[1] - m[1]) * w))
    c0 = centroid(q); n = len(q); sx, sz = R.gauss(0, .006), R.gauss(0, .006); y0 = y - abs(R.gauss(0, .006)) - .004 - low; bev = min(.035, max(math.dist(c0, a) for a in q) * .12)
    def ht(a): return min(y - .001, y0 + (a[0] - c0[0]) * sx + (a[1] - c0[1]) * sz)     # khong bao gio cao hon collider
    def inn(a): k = 1 - bev * 1.3 / max(.05, math.dist(a, c0)); return (c0[0] + (a[0] - c0[0]) * k, c0[1] + (a[1] - c0[1]) * k)
    top = [inn(a) for a in q]
    W = [(*c0, ht(c0) - R.uniform(0, .006))] + [(*a, ht(a) - R.uniform(0, .004)) for a in top] + [(*a, ht(a) - bev * R.uniform(.5, 1)) for a in q] + [(*a, y - .16) for a in q]
    V = np.array([(mp(u, v)[0], h, mp(u, v)[1]) for u, v, h in W]); T = []
    for i in range(n):
        k = (i + 1) % n; T.append((0, 1 + k, 1 + i))
        for r0 in (1, 1 + n): T += [(r0 + i, r0 + k, r0 + n + k), (r0 + i, r0 + n + k, r0 + n + i)]
    T = np.array(T)
    if fnormals(V, T)[0][::5, 1].sum() < 0: T = T[:, ::-1]
    a = R.uniform(0, 6.28); ca, sa = math.cos(a), math.sin(a); put("Floor_CrackedSlabs", V, T, MS, uv=boxuv(V, T, 1.5) @ np.array([[ca, sa], [-sa, ca]]) + [R.random(), R.random()])


def pave(r, sp, mp=None):
    x0, x1, z0, z1, y, kind, e = r; m2 = mp or ident
    for p in voronoi2(x0 - e[0], x1 + e[1], z0 - e[2], z1 + e[3], sp, R):
        ps = [p]
        if not mp:
            for c in cut_at(y): ps = [k for q in ps for k in minus_rect(q, c[:4])]
            for c in (L["hole"] if y < -3 else []): ps = [k for q in ps for k in minus_rect(q, c)]
            for a in ARROWS:
                if abs(a["y"] - y) < .3: ps = [k for q in ps for k in minus_arrow(q, a)]
            if L["drum"] and y == -4:
                o = []; dx, dz, dr = L["drum"]
                for q in ps:
                    cc = centroid(q); d = max(.01, math.dist(cc, (dx, dz))); nx, nz = (cc[0] - dx) / d, (cc[1] - dz) / d; o.append(clip(q, (-nx, -nz), -(nx * dx + nz * dz + dr)))
                ps = [q for q in o if len(q) > 2]
        for q in ps:
            if area(q) < .05: continue
            c = m2(*centroid(q))
            if f1(c[0], y + .25, c[1]) > .55: continue
            pd = min([math.dist(c, (a, b)) / s for a, b, s in puds] + [9]); edge = wall_near(c[0], y, c[1])
            if pd < .72 or (area(q) < 1.1 and R.random() < (.10 if edge > 1.2 else .16)):      # phien mat: dat, soi, reu
                for _ in range(R.randint(2, 6)):
                    g = R.choice(q); t = R.random(); u = (g[0] + (c[0] - g[0]) * t, g[1] + (c[1] - g[1]) * t) if not mp else c
                    if pd > .95 or R.random() < .25: pebble(u[0], y - .035, u[1], R.uniform(.03, .085))
                if pd > 1 and R.random() < .55: moss((c[0], y - .045, c[1]), R.uniform(.16, .34), .055)
                continue
            if area(q) > .55 and R.random() < .26 and not mp:                                    # phien nut doi
                th = R.uniform(0, 3.14); n = (math.cos(th), math.sin(th)); k = n[0] * c[0] + n[1] * c[1] + R.uniform(-.1, .1)
                for h in (clip(q, n, k), clip(q, (-n[0], -n[1]), -k)):
                    if area(h) > .05: slab(h, y, m2, low=R.uniform(0, .010))
            else: slab(q, y, m2)
            if (edge < 1.6 and R.random() < .55 * (1.25 if WET else 1)) or R.random() < .10:
                g = m2(*R.choice(q)); moss((g[0], y - .018, g[1]), R.uniform(.12, .34 if edge < 1.2 else .22), R.uniform(.035, .06))


def gridmesh(u, v, h):
    nx, nz = u.shape; P = np.stack([u, h, v], -1).reshape(-1, 3); i = np.arange(nx * nz).reshape(nx, nz); a, b, c, d = i[:-1, :-1].ravel(), i[1:, :-1].ravel(), i[1:, 1:].ravel(), i[:-1, 1:].ravel()
    return P, np.concatenate([np.stack([a, c, b], 1), np.stack([a, d, c], 1)])


def dirt(r):
    x0, x1, z0, z1, y, kind, e = r; a = (x0 - e[0], x1 + e[1], z0 - e[2], z1 + e[3]); s = .30
    u, v = np.meshgrid(np.linspace(a[0], a[1], max(2, int((a[1] - a[0]) / s) + 1)), np.linspace(a[2], a[3], max(2, int((a[3] - a[2]) / s) + 1)), indexing="ij"); h = y - .050 + .016 * noise(u, u * 0, v, 1.4, 61)
    for px, pz, pr in puds: h = h - .055 * (1 - ss(.55, 1.2, np.hypot(u - px, v - pz) / pr))
    P, t = gridmesh(u, v, h); cc = P[t].mean(1); k = np.ones(len(t), bool)
    for c in cut_at(y): k &= ~((cc[:, 0] > c[0]) & (cc[:, 0] < c[1]) & (cc[:, 2] > c[2]) & (cc[:, 2] < c[3]))
    if L["drum"] and y == -4: k &= np.hypot(cc[:, 0] - L["drum"][0], cc[:, 2] - L["drum"][1]) > L["drum"][2] - .3
    put("Floor_CrackedSlabs", P, t[k], MD, uv=boxuv(P, t[k], 2.0))
    n0, n1 = u.shape; I = np.arange(n0 * n1).reshape(n0, n1)          # vien dat rut xuong, kin khe o mep vuc/mep nuoc
    for ring in (I[:, 0], I[-1, :], I[::-1, -1], I[0, ::-1]):
        q = P[ring]; m = len(q); w = np.concatenate([q, q - [0, .32, 0]]); j = np.arange(m - 1); tt = np.concatenate([np.stack([j, j + 1, j + m + 1], 1), np.stack([j, j + m + 1, j + m], 1)])
        ct = P[:, [0, 2]].mean(0); nn = fnormals(w, tt)[0][0]
        if nn[0] * (q[:, 0].mean() - ct[0]) + nn[2] * (q[:, 2].mean() - ct[1]) < 0: tt = tt[:, ::-1]
        put("Floor_CrackedSlabs", w, tt, MS, uv=boxuv(w, tt, 1.5))


for r in L["reg"]:
    if r[5] == "w": dirt(r); pave(r, 1.02 if (r[1] - r[0]) * (r[3] - r[2]) > 20 else .78)
if L["ring"]:
    cx, cz, r0, r1, y = L["ring"]; RM = (r0 + r1) / 2; pave((0, 2 * math.pi * RM, r0, r1, y, "w", (0,) * 4), .95, lambda u, v: (cx + math.cos(u / RM) * v, cz + math.sin(u / RM) * v))
say("floor", tris("Floor_CrackedSlabs"))

for k, (px, pz, pr) in enumerate(puds):                              # vung nuoc nong, thap hon mep phien
    c = [r for r in L["reg"] if r[5] == "w" and r[0] <= px <= r[1] and r[2] <= pz <= r[3]]
    if not c: continue
    y = min(r[4] for r in c); n = 24; q = [pr * (1 + .22 * math.sin(2 * 6.28318 * i / n + k) + .13 * math.sin(3 * 6.28318 * i / n + 2 * k)) for i in range(n)]
    P = np.array([(px, y - .026, pz)] + [(px + math.cos(6.28318 * i / n) * q[i], y - .026, pz + math.sin(6.28318 * i / n) * q[i] * .8) for i in range(n)]); t = np.array([(0, 1 + (i + 1) % n, 1 + i) for i in range(n)]); put("Puddles", P, t, MPU, uv=boxuv(P, t, 2))
    for _ in range(9):
        a = R.uniform(0, 6.28); s = pr * R.uniform(.85, 1.15); x, z = px + math.cos(a) * s, pz + math.sin(a) * s * .8
        if R.random() < .6: moss((x, y - .03, z), R.uniform(.12, .28), .05)
        else: pebble(x, y - .02, z, R.uniform(.04, .10))


# ================================================================== da tang chan tuong, goc, day vuc
def boulder(x, y, z, s, sy=None):
    tp = BO[R.randrange(12)]; sy = sy or s * R.uniform(.7, 1); P, loc = place(tp[0], rotY(R.uniform(0, 6.28)), np.array([x, y, z]), (s, sy, s * R.uniform(.75, 1.05))); put("Boulder_Scatter", P, tp[1], MK, uv=boxuv(loc, tp[1], 2.2, off=(R.random(), R.random())))
    if R.random() < .75: moss((x, y + sy * .62, z), s * .62, s * .22)


edge_pts = []
for r in L["reg"]:
    if r[5] not in "wl": continue
    x0, x1, z0, z1, y, kind, _ = r; st = .42
    edge_pts += [(x0, y, z, 1, 0, kind) for z in np.arange(z0 + .2, z1, st)] + [(x1, y, z, -1, 0, kind) for z in np.arange(z0 + .2, z1, st)] + [(x, y, z0, 0, 1, kind) for x in np.arange(x0 + .2, x1, st)] + [(x, y, z1, 0, -1, kind) for x in np.arange(x0 + .2, x1, st)]
if L["octagon"]: edge_pts += [(sx * (9 - 3 * t), -4, 85 + sz * (6 + 3 * t), -sx * .707, -sz * .707, "w") for sx in (-1, 1) for sz in (-1, 1) for t in np.arange(.1, 1, .13)]
if L["ring"]: edge_pts += [(math.cos(a) * 10, 0, 86 + math.sin(a) * 10, -math.cos(a), -math.sin(a), "w") for a in np.arange(0, 6.28, .045)]
def at_wall(e):  # co vach phia sau, loi trong phia truoc
    x, y, z, nx, nz, _ = e; f = f_at(np.array([[x - nx * .35, y + .5, z - nz * .35], [x + nx * .9, y + .6, z + nz * .9]])); return f[0] >= 0 and f[1] <= -.1


edge_pts = [e for e in edge_pts if at_wall(e) and not any(r[5] == 'v' and rd(e[0], e[2], r) < .9 for r in L['reg'])]   # khong dat da sat mep vuc
for e in edge_pts:
    x, y, z, nx, nz, kind = e
    if not clear_prop(x + nx * .2, y + .3, z + nz * .2, .35): continue
    corner = max(f1(x + nx * .3 + nz * 1.1, y + .5, z + nz * .3 + nx * 1.1), f1(x + nx * .3 - nz * 1.1, y + .5, z + nz * .3 - nx * 1.1)) > 0; cl = noise(np.array([x]), np.array([y]), np.array([z]), .55, 81)[0]
    if corner or R.random() < .40 + .45 * cl:
        s = R.uniform(.34, .62) if corner else R.uniform(.16, .42); back = s * (.35 if corner else .55) - .05; boulder(x - nx * back + R.uniform(-.1, .1), y + s * .12, z - nz * back + R.uniform(-.1, .1), s)
        if corner and R.random() < .5: s2 = R.uniform(.5, .8); boulder(x - nx * .55, y + .45, z - nz * .55, s2, s2 * 1.1)
    for _ in range(2 if corner else 1):
        if R.random() < .55: d = R.uniform(.05, .6); pebble(x + nx * d + R.uniform(-.2, .2), y - .01, z + nz * d + R.uniform(-.2, .2), R.uniform(.04, .12), "Boulder_Scatter")
    if R.random() < (.62 if kind == "w" else .3): d = R.uniform(-.05, .35); moss((x + nx * d, y - .02, z + nz * d), R.uniform(.2, .5), R.uniform(.05, .10))
for r in L["reg"]:
    if r[5] not in "vl": continue
    for _ in range(int((r[1] - r[0]) * (r[3] - r[2]) * (.35 if r[5] == "v" else .14))):
        x, z = R.uniform(r[0] + .3, r[1] - .3), R.uniform(r[2] + .3, r[3] - .3)
        if r[5] == "v": s = R.uniform(.3, .9); boulder(x, r[4] + s * .1, z, s)
        elif all(rd(x, z, c) > .5 for c in cuts) and wall_near(x, r[4], z) < 1.3: s = R.uniform(.12, .38); boulder(x, r[4] + s * .1, z, s)
say("boulders", tris("Boulder_Scatter"))

# ================================================================== thach nhu, mang da
SL = [stalactite_tpl(i) for i in range(8)]
dn = list(np.nonzero((N[:, 1] < -.55) & (C[:, 1] > grid2(floorY, C[:, 0], C[:, 2]) + 4.6))[0]); R.shuffle(dn); GA = np.zeros((0, 3))
for i in dn:
    c = C[i]; cl = noise(c[:1], c[1:2] * .2, c[2:], .33, 91)[0]
    if len(GA) > 560: break
    if R.random() > .20 + max(0, cl + .12) or (len(GA) and (np.hypot(GA[:, 0] - c[0], GA[:, 2] - c[2]) < .42).any()): continue
    Lh = min(R.choice([.5, .7, .9, 1.3, 1.9, 2.8]) * R.uniform(.8, 1.2) * (1.15 if cl > .2 else .85), c[1] - max(grid2(bodytop, c[0], c[2]), grid2(floorY, c[0], c[2]) + 2.7) - .5)
    if Lh < .3: continue
    GA = np.vstack([GA, c]); wd = (.55 + .45 * Lh) * R.uniform(.8, 1.35); tp = SL[R.randrange(8)]; P, loc = place(tp[0], rotY(R.uniform(0, 6.28)), c + np.array([0, .12, 0]), (wd, Lh, wd))
    put("Stalactites", P, tp[1], "M34_Crystal" if WET and R.random() < .08 else (MF if fl[i] or R.random() < .42 else MK), uv=boxuv(loc, tp[1], 1.6, off=(R.random(), R.random())))
ng = 0
for x, y, z, nx, nz, kind in edge_pts:
    if R.random() > .075 or not clear_prop(x, y + .4, z, .6): continue
    for _ in range(R.randint(2, 4)):
        h = R.uniform(.35, 1.35); wd = R.uniform(.7, 1.15) * (.5 + .4 * h); tp = SL[R.randrange(8)]; px, pz = x + R.uniform(-.35, .35) * abs(nz) - nx * R.uniform(-.02, .25), z + R.uniform(-.35, .35) * abs(nx) - nz * R.uniform(-.02, .25)
        P, loc = place(tp[0], np.diag([1., -1., -1.]), np.array([px, y - .08, pz]), (wd, h, wd)); put("Stalactites", P, tp[1], MF, uv=boxuv(loc, tp[1], 1.6, off=(R.random(), 0))); ng += 1
say("stalactites", len(GA), "stalagmites", ng, tris("Stalactites"))

# ================================================================== reu mach da, dia y, duong xi, co, reu treo, re
for p, M, rad, hf in moss_spots:
    if R.random() < (1 - ss(.2, 2.6, hf)) * .8 + .30 + .4 * noise(p[:1], p[1:2], p[2:], .5, 95)[0] + .1 * WET: moss(p, max(.10, rad * R.uniform(.45, 1)), R.uniform(.05, .085), np.stack([M[:, 0], M[:, 2], -M[:, 1]], 1))


def card(c, r, u, w, h, tile):
    tx, ty = tile; P = np.array([c - r * w / 2, c + r * w / 2, c + r * w / 2 + u * h, c - r * w / 2 + u * h]); t = np.array([(0, 1, 2), (0, 2, 3)])
    put("Foliage", P, t, MFO, uv=np.array([(tx + .01, ty + .01), (tx + .49, ty + .01), (tx + .49, ty + .49), (tx + .01, ty + .49)])[t])


def strands(top, r, n, w, h):
    """Reu treo: nhieu dai hep so le thay cho mot tam chu nhat."""
    for k in range(max(4, int(w / .10))):
        sw = R.uniform(.09, .17); hh = h * R.uniform(.35, 1); u0 = .52 + R.random() * .38; v1 = .985; v0 = .53 if hh > h * .6 else .62; a = R.uniform(-.7, .7); rr = r * math.cos(a) + n * math.sin(a)
        c = top + r * R.uniform(-.5, .5) * w + n * R.uniform(.0, .16) + UPV * R.uniform(-.22, .10); b = rr * R.uniform(-.06, .06) + n * R.uniform(0, .06)
        P = np.array([c - rr * sw / 2, c + rr * sw / 2, c - UPV * hh * .5 + b + rr * sw * .5, c - UPV * hh * .5 + b - rr * sw * .5, c - UPV * hh + b * .4 + rr * sw * .4, c - UPV * hh + b * .4 - rr * sw * .4]); t = np.array([(0, 1, 2), (0, 2, 3), (3, 2, 4), (3, 4, 5)]); m = (v0 + v1) / 2
        put("Foliage", P, t, MFO, uv=np.array([(u0, v1), (u0 + .085, v1), (u0 + .085, m), (u0, m), (u0 + .085, v0), (u0, v0)])[t])


R.shuffle(stone_fronts); UPV = np.array([0, 1., 0])
for p, M, w, h in stone_fronts[:int(len(stone_fronts) * .035)]:
    s = min(w, h) * R.uniform(.45, .8); a = R.uniform(0, 6.28); u = M[:, 1] * math.cos(a) - M[:, 0] * math.sin(a); card(p + M[:, 2] * .03 - u * s / 2, M[:, 0] * math.cos(a) + M[:, 1] * math.sin(a), u, s, s, (.5, 0))


def addfern(p, size, ang): v, t, uvt = fern(R, size, ang); put("Foliage", v + p, t, MFO, uv=uvt)


HF = C[:, 1] - grid2(floorY, C[:, 0], C[:, 2]); pts = np.zeros((0, 3)); nf = 0
wall = list(np.nonzero((np.abs(N[:, 1]) < .6) & (HF > .5) & (HF < 6.5))[0]); R.shuffle(wall)
for i in wall:
    c = C[i]
    if len(pts) > 190: break
    if noise(c[:1], c[1:2], c[2:], .4, 101)[0] < .12 or (len(pts) and (np.linalg.norm(pts - c, axis=1) < .75).any()) or not clear_prop(*c, .3): continue
    addfern(c + N[i] * .02, R.uniform(.30, .55) if c[1] < grid2(bodytop, c[0], c[2]) else R.uniform(.5, .95), math.atan2(N[i, 2], N[i, 0])); pts = np.vstack([pts, c])
for p, M, rad, hf in moss_spots[::9]:
    if hf > .4 and clear_prop(*p, .25): addfern(p + M[:, 2] * .03, R.uniform(.22, .38), math.atan2(M[2, 2], M[0, 2])); nf += 1
for x, y, z, nx, nz, kind in edge_pts:
    if kind != "w" or not clear_prop(x + nx * .2, y + .3, z + nz * .2, .3): continue
    q = R.random(); d = R.uniform(-.02, .28); c = np.array([x + nx * d, y - .01, z + nz * d])
    if q < .13: addfern(c, R.uniform(.38, .72), math.atan2(nz, nx)); nf += 1
    elif q < .36:
        for _ in range(2): a = R.uniform(0, 3.14); card(c + [R.uniform(-.1, .1), 0, R.uniform(-.1, .1)], np.array([math.cos(a), 0, math.sin(a)]), UPV, R.uniform(.3, .5), R.uniform(.22, .42), (0, 0))
say("ferns", len(pts) + nf)
led = list(np.nonzero((HF > 3.2) & (N[:, 1] < .15) & (N[:, 1] > -.8))[0]); R.shuffle(led); pts = np.zeros((0, 3))
for i in led:
    c = C[i]
    if len(pts) > 230: break
    if noise(c[:1], c[1:2], c[2:], .38, 111)[0] < .10 or (len(pts) and (np.linalg.norm(pts - c, axis=1) < .7).any()) or f_at(np.array([c + [0, -.9, 0] + N[i] * .25]))[0] > 0: continue
    n2 = N[i] * [1, 0, 1]; n2 = n2 / max(np.linalg.norm(n2), 1e-3); r = np.array([n2[2], 0, -n2[0]]); hgt = min(R.uniform(.7, 2), max(.5, c[1] - grid2(bodytop, c[0], c[2]) + .4))
    strands(c, r, n2, R.uniform(.5, 1.3), hgt)
    pts = np.vstack([pts, c])


def tubeuv(t, seg): return np.stack([(t % seg) / seg * .6, (t // seg) * .2], -1)


def root(p, length, r0, depth=0):
    P = [np.array(p, float)]; d = np.array([R.uniform(-.4, .4), -1, R.uniform(-.4, .4)]); s = .22; n = int(length / s)
    for k in range(n):
        d = d * .75 + np.array([R.gauss(0, .30), -.42, R.gauss(0, .30)]) * .6; d /= np.linalg.norm(d); q = (P[-1] + d * s)[None]
        for _ in range(3): q = q + grad(q) * np.clip(f_at(q) + .05, -.15, .15)[:, None]
        q = q[0]
        if q[1] < grid2(floorY, q[0], q[2]) + .02: break
        P.append(q)
        if depth < 2 and R.random() < .10: root(q, length * R.uniform(.3, .6) * (1 - k / n), r0 * (1 - k / n) * .7, depth + 1)
    # khong de re ru ngang tam nguoi giua khoang trong (chan loi di, chan tam nhin): cat ngay phia tren 2,5 m
    for k, q in enumerate(P):
        if q[1] < max(grid2(floorY, q[0], q[2] + dz) for dz in (-4.6, -3, -1.5, 0, 1.5, 3, 4.6)) + 2.5 and all(any(r[5] != 'v' and r[0] <= q[0] + dx <= r[1] and r[2] <= q[2] + dz <= r[3] for r in L['reg']) for dx, dz in ((-.9, 0), (.9, 0), (0, -.9), (0, .9))): P = P[:k]; break
    if len(P) < 4: return
    v, t = tube(P, r0 * (1 - np.linspace(0, 1, len(P)) ** 1.4 * .85), 6); put("Roots", v, t, "M34R_Root", uv=tubeuv(t, 6))


hp = list(np.nonzero((HF > 3.6) & (HF < 10) & (np.abs(N[:, 1]) < .75))[0]); R.shuffle(hp); rt_ = np.zeros((0, 3))
for i in hp:
    c = C[i]
    if len(rt_) >= 64: break
    if len(rt_) and (np.linalg.norm(rt_ - c, axis=1) < 2.6).any(): continue
    rt_ = np.vstack([rt_, c])
    for _ in range(R.randint(1, 3)): root(c + [R.uniform(-.2, .2), 0, R.uniform(-.2, .2)], R.uniform(2.5, 6), R.uniform(.035, .085))
nv = 0
for _ in range(4000):                                               # day leo vong duoi tran
    if nv >= 46: break
    a, b = C[R.choice(dn)], C[R.choice(dn)]; d = math.hypot(a[0] - b[0], a[2] - b[2])
    if not 1.2 < d < 4.6: continue
    t = np.linspace(0, 1, 13)[:, None]; P = a * (1 - t) + b * t - UPV * 4 * R.uniform(.5, 1.5) * t * (1 - t)
    if (f_at(P[2:-2]) > -.05).any() or (P[:, 1] < grid2(bodytop, P[:, 0], P[:, 2]) + .4).any(): continue
    v, q = tube(P, np.full(13, R.uniform(.014, .03)), 5); put("Roots", v, q, "M34R_Root", uv=tubeuv(q, 5)); nv += 1
    for k in (4, 6, 8):
        if R.random() < .6: strands(P[k] + UPV * .08, np.array([1., 0, 0]), np.array([0, 0, 1.]), .3, R.uniform(.4, .9))
say("roots", len(rt_), "vines", nv, "hang moss", len(pts))

# ================================================================== muoi khoi tren vach sau be lua
for fx, fy0, fz in L["fires"]:
    tri = []
    for kind in ("Cave_Karst", "Ruin_Masonry"):
        for i in {room(fz), room(fz - 2), room(fz + 2)}:
            a = A[kind][i]
            if not a.V: continue
            v = np.concatenate(a.V); t = np.concatenate(a.T); c = v[t].mean(1); m = (np.hypot(c[:, 0] - fx, c[:, 2] - fz) < 2.3) & (c[:, 1] > fy0 + .7) & (c[:, 1] < fy0 + 4.2)
            if m.any(): tri.append(v[t[m]])
    if not tri: continue
    q = np.concatenate(tri); n = np.cross(q[:, 1] - q[:, 0], q[:, 2] - q[:, 0]); n /= np.maximum(np.linalg.norm(n, axis=1, keepdims=True), 1e-9); c = q.mean(1)
    ok = (n[:, [0, 2]] * (c[:, [0, 2]] - [fx, fz])).sum(1) < 0; q, n, c = q[ok], n[ok], c[ok]
    if not len(q): continue
    nd = n[np.argmin(np.hypot(c[:, 0] - fx, c[:, 2] - fz))] * [1, 0, 1]; ax = np.array([nd[2], 0, -nd[0]]); ax /= max(np.linalg.norm(ax), 1e-6)
    uvs = np.stack([((q - [fx, 0, fz]) @ ax) / 1.9 + .5, (q[..., 1] - fy0 - .75) / 3.2], -1); ok = ((uvs > 0) & (uvs < 1)).all(2).any(1); P = (q + n[:, None] * .018)[ok].reshape(-1, 3)
    if len(P): put("Soot", P, np.arange(len(P)).reshape(-1, 3), MSO, z=fz, uv=np.clip(uvs[ok], .002, .998))

total = 0
for i, n in enumerate(names):
    c = {k: A[k][i].tris for k in A}; total += sum(c.values()); say(n, sum(c.values()), c); export(f"R_{CH.upper()}_{n}", [A[k][i].object() for k in A])
json.dump(dict(hide_cubes=sorted(hidden_cubes)), open(f"{ROOT}/SourceAssets/C3C4/Rework/{CH}_out.json", "w"))
if "--blend" in sys.argv: bpy.ops.wm.save_as_mainfile(filepath=f"{ROOT}/SourceAssets/C3C4/Blender/C34_Rework_{CH.upper()}.blend", compress=True)
say("DONE total tris", total)
