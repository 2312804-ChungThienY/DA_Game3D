# -*- coding: utf-8 -*-
"""Clip 30 FPS cho hai trum. sh run.sh anim.py retda|tl [strip]. Than nhin -Y, goc = diem duoi dat (Ret Da) / mat nuoc hoac day ho (Thuong Luong).
Duong tam viet tu dau ve duoi; Rx(+) = cui dau."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from boss_lib import *
import pickle
WHO = sys.argv[sys.argv.index("--") + 1]; RD = WHO == "retda"; pi = math.pi
bpy.ops.wm.open_mainfile(filepath=f"{HERE}/{'RetDa' if RD else 'ThuongLuong'}_model.blend"); sc = bpy.context.scene
arm = next(o for o in sc.objects if o.type == 'ARMATURE'); S = Poser(arm); CL = []; D = pickle.load(open(f"{HERE}/{'retda' if RD else 'thuongluong'}.pkl", "rb"))
SP = [(f"Seg{i + 1}", y, k * .98) for i, (y, k) in enumerate(D["pos"])] + [("Tail", D["tail"], .75)] if RD else [(f"Seg{i + 1}", y, 0) for i, y in enumerate(D["cen"][:10])] + [("Tail", D["cen"][10], 0)]
BL = 9.2 if RD else 13.0; M = 70
sin = lambda t, T, ph=0., n=1: math.sin(2 * pi * (n * t / T + ph))
def res(pts): c = Curve(pts); return np.array([c.at(q)[0] for q in np.linspace(0, BL, M)])


HU = False
def lay(s, P, hd=(0, 0, 0), off=0., tw=0.):
    """P: duong tam (mang diem). off>0: than truot len truoc theo chinh duong nay."""
    c = P if isinstance(P, Curve) else Curve(P, 160, HU); p, t, u = c.at(-off) if not isinstance(P, Curve) else c.at(max(0, c.zero - off))
    z = c.zero if isinstance(P, Curve) else 0
    R = Rz(hd[1]) @ Rx(hd[0]) @ Ry(hd[2]); s.rot["Head"] = R; s.loc["Head"] = p - s.H["Head"]
    for n, y, l in SP:
        q = z + y - off; a, ta, ua = c.at(max(q, 0))
        if l: b, _, ub = c.at(max(q + l, .01)); ta = b - a; ua = ua + ub
        s.rot[n] = basis(ta, ua) @ Ry(tw * math.sin(y * 1.7)); s.loc[n] = a - s.H[n]


def chans(K, period=None):
    C = {}
    for f, d in K.items():
        for k, v in d.items(): C.setdefault(k, {})[f] = np.asarray(v, float).ravel()
    def go(t):
        o = {}
        for k, v in C.items():
            x = np.atleast_1d(track(v, t, period)) if len(v) > 1 else next(iter(v.values())); o[k] = x.reshape(-1, 3) if k == "P" else (float(x[0]) if len(x) == 1 else x)
        return o
    return go


def clip(name, T, fn, loop=False): CL.append(S.clip(name, T, fn, loop)); print("[CLIP]", name, T, flush=True)
def legs(s, t, T, n=1, sw=20, lf=16, curl=0., noise_=0.):
    for i in range(1, 9):
        for q, sg in (("L", 1), ("R", -1)):
            ph = i * .19 + (0 if sg > 0 else .5); a = 2 * pi * (n * t / T - ph); w = math.sin(a) * sw; l = max(0, math.cos(a)) * lf
            s.rot[f"Leg{i}U.{q}"] = Rz(-sg * w) @ Ry(-sg * (l - curl * .5)); s.rot[f"Leg{i}L.{q}"] = Ry(sg * (l * .7 + curl) + noise_ * sg * 14 * math.sin(a * 2 + i))
def mouth(s, c):
    g = lambda k: c.get(k, 0.); s.rot["Jaw"] = Rx(g("jw"))
    if RD:
        for q, sg in (("L", 1), ("R", -1)): s.rot[f"Mand.{q}"] = Rz(sg * g("mn")); s.rot[f"Ant.{q}"] = Rx(g("an")) @ Ry(sg * g("ay")); s.rot[f"Pin.{q}"] = Rz(sg * -g("pn"))
    else:
        for i in (1, 2):
            for q, sg in (("L", 1), ("R", -1)): s.rot[f"Fin{i}.{q}"] = Ry(-sg * (g("fn") + g("fw") * (i - 1.5))) @ Rz(sg * g("fz"))
def keyed(name, T, K, loop=False, extra=None, lg=None):
    f = chans(K, T if loop else None)
    def go(s, t):
        c = f(t)
        if extra: extra(c, t)
        lay(s, c["P"], c.get("hd", (0, 0, 0)), tw=c.get("tw", 0)); mouth(s, c)
        if RD: legs(s, t, *(lg or (T, 1, 6, 5)), curl=c.get("cl", 0), noise_=c.get("ns", 0))
    clip(name, T, go, loop)


# ================================================================ RET DA
def lower(a1, k2, zt=0., zmid=0.):
    """nua than sau nam dat: quan quanh chan co (r 1.05) toi goc a1, roi bung ra voi do cong k2; duoi nhac cao zt"""
    r = 1.05; a = 100.; p = np.array([r * math.cos(math.radians(a)), r * math.sin(math.radians(a)), 0]); h = a + 90; o = []; L_ = 6.3; ds = .35; q = 0.; q1 = max(0., math.radians(a1 - 100) * r)
    while q < L_:
        u = np.array(q / L_); o.append(p + [0, 0, .78 + zt * float(ss(.45, 1, u)) ** 1.5 + zmid * math.sin(pi * q / L_)]); k = 1 / r if q < q1 else k2 + (1 / r - k2) * math.exp(-(q - q1) / .5)
        h += math.degrees(k * ds / 2); p = p + ds * np.array([math.cos(math.radians(h)), math.sin(math.radians(h)), 0]); h += math.degrees(k * ds / 2); q += ds
    return o
def coil(neck, a1=120, k2=.42, zt=0., zmid=0.): return res([np.array(p, float) for p in neck] + lower(a1, k2, zt, zmid)[1:])
def line(h, x=lambda y: 0, n=26): return np.array([(x(y), y, h(y)) for y in np.linspace(0, BL, n)])
NI = [(0, -1.0, 2.1), (0, -.50, 2.58), (0, .12, 2.55), (0, .55, 2.0), (0, .60, 1.35), (.02, .80, .90)]
NR = [(0, -.35, 3.05), (0, .18, 3.38), (0, .78, 3.10), (0, 1.02, 2.35), (0, .92, 1.6), (0, .92, .98)]
NM = [(0, -2.1, 2.2), (0, -1.45, 2.72), (0, -.6, 2.70), (0, .10, 2.15), (0, .48, 1.45), (0, .76, .92)]
NH = [(0, -2.75, .42), (0, -2.42, 1.12), (0, -1.75, 1.72), (0, -.85, 1.72), (0, .0, 1.28), (0, .70, .90)]
NL = [(0, -.75, 1.75), (0, -.35, 2.25), (0, .22, 2.30), (0, .60, 1.85), (0, .62, 1.28), (.02, .80, .88)]
def retda():
    I = coil(NI); base = dict(P=I, hd=(12, 0, 0), jw=4, mn=0, an=0, ay=0, pn=0)
    def idle(c, t): b = sin(t, 45); c["P"] = c["P"] + np.linspace(1, 0, M)[:, None] ** 2 * [.10 * sin(t, 45, .2), 0, .07 * b]; c["hd"] = (12 + 2 * b, 5 * sin(t, 45, .1), 3 * b); c["jw"] = 5 + 5 * b; c["mn"] = 8 * sin(t, 45, 0, 2); c["an"] = 5 * sin(t, 45, .3); c["pn"] = 8 * sin(t, 45, .5)
    keyed("RetDa_Idle", 45, {0: base}, True, idle, (45, 1, 5, 4))
    def turn(c, t): w = sin(t, 20); c["P"] = c["P"] + np.linspace(1, 0, M)[:, None] * [.12 * w, 0, .04 * sin(t, 20, 0, 2)]; c["hd"] = (12, 10 * w, 0); c["mn"] = 6 * w
    keyed("RetDa_Turn", 20, {0: base}, True, turn, (20, 1, 24, 18))
    def move(s, t):
        lay(s, line(lambda y: .80 + .05 * sin(t, 24, -y / 4.2, 2) + .16 * math.exp(-y * y / 1.2), lambda y: .10 * sin(t, 24, -y / 6.)), (6 + 2 * sin(t, 24, 0, 2), 5 * sin(t, 24, .05), 0)); mouth(s, dict(jw=6, mn=7 * sin(t, 24), an=6 * sin(t, 24, .2, 2), pn=6 * sin(t, 24, .4))); legs(s, t, 24, 2, 26, 20)
    clip("RetDa_Move", 24, move, True)
    # --- chieu 1
    rear = dict(P=coil(NR, 105, .30), hd=(-8, 0, 0), jw=34, mn=30, an=-18, ay=10, pn=24, cl=10)
    keyed("RetDa_Slam", 60, {0: base, 6: dict(P=coil(NL, 128, .46), hd=(20, 0, 0), jw=2, mn=-6, an=6), 15: rear, 18: dict(rear, hd=(-14, 0, 0), jw=40), 23: dict(P=coil(NM, 100, .34, .5), hd=(44, 0, 0), jw=36, mn=34, an=-30), 28: dict(P=coil(NH, 100, .30, 1.1), hd=(82, 0, 0), jw=14, mn=10, an=-40, pn=34, cl=-8),
                               30: dict(P=coil([(0, -2.78, .18)] + NH[1:], 100, .32, .6), hd=(88, 0, 0), jw=6, mn=-4, an=14), 36: dict(P=coil([(0, -2.76, .24)] + NH[1:], 100, .34, .1), hd=(84, 0, 4), jw=6, mn=0, an=4), 45: dict(P=coil([(0, -1.95, 1.35), (0, -1.5, 1.95), (0, -.8, 2.2), (0, -.1, 1.9), (0, .35, 1.35), (0, .75, .88)], 112, .40), hd=(40, 0, -8), jw=16, mn=8), 52: dict(P=coil(NL, 118, .42), hd=(20, 0, 6), jw=10), 60: base},
          extra=lambda c, t: c.update(P=c["P"] + np.linspace(1, 0, M)[:, None] ** 3 * [.05 * sin(t, 3) * (28 < t < 37), 0, 0]), lg=(60, 2, 10, 8))
    # --- chieu 2
    keyed("RetDa_Sweep", 54, {0: base, 9: dict(P=coil(NL, 100, .16, 1.0), hd=(16, -14, 4), jw=6, mn=10, pn=10), 18: dict(P=coil([(.25, -.6, 1.9), (.2, -.2, 2.35), (.1, .35, 2.3), (0, .65, 1.8), (0, .62, 1.25), (.02, .80, .88)], 100, -.02, 2.3), hd=(14, -22, 8), jw=14, mn=20, pn=34),
                               21: dict(P=coil(NL, 150, .06, .35), hd=(14, -8, 4), jw=20, pn=30), 24: dict(P=coil(NL, 205, .08, .05), hd=(12, 6, 0), jw=24, pn=26), 28: dict(P=coil([(-.2, -.8, 1.85), (-.15, -.4, 2.3), (-.05, .2, 2.35), (0, .6, 1.9), (0, .62, 1.3), (.02, .80, .88)], 285, .12, .05), hd=(12, 20, -6), jw=18, mn=6, pn=20),
                               33: dict(P=coil(NL, 300, .30, .05), hd=(14, 16, -4), jw=10, pn=12), 42: dict(P=coil(NL, 215, .40, .10), hd=(14, 4, 0), jw=6, pn=4), 54: base}, lg=(54, 3, 12, 10))
    # --- lan: than truot theo chinh duong cua no roi cam xuong dat
    nose = [(0, -2.3, -9.5), (0, -2.35, -5), (0, -2.45, -2), (0, -2.55, -.4), (0, -2.45, .9), (0, -2.0, 1.75), (0, -1.55, 2.02)]; full = Curve(nose + [tuple(p) for p in I[::3]], 420); full.zero = full.L[np.argmin(np.linalg.norm(full.P - I[0], axis=1))]
    def dive(s, t):
        u = t / 60; off = track({0: 0, 6: -.25, 16: 2.6, 60: full.zero + .0}, t); off = min(off, full.zero); lay(s, full, (0, 0, 0), off=off); p, ta, _ = full.at(max(full.zero - off, 0)); pt = math.degrees(math.atan2(ta[2], ta[1])); k = float(ss(0, 10, np.array(float(t)))); s.rot["Head"] = Rx(12 * (1 - k) + (pt) * k); mouth(s, dict(jw=20 * (1 - u), mn=24 * sin(t, 10), an=-30 * k, pn=14)); legs(s, t, 60, 5, 24, 16)
    clip("RetDa_Dive", 60, dive)
    # --- chieu 3: goc = duoi dau, than thang
    low_ = lambda y: .78 + .10 * math.exp(-y * y / .8)
    def rumble(s, t): lay(s, line(lambda y: .78 + .03 * sin(t, 4, -y / 2), lambda y: .05 * sin(t, 3, y / 3)), (8 + 2 * sin(t, 4), 3 * sin(t, 6), 0)); mouth(s, dict(jw=10 + 6 * sin(t, 9), mn=14 * sin(t, 9), an=4 * sin(t, 4), pn=8)); legs(s, t, 36, 6, 18, 10)
    clip("RetDa_HoleRumble", 36, rumble, True)
    arch = lambda a, hz: line(lambda y: hz + a * math.exp(-(y - 1.9) ** 2 / 1.1) + (.78 - hz) * ss(0, 1.2, np.array(y)))
    run = dict(P=arch(.50, .62), hd=(20, 0, 0), jw=18, mn=22, an=-34, pn=10)
    keyed("RetDa_ChargeWindup", 18, {0: dict(P=arch(0, .78), hd=(8, 0, 0), jw=8, mn=0, an=0, pn=4), 9: dict(P=arch(.62, .52) + [0, .35, 0], hd=(34, 0, 0), jw=26, mn=30, an=-20, pn=20), 14: dict(P=arch(.70, .48) + [0, .42, 0], hd=(38, 0, 0), jw=30, mn=34, an=-26), 18: run}, extra=lambda c, t: c.update(mn=c["mn"] + 10 * sin(t, 4)), lg=(18, 2, 20, 10))
    def charge(c, t): c["P"] = np.array([(p[0] + .10 * sin(t, 18, -p[1] / 5), p[1], p[2] + .09 * sin(t, 18, -p[1] / 4.2, 2)) for p in c["P"]]); c["hd"] = (20 + 5 * sin(t, 18, 0, 2), 4 * sin(t, 18), 0); c["jw"] = 20 + 8 * sin(t, 18, 0, 2)
    keyed("RetDa_ChargeLoop", 18, {0: run}, True, charge, (18, 3, 34, 24))
    def slump(y, t=0): return .52 + .58 * math.exp(-(y - 1.7) ** 2 / .9) + .24 * ss(0, 1, np.array(y)) + 1.5 * ss(6.2, 9.2, np.array(y)) ** 1.4
    def stunp(t, T): return np.array([(.12 * sin(t, T, -y / 7, 2) * (y < 3) + .22 * sin(t, T, -y / 5, 2) * (y > 6), y, slump(y) + .03 * sin(t, T, y / 5, 3)) for y in np.linspace(0, BL, 26)])
    def stun(c, t): c["P"] = stunp(t, 120); c["hd"] = (22 + 5 * sin(t, 120, .1, 3), 12 * sin(t, 120, 0, 2), 13 * sin(t, 120, .25, 2)); c["jw"] = 16 + 8 * sin(t, 120, 0, 4); c["mn"] = 14 + 10 * sin(t, 120, .2, 4); c["an"] = -20 + 10 * sin(t, 120, .1, 3); c["ay"] = 12 * sin(t, 120, .3, 2); c["pn"] = 14 + 14 * sin(t, 120, 0, 5)
    z = dict(P=stunp(0, 120), hd=(22 + 5 * math.sin(.2 * pi), 0, 13), jw=16, mn=14 + 10 * math.sin(.4 * pi), an=-14, ay=11, pn=14); keyed("RetDa_StunLoop", 120, {0: z}, True, stun, (120, 3, 6, 5))
    keyed("RetDa_StunRecovery", 30, {0: z, 8: dict(P=arch(.2, .95) + [0, .2, 0], hd=(-6, 18, -14), jw=30, mn=30, an=10, pn=24), 13: dict(hd=(0, -18, 14), jw=24), 18: dict(P=arch(.35, .85) + [0, .3, 0], hd=(6, 10, -6), jw=16, mn=6), 30: dict(P=arch(0, .78), hd=(8, 0, 0), jw=8, mn=0, an=0, ay=0, pn=4)}, lg=(30, 2, 16, 12))
    keyed("RetDa_Hurt", 14, {0: z, 3: dict(P=z["P"] + np.linspace(1, 0, M if len(z["P"]) == M else 26)[:, None] ** 2 * [.18, .30, .42], hd=(-10, 20, -20), jw=38, mn=36, an=-44, pn=34), 7: dict(P=z["P"] + np.linspace(1, 0, 26)[:, None] ** 2 * [-.06, .12, .08], hd=(30, -10, 10), jw=20, mn=18), 14: z}, lg=(14, 1, 14, 12))
    flat = np.array([(.35 * math.sin(y * 1.1), y, .40) for y in np.linspace(0, BL, 26)])
    keyed("RetDa_Death", 50, {0: z, 7: dict(P=np.array([(0, y + .25 * math.exp(-y), .78 + 1.5 * math.exp(-(y - .2) ** 2 / 1.6) + .9 * ss(6, 9, np.array(y))) for y in np.linspace(0, BL, 26)]), hd=(-28, 10, 0), jw=44, mn=40, an=-50, pn=40, cl=0, ns=1), 14: dict(P=np.array([(.2 * math.sin(y), y, .78 + 1.15 * math.exp(-(y - .3) ** 2 / 1.6)) for y in np.linspace(0, BL, 26)]), hd=(-10, -22, 18), jw=34, mn=20, ns=1),
                              24: dict(P=flat + [0, 0, .06], hd=(26, 6, 30), jw=20, mn=34, an=-10, pn=10, cl=40, tw=14, ns=0), 29: dict(P=flat + [0, 0, .12], hd=(18, 8, 34), jw=26, cl=52), 36: dict(P=flat, hd=(24, 8, 38), jw=20, mn=26, an=4, pn=0, cl=62, tw=20), 50: dict(P=flat, hd=(24, 8, 38), jw=18, mn=24, an=6, pn=-4, cl=66, tw=20)}, lg=(50, 4, 8, 6))


# ================================================================ THUONG LUONG
def tl():
    BODY = [(0, 1.5, -1.05), (0, 2.7, -.85), (0, 3.8, -.10), (0, 4.9, -.12), (0, 6.1, -1.0), (0, 7.6, -1.35), (0, 9.2, -1.2), (0, 10.8, -.7), (0, 12.4, -.6)]
    W = lambda neck, b=BODY: res(neck + b)
    nI = [(0, -1.15, 2.15), (0, -.60, 2.66), (0, .05, 2.58), (0, .42, 1.95), (0, .40, 1.1), (0, .55, .1)]; nR = [(0, -.35, 3.0), (0, .30, 3.35), (0, .95, 3.05), (0, 1.15, 2.2), (0, .85, 1.1), (0, .65, .1)]
    nF = [(0, -1.9, 1.9), (0, -1.25, 2.42), (0, -.45, 2.40), (0, .15, 1.85), (0, .35, 1.05), (0, .55, .1)]; nD = [(0, -1.35, 1.25), (0, -.95, 1.85), (0, -.35, 2.05), (0, .15, 1.65), (0, .35, .95), (0, .55, .05)]
    base = dict(P=W(nI), hd=(10, 0, 0), jw=8, fn=0, fw=0, fz=0)
    fade = np.linspace(1, 0, M)[:, None] ** 1.5
    def idle(c, t): b = sin(t, 48); c["P"] = c["P"] + fade * [.14 * sin(t, 48, .2), 0, .10 * b] + np.array([[0, 0, .07 * sin(t, 48, -y / 5)] for y in np.linspace(0, BL, M)]); c["hd"] = (10 + 3 * sin(t, 48, .1), 4 * sin(t, 48, .3), 3 * b); c["jw"] = 8 + 5 * b; c["fn"] = 14 * sin(t, 48, .25)
    keyed("ThuongLuong_Idle", 48, {0: base}, True, idle)
    def turn(c, t): w = sin(t, 22); c["P"] = c["P"] + fade * [.22 * w, 0, 0]; c["hd"] = (10, 14 * w, 5 * w); c["fn"] = 20 * w
    keyed("ThuongLuong_Turn", 22, {0: base}, True, turn)
    def swim(s, t): lay(s, line(lambda y: .04 * sin(t, 30, -y / 6), lambda y: (.10 + .028 * y) * sin(t, 30, -y / 6.5)), (0, 6 * sin(t, 30, .15), 0)); mouth(s, dict(jw=3, fn=-18 + 22 * sin(t, 30), fz=-16 + 12 * sin(t, 30, .25)))
    clip("ThuongLuong_Swim", 30, swim, True)
    # lan: truot theo duong cua minh, vong qua mat nuoc
    nose = [(0, 9.5, -1.95), (0, 5.0, -1.95), (0, 1.5, -1.95), (0, -1.0, -1.95), (0, -2.1, -1.5), (0, -2.55, -.4), (0, -2.50, .9), (0, -2.05, 1.75)]; full = Curve(nose + [tuple(p) for p in base["P"][::3]], 460); full.zero = full.L[np.argmin(np.linalg.norm(full.P - base["P"][0], axis=1))]
    def dive(s, t):
        off = min(track({0: 0, 4: .5, 10: 4.2, 24: full.zero - .1}, t), full.zero); lay(s, full, off=off); p, ta, _ = full.at(max(full.zero - off, 0)); pt = math.degrees(math.atan2(ta[2], ta[1])); k = float(ss(0, 6, np.array(float(t)))); s.rot["Head"] = Rx(10 * (1 - k) + pt * k); mouth(s, dict(jw=14 * (1 - k), fn=-30 * k, fz=-20 * k))
    clip("ThuongLuong_Dive", 24, dive)
    under = res([(0, -.6, -2.0), (0, 1, -2.0), (0, 4, -2.0), (0, 8, -1.9), (0, 13, -1.7)]); mid = W([(0, -.65, .6), (0, -.15, .75), (0, .25, .2), (0, .5, -.6), (0, .8, -1.2), (0, 1.1, -1.5)], [(0, 1.9, -1.6), (0, 3, -1.4), (0, 4.2, -.9), (0, 5.4, -.9), (0, 6.6, -1.4), (0, 8, -1.6), (0, 9.5, -1.5), (0, 11, -1.2), (0, 12.6, -1)])
    keyed("ThuongLuong_Emerge", 30, {0: dict(P=under, hd=(-30, 0, 0), jw=4, fn=-30, fz=-20), 9: dict(P=mid, hd=(-38, 0, 0), jw=12), 18: dict(P=W(nR), hd=(-20, 8, 6), jw=40, fn=34, fz=10), 24: dict(P=W(nF), hd=(16, -5, -4), jw=26, fn=10, fz=0), 30: base})
    # --- chieu 1: duoi dung len bao truoc, quat thang -Y
    def tail(up, n=14): return res([(0, 4.1, -2.1), (0, 3.0, -2.1), (0, 2.0, -2.0), (0, 1.1, -1.7), (0, .50, -.9)] + up)
    tv = lambda b, x=0, h=1.: [(x * .1, .30, .5 * h), (x * .3, .30 + b * .1, 2.0 * h), (x * .6, .30 + b * .4, 3.6 * h), (x, .25 + b, 5.2 * h), (x * 1.3, b * 1.9, 6.8 * h), (x * 1.4, b * 2.6, 8.2 * h)]
    hid = dict(hd=(0, 0, 0), jw=2, fn=-20, fz=-20, fw=0); lowt = res([(0, 4.1, -2.1), (0, 2.4, -2.1), (0, 0, -2.0), (0, -2.0, -1.9), (0, -4.0, -1.8), (0, -6, -1.7), (0, -8.8, -1.7)])
    global HU; HU = True
    keyed("ThuongLuong_WaveTelegraph", 30, {0: dict(hid, P=lowt), 8: dict(P=tail([(0, .2, .0), (0, .1, 1.0), (0, -.3, 2.0), (0, -.9, 2.8), (0, -1.6, 3.2), (0, -3, 3.6)])), 18: dict(P=tail(tv(.6, .35))), 26: dict(P=tail(tv(1.5, -.2))), 30: dict(P=tail(tv(1.8, 0)))})
    slap = tail([(0, -.35, .30), (0, -1.9, .85), (0, -4.0, .80), (0, -6.2, .74), (0, -8.6, .72)])
    keyed("ThuongLuong_Strike", 32, {0: dict(hid, P=tail(tv(1.8, 0))), 3: dict(P=tail([(0, .1, .6), (0, -.6, 2.2), (0, -1.6, 3.6), (0, -3.0, 4.8), (0, -4.8, 5.4), (0, -6.4, 5.5)])), 6: dict(P=slap), 9: dict(P=slap + np.linspace(0, 1, M)[:, None] ** 2 * [0, 0, .18]), 12: dict(P=slap), 20: dict(P=tail([(.1, -.2, .35), (.4, -1.4, .95), (.9, -2.8, 1.0), (1.2, -4.2, .8), (1.0, -5.6, .72)])), 32: dict(P=lowt)})
    # --- chieu 2
    HU = False
    def vib(c, t): c["P"] = c["P"] + fade ** 2 * [.035 * sin(t, 3) * (24 <= t <= 43), 0, .02 * sin(t, 4) * (24 <= t <= 43)]
    keyed("ThuongLuong_Cannon", 66, {0: base, 10: dict(P=W(nR), hd=(-16, 0, 0), jw=30, fn=24), 22: dict(P=W([(0, -.15, 3.05), (0, .5, 3.40), (0, 1.15, 3.05), (0, 1.3, 2.2), (0, .95, 1.1), (0, .65, .1)]), hd=(-6, 0, 0), jw=52, fn=34, fz=10), 25: dict(P=W(nF), hd=(20, 0, 0), jw=50, fn=-10), 42: dict(P=W([(p[0], p[1] - .12, p[2] - .08) for p in nF]), hd=(20, 0, 0), jw=48, fn=-16), 50: dict(P=W(nD), hd=(38, 6, 5), jw=30, fn=10, fz=0), 57: dict(P=W([(p[0], p[1], p[2] + .10) for p in nD]), hd=(30, -5, -4), jw=24), 66: base}, extra=vib)
    # --- chieu 3
    nL = [(0, -4.35, 2.3), (0, -3.75, 2.95), (0, -2.6, 3.25), (0, -1.4, 2.95), (0, -.4, 2.0), (0, .3, .7)]; nP = [(0, -4.95, .95), (0, -4.75, 1.7), (0, -4.1, 2.45), (0, -2.9, 2.75), (0, -1.5, 2.3), (0, -.2, .9)]
    B2 = [(0, .9, -.5), (0, 2.1, -1.1), (0, 3.5, -1.2), (0, 5, -1.2), (0, 7, -1.3), (0, 9, -1.3), (0, 11, -1)]
    keyed("ThuongLuong_Bite", 30, {0: base, 8: dict(P=W(nR), hd=(-18, 0, 0), jw=44, fn=26, fz=0), 12: dict(P=W([(0, -.2, 3.1), (0, .45, 3.45), (0, 1.1, 3.1), (0, 1.25, 2.2), (0, .95, 1.1), (0, .65, .1)]), hd=(-10, 0, 0), jw=54), 17: dict(P=W(nL, B2), hd=(40, 0, 0), jw=56, fn=-20, fz=-20), 20: dict(P=W(nP, B2), hd=(74, 0, 0), jw=44), 22: dict(P=W([(0, -4.95, .72)] + nP[1:], B2), hd=(80, 0, 0), jw=4), 26: dict(P=W([(0, -4.6, 1.0), (0, -4.3, 1.7)] + nP[2:], B2), hd=(62, 0, 10), jw=8), 30: dict(P=W([(0, -3.4, 1.35), (0, -2.9, 1.95), (0, -2.1, 2.2), (0, -1.1, 1.9), (0, -.2, 1.2), (0, .4, .2)], B2), hd=(40, 0, 0), jw=10, fn=0)})
    # --- mac can: goc = day ho, than thang (Unity uon theo cung)
    rad = lambda y: np.interp(y, [0, 3.6, 8, 11, 13], [.42, .55, .42, .20, .16])
    def lie(t, T): return np.array([(.10 * sin(t, T, -y / 8, 2) + .40 * ss(8, 12.5, np.array(y)) * sin(t, T, -y / 6, 6) * (.5 + .5 * sin(t, T, 0, 2)), y, rad(y) + .05 * max(0, sin(t, T, 0, 3)) * math.exp(-(y - 3) ** 2 / 4) + .45 * ss(9, 12.5, np.array(y)) * max(0, sin(t, T, .1, 6)) * (.5 + .5 * sin(t, T, 0, 2))) for y in np.linspace(0, BL, 34)])
    z = dict(P=lie(0, 180), hd=(4, 0, 16), jw=20, fn=-30, fz=0, fw=0)
    def strand(c, t): g = sin(t, 180, 0, 5); c["P"] = lie(t, 180) + np.linspace(1, 0, 34)[:, None] ** 4 * [0, 0, .10 * max(0, g)]; c["hd"] = (4 - 5 * max(0, g), 6 * sin(t, 180, 0, 2), 16 + 4 * sin(t, 180, 0, 2)); c["jw"] = 20 + 14 * g; c["fn"] = -30 + 8 * sin(t, 180, 0, 5)
    keyed("ThuongLuong_StrandedLoop", 180, {0: z}, True, strand)
    up1 = z["P"] + np.array([[0, .3 * math.exp(-y), 1.1 * math.exp(-(y - .3) ** 2 / 2.2)] for y in np.linspace(0, BL, 34)])
    keyed("ThuongLuong_StrandedRecovery", 36, {0: z, 12: dict(P=up1, hd=(-22, 12, -10), jw=44, fn=20), 20: dict(P=z["P"] + np.array([[.2 * math.sin(y), 0, .5 * math.exp(-(y - .6) ** 2 / 2.2) + .2] for y in np.linspace(0, BL, 34)]), hd=(0, -10, 6), jw=20, fn=-10), 36: dict(P=line(lambda y: .75, n=34), hd=(0, 0, 0), jw=5, fn=-20, fz=-16)})
    e34 = np.linspace(1, 0, 34)[:, None]
    keyed("ThuongLuong_Hurt", 14, {0: z, 3: dict(P=z["P"] + e34 ** 4 * [.25, .30, .55], hd=(-22, 18, -14), jw=52, fn=20), 7: dict(P=z["P"] + e34 ** 4 * [-.08, .08, .12], hd=(14, -8, 22), jw=26, fn=-20), 14: z})
    end = np.array([(.45 * math.sin(y * .8), y, rad(y) * .92) for y in np.linspace(0, BL, 34)])
    keyed("ThuongLuong_Death", 55, {0: z, 8: dict(P=z["P"] + np.array([[0, .4 * math.exp(-y), 2.1 * math.exp(-(y - .2) ** 2 / 3)] for y in np.linspace(0, BL, 34)]), hd=(-40, 8, 0), jw=56, fn=40), 17: dict(P=z["P"] + np.array([[.5 * math.sin(y), .2, 1.5 * math.exp(-(y - .4) ** 2 / 3) + .5 * ss(8, 12, np.array(y))] for y in np.linspace(0, BL, 34)]), hd=(-14, -24, 14), jw=46, fn=10), 28: dict(P=end, hd=(10, 6, 34), jw=26, fn=-34, tw=6), 32: dict(P=end + e34 ** 4 * [0, 0, .12], hd=(4, 7, 34), jw=32), 40: dict(P=end, hd=(10, 8, 40), jw=22, tw=10, fn=-40), 55: dict(P=end, hd=(10, 8, 42), jw=16, tw=10, fn=-40)})


(retda if RD else tl)()
N = "RetDa" if RD else "ThuongLuong"; obs = [o for o in sc.objects if o.type == 'MESH' and o.parent == arm]; export_rig(N, arm, obs, CL); bpy.ops.wm.save_as_mainfile(filepath=f"{HERE}/{N}.blend")
if "strip" in sys.argv:
    for t in arm.animation_data.nla_tracks: t.mute = True
    studio((520, 330), 10, .6, 3.4); import itertools
    SH = {"RetDa_Slam": (0, 18, 24, 29, 45), "RetDa_Sweep": (9, 18, 22, 27, 36), "RetDa_Dive": (0, 12, 22, 34, 50), "RetDa_ChargeLoop": (0, 6, 9, 12, 15), "RetDa_StunLoop": (0, 20, 40, 60, 90), "RetDa_Death": (7, 14, 24, 36, 50)} if RD else \
         {"ThuongLuong_Idle": (0, 12, 24, 36, 40), "ThuongLuong_Dive": (2, 6, 10, 15, 23), "ThuongLuong_Emerge": (2, 9, 14, 18, 25), "ThuongLuong_WaveTelegraph": (4, 8, 14, 20, 30), "ThuongLuong_Strike": (2, 4, 6, 15, 24), "ThuongLuong_Cannon": (10, 22, 26, 40, 52), "ThuongLuong_Bite": (8, 12, 16, 20, 27), "ThuongLuong_StrandedLoop": (0, 10, 40, 80, 120), "ThuongLuong_Death": (8, 17, 28, 40, 55)}
    g = bpy.data.meshes.new("g"); g.from_pydata([(-20, -20, 0), (20, -20, 0), (20, 20, 0), (-20, 20, 0)], [], [(0, 1, 2, 3)]); go = bpy.data.objects.new("g", g); sc.collection.objects.link(go); gm = bpy.data.materials.new("gm"); gm.use_nodes = True; bs = next(n for n in gm.node_tree.nodes if n.type == 'BSDF_PRINCIPLED'); bs.inputs["Base Color"].default_value = (.35, .31, .25, 1) if RD else (.03, .12, .14, 1); bs.inputs["Alpha"].default_value = 1 if RD else .55; g.materials.append(gm)
    for n, fr in SH.items():
        a = bpy.data.actions[n]; arm.animation_data.action = a
        if a.slots: arm.animation_data.action_slot = a.slots[0]
        for k, f in enumerate(fr): sc.frame_set(f); shot(f"{QA}/strip/{n}_{k}.png", (0, 1.2 if RD else 1.6, .9), (1, -.75, .32), 11 if RD else 14)
