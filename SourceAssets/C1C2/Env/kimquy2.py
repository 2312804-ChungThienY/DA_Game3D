# -*- coding: utf-8 -*-
"""Tuong Rua Than Kim Quy (C1, khu 5) ban 2 theo ho so C5 muc 1: 3,8 x 2,8 x 3,2 m, de 1,1 m, 4 khoi mesh roi, mat troi 12 tia, goc o tam day de da, mat nhin -Y (Unity -Z).
Mai + de da: luoi tham so, hoa van ve thang tung diem anh 2K. Dau, co, chan, yem, duoi: dieu khac SDF roi bake.  sh run.sh kimquy2.py [draft|all]"""
import sys, os; H = os.path.dirname(os.path.abspath(__file__)).replace("\\", "/"); sys.path.insert(0, H + "/../Creatures"); sys.path.insert(0, H)
from cl import *
OUT = ROOT + "/Assets/_Project/Art/Chapter01_02/Env/KimQuy"; os.makedirs(OUT, exist_ok=True); QD = QA + "/kimquy2"; os.makedirs(QD, exist_ok=True)
N = 2048; HN = N // 2; pi = math.pi; PAT, GOLD, STONE = lin("#3F7668") * .86, lin("#C99D52") * .84, lin("#4B5752")
bpy.ops.wm.read_factory_settings(use_empty=True)
BC, HX, HL = .10, 1.05, 1.12            # tam mai (y), nua rong, nua dai
APEX = 2.10; K1 = 1.2; rho_of = lambda r: np.sin(np.clip(r, 0, 1) * K1) / math.sin(K1)
def rimz(c): return 1.335 + .265 * np.clip(c, 0, 1) ** 4 - .05 * np.clip(-c, 0, 1) ** 2      # c=1 phia dau
YS = .165
def Tb(p):
    p = np.asarray(p, float); return np.stack([p[..., 0] * 1.22, p[..., 1] * 1.10 + YS, 1.1 + (p[..., 2] - .78) * 1.585], -1)
def warp(p):
    """Than keo theo Tb; dau va ngon co giu dang, chi phong deu 1,25 lan de khong bi bop."""
    p = np.asarray(p, float); a = Tb(p); c = np.array([0, -1.45, 1.95]); b = np.array([0, -1.50 + YS, 2.86]) + 1.25 * (p - c)
    w = np.clip((-1.02 - p[..., 1]) / .30, 0, 1) * np.clip((p[..., 2] - 1.35) / .30, 0, 1); w = (w * w * (3 - 2 * w))[..., None]; return a * (1 - w) + b * w
def shell0(rho, th):
    """th = 0 phia dau (-Y), tang ve +X"""
    c, s = np.cos(th), np.sin(th); k = 1 - .05 * c; x = HX * k * rho * s; y = BC - HL * rho * c; zr = rimz(c); p = np.clip(1 - rho ** 2.15, 0, 1) ** .70; return np.stack([x, y, zr + (APEX - zr) * p], -1)

# ============================================================ luoi mai
shell = lambda rho, th: Tb(shell0(rho, th))
V, F, U = [], [], []; NS12 = 12; RSUN = .40
def A(v, u): V.append(tuple(v)); U.append(u); return len(V) - 1
duv = lambda r, th: (.25 + r * 500 / N * math.sin(th), .25 + r * 500 / N * math.cos(th) * 1.0)
SUNC = (820, 1752); suv = lambda r, th: ((SUNC[0] + r * 500 * math.sin(th)) / N, (SUNC[1] + r * 500 * math.cos(th)) / N)
off6 = (-.5, -.462, -.22, 0., .22, .462); TH = [(k + o) * 2 * pi / NS12 for k in range(NS12) for o in off6]; SEG = len(TH); GRV = np.array([1., 0, 0, 0, 0, 0] * NS12)
RR = [(.10, 0, 0), (.20, 0, 0), (.30, 0, 0), (.345, 0, 0), (.385, .000, 0), (RSUN, -.004, 0), (.43, -.016, 0), (.485, -.016, 0), (.50, .004, 1), (.52, .016, 1), (.56, .021, 1), (.60, .022, 1), (.65, .022, 1), (.69, .022, 1), (.725, .020, 1), (.755, .016, 1), (.775, .0, 1), (.79, -.016, 0), (.83, -.016, 0), (.848, .004, .6), (.87, .014, .6), (.91, .016, .6), (.95, .012, .6), (.968, .0, .6), (.985, .010, 0), (1.0, .006, 0)]
def sp_(r, j, up, gr):
    q = np.float64(rho_of(np.float64(r))); P_ = shell(q, TH[j]); e = 1e-3; a_ = shell(min(q + e, 1.), TH[j]) - shell(q - e, TH[j]); b_ = shell(q, TH[j] + e) - shell(q, TH[j] - e); n_ = np.cross(b_, a_); n_ /= np.linalg.norm(n_) + 1e-12; n_ *= np.sign(n_ @ (P_ - np.array([0, BC * 1.1 + YS, 1.9]))) or 1; return P_ + n_ * (up - .030 * gr * GRV[j])
ci = A(shell(np.float64(0), 0.), suv(0, 0)); G = []
for r, up, gr in RR:
    uvf = suv if r <= RSUN else duv; G.append([A(sp_(r, j, up, gr), uvf(r, TH[j])) for j in range(SEG)])
    if r == RSUN: G.append([A(V[G[-1][j]], duv(r, TH[j])) for j in range(SEG)])                      # duong cat: mat troi nam tren dao UV rieng
def lip(scale, dz, r): return [A(np.array(shell(np.float64(1.), t)) * [scale, 1, 1] + [0, (scale - 1) * (shell(np.float64(1.), t)[1] - BC * 1.1 - YS), dz], duv(r, t)) for t in TH]
G += [lip(1.016, -.05, 1.018), lip(.985, -.115, 1.022), lip(.80, -.07, 1.0)]
for j in range(SEG): F.append((ci, G[0][(j + 1) % SEG], G[0][j]))
for a, b in zip(G[:-1], G[1:]):
    if V[a[0]] == V[b[0]]: continue
    for j in range(SEG): q = (j + 1) % SEG; F.append((a[j], a[q], b[q], b[j]))
SH = (np.array(V), [f[::-1] for f in F], np.array(U))

# ============================================================ de da 3 cap
rg = random.Random(5); V, F, U = [], [], []; HY = 1.9; HXB = 1.4; LN0 = 3.8
ROW = dict(base=(1024, 64), top=(1088, 64), long=(1152, 150), short=(1302, 150), face=(1452, 596))
def slab(hx, hy, z0, z1, bev, row, jit, face=True, n=(5, 7)):
    global F; P = []
    for a, b, m in (((-hx, -hy), (hx, -hy), n[0]), ((hx, -hy), (hx, hy), n[1]), ((hx, hy), (-hx, hy), n[0]), ((-hx, hy), (-hx, -hy), n[1])):
        L = math.hypot(b[0] - a[0], b[1] - a[1]); s = [(a[0] + (b[0] - a[0]) * t / m, a[1] + (b[1] - a[1]) * t / m, L * t / m) for t in range(m + 1)]; P.append((s, (np.array(b) - a) / L))
    key = {}
    def off(x, y, k):
        q = (round(x, 3), round(y, 3), k)
        if q not in key: key[q] = (1 - abs(rg.gauss(0, jit)) / hx, -abs(rg.gauss(0, jit * .5)))
        return key[q]
    r0, h = ROW[row]; top = []; bot = []
    for s, d in P:
        C = []
        for x, y, l in s:
            o = off(x, y, 1); ix, iy = x * o[0], y * o[0]; c = []
            for X, Y, z, v in ((x, y, z0, 0), (ix, iy, z1 - bev + o[1], .86), (ix * (1 - bev / hx), iy * (1 - bev / hy), z1, 1)): c.append(A((X, Y, z), (np.clip(l / LN0, 0, 1) * .4995 + .0002, (r0 + 1 + v * (h - 2)) / N)))
            C.append(c)
        for a, b in zip(C[:-1], C[1:]): F += [(a[0], b[0], b[1], a[1]), (a[1], b[1], b[2], a[2])]
        top += [V[c[2]] for c in C[:-1]]; bot += [V[c[0]] for c in C[:-1]]
    if face:
        r0, h = ROW["face"]; fu = lambda p: ((2 + (p[1] + HY) / (2 * HY) * 604) / N, (r0 + 2 + (p[0] + HXB) / (2 * HXB) * (h - 4)) / N); t = [A(p, fu(p)) for p in top]; inn = [A((p[0] * .5, p[1] * .5, p[2]), fu((p[0] * .5, p[1] * .5))) for p in top]; m = len(t)
        for i in range(m): F.append((t[i], t[(i + 1) % m], inn[(i + 1) % m], inn[i]))
        F.append(tuple(inn)); F.append(tuple([A(p, fu(p)) for p in bot][::-1]))
slab(HXB, HY, 0, .20, .03, "base", .010, True, (8, 10)); slab(1.325, 1.825, .20, .325, .03, "base", .006, True, (8, 10))
PW, PL = 1.24, 1.74
for s, (a, b, row) in enumerate((((-PW, -PL), (PW, -PL), "short"), ((PW, -PL), (PW, PL), "long"), ((PW, PL), (-PW, PL), "short"), ((-PW, PL), (-PW, -PL), "long"))):
    r0, h = ROW[row]; w = (2 * PW if row == "short" else 2 * PL) / (2 * PL) * .4995; F.append(tuple(A((p[0], p[1], z), (u * w + .0002, (r0 + 1 + v * (h - 2)) / N)) for p, z, u, v in ((a, .325, 0, 0), (b, .325, 1, 0), (b, .79, 1, 1), (a, .79, 0, 1)))); rt, ht = ROW['top']; F.append(tuple(A((p[0], p[1], z), (u * w + .0002, (rt + 4 + v * 14) / N)) for p, z, u, v in ((a, .79, 0, 0), (b, .79, 1, 0), (b, .915, 1, 1), (a, .915, 0, 1))))
def petals(x0, y0, dx, dy, L, n):                                        # hang canh sen ngua do mat de: khoi that
    r0, h = ROW["top"]; w = L / n; o = np.array([dy, -dx])
    for i in range(n):
        c = np.array([x0, y0]) + np.array([dx, dy]) * (i + .5) * w; P_ = []
        for t, z, out in ((-.49, .915, .075), (-.47, .85, .075), (-.30, .79, .050), (0, .755, .025), (.30, .79, .050), (.47, .85, .075), (.49, .915, .075)): P_.append(A((c[0] + dx * t * w + o[0] * out, c[1] + dy * t * w + o[1] * out, z), ((.1 + .3 * (t + .5) + .02 * i) % .45, (r0 + 6 + (z - .755) / .16 * 48) / N)))
        m_ = [A((c[0] + dx * t * w + o[0] * .112, c[1] + dy * t * w + o[1] * .112, z), ((.1 + .3 * (t + .5) + .02 * i) % .45, (r0 + 6 + (z - .755) / .16 * 48) / N)) for t, z in ((-.22, .905), (0, .838), (.22, .905))]
        for q in ((0, 1, 7), (1, 2, 8), (1, 8, 7), (2, 3, 8), (3, 4, 8), (4, 5, 8), (5, 9, 8), (5, 6, 9), (7, 8, 9), (0, 7, 9), (0, 9, 6)): F.append(tuple((P_ + m_)[k] for k in q))
for x0, y0, dx, dy, L, n in ((-PW, -PL, 1, 0, 2 * PW, 9), (PW, -PL, 0, 1, 2 * PL, 12), (PW, PL, -1, 0, 2 * PW, 9), (-PW, PL, 0, -1, 2 * PL, 12)): petals(x0, y0, dx, dy, L, n)
slab(1.365, 1.865, .905, 1.10, .035, "top", .010, True, (10, 13))
PD = (np.array(V), F, np.array(U))
def mk(name, D):
    me = bpy.data.meshes.new(name); me.from_pydata([tuple(map(float, v)) for v in D[0]], [], D[1]); uv = me.uv_layers.new(name="UVMap")
    for f in me.polygons:
        for l in f.loop_indices: uv.data[l].uv = D[2][me.loops[l].vertex_index]
    ob = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(ob); return ob
osh, opd = mk("mai", SH), mk("de", PD); osh.data.polygons.foreach_set("use_smooth", np.ones(len(osh.data.polygons), bool))
for o in (osh, opd):                     # UV mai: v=0 la mep duoi anh -> dau huong len; kiem phap tuyen huong ra
    c = np.array([0, .2, 1.9 if o is osh else .5]); print("[NORMAL]", o.name, np.mean([(np.array(f.center) - c) @ np.array(f.normal) > 0 for f in o.data.polygons]))

# ============================================================ than, dau, chan (SDF)
s = Sculpt((-1.14, -1.95, .76), (1.14, 1.56, 2.26), .016 if DRAFT else .0125)
L_ = dict(bone="r")
s.ell((0, .10, 1.17), (.84, 1.00, .245), k=.04, mat="plas", bone="r")                                                             # yem bung
s.ell((0, .12, 1.36), (.88, .98, .22), k=.05, mat="skin", bone="r")
NK = [(0, -.55, 1.22), (0, -.86, 1.27), (0, -1.10, 1.46), (0, -1.27, 1.71), (0, -1.38, 1.90)]; s.chain(NK, [.40, .335, .285, .245, .225], k=.06, mat="skin", bone="r")
s.ell((0, -1.47, 1.985), (.272, .29, .200), (12, 0, 0), k=.05, mat="skin", bone="r"); s.ell((0, -1.665, 1.945), (.200, .180, .145), (14, 0, 0), k=.05, mat="skin", bone="r")
s.chain([(0, -1.46, 2.085), (0, -1.65, 2.035), (0, -1.79, 1.970), (0, -1.825, 1.915), (0, -1.815, 1.862)], [.10, .090, .060, .042, .020], k=.045, mat="skin", bone="r", sq=(0, 1.25))      # song mui -> mo
s.chain([(.195, -1.38, 1.80), (.155, -1.57, 1.805), (.07, -1.72, 1.82), (0, -1.75, 1.825)], [.075, .072, .060, .052], k=.03, mat="skin", bone="r", mir=True)                               # ham duoi
s.fine = True
s.chain([(.272, -1.42, 1.900), (.222, -1.58, 1.868), (.130, -1.72, 1.892), (.05, -1.805, 1.878), (0, -1.825, 1.866)], [.008, .010, .010, .009, .009], k=.012, mat="line", bone="r", mir=True, op=-1)     # mieng
s.chain([(.250, -1.42, 1.925), (.212, -1.58, 1.900), (.120, -1.735, 1.925), (.05, -1.830, 1.905)], [.014, .018, .018, .012], k=.014, mat="lip", bone="r", mir=True)
s.fine = False
s.ell((.205, -1.575, 2.020), (.080, .096, .076), (0, 0, -16), k=.020, mat="skin", bone="r", mir=True); s.ell((.236, -1.590, 2.018), (.048, .066, .050), (0, 0, -18), k=.004, mat="eye", bone="r", mir=True)
s.fine = True; s.chain([(.274, -1.505, 2.006), (.288, -1.560, 2.052), (.270, -1.635, 2.062), (.228, -1.690, 2.030)], [.010, .017, .016, .009], k=.010, mat="lip", bone="r", mir=True); s.chain([(.274, -1.525, 2.004), (.284, -1.590, 1.978), (.254, -1.660, 1.985)], [.008, .011, .008], k=.008, mat="lip", bone="r", mir=True); s.fine = False
s.chain([(.210, -1.44, 2.060), (.214, -1.56, 2.088), (.168, -1.67, 2.066), (.11, -1.74, 2.015)], [.030, .032, .026, .014], k=.035, mat="skin", bone="r", mir=True)                                # cung may
s.fine = True; s.ell((.050, -1.822, 1.965), (.012, .014, .009), k=.005, mat="line", bone="r", mir=True, op=-1); s.fine = False
# chan truoc / sau
s.ell((.58, -.50, 1.20), (.25, .26, .20), k=.05, mat="skin", bone="r", mir=True); s.chain([(.60, -.56, 1.20), (.755, -.78, 1.14), (.775, -.84, .99), (.765, -.87, .86)], [.20, .205, .175, .165], k=.04, mat="skin", bone="r", mir=True)
s.ell((.775, -.93, .845), (.185, .215, .095), k=.04, mat="skin", bone="r", mir=True)
s.chain([(.54, .70, 1.20), (.70, .86, 1.09), (.755, .95, .96), (.765, .95, .86)], [.23, .205, .165, .155], k=.04, mat="skin", bone="r", mir=True); s.ell((.785, .93, .84), (.18, .20, .088), k=.04, mat="skin", bone="r", mir=True)
for j, (x, y) in enumerate(((-.135, -.150), (-.048, -.185), (.048, -.185), (.135, -.140))):
    for cx, cy, sc in ((.775, -.93, 1.), (.79, .93, .92)):
        q = np.array([cx + x * sc, cy + y * sc]); d = np.array([x * .9, -.17]); d /= np.linalg.norm(d); e = q + d * .095 * sc; s.ell((q[0], q[1], .842), (.050, .066, .054), k=.014, mat="skin", bone="r", mir=True); s.chain([(q[0] + d[0] * .03, q[1] + d[1] * .03, .862), (e[0], e[1], .848), (e[0] + d[0] * .045, e[1] + d[1] * .045, .798)], [.036, .027, .005], k=.005, mat="claw", bone="r", mir=True)
s.chain([(0, .98, 1.20), (0, 1.20, 1.13), (.01, 1.36, 1.13), (.015, 1.46, 1.21), (.015, 1.495, 1.31)], [.16, .115, .075, .040, .008], k=.05, mat="skin", bone="r")
def under(X, Y, Z):        # bo phan than nam trong long mai
    x, y = X / HX, (Y - BC) / HL; rho = np.sqrt(x * x + y * y); c = -y / np.maximum(rho, 1e-3); zr = rimz(c); z = zr + (APEX - zr) * np.clip(1 - np.clip(rho, 0, 1) ** 2.15, 0, 1) ** .7; return np.maximum((z - .085 - Z) * .7, (rho - 1.03) * 1.0).astype(F32)
s._add(under, (-1.1, -1.1, 1.2), (1.1, 1.3, 2.26), .012, None, "r", -1); s._add(lambda X, Y, Z: (Z - .78 + 0 * X + 0 * Y).astype(F32), (-1.14, -1.95, .70), (1.14, 1.56, .78), .002, None, "r", -1)

bibz = lambda y: np.interp(y, [-1.50, -1.28, -1.10, -.80], [1.80, 1.62, 1.40, 1.12])
def zones(P):
    x, y, z = P[:, 0], P[:, 1], P[:, 2]; ax = np.abs(x); nk = np.array(NK); t = np.clip((y - nk[0, 1]) / (nk[-1, 1] - nk[0, 1]), 0, 1); cz = np.interp(y, nk[::-1, 1], nk[::-1, 2]); wb = np.interp(y, [-1.48, -1.25, -1.0, -.75], [.11, .135, .20, .27]); bib = (ax < wb) & (z < cz - .02) & (y < -.62) & (y > -1.52) & (z > 99)
    leg = (ax > .46) & (z < 1.36) & ((y < -.45) | (y > .6)); return ax, bib, leg, wb
def bibu(P): return (P[:, 1] * -.62 + P[:, 2] * .78) / .085                        # toa do doc yem co: tam ngang
def disp(x, y, z):
    P = np.stack([x, y, z], 1); ax, bib, leg, wb = zones(P); o = np.zeros(len(x)); c1, c2, v = cells(x, y, z, 19.0, 7); sc = np.clip((c2 - c1) / .40, 0, 1); hd = (y < -1.33) & (z > 1.78)
    amp = np.where(leg & (z > .90), .010, np.where(hd, .0022, np.where((y < -.62) & (z > 1.0), .0065, .0045))); ok = ~bib & ~((ax > .12) & (np.abs(y + 1.59) < .12) & (z > 1.97)); o += ok * amp * (1 - sc) ** 1.2
    u = bibu(P); w = np.abs((u % 1) - .5) * 2; o += bib * .013 * np.clip((w - .80) / .2, 0, 1) + (np.abs(ax - wb) < .012) * (y < -.62) * (y > -1.5) * (z < 1.8) * (z > 99) * (np.abs(x) < .3) * .006 * (bib | 1)
    pl = (z < 1.17) & ~leg & (y > -.85) & (y < 1.06); a, b = np.abs(((x + .0) / .42 + .5) % 1 - .5) * .42, np.abs(((y - .1) / .36 + .5) % 1 - .5) * .36; o += pl * .012 * np.clip(1 - np.minimum(a, b) / .016, 0, 1)
    return o - .0022 * noise(x, y, z, 9, 4) - .004 * noise(x, y, z, 3, 5)
s.displace(disp); hi = s.mesh(); print("[HI]", len(hi.data.polygons), flush=True)
LOW = 3100; lo = low(hi, LOW * 6, "than"); vv = verts(lo); w = np.full(len(vv), .34); w[(vv[:, 1] < -1.25) & (vv[:, 2] > 1.70)] = .80; w[(np.abs(vv[:, 0]) > .5) & (vv[:, 2] < 1.3)] = .50; w[(vv[:, 2] < .95) & (np.abs(vv[:, 0]) > .5)] = .66; w[(np.abs(vv[:, 0]) < .55) & (np.abs(vv[:, 1]) < .85)] = .30; w[(np.abs(vv[:, 1] + 1.60) < .13) & (np.abs(vv[:, 2] - 2.02) < .09) & (np.abs(vv[:, 0]) > .14)] = .80
g = lo.vertex_groups.new(name="w")
for i, q in enumerate(w): g.add([i], float(q), 'REPLACE')
bpy.context.view_layer.objects.active = lo
for _ in range(14):
    n = len(lo.data.polygons)
    if n <= LOW + 4: break
    m = lo.modifiers.new("d", "DECIMATE"); m.ratio = max(LOW / n, .72); m.vertex_group = "w"; m.vertex_group_factor = .55; m.invert_vertex_group = True; m.use_symmetry = True; m.symmetry_axis = 'X'; bpy.ops.object.modifier_apply(modifier="d")
lo.vertex_groups.clear(); print("[LOW]", LOW, len(lo.data.polygons), flush=True)
# mau theo dinh luoi cao
P = verts(hi); D = s.dist(P); ms = [p.mat for p in s.P]; best = D.argmin(0); mt = np.array([m or "skin" for m in ms])[best]; ax, bib, leg, wb = zones(P); cv = s.convex(P, 3); x, y, z = P.T
n1, n2, n3 = noise(x, y, z, 3, 11), noise(x, y, z, 11, 12), noise(x, y, z, 30, 13); C = np.repeat(PAT[None], len(P), 0) * (1 + .22 * n1 + .16 * n2 + .08 * n3)[:, None]; M = np.full(len(P), .20); R = np.full(len(P), .35)
def mixc(w, col): global C; w = np.clip(w, 0, 1)[:, None]; C = C * (1 - w) + np.asarray(col) * w
mixc(np.clip(n1 * 1.2 + .5 * n2 - .35, 0, .5), lin("#6FA08A")); mixc(np.clip(-n1 * 1.3 - .35 + .3 * n2, 0, .6), lin("#24483F"))
c1, c2, v = cells(x, y, z, 19.0, 7); sc = np.clip((c2 - c1) / .30, 0, 1); sk = ((leg & (z > .90) | (y < -.62) & (y > -1.40) & (z > 1.0)) & (mt == "skin")); C[sk] *= (.46 + .60 * sc[sk] + .16 * (v[sk] - .5))[:, None]; mixc(sk * np.clip(sc - .75, 0, .25) * 1.0 * (v > .55), lin("#8FAE94"))
u = bibu(P); w = np.abs((u % 1) - .5) * 2; g = bib * 1.; mixc(g * .86, GOLD * .78); C *= (1 - .62 * bib * np.clip((w - .72) / .28, 0, 1))[:, None]; mixc(bib * np.clip(.5 - w, 0, .5) * .7, lin("#E6C27C"))
pl = (z < 1.20) & ~leg & (y > -.85) & (y < 1.06) & (mt != "claw"); mixc(pl * .72, GOLD * .62); a, b = np.abs((x / .42 + .5) % 1 - .5) * .42, np.abs(((y - .1) / .36 + .5) % 1 - .5) * .36; C *= (1 - .6 * pl * np.clip(1 - np.minimum(a, b) / .022, 0, 1))[:, None]
for k, w_, col in (("claw", .95, GOLD), ("lip", .42, GOLD), ("ear", .30, GOLD), ("eye", .9, lin("#D8B46A"))): mixc((mt == k) * w_, col)
hl = np.clip(cv * 1.9 - .10, 0, .62) * (1 - bib); mixc(hl * ((y < -1.2) * .8 + .35), lin("#B99A5C")); C *= (1 - np.clip(-cv * 1.5 - .05, 0, .55))[:, None]
hd = (mt == "line") | ((mt == "lip") & (cv < -.25)); C[hd] *= .35
# dong tu: mat dong vang, con nguoi toi
ec = np.array([.262, -1.625, 2.018]); e1 = (np.abs(x) - .236) * .37 + (y + 1.590) * .93; q = np.hypot(e1 * 1.1, (z - 2.020) * .95); pu = (mt == "eye") & (q < .021); sc_ = (mt == "eye") & (q < .026); C[sc_] *= .55; C[pu] = lin("#1C2A22")
GW = np.clip((bib | pl) * .6 + (mt == "claw") * 1. + (mt == "lip") * .5, 0, 1); M += .65 * GW; R += .20 * GW + .08 * np.clip(cv, 0, 1); C = np.clip(C, 0.003, 1); MASK = np.stack([M, R, np.zeros(len(P))], 1); GL = np.zeros((len(P), 3)); GL[(mt == "eye") & ~pu] = lin("#F2B84B") * .55

for o_ in (hi, lo): o_.data.vertices.foreach_set("co", warp(verts(o_)).astype(F32).ravel()); o_.data.update()
bpy.ops.object.select_all(action='DESELECT'); lo.select_set(True); bpy.context.view_layer.objects.active = lo
attr(hi, "Col", C); attr(hi, "Mask", MASK); attr(hi, "Glow", GL)
unwrap(lo, 62, .003); uvl = lo.data.uv_layers[0]; uvl.name = "UVMap"; a = np.empty(len(lo.data.loops) * 2, F32); uvl.data.foreach_get("uv", a); a = a.reshape(-1, 2); a -= a.min(0); a /= a.max(0); a[:, 0] = .503 + a[:, 0] * .495; a[:, 1] = .002 + a[:, 1] * .996; uvl.data.foreach_set("uv", a.ravel())
B = bake(hi, lo, "than", N, .045, ao=False); bpy.data.objects.remove(hi)

# ============================================================ ve hoa van mai
yy, xx = np.mgrid[0:HN, 0:HN].astype(F32); px, py = (xx + .5 - 512) / 500, (yy + .5 - 512) / 500; r = np.hypot(px, py); th = np.arctan2(px, py); rho = rho_of(r); rho = np.where(r > 1, 1 + (r - 1), rho)
W3 = shell(np.clip(rho, 0, 1), th); wx, wy, wz = W3[..., 0], W3[..., 1], W3[..., 2]; rs = np.linspace(0, 1, 400); arc = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(shell(rs, np.full(400, pi / 2)), axis=0), axis=1))]); arc /= 1.28; mr = np.interp(rho, rs, arc); m_at = lambda q: float(np.interp(q, rs, arc)); Rm = 1.07 * rho
h = np.zeros((HN, HN), F32); g = np.zeros((HN, HN), F32); dark = np.zeros((HN, HN), F32)           # cao (m), do vang, ranh toi
edge = lambda d, w: np.clip(.5 - d / w, 0, 1)                                                    # d<0 ben trong
def put(d, up, gold=1., soft=.004):
    global h, g, dark; m = edge(d, soft); h = h * (1 - m) + (h + up) * m; g = np.maximum(g, m * gold); dark = np.maximum(dark, (edge(np.abs(d) - .0035, .005)) * .8)
def ring(q, w, up=.006, gold=1.): put(np.abs(mr - m_at(q)) - w, up, gold)
def seg(X, Y, pts):
    d = np.full(X.shape, 9., F32)
    for a, b in zip(pts[:-1], pts[1:]):
        a, b = np.array(a, float), np.array(b, float); e = b - a; t = np.clip(((X - a[0]) * e[0] + (Y - a[1]) * e[1]) / max(e @ e, 1e-12), 0, 1); d = np.minimum(d, np.hypot(X - a[0] - e[0] * t, Y - a[1] - e[1] * t))
    return d
def poly(X, Y, pts):
    d = seg(X, Y, pts + pts[:1]); ins = np.zeros(X.shape, bool)
    for a, b in zip(pts, pts[1:] + pts[:1]):
        c = (a[1] > Y) != (b[1] > Y); ins ^= c & (X < (b[0] - a[0]) * (Y - a[1]) / ((b[1] - a[1]) or 1e-9) + a[0])
    return np.where(ins, -d, d)
def sect(n, off=0.): k = np.floor(th / (2 * pi) * n + off + .5); return th - (k - off) * 2 * pi / n, k.astype(int) % n
# 1) mat troi 12 tia
R0, R1 = m_at(.150), m_at(.375); put(mr - R0, .012); a, _ = sect(12); half = np.clip((R1 - mr) / (R1 - R0), 0, 1) * R0 * math.tan(pi / 12) * 1.12; put(np.maximum(np.abs(np.sin(a)) * mr - half, np.maximum(mr - R1, R0 * .9 - mr)), .012)
ring(.395, .0085); ring(.418, .004)
# 2) rang cua + cham tron
a, _ = sect(60); c0, c1_ = m_at(.432), m_at(.462); t = (mr - c0) / (c1_ - c0); put(np.maximum(np.abs(a) * Rm - (1 - t) * .020, np.maximum(c0 - mr, mr - c1_)), .005, .9); ring(.474, .0065)
# 3) 12 vay thang co chim lac
S0, S1 = m_at(.50), m_at(.775); a, k = sect(12, 0.); X = a * Rm; Y = mr - (S0 + S1) / 2; hh = (S1 - S0) / 2; hw = np.tan(pi / 12) * Rm * 1.0; e = np.maximum(np.abs(X) - hw + .020, np.abs(Y) - hh + .006); band = (mr > S0 - .02) & (mr < S1 + .02)
e = np.where(band, e, 9.); h += .020 * ss(.0, -.06, e); d1 = np.where(band, np.abs(e + .022) - .0085, 9); put(d1, .007); put(np.where(band, np.abs(e + .046) - .0038, 9), .004, .75)
from mathutils.geometry import tessellate_polygon
BIRD = [(-1.0, .02), (-.62, .10), (-.50, .20), (-.36, .27), (-.20, .16), (-.02, .16), (.10, .62), (.34, .74), (.26, .18), (.46, .10), (1.0, .20), (.96, .02), (1.0, -.12), (.44, -.10), (.22, -.16), (.16, -.34), (.06, -.17), (-.16, -.12), (-.34, .02), (-.52, .04)]
bs = .118; BX, BY = X / bs, -(Y + .010) / bs * -1; BX, BY = X / bs, (-Y) / bs + .18; bz = band & (np.abs(BX) < 1.15) & (np.abs(BY) < 1.0); d = np.full(h.shape, 9., F32); d[bz] = poly(BX[bz], BY[bz], BIRD) * bs; put(d, .011)
for q in ([(.12, .24), (.27, .62)], [(.5, .02), (.95, .06)], [(-.18, .02), (.14, .04)]): dd = np.full(h.shape, 9., F32); dd[bz] = seg(BX[bz], BY[bz], q) * bs; dark = np.maximum(dark, edge(dd - .004, .004) * .9); h -= edge(dd - .004, .004) * .006
ring(.785, .0085)
# 4) song nuoc chu S
W0, W1 = m_at(.795), m_at(.825); cy = (W0 + W1) / 2; a, _ = sect(60); X = a * Rm; q = X / (2 * pi * Rm / 60) ; put(np.where((mr > W0) & (mr < W1), np.abs(mr - cy - .0105 * np.sin(q * 2 * pi)) - .0042, 9), .005, .9); ring(.833, .007)
# 5) hoi van 30 o
K0, K1_ = m_at(.848), m_at(.968); a, k = sect(36); X, Y = a * Rm, mr - (K0 + K1_) / 2; hh = (K1_ - K0) / 2; hw = pi / 36 * Rm; band = (mr > K0) & (mr < K1_); u_, v_ = X / (hw - .010), Y / (hh - .004); e = np.maximum(np.abs(X) - hw + .006, np.abs(Y) - hh); h += band * .014 * ss(0, -.03, e)
FR = [(-.82, -.82), (-.82, .82), (.82, .82), (.82, -.46), (-.40, -.46), (-.40, .42), (.42, .42), (.42, -.06), (.02, -.06)]; d = np.full(h.shape, 9., F32); d[band] = seg(np.where(k % 2, -u_, u_)[band], v_[band], FR) * float(hh) - .0075; put(d, .007, .85)
ring(.978, .010, .008); put(m_at(1.) - .012 - mr, .004)
# mau mai
n1, n2, n3, n4 = [noise(wx.ravel(), wy.ravel(), wz.ravel(), f, sd).reshape(h.shape) for f, sd in ((2.6, 21), (9, 22), (30, 23), (70, 24))]
def colour(h, g, dark, base):
    C = base * (1 + .20 * n1 + .16 * n2 + .10 * n3)[..., None]; mx = lambda C, w, c: C * (1 - np.clip(w, 0, 1)[..., None]) + c * np.clip(w, 0, 1)[..., None]
    C = mx(C, np.clip(n1 * 1.1 + .6 * n2 - .30, 0, .55), lin("#74A892")); C = mx(C, np.clip(-n1 - .6 * n3 - .30, 0, .6), lin("#25493F")); C = mx(C, np.clip(n2 * 1.1 + .7 * n3 - .60, 0, .6) * (g < .5), lin("#7A6038")); C = mx(C, np.clip(n3 * .9 + n2 * .5 - .25, 0, .35), lin("#2C5348"))
    wear = np.clip(.97 - np.clip(n2 * 1.1 + n3 * .9 - .38, 0, .7), 0, 1); Gd = GOLD * (1 + .16 * n2 + .14 * n3)[..., None]; C = mx(C, g * wear, Gd); C = C * (1 - .62 * np.clip(dark * (1 - g * .8), 0, 1))[..., None]; return np.clip(C, .003, 1)
CS = colour(h, g, dark, PAT); CS[r > .30] *= 1; MS = np.stack([.20 + .65 * g, .0 * g, .35 + .20 * g - .10 * np.clip(n2, 0, 1)], -1); EM = lin("#F2B84B") * (.10 * g * (mr < R1 + .002))[..., None]; HS = h - .0012 * n3 - .0022 * n2
def nrm(H, pxm): gy, gx = np.gradient(H, pxm[0], pxm[1]); n = np.stack([-gx, -gy, np.ones_like(H)], -1); return n / np.linalg.norm(n, axis=-1, keepdims=True) * .5 + .5
NS = nrm(HS, (m_at(1.) / 500 * 1.1,) * 2)

# ============================================================ ve de da
def stone(X, Y, Z, moss, dirt):
    f = lambda q, sd: noise(X.ravel(), Y.ravel(), Z.ravel(), q, sd).reshape(X.shape); a, b, c, d = f(2.2, 31), f(7, 32), f(24, 33), f(60, 34); c1, c2, v = cells(X.ravel(), Y.ravel(), Z.ravel(), 1.9, 9); cr = (np.clip(1 - (c2 - c1).reshape(X.shape) / .016, 0, 1)) * np.clip((a + .4 * b - .18) * 5, 0, 1) * (np.abs(dirt).max() == 0); C = lin("#5E6A65") * (1 + .16 * a + .16 * b + .14 * c + .08 * d)[..., None]
    w = np.clip(.42 + .5 * a - .2 * b, 0, .8)[..., None]; C = C * (1 - w) + STONE * 1.15 * w; C *= (1 - .55 * cr)[..., None]; C *= (1 - .5 * np.clip(dirt, 0, 1))[..., None]; m = ss(.30, .62, b * .55 + a * .45 + c * .15 + moss); mc = (lin("#3D5E3A") * .95 * (1 + .5 * c + .3 * d)[..., None]); C = C * (1 - m[..., None] * .88) + mc * m[..., None] * .88
    return np.clip(C, .003, 1), -.006 * cr + .0022 * c + .0035 * b + .007 * m + .0012 * d, m
AT = {}; 
def strip(row, L, Hh, draw=None, seed=0):
    r0, hp = ROW[row]; Y, X = np.mgrid[0:hp, 0:HN].astype(F32); X = (X + .5) / HN * L; Y = (Y + .5) / hp * Hh; h0 = np.zeros_like(X); dirt = np.zeros_like(X)
    if draw: h0, dirt = draw(X, Y, L, Hh)
    C, hs, m = stone(X, np.full_like(X, seed * 3.3), Y, (.10 if row == "base" else -.02 if row == "top" else -.30) - .5 * (Y / Hh - .4) * (row == "base") - (0.1 if draw else 0), dirt); AT[row] = (C, nrm(h0 + hs, (Hh / hp, L / HN)), m)
def sp(cx, cy, R, turns, start, hand, tail=None, n=34):
    P = [(cx + R * (1 - .86 * i / (n - 1)) * math.cos(math.radians(start) + hand * turns * 2 * pi * i / (n - 1)), cy + R * (1 - .86 * i / (n - 1)) * math.sin(math.radians(start) + hand * turns * 2 * pi * i / (n - 1))) for i in range(n)]; return (list(map(tuple, spline(np.array(tail + [P[0]]), 10)))[:-1] if tail else []) + P
def carve(X, Y, L, Hh):
    """khung triet cap, goc gap vuong; song nuoc co: may cuon + song lop"""
    fr = .075; gx = np.minimum(X, L - X) - fr - .05; gy = np.minimum(Y, Hh - Y) - fr; e = np.minimum(gx, gy); h0 = -.022 * ss(-.004, .010, e); dirt = .35 * ss(.0, .014, e); ln = np.abs(e - .020); h0 += .009 * edge(ln - .0045, .005)
    ins = e > .026; xc, yc = L / 2, Hh / 2; pw, ph = L / 2 - fr - .08, Hh / 2 - fr - .028; U, V_ = np.abs(X - xc), Y - (yc - ph); top = 2 * ph; LN = []
    nw = 4 if L > 2.5 else 3; step = pw / nw                                               # cac cum song doi xung hai ben
    c_ = (0, top * .56)
    for k_ in (2, 1, 0):                                                   # bong sen no: canh giua va hai doi canh ben
        for e_ in ((-1, 1) if k_ else (1,)):
            an = math.radians(90 - e_ * k_ * 34); ln_ = top * (.50 - .05 * k_); wd = top * .115; bx, by = e_ * k_ * top * .030, top * .30; ax_, ay_ = math.cos(an), math.sin(an)
            for side in (-1, 1): LN.append(([(bx + ax_ * ln_ * t + -ay_ * side * wd * math.sin(pi * t ** .85), by + ay_ * ln_ * t + ax_ * side * wd * math.sin(pi * t ** .85)) for t in np.linspace(0, 1, 14)], .0115))
    LN.append(([(top * q_, top * (.24 + .10 * abs(q_) ** 1.5)) for q_ in np.linspace(-.46, .46, 14)], .0125)); LN.append(([(top * q_, top * .155) for q_ in np.linspace(-.34, .34, 10)], .0115))
    for i, (x_, y_, R_) in enumerate(((.60, .56, .13), (.50, .84, .10))): LN.append((sp(top * x_, top * y_, top * R_, 1.1, 150 - i * 40, -1), .012))                 # tui may hai ben vong tron
    x1 = top * .78; step = (pw - x1) / nw
    for j in range(nw):
        x0 = x1 + step * (j + .62); R = top * (.275 if j % 2 == 0 else .225); y0 = top * (.62 if j % 2 == 0 else .55)                                                      # song cuon: than song vuot len, ngon cuon vao
        LN.append((sp(x0, y0, R, 1.5, 180, -1, [(x0 - step * .92, top * .14), (x0 - step * .62, top * .15), (x0 - R * 1.25, top * .34)]), .0150)); LN.append(([(x0 - step * .55, top * .05), (x0 - R * .55, top * .15), (x0 + R * .10, top * .25), (x0 + R * 1.05, top * .20), (x0 + step * .55, top * .07)], .0125))
        LN.append((sp(x0 + step * .46, top * .80, top * .095, 1.0, 180, -1, [(x0 + step * .20, top * .93), (x0 + step * .30, top * .90)]), .0105))
    H2 = np.zeros_like(X); box = ins
    for pts, w in LN:
        if len(pts) < 8: pts = list(map(tuple, spline(np.array(pts), 22)))
        d = np.full(X.shape, 9., F32); d[box] = seg(U[box], V_[box], pts); n_ = .020 * np.sqrt(np.clip(1 - (d / (w * 1.15)) ** 2, 0, 1)); H2 = np.where(d < w * 1.7, np.maximum(n_, H2 * np.clip((w * 1.7 - d) / -w, 0, 1) if False else n_), H2); dirt = np.where(d < w * 1.15, .12, np.maximum(dirt, .9 * np.exp(-((d - w * 1.5) / (w * .5)) ** 2) * ins))
    d = np.abs(V_ - top * (.035 + .02 * np.sin(U / step * 2 * pi))); H2 = np.where(ins & (H2 < .002), .012 * np.sqrt(np.clip(1 - (d / .011) ** 2, 0, 1)), H2)
    q = np.maximum(np.abs(gx + .022), 0); cor = (np.minimum(X, L - X) < .10); h0 += -.008 * edge(np.abs(np.minimum(X, L - X) - .055) - .004, .005) * (np.minimum(Y, Hh - Y) > .05); return h0 + H2, dirt
strip("base", 3.8, .22, seed=1); strip("top", 3.8, .22, seed=2); strip("long", 3.48, .465, carve, 3)
r0, hp = ROW["short"]; Y, X = np.mgrid[0:hp, 0:HN].astype(F32); X = (X + .5) / HN * 3.48; Y = (Y + .5) / hp * .465; hh0, dd0 = carve(np.clip(X, 0, 2.48), Y, 2.48, .465); C, hs, m = stone(X, np.full_like(X, 13.), Y, np.full_like(X, -.40), dd0); AT["short"] = (C, nrm(hh0 + hs, (.465 / hp, 3.48 / HN)), m)
r0, hp = ROW["face"]; X, Y = np.mgrid[0:hp, 0:HN].astype(F32); X = (X + .5) / hp * 2 * HXB - HXB; Y = (Y + .5) / 608 * 2 * HY - HY; ed = np.minimum(1.365 - np.abs(X), 1.865 - np.abs(Y)); C, hs, m = stone(X, Y, np.zeros_like(X), -.10 + .16 * ss(.25, .02, ed), np.zeros_like(X)); AT["face"] = (C, nrm(hs, (2 * HXB / hp, 2 * HY / 608)), m)

# ============================================================ ghep tap anh
cD, cN, cM, cG = B['Col'].astype(F32), B['N'].astype(F32), B['Mask'].astype(F32), B['Glow'].astype(F32); blank = cN.sum(-1) < .05; cN[blank] = (.5, .5, 1); met = cM[..., 0].copy(); smo = cM[..., 1].copy()
cD[:HN, :HN] = CS; cN[:HN, :HN] = NS; met[:HN, :HN] = MS[..., 0]; smo[:HN, :HN] = MS[..., 2]; cG[:HN, :HN] = EM
for k, (C, n_, m) in AT.items(): r0, hp = ROW[k]; cD[r0:r0 + hp, :HN] = C; cN[r0:r0 + hp, :HN] = n_; met[r0:r0 + hp, :HN] = 0; smo[r0:r0 + hp, :HN] = .16 - .08 * m; cG[r0:r0 + hp, :HN] = 0
r0 = ROW["face"][0]; cs, ct = SUNC; b_ = 204
for dst, src in ((cD, CS), (cN, NS), (cG, EM)): dst[ct - b_:ct + b_, cs - b_:cs + b_] = src[512 - b_:512 + b_, 512 - b_:512 + b_]
met[ct - b_:ct + b_, cs - b_:cs + b_] = MS[512 - b_:512 + b_, 512 - b_:512 + b_, 0]; smo[ct - b_:ct + b_, cs - b_:cs + b_] = MS[512 - b_:512 + b_, 512 - b_:512 + b_, 2]
MB0, MB1, MX0, MX1, GX0 = 1456, 1540, 616, 900, 910                                                # o reu va o khe sang
Y, X = np.mgrid[0:MB1 - MB0, 0:MX1 - MX0].astype(F32); a = noise(X.ravel(), Y.ravel(), X.ravel() * 0, .09, 41).reshape(X.shape); b = noise(X.ravel(), Y.ravel(), X.ravel() * 0, .35, 42).reshape(X.shape)
cD[MB0:MB1, MX0:MX1] = np.clip(lin("#3D5E3A") * (.95 + .45 * a + .40 * b)[..., None], .003, 1); cN[MB0:MB1, MX0:MX1] = nrm(.012 * a + .012 * b, (.012, .012)); met[MB0:MB1, MX0:] = 0; smo[MB0:MB1, MX0:] = .10; cG[MB0:MB1, MX0:HN] = 0
cD[MB0:MB1, GX0:HN] = lin("#C99D52") * .35; cG[MB0:MB1, GX0:HN] = lin("#F2B84B"); cN[MB0:MB1, GX0:HN] = (.5, .5, 1)

# ============================================================ (D) mang reu roi va khe phat sang
bpy.context.view_layer.update(); from mathutils import Vector; from mathutils.bvhtree import BVHTree
trees = [BVHTree.FromPolygons([tuple(v.co) for v in o.data.vertices], [tuple(f.vertices) for f in o.data.polygons]) for o in (osh, opd, lo)]
def hit(o, d):
    L = [t.ray_cast(Vector(o), Vector(d)) for t in trees]; L = [q for q in L if q[0] is not None]; return min(L, key=lambda q: q[3]) if L else None
V, F, U = [], [], []; rg = random.Random(12)
def moss(o, d, R, asp=1.0, n=9):
    """Mang reu: chieu tia xuong mat that, mep khit, giua phong len."""
    d = np.array(d, float); d /= np.linalg.norm(d); u = np.cross(d, (0, 0, 1) if abs(d[2]) < .9 else (0, 1, 0)); u /= np.linalg.norm(u); w = np.cross(d, u); o = np.array(o, float); base = hit(o, d)
    if base is None: return
    a0 = rg.random() * 6.28; rad = [R * (.62 + .55 * rg.random()) for _ in range(n)]; ids = []
    for k, up in ((0, .022), (.58, .020), (1., .002)):
        for i in range(1 if k == 0 else n):
            t = a0 + i * 2 * pi / n; off = (u * math.cos(t) * asp + w * math.sin(t)) * rad[i] * k; q = hit(o + off, d); p = base[0] + Vector(off) if q is None or abs(q[3] - base[3]) > .16 else q[0]; nn = base[1] if q is None else q[1]; nn = nn if nn.dot(Vector(d)) < 0 else -nn
            p = p + nn * up; p = p if p.z > 1.2 else Vector((max(-1.405, min(1.405, p.x)), max(-1.905, min(1.905, p.y)), max(.004, p.z))); ids.append(A(tuple(p), ((MX0 + MX1) / 2 / N + off @ u / R * 60 / N, (MB0 + MB1) / 2 / N + off @ w / R * 32 / N)))
    for i in range(n):
        j = (i + 1) % n; a, b, c_, e = ids[1 + i], ids[1 + j], ids[1 + n + i], ids[1 + n + j]
        for t in ((ids[0], a, b), (a, c_, e), (a, e, b)):
            P_ = [np.array(V[k]) for k in t]; F.append(t if np.cross(P_[1] - P_[0], P_[2] - P_[0]) @ d < 0 else t[::-1])
dn = (0, 0, -1)
for x, y, R, a in ((-1.16, -1.58, .20, 1.3), (1.10, 1.62, .22, 1.2), (1.18, -.30, .13, .7), (-1.20, .75, .15, .7), (.25, 1.70, .15, 1.6), (.1, -1.72, .12, 1.6)): moss((x, y, 1.6 if abs(y) > 1.4 else 1.35), dn, R, a)
for o, d, R, a in (((-3, -1.5, .12), (1, 0, 0), .13, 1.6), ((3, 1.2, .13), (-1, 0, 0), .14, 1.8), ((.9, -3, .12), (0, 1, 0), .13, 1.8), ((-.7, 4, .12), (0, -1, 0), .13, 1.8), ((-3, 1.35, .98), (1, 0, 0), .10, 1.7), ((-1.05, -3, .99), (0, 1, 0), .09, 1.7)): moss(o, d, R, a)
for x, y, R in ((-.80, .85, .17), (.62, 1.10, .15), (.95, .05, .12)): nv = np.array([x, y - .25, .75]); nv /= np.linalg.norm(nv); moss(np.array([0, .25, 1.95]) + nv * 2.4, -nv, R, 1.2)      # reu bam tren mai
gu = ((GX0 + HN) / 2 / N, (MB0 + MB1) / 2 / N)
def strip3(P, w, Nn):
    for k in range(len(P)): F.append((P[k][0], P[(k + 1) % len(P)][0], P[(k + 1) % len(P)][1], P[k][1]))
ring_ = []
for j in range(48):                                                                             # khe tron quanh mat troi 12 tia phat sang
    t = j * 2 * pi / 48; L2 = []
    for r in (.404, .414): q = hit(tuple(shell(np.float64(rho_of(np.float64(r))), t) + np.array([0, 0, 1.])), dn); L2.append(A(tuple(q[0] + q[1] * .007 * (1 if q[1].z > 0 else -1)), gu))
    ring_.append(L2)
for j in range(48): a, b = ring_[j], ring_[(j + 1) % 48]; F += [(a[0], b[0], b[1]), (a[0], b[1], a[1])]
for k in range(12):                                                                             # vach sang trong 12 khe giua cac phien chim Lac
    t = (k + .5) * 2 * pi / 12; e = .0065; pr = None
    for r in (.52, .64, .755):
        row_ = []
        for s_ in (-1, 1): q = hit(tuple(shell(np.float64(rho_of(np.float64(r))), t + s_ * e / r) + np.array([0, 0, 1.])), dn); row_.append(A(tuple(q[0] + q[1] * .006 * (1 if q[1].z > 0 else -1)), gu))
        if pr: F += [(pr[0], row_[0], row_[1]), (pr[0], row_[1], pr[1])]
        pr = row_
odc = mk("reu", (np.array(V), F, np.array(U)))
for f in odc.data.polygons: f.use_smooth = True
bpy.ops.object.select_all(action='DESELECT')
PARTS = {"Carapace": osh, "Body": lo, "Pedestal": opd, "Decals": odc}
def tri(o): bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.mesh.quads_convert_to_tris(); bpy.ops.object.mode_set(mode='OBJECT')
sc = bpy.context.scene; sc.render.engine = 'CYCLES'; sc.cycles.device = 'CPU'; lm = bpy.data.materials.new("ao"); lm.use_nodes = True; tx = lm.node_tree.nodes.new("ShaderNodeTexImage"); lm.node_tree.nodes.active = tx; im = bpy.data.images.new("ao", HN, HN, float_buffer=True, is_data=True); tx.image = im; sc.world = bpy.data.worlds.new("w"); sc.world.light_settings.distance = .5; sc.cycles.samples = 32
odc.hide_render = True
for k, o in PARTS.items(): o.name = o.data.name = k; o.data.uv_layers[0].name = "UVMap"; tri(o); o.data.set_sharp_from_angle(angle=math.radians(50)); o.data.materials.clear(); o.data.materials.append(lm)
bpy.ops.object.select_all(action='DESELECT'); [PARTS[k].select_set(True) for k in ("Carapace", "Body", "Pedestal")]; bpy.context.view_layer.objects.active = lo; bpy.ops.object.bake(type='AO', margin=6, use_clear=True); odc.hide_render = False
a = np.empty(HN * HN * 4, F32); im.pixels.foreach_get(a); ao = np.repeat(np.repeat(a.reshape(HN, HN, 4)[..., 0], 2, 0), 2, 1); ao[ROW["face"][0]:, :HN] = np.maximum(ao[ROW["face"][0]:, :HN], .35); ao[MB0:MB1, MX0:HN] = 1
for nm in ("base", "top", "long", "short"): r0, hp = ROW[nm]; ao[r0:r0 + hp, :HN] = 1            # cac mat dung chung o UV: khong in AO
cD = cD * (.42 + .58 * ao)[..., None]; T = OUT + "/T_KimQuy"; save(srgb(cD).astype(F32), T + "_D.png"); save(cN, T + "_N.png"); save(np.stack([met, ao, np.zeros_like(met), smo], -1).astype(F32), T + "_M.png", True); save(srgb(cG).astype(F32), T + "_E.png")
MAT = pbr("M_KimQuy", T, emit=1.2); ALL = []; n0 = n1_ = 0; BUD = {"Carapace": 1180, "Body": 2580, "Pedestal": 330, "Decals": 110}
for k, o in PARTS.items():
    o.data.materials.clear(); o.data.materials.append(MAT); o.name = o.data.name = k + "_LOD0"; l1 = o.copy(); l1.data = o.data.copy(); l1.name = l1.data.name = k + "_LOD1"; sc.collection.objects.link(l1); bpy.context.view_layer.objects.active = l1
    for _ in range(12):
        if len(l1.data.polygons) <= BUD[k] + 4: break
        m = l1.modifiers.new("d", "DECIMATE"); m.ratio = max(.6, BUD[k] / len(l1.data.polygons)); bpy.ops.object.modifier_apply(modifier="d")
    ALL += [o, l1]; l1.hide_render = True
    print("[KIMQUY]", k, len(o.data.polygons), len(l1.data.polygons), verts(o).min(0).round(2), verts(o).max(0).round(2)); n0 += len(o.data.polygons); n1_ += len(l1.data.polygons)
v = np.concatenate([verts(o) for o in PARTS.values()]); print("[KIMQUY] LOD0", n0, "LOD1", n1_, "size", (v.max(0) - v.min(0)).round(3), v.min(0).round(3), v.max(0).round(3), flush=True)
bpy.ops.object.select_all(action='DESELECT'); [(setattr(o, 'hide_render', False), o.select_set(True)) for o in ALL]
bpy.ops.export_scene.fbx(filepath=OUT + "/KimQuy.fbx", use_selection=True, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', bake_space_transform=True, object_types={'MESH'}, mesh_smooth_type='FACE', use_tspace=False, add_leaf_bones=False, bake_anim=False)
[setattr(o, 'hide_render', o.name.endswith('_LOD1')) for o in ALL]; bpy.ops.wm.save_as_mainfile(filepath=H + "/KimQuy2.blend", compress=True)
studio((900, 800), samples=24); Fs = []
for n, d, t, w in (("truoc", (0, -1, .04), (0, 0, 1.6), 4.2), ("ben", (-1, 0, .04), (0, 0, 1.6), 5.0), ("34", (-.9, -1, .42), (0, 0, 1.5), 5.2), ("tren", (0, -.0001, 1), (0, 0, 2.), 4.8), ("mai", (-.25, -.55, 1), (0, .3, 2.8), 2.4), ("dau", (-.8, -1, .2), (0, -1.45, 2.7), 1.6), ("de", (-.8, -1, .3), (-.8, -1.5, .75), 2.0), ("sau", (.9, 1, .5), (0, 0, 1.5), 5.2)): Fs.append(f"{QD}/{n}.png"); shot(Fs[-1], t, d, w)
sheet(Fs, QA + "/kimquy2_sheet.png", 4)
