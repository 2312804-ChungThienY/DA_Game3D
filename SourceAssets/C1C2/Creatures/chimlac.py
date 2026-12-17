import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from cl import *
SZ = 1024 if DRAFT else 2048
bpy.ops.wm.read_factory_settings(use_empty=True)
TX = ART + "/Textures/"
s = Sculpt((-.46, -1.24, -.02), (.46, .74, 3.0), .0135 if DRAFT else .0092); G_ = dict(mat="green")
# --- than nghieng 35 do, nguc no
s.chain([(0, -.50, 1.70), (0, -.28, 1.58), (0, .02, 1.40), (0, .32, 1.22), (0, .56, 1.06)], [.285, .355, .335, .235, .10], bone=["Chest", "Chest", "Spine", "Pelvis", "Pelvis"], k=.05, **G_)
s.ell((0, -.50, 1.62), (.25, .25, .34), (-18, 0, 0), bone="Chest", k=.08, **G_); s.ell((.20, -.30, 1.76), (.14, .20, .15), bone="Chest", mir=1, k=.06, **G_)
NK = [(0, -.50, 1.90), (0, -.60, 2.12), (0, -.50, 2.36), (0, -.42, 2.54), (0, -.50, 2.70)]; s.chain(NK, [.225, .165, .122, .105, .095], bone=["Neck_01", "Neck_02", "Neck_03", "Neck_04"], k=.06, **G_)
s.ell((0, -.555, 2.735), (.098, .165, .100), (12, 0, 0), bone="Head", k=.03, **G_); s.ell((.060, -.625, 2.715), (.042, .080, .055), (14, 0, 0), bone="Head", mir=1, k=.015, mat="face")
s.chain([(.03, -.72, 2.745), (.072, -.655, 2.765), (.092, -.57, 2.775)], [.014, .020, .014], bone="Head", mir=1, k=.012, **G_)
s.chain([(0, -.64, 2.715), (0, -.78, 2.650), (0, -.95, 2.535), (0, -1.15, 2.360)], [.062, .046, .030, .004], bone="UpperBeak", k=.012, mat="gold", sq=(0, .85)); s.chain([(0, -.64, 2.672), (0, -.78, 2.612), (0, -.95, 2.500), (0, -1.12, 2.360)], [.044, .034, .020, .003], bone="LowerBeak", k=.004, mat="gold", sq=(0, .85))
s.fine = True; s.chain([(.052, -.66, 2.690), (.040, -.80, 2.625), (.024, -.97, 2.505), (.004, -1.13, 2.365)], [.005, .005, .004, .002], op=-1, bone="Head", mir=1, k=.003, mat=None); s.fine = False
# --- chan diec: dui long, ong chan vang co dot
s.ell((.17, -.02, 1.12), (.135, .17, .20), (-14, 0, 0), bone="Thigh*", mir=1, k=.05, **G_); s.chain([(.175, .0, 1.02), (.18, .06, .84), (.18, .085, .73)], [.105, .066, .044], bone="Thigh*", mir=1, k=.03, **G_)
s.chain([(.18, .085, .73), (.18, .03, .42), (.18, -.03, .13)], [.040, .030, .036], bone="Shin*", mir=1, k=.015, mat="leg"); s.ell((.18, .085, .72), (.048, .052, .050), bone="Shin*", mir=1, k=.012, mat="leg")
for i in range(7): t = i / 6; s.ell((.18, .065 - .085 * t, .62 - .42 * t), (.042, .042, .013), bone="Shin*", mir=1, k=.006, mat="leg")
s.ell((.18, -.04, .075), (.052, .062, .045), bone="Talon*", mir=1, k=.015, mat="leg")
for a, L in ((-30, .24), (0, .28), (30, .24), (180, .15)):
    d = np.array([math.sin(math.radians(a)), -math.cos(math.radians(a)), 0]); c = np.array([.18, -.04, 0]); P = [c + d * L * t + [0, 0, z] for t, z in ((.1, .062), (.45, .066), (.8, .040))]; s.chain(P, [.033, .030, .027], bone="Talon*", mir=1, k=.01, mat="leg"); s.chain([P[-1], c + d * L * 1.05 + [0, 0, .046], c + d * L * 1.28 + [0, 0, .006]], [.024, .019, .003], bone="Talon*", mir=1, k=.004, mat="claw")
    for t in (.35, .62): s.ell(c + d * L * t + [0, 0, .066], (.036, .036, .026), bone="Talon*", mir=1, k=.008, mat="leg")
# --- vong co + yem vang chu V (toa do chieu truoc x,z tren mat nguc)
def collar(x, y, z):
    """1 = trong yem; gia tri khoang cach mep"""
    zz = z - .42 * np.clip(y + .55, -.3, .6); top = 2.02 - .10 * (x / .3) ** 2; ax = np.abs(x); bot = 1.26 + ax * 1.35; bot = np.where(y > -.42, np.maximum(bot, 1.84 - .10 * np.clip((y + .42) / .4, 0, 1)), bot); return np.minimum(top - zz, zz - bot)
def scal(x, y, z, f=1.):
    """vay long: tra (do cao, mep)"""
    u = np.arctan2(x, -(y + .1)) * 4.2 * f; v = (z - .45 * y) * 9.0 * f; r = np.floor(v); o = (r % 2) * .5; du = (u + o) % 1 - .5; dv = v - r; e = dv - (1 - 2.6 * du * du) * .72 - .05; return np.clip(dv + .9 * np.abs(du), 0, 1), np.clip(1 - np.abs(e) / .13, 0, 1)
def disp(x, y, z):
    col = ss(-.004, .012, collar(x, y, z)) * ((z > 1.2) & (z < 2.3) & (y < .25)); body = (z > .80) & (z < 2.62) & (np.abs(x) < .5); h, e = scal(x, y, z); return -.020 * col - .010 * (h - .4) * body * (1 - col) - .0016 * noise(x, y, z, 22, 3)
s.displace(disp)
mats = {"green": (lin("#3B7A68"), .18, .42), "face": (lin("#B9D3C2"), .05, .4), "gold": (lin("#A9803F"), .7, .55), "leg": (lin("#9A7138"), .45, .48), "claw": (lin("#3A2C1A"), .2, .5), "dark": (lin("#14110C"), 0, .2)}
SUN = [sp2(0, 1.70, r, 1, 0, 1, w, 48, 1) for r, w in ((.034, .010), (.062, .005), (.092, .006), (.104, .003))] + [[(.066 * math.sin(a), 1.70 + .066 * math.cos(a), .006), (.089 * math.sin(a), 1.70 + .089 * math.cos(a), .002)] for a in np.arange(0, 6.28, math.pi / 6)]
def fretl(x0, z0, sx, sz, w): return [(x0 + u * sx, z0 + v * sz, w) for u, v in ((-1, -1), (-1, 1), (1, 1), (1, -.5), (-.4, -.5), (-.4, .4), (.45, .4), (.45, 0))]
def base(P, N, C, M, G):
    x, y, z = P.T; gr = (np.abs(C - lin("#3B7A68")).max(1) < 1e-4); h, e = scal(x, y, z); n = noise(x, y, z, 3.2, 7) + .5 * noise(x, y, z, 9, 8); body = gr & (z > .80) & (z < 2.66)
    t = np.clip(.5 + .7 * n, 0, 1)[:, None]; g = lin("#1F4D44") * (1 - t) + lin("#3F7C68") * t; lg = np.clip(ss(1.45, 1.0, z) * .6 * (y < .2) + ss(2.62, 2.0, z) * ss(1.86, 2.05, z) * .9 * np.clip(.3 + n * 1.4, 0, 1) * (y < -.45), 0, .85)[:, None]; g = g * (1 - lg) + lin("#A08040") * lg
    g = g * (1 - .50 * (e * body)[:, None]) + lin("#8FBFA4") * (.16 * np.clip(.5 - h, 0, 1) * body)[:, None]; C[gr] = g[gr]; crown = gr & (z > 2.74); C[crown] = (lin("#A8843F") * (1 + .3 * n[:, None]))[crown]
    col = ss(-.004, .012, collar(x, y, z)) * ((z > 1.2) & (z < 2.3) & (y < .25)) * gr; c = lin("#A97F3C") * (1 + .25 * n[:, None]); d = collar(x, y, z); ed = np.clip(1 - np.abs(d - .030) / .007, 0, 1); pat = np.maximum(lines_xz(P, SUN + mirx([fretl(.165, 1.86, .035, .035, .006), fretl(.245, 1.88, .032, .035, .006), fretl(.155, 1.74, .030, .03, .005), [(.02, 1.50, .005), (.055, 1.56, .005), (.10, 1.60, .005)], [(.0, 1.44, .005), (.06, 1.50, .005), (.115, 1.55, .005)], [(.0, 1.385, .004), (.05, 1.43, .004), (.09, 1.46, .004)]])) * (y < -.35), ed)
    th = (np.arctan2(x, -(y + .30)) / .20) % 1 - .5; hb = (z - .42 * np.clip(y + .55, -.3, .6) - 1.92) / .05; q = np.maximum(np.abs(th) / .42, np.abs(hb)); pat = np.maximum(pat, ((((q > .72) & (q < 1)) | ((np.abs(hb) < .2) & (th > -.1))) & (y > -.46) & (np.abs(hb) < 1)) * .9); c = c * (1 - .72 * pat[:, None]) + lin("#3A2A12") * .72 * pat[:, None]; C[:] = C * (1 - col[:, None]) + c * col[:, None]; M[:, 0] = M[:, 0] * (1 - col) + .75 * col; M[:, 1] = M[:, 1] * (1 - col) + .55 * col
    gem = (np.hypot(x, z - 1.70) < .030) & (y < -.5); G[gem] = lin("#FFC65A") * .45
    q = np.hypot((y + .655) / .030, (z - 2.722) / .017); ey = (q < 1.2) & (np.abs(x) > .06); G[ey] = (lin("#FFE7A8") * np.clip(1.6 - q * .7, 0, 1)[:, None])[ey]; C[ey] = lin("#FFF2CF"); rm = (q >= 1.2) & (q < 1.9) & (np.abs(x) > .05) & (np.abs(z - 2.72) < .05); C[rm] = lin("#2A2416")
hi, lo = finish("ChimLac", s, 5000, mats, base, None, SZ, .045, aodist=.35); bpy.data.objects.remove(hi); lo.name = "ChimLac_Body"

# ---------------------------------------------------------------- atlas long vu 1024: 5 cot
def atlas():
    n = 1024; v, u = np.meshgrid((np.arange(n) + .5) / n, (np.arange(n) + .5) / n, indexing='ij'); C = np.zeros((n, n, 3)); H = np.zeros((n, n)); M = np.zeros((n, n, 2)); cst = {"g0": "#1B473E", "g1": "#4C8C76", "au": "#B08A45", "au2": "#E0BB6E", "dk": "#14302B"}
    for k in range(4):
        m = (u >= k * .2) & (u < (k + 1) * .2); a = ((u - k * .2) / .2 * 2 - 1); b = np.abs(a); barb = noise(v * 1.0 - b * .22, a * 0 + k, v * 0, 46, 5 + k) ; stripe = np.sin((v - b * .16) * 210) * .5 + .5; nz = noise(u * 3, v * 2, u * 0, 6, 9 + k); rach = np.clip(1 - b / .055, 0, 1); split = np.clip(1 - np.abs(((v * 9 + b * 1.5 + k * .3) % 1) - .5) / .06, 0, 1) * (b > .45)
        if k == 0: go = (.35 * ss(.55, .1, v) * (1 - b))[..., None]; c = lin(cst["g0"]) * (1 - (.75 * (1 - v) * .6 + .3 * (1 - b))[..., None]) + lin(cst["g1"]) * (.75 * (1 - v) * .6 + .3 * (1 - b))[..., None]; t = ss(.72, 1., v)[..., None] * .6; c = c * (1 - t) + lin(cst["dk"]) * t; c = c * (1 - go) + lin(cst["au"]) * go
        if k == 1: t = np.clip(.15 + .7 * (1 - b) * (1 - v * .4), 0, 1)[..., None]; c = lin(cst["g0"]) * (1 - t) + lin(cst["g1"]) * t; t = (ss(.80, .95, v) * .8)[..., None]; c = c * (1 - t) + lin(cst["au"]) * t
        if k == 2: t = np.clip(.35 + .5 * (1 - b) + .3 * nz, 0, 1)[..., None]; c = lin("#7C5C28") * (1 - t) + lin(cst["au"]) * t; e = np.clip(1 - np.abs(np.hypot(a, (v - .35) / .62 * 1.0) - .93) / .07, 0, 1)[..., None]; c = c * (1 - e * .7) + lin(cst["au2"]) * e * .7
        if k == 3: t = np.clip(.2 + .6 * (1 - b) + .25 * nz, 0, 1)[..., None]; c = lin(cst["g0"]) * (1 - t) + lin(cst["g1"]) * t; t = (ss(.35, .9, v + .2 * nz) * .75)[..., None]; c = c * (1 - t) + lin(cst["au"]) * t; r = np.hypot(a * .55, (v - .84) / .10 * .5); e = np.clip(1 - np.abs(r - .34) / .07, 0, 1)[..., None]; c = c * (1 - e) + lin(cst["au2"]) * e; e = (r < .17)[..., None]; c = np.where(e, lin("#1C4A44"), c)
        c = c * (1 + .22 * barb + .14 * (stripe - .5))[..., None] * (1 - .55 * split)[..., None]; c = c * (1 - .7 * rach[..., None]) + lin("#C39A50") * .7 * rach[..., None]; c = c * (1 - .35 * ss(.8, 1, b))[..., None]; C[m] = c[m]; H[m] = (.5 * stripe * .5 + 1.4 * rach - 1.2 * split + .6 * (1 - b))[m]; M[m, 0] = {0: .15, 1: .2, 2: .65, 3: .3}[k]; M[m, 1] = .46
    m = (u >= .8) & (v < .2); a, b = (u - .8) / .2 * 2 - 1, v / .2 * 2 - 1; r = np.hypot(a, b); th = np.arctan2(a, b); L = lambda q, w: np.clip(1 - np.abs(r - q) / w, 0, 1); p = np.maximum.reduce([L(.18, .05), L(.40, .03), L(.60, .05), L(.90, .05), ((r > .22) & (r < .38)) * np.clip(1 - np.abs(((th / (2 * np.pi) * 12) % 1) - .5) * 2 - (r - .22) / .2, 0, 1) * 2, ((r > .66) & (r < .85)) * (np.abs(((th / (2 * np.pi) * 18) % 1) - .5) < .12) * 1.]); p = np.clip(p, 0, 1); C[m] = (lin("#A97F3C") * (1 - .78 * p[..., None]) + lin("#35260F") * .78 * p[..., None])[m]; H[m] = (2.5 * (1 - p))[m]; M[m] = (.75, .55)
    m = (u >= .8) & (v >= .2); n1 = noise(u * 6, v * 2, u * 0, 8, 44); C[m] = (lin("#A8803C") * (1 + .35 * n1[..., None]) * (.75 + .5 * np.clip(np.sin((u - .8) / .2 * np.pi), 0, 1))[..., None])[m]; M[m] = (.7, .55); H[m] = n1[m] * .6
    dy, dx = np.gradient(H); st = 1.1; N = np.stack([-dx * st, -dy * st, np.ones_like(H)], -1); N /= np.linalg.norm(N, axis=-1, keepdims=True); save(srgb(np.clip(C, 0, 1)).astype(F32), TX + "T_LongVu_D.png"); save((N * .5 + .5).astype(F32), TX + "T_LongVu_N.png"); mm = np.zeros((n, n, 4), F32); mm[..., 0] = mm[..., 1] = mm[..., 2] = M[..., 0]; mm[..., 3] = M[..., 1]; save(mm, TX + "T_LongVu_M.png", True)
atlas()
def loadpx(p):
    i = bpy.data.images.load(p, check_existing=False); i.colorspace_settings.name = 'Non-Color'; w, h = i.size; a = np.empty(w * h * 4, F32); i.pixels.foreach_get(a); bpy.data.images.remove(i); return a.reshape(h, w, 4)
def corrupt(n):      # bo vat lieu Hac Suong: tim den, vien tim, vang xin
    d = loadpx(TX + n + "_D.png")[..., :3]; m = loadpx(TX + n + "_M.png")[..., 0]; l = d @ np.array([.3, .59, .11], F32); t = np.clip(l * 1.75, 0, 1)[..., None]; c = np.where(t < .55, np.array([.055, .048, .085]) + (np.array([.165, .13, .255]) - np.array([.055, .048, .085])) * (t / .55), np.array([.165, .13, .255]) + (np.array([.36, .28, .52]) - np.array([.165, .13, .255])) * ((t - .55) / .45)); g = (np.clip(m * 1.3 - .25, 0, .60))[..., None]; b = l[..., None] * np.array([1.0, .66, .66]) * .62; save((c * (1 - g) + b * g).astype(F32), TX + n + "_HacSuong_D.png")
    h, w = l.shape; v, u = np.meshgrid(np.linspace(0, 1, h), np.linspace(0, 1, w), indexing='ij'); f = noise(u * 3, v * 3, u * 0, 5, 21) ; e = np.clip(.05 - np.abs(f), 0, .05) * 20 * (noise(u, v, u * 0, 3, 33) > .05); em = (e ** 2)[..., None] * np.array([.42, .22, .70]) * .32
    if os.path.exists(TX + n + "_E.png"): q = loadpx(TX + n + "_E.png")[..., :3]; em = np.where(q.max(-1, keepdims=True) > .12, q * np.array([1., .62, .95]), em)
    save(em.astype(F32), TX + n + "_HacSuong_E.png")
corrupt("T_ChimLac"); corrupt("T_LongVu")

# ---------------------------------------------------------------- canh, duoi, mao: luoi long vu
V, F, U, W = [], [], [], []
PF = [.30, .78, 1.0, .96, .70, .0]; PT = [0, .16, .40, .66, .88, 1]
def feather(root, d, up, L, w, col, wt, droop=0., side=0., prof=PF, pts=PT, mir=True, ridge=.10, curl=0.):
    """wt = ham(t) -> [(bone, w)]; droop cong xuong theo -up; side cong trong mat phang"""
    d = np.array(d, float); d /= np.linalg.norm(d); up = np.array(up, float); up -= d * (up @ d); up /= np.linalg.norm(up); sd = np.cross(up, d)
    for q in ((1, -1) if mir else (0,)):
        S = np.array([q or 1, 1, 1]); b0 = len(V); nm = lambda b: b[:-1] + (".L" if q >= 0 else ".R") if b.endswith("*") else b
        for j, (p, t) in enumerate(zip(prof, pts)):
            c = np.array(root, float) + d * L * t - up * droop * L * t * t + sd * side * L * t * t; h = d - up * 2 * droop * t + sd * 2 * side * t; h /= np.linalg.norm(h); s2 = np.cross(up, h); s2 /= np.linalg.norm(s2)
            for e in (-1, 0, 1): V.append((c + s2 * w * p * e + up * (ridge * w * (1 - abs(e)) * (p > 0))) * S); U.append(((col + .5 + .47 * e) * .2, .015 + .97 * t)); W.append([(nm(b), x) for b, x in wt(t)])
        for j in range(len(prof) - 1):
            for e in (0, 1):
                a = b0 + j * 3 + e; f = (a, a + 1, a + 4, a + 3); F.append(f if q >= 0 else f[::-1])
lerp = lambda a, b, t: np.array(a, float) * (1 - t) + np.array(b, float) * t
SH, EL, WR, HD, FN = (.34, -.36, 1.86), (.92, -.12, 1.90), (1.50, -.44, 1.93), (1.86, -.36, 1.93), (2.16, -.22, 1.92); UPV = (0, 0, 1)
RB = lambda b: (lambda t: [(b, 1)])
def mix(a, b, x): return lambda t: [(a, 1 - x), (b, x)]
n = 10
for i in range(n):      # so cap: quat tu huong ra ngoai -> ra sau
    t = i / (n - 1); ang = 24 + 62 * (1 - t) ** .9; r = lerp(WR, FN, .10 + .90 * t); L = (.80 + .30 * math.sin(math.pi * min(1, t * .85 + .12))) * 1.0; feather(r + np.array([0, .02, .000 + .004 * i]), (math.cos(math.radians(ang)), math.sin(math.radians(ang)), -.02), UPV, L, .088, 0, mix("WingHand*", "FeatherFan*", t ** .8), droop=.05, side=.06)
n = 9
for i in range(n): t = i / (n - 1); r = lerp(EL, WR, .04 + .96 * t); feather(r + np.array([0, .03, -.004 + .004 * i]), (.02 + .10 * t, 1, -.05), UPV, .80 + .06 * t, .094, 1, RB("WingFore*"), droop=.05)
for i in range(5): t = i / 4; r = lerp(SH, EL, .22 + .74 * t); feather(r + np.array([0, .03, -.008 + .003 * i]), (-.10 + .10 * t, 1, -.07), UPV, .70 + .07 * t, .100, 1, mix("WingShoulder*", "WingUpper*", .12), droop=.05)
for i in range(13):      # long phu lon mau vang
    t = i / 12; r = lerp(SH, EL, t / .40) if t < .40 else lerp(EL, WR, (t - .40) / .42) if t < .82 else lerp(WR, HD, (t - .82) / .18 * 1.2); b = "WingShoulder*" if t < .40 else "WingFore*" if t < .82 else "WingHand*"; a = 92 - 26 * max(0, t - .72) / .28; feather(r + np.array([0, .02, .030]), (math.cos(math.radians(a)), math.sin(math.radians(a)), -.10), UPV, .46 - .04 * t, .080, 2, RB(b), droop=.04)
    if i < 12: feather(r + np.array([.02, -.015, .054]), (math.cos(math.radians(a)), math.sin(math.radians(a)), -.16), UPV, .27, .070, 2, RB(b), droop=.04)
for i in range(11):      # phu mat duoi canh
    t = i / 10; r = lerp(SH, EL, t / .40) if t < .40 else lerp(EL, WR, (t - .40) / .45) if t < .85 else lerp(WR, HD, (t - .85) / .15); b = "WingUpper*" if t < .40 else "WingFore*" if t < .85 else "WingHand*"; feather(r + np.array([0, .0, -.034]), (.04, 1, .04), (0, 0, -1), .38, .092, 1, RB(b), droop=.02)
def tube(P, R, flat, bones, uv0, mir=True, sides=6):
    P = np.array(P, float)
    for q in ((1, -1) if mir else (0,)):
        S = np.array([q or 1, 1, 1]); b0 = len(V); nm = lambda b: b[:-1] + (".L" if q >= 0 else ".R") if b.endswith("*") else b
        for j in range(len(P)):
            h = P[min(j + 1, len(P) - 1)] - P[max(j - 1, 0)]; h /= np.linalg.norm(h); a = np.cross(h, [0, 0, 1]); a /= np.linalg.norm(a); b = np.cross(a, h)
            for k in range(sides + 1): an = 2 * math.pi * k / sides; V.append((P[j] + a * math.cos(an) * R[j] + b * math.sin(an) * R[j] * flat) * S); U.append((.81 + .18 * k / sides, uv0 + .25 * j / (len(P) - 1))); W.append([(nm(x), y) for x, y in bones[j]])
        for j in range(len(P) - 1):
            for k in range(sides): a = b0 + j * (sides + 1) + k; f = (a, a + 1, a + sides + 2, a + sides + 1); F.append(f[::-1] if q >= 0 else f)
tube([(.20, -.36, 1.82), SH, lerp(SH, EL, .55), EL, lerp(EL, WR, .5), WR, HD, FN], [.12, .115, .085, .070, .062, .055, .040, .012], .62, [[("WingShoulder*", 1)], [("WingShoulder*", .5), ("WingUpper*", .5)], [("WingUpper*", 1)], [("WingUpper*", .5), ("WingFore*", .5)], [("WingFore*", 1)], [("WingFore*", .5), ("WingHand*", .5)], [("WingHand*", .6), ("FeatherFan*", .4)], [("FeatherFan*", 1)]], .25)
for q in (1, -1):      # dia mat troi vang tren vai canh (mat tren canh)
    b0 = len(V); C0 = np.array([.50, -.22, 1.962]); bn = "WingShoulder" + (".L" if q > 0 else ".R"); V.append((C0 + [0, 0, .030]) * [q, 1, 1]); U.append((.9, .1)); W.append([(bn, 1)])
    for r, z in ((.62, .022), (1., -.060)):
        for k in range(14): a = 2 * math.pi * k / 14; V.append((C0 + [.185 * r * math.cos(a), .185 * r * math.sin(a), z]) * [q, 1, 1]); U.append((.9 + .098 * r * math.sin(a), .1 + .098 * r * math.cos(a))); W.append([(bn, 1)])
    for k in range(14): k2 = (k + 1) % 14; f = [(b0, b0 + 1 + k, b0 + 1 + k2), (b0 + 1 + k, b0 + 15 + k, b0 + 15 + k2, b0 + 1 + k2)]; F += f if q > 0 else [x[::-1] for x in f]
# duoi: 9 long thang + 5 dai dai uon
TW = lambda t: [("Tail_01", max(0, 1 - t * 2.2)), ("Tail_02", max(0, 1 - abs(t - .5) * 2.2)), ("Tail_03", max(0, (t - .42) / .58))]
def tw(x): return lambda t: [(b, w * (1 - .45 * abs(x))) for b, w in TW(t) if w > 0] + ([("TailFan.L" if x > 0 else "TailFan.R", .45 * abs(x))] if x else [])
P7, T7 = [.45, .85, 1, 1, .92, .70, 0], [0, .14, .34, .55, .76, .92, 1]; TD = np.array([0, .74, -.67])
for i in range(9): x = (i - 4) / 4; feather((x * .085, .50 + .03 * abs(x), 1.10 + .02 * (1 - abs(x)) + .006 * (i % 2)), TD + [x * .26, 0, .02], (x * .75, .67, .74), 1.16 - .22 * abs(x), .098, 1 if i % 2 else 0, tw(x), prof=P7, pts=T7, mir=False, droop=-.02)
for i in range(5): x = (i - 2) / 2; feather((x * .05, .52, 1.06 - .01 * i), TD + [x * .16, .03, -.10 - .05 * (i % 2)], (x * 1.1 + .3 * (i % 2), .67, .74), 1.52 - .16 * abs(x), .060, 3, tw(x * .8), prof=[.4, .6, .62, .66, .8, 1, 0], pts=T7, mir=False, droop=.05 * (1 if i % 2 else -1), side=.10 * x)
for i in range(7): x = (i - 3) / 3; feather((x * .12, .36, 1.28), TD + [x * .22, .1, .06], (x * .9, .67, .74), .42, .092, 2, RB("Pelvis"), mir=False)
# long yem vang duoi mai chu V
for i in range(7): x = (i - 3) / 3; feather((x * .16, -.735 + .07 * x * x, 1.42 + .16 * abs(x)), (x * .35, .10 + .05 * abs(x), -1), (x * .5, -1, 0), .25 - .04 * abs(x), .050, 2, RB("Chest"), mir=False)
# mao cuon: ong det vang
def crest(p, d, L, r, hook, up, bones, ph=0., amp=14, mir=True, seg=9):
    K = Smoke(); K.add(p, d, L, r, "X", up=up, amp=amp, ph=ph, hook=hook, seg=seg, flat=.55, k0=.55)
    for q in ((1, -1) if mir else (0,)):
        S = np.array([q or 1, 1, 1]); b0 = len(V); nm = lambda b: b[:-1] + (".L" if q >= 0 else ".R") if b.endswith("*") else b
        for i, v in enumerate(K.V): t = K.U[i][1]; V.append(v * S); U.append((.82 + .16 * K.U[i][0] / .75, .55 + .4 * t)); W.append([(nm(b), x) for b, x in ((bones[0], 1 - .8 * t), (bones[1], .8 * t))])
        for f in K.F: F.append(tuple(b0 + i for i in (f if q >= 0 else f[::-1])))
CB = [("Crest_01", "Crest_02")]
for p, d, L, r, hk, mi, b, ph in (((0, -.60, 2.82), (0, .35, 1), .46, .030, -235, 0, ("Crest_01", "Crest_02"), 0), ((0, -.50, 2.83), (0, 1, .85), .62, .034, 200, 0, ("Crest_01", "Crest_02"), 1.), ((.035, -.52, 2.82), (.25, .8, .75), .52, .028, -210, 1, ("Crest_01", "Crest_03*"), 0), ((.045, -.48, 2.80), (.35, 1, .30), .56, .030, 215, 1, ("Crest_01", "Crest_03*"), .5), ((.055, -.46, 2.76), (.28, 1, -.10), .50, .028, -190, 1, ("Head", "Crest_03*"), 0), ((.05, -.44, 2.70), (.22, .8, -.60), .40, .026, 180, 1, ("Head", "Crest_03*"), .6)): crest(p, d, L, r, hk, (0, 0, 1) if abs(d[2]) < .9 else (0, 1, 0), b, ph, mir=bool(mi))

BONES = mirror_bones([("Root", None, (0, 0, 0), (0, .3, 0)), ("Pelvis", "Root", (0, .22, 1.28), (0, .05, 1.38)), ("Spine", "Pelvis", (0, .05, 1.40), (0, -.18, 1.54)), ("Chest", "Spine", (0, -.18, 1.54), (0, -.46, 1.78)), ("Neck_01", "Chest", (0, -.48, 1.84), (0, -.60, 2.08)), ("Neck_02", "Neck_01", (0, -.60, 2.08), (0, -.54, 2.30)), ("Neck_03", "Neck_02", (0, -.54, 2.30), (0, -.43, 2.52)), ("Neck_04", "Neck_03", (0, -.43, 2.52), (0, -.46, 2.68)), ("Head", "Neck_04", (0, -.46, 2.68), (0, -.68, 2.72)),
    ("UpperBeak", "Head", (0, -.66, 2.71), (0, -1.12, 2.38)), ("LowerBeak", "Head", (0, -.64, 2.67), (0, -1.08, 2.38)), ("Crest_01", "Head", (0, -.54, 2.82), (0, -.42, 2.98)), ("Crest_02", "Crest_01", (0, -.42, 2.98), (0, -.20, 3.08)), ("Crest_03*", "Head", (.05, -.46, 2.78), (.16, -.14, 2.84)),
    ("WingShoulder*", "Chest", (.18, -.36, 1.82), SH), ("WingUpper*", "WingShoulder*", SH, EL), ("WingFore*", "WingUpper*", EL, WR), ("WingHand*", "WingFore*", WR, HD), ("FeatherFan*", "WingHand*", HD, FN),
    ("Thigh*", "Pelvis", (.17, .0, 1.14), (.18, .085, .72)), ("Shin*", "Thigh*", (.18, .085, .72), (.18, -.035, .10)), ("Talon*", "Shin*", (.18, -.035, .10), (.18, -.26, .05)), ("Tail_01", "Pelvis", (0, .48, 1.10), (0, .82, .80)), ("Tail_02", "Tail_01", (0, .82, .80), (0, 1.18, .46)), ("Tail_03", "Tail_02", (0, 1.18, .46), (0, 1.56, .12)), ("TailFan*", "Tail_01", (.05, .52, 1.08), (.22, .90, .76))])
arm = rig("Rig_ChimLac", BONES); names = [b[0] for b in BONES]; skin(lo, arm, s.weights(verts(lo), names, .03), names, smooth=3)
me = bpy.data.meshes.new("ChimLac_Feathers"); me.from_pydata([tuple(v) for v in V], [], F); uv = me.uv_layers.new(name="UVMap")
for l in me.loops: uv.data[l.index].uv = U[l.vertex_index]
bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.triangulate(bm, faces=bm.faces); dg = [f for f in bm.faces if f.calc_area() < 1e-8]; bmesh.ops.delete(bm, geom=dg, context='FACES_ONLY'); bm.to_mesh(me); bm.free(); me.polygons.foreach_set("use_smooth", np.ones(len(me.polygons), bool)); fe = bpy.data.objects.new("ChimLac_Feathers", me); bpy.context.scene.collection.objects.link(fe)
for b in names: fe.vertex_groups.new(name=b)
for i, w in enumerate(W):
    t = sum(x for b, x in w) or 1
    for b, x in w: fe.vertex_groups[b].add([i], x / t, 'ADD')
fe.parent = arm; fe.modifiers.new("Armature", 'ARMATURE').object = arm; fe.data.materials.append(pbr("M_LongVu", TX + "T_LongVu")); rename_bones(arm); print("[BONES]", len(arm.data.bones), "tris", len(lo.data.polygons), len(me.polygons))
bpy.ops.wm.save_as_mainfile(filepath=HERE + "/ChimLac_model.blend")
studio((700, 620)); T = (0, .1, 1.6); F_ = []
for n_, d, w in (("front", (0, -1, .05), 5.5), ("side", (1, 0, .02), 3.9), ("top", (.3, -.6, 1), 5.5), ("34", (.75, -1, .15), 5.0)): F_.append(f"{QA}/cl_{n_}.png"); shot(F_[-1], T, d, w)
sheet(F_, QA + "/chimlac_bind.png", 2)
