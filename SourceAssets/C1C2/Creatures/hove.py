import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from cl import *
SZ = 1024 if DRAFT else 2048
bpy.ops.wm.read_factory_settings(use_empty=True)
s = Sculpt((-1.46, -.74, -.03), (1.46, 1.06, 3.70), .021 if DRAFT else .0125)
ST = dict(mat="stone")
def B(c, r, bone, e=(0, 0, 0), rd=.05, k=.02, mir=0, mat="stone", op=1, **kw): s.box(c, r, e, rd=rd, k=k, mat=mat, bone=bone, mir=mir, op=op, **kw)
# --- mau than
s.ell((0, .06, 2.46), (.56, .38, .44), bone="Chest", k=.05); s.ell((.25, -.14, 2.58), (.33, .24, .30), (14, 6, -14), bone="Chest", mir=1, k=.04); s.ell((.40, .03, 2.40), (.23, .32, .36), (0, -14, 0), bone="Chest", mir=1, k=.05); s.ell((.20, -.12, 2.32), (.20, .16, .16), (0, 0, -14), bone="Chest", mir=1, k=.02)
s.ell((.30, .05, 2.86), (.34, .24, .17), (0, 18, 0), bone="Chest", mir=1, k=.05)
s.chain([(0, .05, 2.25), (0, .04, 1.98), (0, .04, 1.72)], [.34, .345, .35], bone=["Spine_02", "Spine_01", "Pelvis"], k=.04, sq=(1, .85))
for z, w in ((2.17, .125), (2.015, .12)):
    B((.085, -.215, z), (.086, .075, .074), "Spine_02" if z > 2.1 else "Spine_01", (6, 0, 0), .035, .008, 1); B((.245, -.165, z + .01), (.085, .08, .074), "Spine_02" if z > 2.1 else "Spine_01", (0, 0, 26), .035, .008, 1)
# that lung + khoa dong + gu lung
s.chain([(.46 * math.sin(math.radians(a)), .035 - .355 * math.cos(math.radians(a)), 1.80) for a in range(0, 361, 15)], [.085] * 25, smooth=False, bone="Belt", k=.01, mat="belt")
for a in (38, 76, 112, 150): t = math.radians(a); B((.475 * math.sin(t), .035 - .385 * math.cos(t), 1.80), (.115, .055, .098), "Belt", (0, 0, a), .02, .006, 1, "belt")
B((0, -.375, 1.80), (.155, .06, .085), "Belt", rd=.02, k=.005, mat="patina"); s.chain([(0, -.385, 1.76), (0, -.375, 1.665)], [.125, .05], n=4, bone="Belt", k=.008, mat="patina", sq=(1, .45))
s.ell((0, .02, 1.52), (.30, .27, .22), bone="Pelvis", k=.04); s.chain([(0, -.18, 1.62), (0, -.12, 1.34)], [.20, .13], bone="Pelvis", k=.03, sq=(1, .75))
# --- dau doi mu
s.chain([(0, .03, 2.88), (0, -.09, 3.08)], [.20, .165], bone=["Neck"], k=.04, mat="joint")
s.ell((0, -.14, 3.30), (.245, .285, .285), bone="Head", k=.03); B((0, -.20, 3.16), (.165, .20, .17), "Head", (6, 0, 0), .05, .03)
s.chain([(0, -.425, 3.40), (0, -.36, 3.52), (0, -.18, 3.60), (0, .05, 3.55), (0, .13, 3.38)], [.050, .046, .042, .046, .040], bone="Head", k=.03, sq=(0, 1.9))      # song mu
s.chain([(.02, -.445, 3.335), (.10, -.425, 3.365), (.20, -.33, 3.42), (.245, -.18, 3.43)], [.040, .046, .046, .040], bone="Head", mir=1, k=.022)                        # vien mu chu V
B((.115, -.365, 3.285), (.07, .06, .030), "Head", (0, 10, 22), .012, .008, 1, "dark", -1); B((.115, -.375, 3.283), (.055, .035, .018), "Head", (0, 10, 22), .01, .002, 1, "eye", glow=1)
s.chain([(0, -.43, 3.34), (0, -.475, 3.22), (0, -.455, 3.18)], [.030, .042, .030], bone="Head", k=.015); B((.155, -.315, 3.17), (.065, .125, .115), "Head", (0, 6, 30), .03, .015, 1)
B((0, -.365, 3.035), (.115, .085, .060), "Head", (-6, 0, 0), .03, .02); B((0, -.455, 3.115), (.085, .03, .010), "Head", rd=.004, k=.006, mat="dark", op=-1)
s.ell((.225, -.12, 3.27), (.05, .085, .105), bone="Head", mir=1, k=.012)
s.ell((0, -.455, 3.425), (.040, .032, .060), bone="Head", k=.004, mat="patina"); s.chain([(.0, -.46, 3.50), (.05, -.45, 3.425), (0, -.465, 3.355)], [.010, .011, .010], bone="Head", mir=1, k=.004, mat="patina", smooth=False)
# --- tay
s.ell((.82, .03, 2.72), (.24, .23, .25), bone="UpperArm*", mir=1, k=.03, mat="joint")
s.chain([(.84, .03, 2.66), (.96, .05, 2.40), (1.01, .04, 2.22)], [.185, .190, .150], bone="UpperArm*", mir=1, k=.03); B((.985, -.11, 2.42), (.12, .09, .15), "UpperArm*", (4, -14, 10), .05, .02, 1); B((1.10, .05, 2.43), (.085, .15, .15), "UpperArm*", (0, -16, 0), .05, .02, 1)
s.ell((1.02, .03, 2.20), (.17, .17, .16), bone="ForeArm*", mir=1, k=.02, mat="joint")
AX = [(1.04, .02, 2.20), (1.085, -.025, 1.83), (1.105, -.06, 1.46)]
s.chain(AX, [.290, .262, .205], bone="ForeArm*", mir=1, k=.02, mat="bracer"); B((1.19, .03, 2.14), (.085, .20, .20), "ForeArm*", (0, -10, 0), .05, .02, 1, "bracer"); s.chain([(1.22, .02, 2.22), (1.27, .03, 2.40)], [.19, .06], bone="ForeArm*", mir=1, k=.03, mat="bracer", sq=(0, .55))
def cyl(a, z, off=0):     # goc a quanh truc cang tay (0 = ra truoc -Y, 90 = ra ngoai +X)
    t = np.clip((2.20 - z) / .74, 0, 1); c = spline(AX, 21)[int(round(t * 20))]; r = np.interp(t, [0, .5, 1], [.290, .262, .205]) + off; a = math.radians(a); return (c[0] + r * math.sin(a), c[1] - r * math.cos(a), z)
for z, r in ((1.515, .030), (1.445, .038)): s.chain([cyl(a, z, .004) for a in range(0, 361, 20)], [r] * 19, smooth=False, bone="ForeArm*", mir=1, k=.006, mat="bracer")
def fret(a0, z0, ha, hz, w, off, hand=1):    # hoi van vuong xoan
    Q = [(-1, -1), (-1, 1), (1, 1), (1, -.55), (-.45, -.55), (-.45, .5), (.48, .5), (.48, -.1), (0, -.1)]; P = [cyl(a0 + hand * u * ha, z0 + v * hz, off) for u, v in Q]; D = []
    for a, b in zip(P[:-1], P[1:]): D += [tuple(np.array(a) * (1 - t) + np.array(b) * t) for t in (0, .5)]
    D.append(P[-1]); s.chain(D, [w] * len(D), smooth=False, bone="ForeArm*", mir=1, k=.004, mat="bracer")
fret(46, 1.84, 44, .19, .034, .004); fret(146, 1.84, 36, .17, .030, .004, -1); s.chain([cyl(a, 2.16, .006) for a in range(0, 361, 20)], [.036] * 19, smooth=False, bone="ForeArm*", mir=1, k=.01, mat="bracer")
s.fine = True; s.chain([cyl(a, 2.09, .0) for a in range(-40, 221, 20)], [.016] * 14, smooth=False, bone="ForeArm*", mir=1, k=.01, mat="bracer", op=-1); s.fine = False
# nam dam
B((1.09, -.075, 1.30), (.155, .165, .10), "Hand*", rd=.06, k=.02, mir=1, mat="joint"); B((1.095, -.08, 1.15), (.165, .205, .15), "Hand*", (0, 4, 0), .06, .02, 1)
for j, y in enumerate((-.225, -.125, -.025, .07)):
    B((1.13, y, 1.00), (.105, .048, .080), "Hand*", (0, 14, 0), .030, .006, 1); B((.985, y, 1.015), (.075, .046, .088), "Hand*", (0, -12, 0), .028, .006, 1); B((.935, y, 1.125), (.05, .044, .065), "Hand*", (0, 0, 0), .024, .006, 1)
s.chain([(1.10, -.27, 1.23), (1.01, -.315, 1.14), (.93, -.28, 1.06)], [.072, .066, .054], bone="Hand*", mir=1, k=.012)
# --- chan
s.chain([(.34, .03, 1.56), (.42, .0, 1.25), (.47, -.03, .97)], [.245, .240, .185], bone="Thigh*", mir=1, k=.03); s.ell((.41, -.12, 1.30), (.20, .17, .27), (5, 6, 4), bone="Thigh*", mir=1, k=.03); s.ell((.57, .0, 1.30), (.12, .20, .26), (0, 8, 0), bone="Thigh*", mir=1, k=.03)
s.ell((.48, -.02, .86), (.17, .17, .15), bone="Shin*", mir=1, k=.02, mat="joint"); s.ell((.49, -.165, .875), (.155, .115, .155), bone="Shin*", mir=1, k=.012)
s.chain([(.49, .01, .76), (.52, .05, .52), (.53, .06, .27)], [.205, .235, .20], bone="Shin*", mir=1, k=.02); s.ell((.51, -.10, .55), (.20, .18, .25), (-4, 0, 3), bone="Shin*", mir=1, k=.03); s.ell((.66, .04, .55), (.12, .19, .23), bone="Shin*", mir=1, k=.03); s.chain([(.31 + .02, -.13, .31), (.52, -.22, .30), (.72, -.10, .31), (.75, .10, .31)], [.05, .055, .05, .045], bone="Shin*", mir=1, k=.015)
B((.545, .02, .135), (.225, .30, .13), "Foot*", (0, 0, 4), .07, .02, 1)
for x, y in ((-.165, -.315), (-.055, -.345), (.058, -.335), (.165, -.295)): B((.565 + x, y, .085), (.053, .115, .085), "Toe*", (0, 0, 4 + x * 40), .035, .008, 1)
s.box((0, 0, -.13), (2, 2, .13), op=-1, k=.002, rd=.002, mat=None)

# --- mai rua
def shell(C, U, V, Nn, R, cen, mat, bone, mir, ring=.80, seg=16, g=.030, depth=.040, back=.10):
    """vom elip: C tam dia, U V truc mat dia, Nn huong loi; R=(ru, rv, h); cen = tam vay (u,v) chuan hoa; mep chia seg o"""
    U, V, Nn = [np.array(a, float) / np.linalg.norm(a) for a in (U, V, Nn)]; cen = np.array(cen, float)
    for q in ((1, -1) if mir else (1,)):
        S = np.array([q, 1, 1]); c0, u0, v0, n0 = np.array(C, float) * S, U * S, V * S, Nn * S
        def f(X, Y, Z):
            x, y, z = X - c0[0], Y - c0[1], Z - c0[2]; u, v, w = [(x * A[0] + y * A[1] + z * A[2]) for A in (u0, v0, n0)]; a, b = u / R[0], v / R[1]; rho = np.sqrt(a * a + b * b)
            e = np.sqrt(a * a + b * b + (w / R[2]) ** 2); gr = np.sqrt((a / R[0]) ** 2 + (b / R[1]) ** 2 + (w / R[2] ** 2) ** 2); d = e * (e - 1) / np.maximum(gr, 1e-4)
            F1 = np.full(np.broadcast(a, b).shape, 9.); F2 = F1.copy()
            for p in cen: t = np.hypot(a - p[0], b - p[1]); F2 = np.where(t < F1, F1, np.minimum(F2, t)); F1 = np.minimum(F1, t)
            m = min(R[0], R[1]); inn = (F2 - F1) * m * .6; th = np.arctan2(b, a); ed = np.abs(((th / (2 * np.pi) * seg) % 1) - .5) * 2 * np.pi / seg * m * rho; rimd = np.abs(rho - ring) * m
            gd = np.where(rho < ring, np.minimum(inn, rimd), np.minimum(ed, rimd)); pl = np.clip(gd / g, 0, 1); pl = pl * pl * (3 - 2 * pl); d = d + depth * (1 - pl) - .012 * np.where(rho < ring, np.clip(gd / (g * 3), 0, 1), 0)
            return np.maximum(d, -w - back).astype(F32)
        L = np.max(R) * 1.08; s._add(f, c0 - L, c0 + L, .006, mat, bone[:-1] + (".L" if q > 0 else ".R") if bone.endswith("*") else bone)
        E = [c0 + u0 * math.cos(a) * R[0] * 1.0 + v0 * math.sin(a) * R[1] * 1.0 - n0 * .03 for a in np.linspace(0, 2 * np.pi, 33)]
        s.chain(E, [.052 if not mir else .046] * 33, smooth=False, bone=bone[:-1] + (".L" if q > 0 else ".R") if bone.endswith("*") else bone, k=.012, mat="rim" if mat == "patina" else mat)
hexc = lambda r: [(0, 0)] + [(r * math.cos(math.radians(a)), r * math.sin(math.radians(a))) for a in range(30, 390, 60)]
shell((.775, .02, 2.90), (.69, 0, -.72), (0, 1, 0), (.72, 0, .69), (.575, .50, .36), hexc(.60), "patina", "Pauldron*", True, ring=.80, seg=14, back=.06)
shell((0, .40, 2.40), (1, 0, 0), (0, -.05, 1), (0, 1, .05), (.64, .90, .56), [(0, .62), (0, .21), (0, -.21), (0, -.62), (.48, .44), (.56, .0), (.48, -.44), (-.48, .44), (-.56, 0), (-.48, -.44)], "patina", "Shell", False, ring=.80, seg=22, g=.036, depth=.045, back=.05)
s.ell((0, .30, 2.45), (.50, .20, .55), bone="Chest", k=.04, mat="joint")

def disp(x, y, z):
    st = 1 - ((y > .42) & (z > 1.45)) * 1.; sh = ((np.abs(x) > .55) & (z > 2.55)) * 1.; st = st * (1 - sh) * (1 - ((z > 2.95) & (y < -.16) & (np.abs(x) < .3)) * .85)
    c1, c2, v = cells(x, y, z, 3.1, 31); e = c2 - c1; plate = np.clip(e / .085, 0, 1); c1b, c2b, v2 = cells(x, y, z, 7.5, 12); chip = np.clip(1 - (c2b - c1b) / .05, 0, 1) * (noise(x, y, z, 2.1, 8) > .05)
    return st * (.030 * (1 - plate) ** 2 + .006 * chip) - .006 * noise(x, y, z, 5, 3) - .0035 * noise(x, y, z, 14, 4)
s.displace(disp)
mats = {"stone": (lin("#605D49"), 0, .20), "bracer": (lin("#5C5B47"), 0, .22), "belt": (lin("#56564400"[:7]), 0, .22), "joint": (lin("#35342B"), 0, .14), "dark": (lin("#1B1A16"), 0, .1), "eye": (lin("#F5B02E"), 0, .5), "patina": (lin("#315F54"), .4, .42), "rim": (lin("#465F4C"), .45, .42)}
def base(P, N, C, M, G):
    e = G.max(1) > .5; ax = np.abs(P[:, 0]); C[e] = lin("#1B1A16"); G[:] = 0; qx, qz = (ax - .115), (P[:, 2] - 3.285) + (ax - .115) * -.38
    q = np.maximum(np.abs(qx) / .058, np.abs(qz) / .021); so = (np.abs(qx) < .085) & (np.abs(qz) < .036) & (P[:, 1] < -.24); C[so] = lin("#1B1A16"); e = so & (q < 1); G[e] = (lin("#FFB52A") * np.clip(1.5 - q * .7, 0, 1)[:, None])[e]; C[e] = lin("#F5B02E")
    c1, c2, v = cells(P[:, 0], P[:, 1], P[:, 2], 3.1, 31); fc = (P[:, 2] > 2.95) & (P[:, 1] < -.16) & (np.abs(P[:, 0]) < .3); c2 = np.where(fc, c1 + 1, c2); st = (M[:, 0] < .1) & ~e; C[st] *= ((.80 + .40 * v[st]) * (1 - .55 * np.clip(1 - (c2 - c1)[st] / .05, 0, 1)))[:, None]
    n = noise(P[:, 0], P[:, 1], P[:, 2], 4, 40) + .6 * noise(P[:, 0], P[:, 1], P[:, 2], 12, 41); cv = s.convex(P, 4); b = M[:, 0] > .3
    r = np.clip(n * .9 - .12 - cv * .5, 0, .75)[:, None] * b[:, None]; C[:] = C * (1 - r) + lin("#254C46") * r; r2 = (np.clip(noise(P[:, 0], P[:, 1], P[:, 2], 6, 77) * 1.6 - .45, 0, .55) * b)[:, None]; C[:] = C * (1 - r2) + lin("#8C5B3A") * r2
    hl = (np.clip(cv * 1.8 - .12, 0, .55) * b)[:, None]; C[:] = C * (1 - hl) + lin("#5E9380") * hl; M[b, 0] = .45 + .3 * hl[b, 0]
    # hoi van that lung: ve ranh toi
    t = np.degrees(np.arctan2(P[:, 0] / .46, -(P[:, 1] - .035) / .355)); h = (P[:, 2] - 1.80) / .075; u = (t / 18.0) % 1 * 2 - 1; q = np.maximum(np.abs(u) / .86, np.abs(h)); z = (np.abs(P[:, 2] - 1.80) < .075) & (np.hypot(P[:, 0] / .46, (P[:, 1] - .035) / .355) > 1.02) & (np.abs(P[:, 0]) > .17) & (np.abs(P[:, 0]) < .62)
    key = ((q > .72) & (q < .95)) | ((np.abs(h) < .17) & (u > -.2) & (u < .74)) | ((np.abs(u + .12) < .14) & (h < .17) & (h > -.5)); C[z & key] *= .42
def moss(P, N, cv):
    n = noise(P[:, 0], P[:, 1], P[:, 2], 2.2, 77) + .55 * noise(P[:, 0], P[:, 1], P[:, 2], 6.5, 78); up = N[:, 2]; return ss(.16, .34, n - .42 + .40 * np.clip(up, 0, 1) + .16 * ss(.9, .1, P[:, 2]) - cv * .25) * .92 * (1 - ((P[:, 2] > 2.95) & (P[:, 1] < -.25)) * .8)
hi, lo = finish("HoVeDa", s, 8300, mats, base, moss, SZ, .06, aodist=.5); lo.name = "HoVe_Body"; bpy.data.objects.remove(hi)

# --- loi ngoc mat troi (khe vat lieu phat sang rieng)
c = Sculpt((-.44, -.60, 2.08), (.44, -.18, 2.98), .0075 if DRAFT else .0050); CC = np.array([0, -.385, 2.53])
def onch(x, z): return -.385 + .22 * (x * x) * 1.6 + .10 * (z - 2.53) ** 2 - .03 * (z - 2.53) * 0
for i in range(8):
    a = math.radians(i * 45); L = .365 if i % 2 == 0 else .315; P = [(r * math.sin(a), onch(r * math.sin(a), 2.53 + r * math.cos(a)), 2.53 + r * math.cos(a)) for r in (.15, .22, L)]; c.chain(P, [.052, .040, .004], bone="Core", k=.012, mat="ray", sq=(1, .9))
for R_, w in ((.185, .026), (.215, .012)): c.chain([(R_ * math.sin(a), onch(R_ * math.sin(a), 2.53 + R_ * math.cos(a)) - .012, 2.53 + R_ * math.cos(a)) for a in np.linspace(0, 2 * np.pi, 29)], [w] * 29, smooth=False, bone="Core", k=.006, mat="ray")
c.ell((0, -.395, 2.53), (.170, .095, .170), bone="Core", k=.004, mat="gem")
def cbase(P, N, C, M, G):
    q = np.hypot(P[:, 0], P[:, 2] - 2.53); g = q < .172; w = np.clip(1.2 - q / .16, 0, 1)[:, None]; sw = noise(P[:, 0], P[:, 1], P[:, 2], 14, 5)[:, None]; C[:] = lin("#C98A22"); G[:] = lin("#E88A12") * .55
    G[g] = (lin("#F79A14") * (1 - w) + lin("#FFE48A") * w + .12 * sw)[g]; C[g] = lin("#FFC24A")
chi, clo = finish("HoVeLoi", c, 620, {"ray": (lin("#D79A2B"), .2, .5), "gem": (lin("#FFB52E"), 0, .85)}, cbase, None, 512, .03, aodist=.1, symmetric=False); bpy.data.objects.remove(chi); clo.name = "Core"

BONES = mirror_bones([("Root", None, (0, 0, 0), (0, .3, 0)), ("Pelvis", "Root", (0, .04, 1.58), (0, .04, 1.82)), ("Belt", "Pelvis", (0, .04, 1.80), (0, -.3, 1.80)), ("Spine_01", "Pelvis", (0, .04, 1.84), (0, .04, 2.08)), ("Spine_02", "Spine_01", (0, .04, 2.08), (0, .04, 2.28)), ("Chest", "Spine_02", (0, .04, 2.28), (0, .04, 2.86)), ("Core", "Chest", (0, -.30, 2.53), (0, -.50, 2.53)), ("Shell", "Chest", (0, .40, 2.40), (0, .90, 2.40)), ("Neck", "Chest", (0, .03, 2.88), (0, -.08, 3.06)), ("Head", "Neck", (0, -.08, 3.06), (0, -.14, 3.58)),
    ("Shoulder*", "Chest", (.28, .04, 2.80), (.72, .03, 2.76)), ("Pauldron*", "Shoulder*", (.70, .02, 2.80), (1.02, .02, 3.12)), ("UpperArm*", "Shoulder*", (.82, .03, 2.72), (1.02, .05, 2.20)), ("ForeArm*", "UpperArm*", (1.02, .05, 2.20), (1.10, -.06, 1.36)), ("Hand*", "ForeArm*", (1.10, -.06, 1.36), (1.10, -.09, .95)),
    ("Thigh*", "Pelvis", (.35, .03, 1.55), (.48, -.03, .87)), ("Shin*", "Thigh*", (.48, -.03, .87), (.53, .07, .24)), ("Foot*", "Shin*", (.53, .07, .24), (.55, -.20, .08)), ("Toe*", "Foot*", (.55, -.22, .08), (.57, -.43, .08))])
arm = rig("Rig_HoVeDa", BONES); names = [b[0] for b in BONES]; skin(lo, arm, s.weights(verts(lo), names, .025), names, smooth=1); rigid(clo, arm, "Core"); rename_bones(arm); print("[BONES]", len(arm.data.bones))
bpy.ops.wm.save_as_mainfile(filepath=HERE + "/HoVeDa_model.blend")
studio((700, 900)); T = (0, .15, 1.82); F = []
for n, d in (("front", (0, -1, .02)), ("side", (1, 0, .02)), ("34", (.75, -1, .12)), ("back", (-.5, 1, .15))): F.append(f"{QA}/hv_{n}.png"); shot(F[-1], T, d, 3.95)
sheet(F, QA + "/hoveda_sheet.png", 4)
