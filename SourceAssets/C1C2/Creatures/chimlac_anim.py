import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import ca; from ca import *
sc, arm, S = load("ChimLac"); ONLY = sys.argv[sys.argv.index("--") + 1] if len(sys.argv) > sys.argv.index("--") + 1 else ""; TX = ART + "/Textures/"
Z4 = (0, 0, 0, 0)
def bird(s, c):
    """f fold 0..1, lf nang canh, sw quet sau, tw xoan, e/h/fa = gap khuyu/ban/quat theo nhip (Ry), hb = gap phang ban canh; hau to L/R de lech ben"""
    g = lambda k, d=0.: c.get(k, d); s.loc["Pelvis"] = (g("x"), g("y"), g("z")); s.rot["Pelvis"] = Rz(g("yaw")) @ Ry(g("rol")) @ Rx(g("pit")); s.rot["Spine"] = Rz(g("sy") * .5) @ Rx(g("sp") * .5); s.rot["Chest"] = Rz(g("sy") * .5) @ Rx(g("sp") * .5)
    n = np.array(c.get("N", (0, 0, 0, 0)), float)
    for i in range(4): s.rot[f"Neck_0{i+1}"] = Rz(g("ny") * .25) @ Ry(g("nr") * .25) @ Rx(n[i])
    s.rot["Head"] = Rz(g("hy")) @ Ry(g("hr")) @ Rx(g("hp")); s.rot["LowerBeak"] = Rx(g("jw")); s.rot["Crest_01"] = Rx(g("cr")); s.rot["Crest_02"] = Rx(g("cr") * .8)
    for q, sg in (("L", 1), ("R", -1)):
        w = lambda k, d=0.: c.get(k, d) + c.get(k + q, 0.); f = w("f"); s.rot[f"Crest_03_{q}"] = Rz(sg * g("cs")) @ Rx(g("cr"))
        s.loc[f"WingShoulder_{q}"] = (sg * .085 * f, .10 * f, .22 * f); s.rot[f"WingShoulder_{q}"] = Rx(-33 * f + w("tw")) @ Ry(sg * (84 * f - w("lf") * .55)); s.rot[f"WingUpper_{q}"] = Rz(sg * (75 * f + w("sw"))) @ Ry(-sg * w("lf") * .45); s.rot[f"WingFore_{q}"] = Rz(sg * (-72 * f + w("eb"))) @ Ry(-sg * w("e")); s.rot[f"WingHand_{q}"] = Rz(sg * (6 * f + w("hb"))) @ Ry(-sg * w("h")); s.rot[f"FeatherFan_{q}"] = Rz(sg * (62 * f + w("fs"))) @ Ry(-sg * w("fa"))
        v = np.array(c.get("F" + q, Z4), float); k = g("lg", 0.); s.solve("Pelvis"); D, P = s.D["Pelvis"], s.P["Pelvis"]; n_ = f"Talon_{q}"; a = s.H[n_] + v[:3]; b = P + D @ (np.array([sg * .16, .30 + .0, .62]) + v[:3] * [1, 1, 1] - s.H["Pelvis"]); fd = np.array(Quaternion().slerp((Matrix(D.tolist()) @ Matrix(Rx(52).tolist())).to_quaternion(), float(np.clip(k, 0, 1))).to_matrix()) @ Rx(v[3]); s.ik(f"Thigh_{q}", f"Shin_{q}", n_, a * (1 - k) + b * k, fd, D @ np.array([sg * .1, 1, .2]))
        s.rot[f"TailFan_{q}"] = Rz(-sg * g("tf"))
    for i in (1, 2, 3): s.rot[f"Tail_0{i}"] = Rz(g(f"ty{i}", g("ty"))) @ Rx(g(f"t{i}"))
def wav(c, t, T, a=1., n=1):
    for i in (1, 2, 3): c[f"t{i}"] = c.get(f"t{i}", 0) + a * (2 + 4 * i) * sin(t, T, -.17 * i, n); c[f"ty{i}"] = c.get(f"ty{i}", c.get("ty", 0)) + a * (1 + 3 * i) * sin(t, T, .2 - .17 * i, n)
    c["cr"] = c.get("cr", 0) + a * 7 * sin(t, T, -.2, n); c["cs"] = c.get("cs", 0) + a * 5 * sin(t, T, -.05, n); return c
P0 = dict(x=0, y=0, z=0, yaw=0, rol=0, pit=0, sp=0, sy=0, N=(0, 0, 0, 0), ny=0, nr=0, hp=0, hy=0, hr=0, jw=0, cr=0, cs=0, f=1, lf=0, sw=0, tw=0, e=0, h=0, fa=0, eb=0, hb=0, fs=0, FL=Z4, FR=Z4, lg=0, t1=0, t2=0, t3=0, tf=0)
def perched(s, t):
    T = 48; w = sin(t, T); d = dict(P0, z=.008 * w, sp=1.2 * w, N=(1.5 * w, -1.5 * w, 1 * sin(t, T, -.1), -1 * w), lf=-1.5 * w, tw=.8 * w); a = track({0: 0, 6: 0, 11: 26, 22: 26, 27: -18, 37: -18, 43: 0, 48: 0}, t); d.update(hy=a * .55, ny=a * .9, hr=a * .25, hp=-3 * abs(a) / 26); bird(s, wav(d, t, T, .30))
clip("ChimLac_Perched", 48, perched, True)
# tu the bay: than nghieng ngang, co duoi truoc, chan co ve sau
FY = dict(P0, f=0, pit=24, z=.25, N=(6, 10, -6, -22), hp=-10, lg=1, t1=22, t2=8, t3=4, tf=8)
def flap(t, T, A=34., c0=6., ph=0.):
    """canh dap: ha xuong manh (truoc), nang len gap co tay"""
    a = 2 * pi * (t / T + ph); up = math.cos(a); dn = math.sin(a); return dict(lf=c0 + A * up, e=-(A * .28) * dn + 4, h=-(A * .55) * dn, fa=-(A * .42) * dn, eb=-16 * max(0, -dn), hb=30 * max(0, -dn), fs=14 * max(0, -dn), sw=9 * max(0, -dn) - 8 * max(0, dn), tw=10 * dn)
def fly(s, t): T = 30; d = dict(FY); d.update(flap(t, T)); w = math.sin(2 * pi * t / T); d.update(z=.25 + .085 * w, sp=-3 * w, N=(6 - 3 * w, 10 + 2 * w, -6, -22 + 2 * w)); bird(s, wav(d, t, T, .75))
clip("ChimLac_Fly", 30, fly, True)
ex = lambda a, T: (lambda c, t: wav(c, t, T, a))
FL = {k: v for k, v in {**FY, **flap(0, 30)}.items()}
keyed("ChimLac_Land", 24, {0: dict(FL), 6: dict(pit=-6, sp=-10, z=.34, lf=-6, e=-6, h=-14, fa=-10, tw=-24, sw=-10, eb=0, hb=0, fs=-6, N=(0, 14, 4, -10), hp=6, lg=.55, t1=34, t2=14, tf=18), 11: dict(pit=-12, sp=-10, z=.16, lf=44, e=8, h=12, fa=8, tw=-26, hb=10, lg=.0, FL=(0, -.06, 0, -8), FR=(0, -.06, 0, -8), t1=30, tf=20), 15: dict(pit=4, sp=6, z=-.16, lf=26, e=4, h=0, fa=0, tw=-8, sw=8, N=(6, 6, -6, -4), hp=0, FL=Z4, FR=Z4, t1=10, t2=0, tf=10, f=.15), 20: dict(pit=1, sp=1, z=-.03, f=.82, lf=6, tw=0, sw=0, hb=0, fs=0, N=(2, 2, 0, -2), t1=2, tf=2), 24: dict(P0)}, bird, extra=ex(.35, 24))
# SAT CANH: F1-18 xoe canh, F19-26 quat hai canh ve truoc, F27-48 hoi
keyed("ChimLac_WingSlash", 48, {0: dict(P0), 6: dict(z=-.06, sp=6, f=.45, lf=10, N=(8, 6, -4, -6), t1=6), 12: dict(z=.05, pit=-8, sp=-12, f=0, lf=40, e=10, h=10, fa=8, sw=16, tw=-12, N=(-10, 4, 8, 4), hp=8, jw=8, t1=14, tf=14, cr=-14), 18: dict(z=.07, pit=-11, sp=-15, f=0, lf=50, e=14, h=16, fa=12, sw=22, tw=-18, N=(-12, 2, 10, 6), hp=8, jw=14, t1=18, tf=18, cr=-18),
    20: dict(z=.02, pit=-2, sp=0, lf=22, e=4, h=14, fa=16, sw=-14, tw=-30, N=(4, 6, 0, -6), hp=0, jw=24, t1=6), 22: dict(z=-.04, pit=7, sp=12, lf=-6, e=-14, h=-10, fa=-4, sw=-46, tw=-40, eb=-8, N=(16, 10, -8, -14), hp=-6, jw=26, t1=-4, t2=-6, cr=14), 26: dict(z=-.07, pit=10, sp=15, lf=-24, e=-18, h=-22, fa=-16, sw=-52, tw=-34, eb=-10, N=(18, 12, -8, -16), hp=-8, jw=16, t1=-8, t2=-10, tf=10, cr=16),
    34: dict(z=-.02, pit=3, sp=4, lf=2, e=-2, h=0, fa=2, sw=-14, tw=-10, eb=0, f=.10, N=(6, 6, -2, -6), hp=-2, jw=3, t1=2, t2=0, tf=4, cr=4), 42: dict(z=0, pit=0, sp=0, f=.86, lf=4, sw=0, tw=0, N=(1, 1, 0, -1), hp=0, jw=0, t1=0), 48: dict(P0)}, bird, extra=ex(.25, 48))
# SA XUONG: F1-20 lay da tren cao, F21-30 lao thang, F31-56 voi canh bay len
keyed("ChimLac_DiveSwoop", 56, {0: dict(FL), 8: dict(pit=-16, sp=-12, z=.55, lf=-10, e=-8, h=-16, fa=-12, tw=-16, sw=-6, eb=0, hb=0, fs=0, N=(-4, 10, 10, 0), hp=6, t1=34, t2=12, lg=.8), 14: dict(pit=0, sp=0, z=.68, lf=52, e=10, h=12, fa=10, tw=-6, sw=6, N=(10, 18, 2, -10), hp=2, t1=24, tf=16), 20: dict(pit=44, sp=8, z=.60, lf=46, e=4, h=0, fa=0, sw=26, hb=24, fs=16, tw=0, N=(16, 12, -14, -26), hp=-14, t1=10, t2=4, t3=0, lg=1, tf=2, cr=20),
    23: dict(pit=58, sp=6, z=.25, lf=40, e=0, h=-4, fa=-4, sw=42, hb=40, fs=26, N=(16, 10, -14, -26), hp=-14, t1=-2, t2=-2, cr=26, jw=8), 27: dict(pit=56, sp=4, z=.05, lf=38, sw=44, hb=42, fs=28, N=(14, 10, -12, -24), hp=-12, t1=-4, jw=14, lg=1), 30: dict(pit=30, sp=-6, z=-.05, lf=30, e=6, h=6, fa=6, sw=16, hb=10, fs=4, tw=-22, N=(4, 8, 0, -12), hp=-4, jw=4, t1=20, t2=12, lg=.45, FL=(0, -.10, -.05, -16), FR=(0, -.10, -.05, -16), tf=22),
    35: dict(pit=-6, sp=-10, z=.06, lf=-22, e=-12, h=-20, fa=-16, sw=-8, hb=0, fs=0, tw=-14, N=(-4, 8, 8, -4), hp=0, jw=0, t1=30, lg=.7, FL=Z4, FR=Z4, cr=0), 41: dict(pit=-18, sp=-8, z=.26, lf=46, e=6, h=16, fa=12, sw=10, hb=22, fs=10, tw=-6, N=(-6, 8, 8, 0), t1=34, lg=1, tf=10), 47: dict(pit=-8, sp=-6, z=.40, lf=-24, e=-8, h=-18, fa=-14, sw=-6, hb=0, fs=0, t1=32), 56: dict(FL)}, bird, extra=ex(.5, 56))
# BAO GIO: F1-24 hu, F25-42 quay canh, F43-66 hoi
def stormx(c, t):
    wav(c, t, 33, .4); k = ss(22, 27, t) * ss(44, 39, t)
    if k > 0: a = 2 * pi * (t - 24) / 9; c["lf"] += k * 24 * math.cos(a); c["e"] = c.get("e", 0) - k * 8 * math.sin(a); c["h"] = c.get("h", 0) - k * 16 * math.sin(a); c["fa"] = c.get("fa", 0) - k * 12 * math.sin(a); c["sw"] += k * 12 * math.sin(a); c["jw"] += 4 * k * math.sin(a * 2)
keyed("ChimLac_Storm", 66, {0: dict(P0), 8: dict(z=-.10, sp=14, f=.65, lf=6, N=(16, 14, 4, 6), hp=10, t1=6), 18: dict(z=.06, pit=-12, sp=-18, f=0, lf=42, e=8, h=10, fa=8, sw=8, tw=-14, N=(-20, -14, 6, 4), hp=-16, jw=30, cr=-16, t1=20, tf=20), 24: dict(z=.07, pit=-13, sp=-20, lf=34, N=(-22, -16, 4, 2), hp=-18, jw=36, cr=-20), 33: dict(z=.09, sy=0, pit=-13, sp=-18, lf=26, sw=2, hr=6), 42: dict(z=.06, pit=-11, sp=-16, lf=26, sw=2, N=(-20, -14, 4, 2), hp=-16, jw=30, hr=-6), 50: dict(z=-.04, pit=2, sp=6, f=.1, lf=2, e=-4, h=-8, fa=-4, sw=-6, tw=0, N=(8, 8, 0, -4), hp=0, jw=6, hr=0, cr=6, t1=4, tf=4), 60: dict(z=0, pit=0, sp=0, f=.9, lf=2, sw=0, e=0, h=0, fa=0, N=(1, 1, 0, 0), jw=0, cr=0, t1=0, tf=0), 66: dict(P0)}, bird, extra=stormx)
HV = dict(FL)
keyed("ChimLac_Hurt", 14, {0: dict(FL), 3: dict(pit=-14, sp=-16, z=.40, rol=14, lf=20, lfL=16, lfR=-30, e=-10, h=-24, fa=-18, sw=12, N=(-14, -6, 14, 18), hp=14, hr=14, jw=26, t1=-4, lg=.6, cr=-20), 8: dict(pit=14, sp=4, z=.16, rol=-6, lf=-8, lfL=-6, lfR=8, e=-4, h=-10, fa=-6, sw=0, N=(8, 10, -2, -14), hp=-4, hr=-4, jw=6, t1=24, lg=.9, cr=6), 14: dict(FL, lfL=0, lfR=0)}, bird, extra=ex(.3, 14))
# tu the kiet suc tren san (Landed/Stunned cua FSM): canh ru, dau guc
def stunned(s, t): T = 45; w = sin(t, T); bird(s, wav(dict(P0, z=-.30 + .015 * w, pit=12, rol=3 * w, sp=8, f=.30, lf=-24 + 2 * w, e=-6, h=-4, sw=4, tw=-4, N=(22 + 2 * w, 18, 12, 10), hp=16 + 3 * sin(t, T, -.1), hr=10 * sin(t, T, .1), ny=12 * sin(t, T, .2), jw=8 + 4 * w, t1=8, tf=8, FL=(.04, -.04, 0, 0), FR=(-.04, .06, 0, 0)), t, T, .3))
clip("ChimLac_Stunned", 45, stunned, True)
keyed("ChimLac_Purify", 60, {0: dict(P0, z=-.30, pit=12, sp=8, f=.30, lf=-24, e=-6, h=-4, sw=4, tw=-4, N=(22, 18, 12, 10), hp=16, jw=8, t1=8, tf=8, FL=(.04, -.04, 0, 0), FR=(-.04, .06, 0, 0)), 14: dict(z=-.34, pit=14, sp=14, f=.55, lf=-10, N=(24, 20, 10, 10), hp=18, jw=0, hr=0), 28: dict(z=-.02, pit=-4, sp=-8, f=.1, lf=20, e=4, h=0, fa=0, sw=2, tw=-6, N=(-6, 2, 4, 4), hp=2, t1=14, tf=14, FL=Z4, FR=Z4), 40: dict(z=.08, pit=-12, sp=-16, f=0, lf=46, e=8, h=12, fa=10, sw=6, tw=-12, N=(-18, -8, 8, 4), hp=-12, jw=12, t1=22, t2=8, tf=22, cr=-16), 52: dict(z=.08, pit=-12, sp=-15, lf=42, e=8, h=10, fa=9, N=(-17, -8, 8, 4), hp=-10, jw=2), 60: dict(z=.07, pit=-11, sp=-14, f=0, lf=40, e=8, h=10, fa=8, sw=6, tw=-12, N=(-16, -8, 8, 4), hp=-9, jw=0, t1=22, t2=8, tf=22, cr=-14)}, bird, extra=ex(.35, 60))
# ---------------------------------------------------------------- HO SO ML-AGENTS BOSS MAN 2: clip bo sung (CL_*)
def waiting(s, t): T = 60; w = sin(t, T); a = track({0: 0, 14: 0, 20: 16, 34: 16, 42: -10, 52: -10, 60: 0}, t); bird(s, wav(dict(P0, z=-.05 + .012 * w, sp=5 + 1.6 * w, N=(10 + 1.5 * w, 8, -4, -8), hp=-4, hy=a * .6, ny=a * .8, lf=-2 * w, f=.97), t, T, .35))
clip("CL_Waiting", 60, waiting, True)
# F01-17 cho; F18-36 nhun goi, dap canh manh, roi cot
keyed("CL_Takeoff", 36, {0: dict(P0, z=-.05, sp=5, N=(10, 8, -4, -8), hp=-4), 10: dict(z=-.07, sp=8, hy=0), 17: dict(z=-.24, sp=14, pit=4, f=.6, lf=8, N=(14, 12, 0, -4), hp=-8, t1=8), 22: dict(z=-.16, pit=-6, sp=-8, f=0, lf=56, e=12, h=12, fa=8, tw=-10, sw=4, N=(-6, 6, 4, 0), hp=0, jw=12, t1=16, tf=16, lg=0), 27: dict(z=.24, pit=-12, sp=-10, lf=-26, e=-14, h=-22, fa=-18, sw=-8, tw=-14, N=(-8, 8, 6, -2), jw=8, t1=32, t2=10, lg=.15, FL=(0, 0, 0, 22), FR=(0, 0, 0, 22)), 31: dict(z=.46, pit=2, sp=-4, lf=20, e=4, h=14, fa=12, sw=8, hb=22, fs=10, tw=0, lg=.6, FL=Z4, FR=Z4, jw=0), 36: dict(FL)}, bird, extra=ex(.4, 36))
def flyp(s, t): T = 30; d = dict(FY); d.update(flap(t, T, 38., 5.)); w = math.sin(2 * pi * t / T); d.update(z=.25 + .10 * w, pit=27, rol=-5 + 2 * w, sp=-3 * w, N=(6 - 3 * w, 10 + 2 * w, -6, -24 + 2 * w), hy=6); bird(s, wav(d, t, T, .85))
clip("CL_FlyToPerch", 30, flyp, True)
# F01-14 hit hoi giuong canh; F15-28 hai nhip quat manh; F29-36 thu canh
keyed("CL_Gust", 36, {0: dict(P0), 5: dict(z=-.09, sp=9, f=.5, lf=8, N=(10, 8, -2, -4), t1=6), 10: dict(z=.06, pit=-9, sp=-13, f=0, lf=48, e=12, h=12, fa=8, sw=14, tw=-12, N=(-12, 2, 8, 4), hp=6, jw=10, t1=16, tf=16, cr=-16), 14: dict(z=.08, pit=-12, sp=-16, lf=56, e=14, h=16, fa=12, sw=20, tw=-16, N=(-14, 0, 10, 6), hp=8, jw=16, t1=20, tf=20, cr=-20),
    17: dict(z=-.03, pit=6, sp=10, lf=-4, e=-12, h=-8, fa=-2, sw=-40, tw=-38, eb=-8, N=(14, 10, -8, -14), hp=-6, jw=30, t1=-2, cr=14), 20: dict(z=-.05, pit=8, sp=12, lf=-22, e=-16, h=-20, fa=-14, sw=-46, tw=-30, N=(16, 11, -8, -15), jw=26), 23: dict(z=.04, pit=-3, sp=-5, lf=34, e=8, h=14, fa=12, sw=4, tw=-18, eb=0, N=(2, 6, 0, -6), jw=22, cr=0), 26: dict(z=-.04, pit=7, sp=11, lf=-18, e=-14, h=-16, fa=-12, sw=-44, tw=-34, eb=-8, N=(16, 10, -8, -14), jw=30, cr=12), 28: dict(z=-.04, pit=6, sp=9, lf=-20, sw=-38, jw=18), 32: dict(z=-.02, pit=2, sp=3, f=.5, lf=4, e=0, h=0, fa=0, sw=-6, tw=-4, eb=0, N=(5, 5, -2, -4), hp=0, jw=2, t1=2, tf=4, cr=2), 36: dict(P0)}, bird, extra=ex(.3, 36))
# 45 khung phuc tren san sau khi lao hut: canh xoe chong, dau cui, tho gap
keyed("CL_Landed", 45, {0: dict(FY, pit=30, sp=-6, z=-.05, lf=30, e=6, h=6, fa=6, sw=16, tw=-22, N=(4, 8, 0, -12), t1=20, t2=12, lg=.3, tf=22), 5: dict(z=-.34, pit=18, sp=10, lf=38, e=10, h=10, fa=8, sw=14, tw=-12, N=(18, 16, 4, 0), hp=10, jw=12, lg=0, FL=(.06, -.16, 0, 0), FR=(-.06, .10, 0, 0), t1=6, t2=2, tf=14), 11: dict(z=-.28, pit=15, sp=8, lf=20, e=4, h=0, fa=0, sw=10, N=(20, 16, 6, 4), hr=8, jw=8), 18: dict(z=-.33, pit=17, sp=10, lf=12, e=0, h=-6, sw=8, N=(22, 17, 8, 4), hr=-8, rol=4), 25: dict(z=-.27, pit=14, sp=7, lf=18, h=0, N=(20, 15, 6, 2), hr=6, rol=-3, jw=12), 32: dict(z=-.31, pit=15, lf=12, hr=-2, rol=0, FL=(.05, -.10, 0, 0), FR=(-.05, .06, 0, 0)), 39: dict(z=-.14, pit=4, sp=2, f=.45, lf=8, sw=2, tw=0, N=(8, 8, 0, -2), hp=2, hr=0, jw=2, tf=6, FL=(.02, -.04, .05, 0), FR=Z4), 45: dict(P0)}, bird, extra=ex(.35, 45))
DN = dict(P0, f=0, z=-.84, pit=24, rol=4, sp=2, lf=-21, e=-7, h=-4, fa=0, sw=10, tw=0, N=(50, 34, -4, -26), hp=-52, hr=14, jw=6, lg=1, t1=14, t2=4, t3=0, tf=12)
keyed("CL_FocusCrash", 18, {0: dict(P0), 3: dict(z=.10, pit=-22, sp=-18, f=0, rol=12, lf=24, lfL=18, lfR=-24, e=-8, h=-20, fa=-14, sw=10, N=(-18, -10, 14, 16), hp=16, hr=16, jw=30, t1=-6, lg=.4, cr=-22), 8: dict(z=.12, pit=30, rol=-26, sp=6, lf=46, lfL=-10, lfR=16, e=14, h=22, fa=16, sw=20, N=(10, 12, 6, 0), hp=6, hr=-14, jw=18, t1=30, t2=10, lg=.8), 13: dict(z=-.10, pit=40, rol=-12, lf=56, lfL=0, lfR=0, e=16, h=24, fa=18, N=(16, 10, 0, -4), t1=34, lg=1), 16: dict(DN, z=-.88, lf=10, h=14, fa=12), 18: dict(DN, z=-.80, lf=-6, h=4)}, bird, extra=ex(.3, 18))
def down(s, t):
    T = 120; w = sin(t, T, 0, 4); j = math.exp(-((t - 38) / 4.) ** 2) + math.exp(-((t - 86) / 4.) ** 2); k = ss(6, 0, t); bird(s, wav(dict(DN, z=-.87 + .014 * w + .04 * k + .03 * j, lf=-21 + 1.5 * w + 8 * k + 12 * j, h=-4 - 6 * j, fa=2 * w, N=(50 - 9 * j, 34 - 6 * j, -4 + 1.5 * w, -26), hr=14 - 8 * j, hy=8 * sin(t, T, .1, 2), jw=6 + 3 * w, rol=4 - 4 * j), t, T, .22, 2))
clip("CL_Stunned", 120, down)
keyed("CL_StunRecovery", 36, {0: dict(DN), 7: dict(z=-.80, pit=20, sp=-6, lf=-22, e=-12, h=-10, N=(4, 8, 2, -4), hr=0, hp=0, rol=0, lg=.7), 14: dict(z=-.40, pit=8, sp=-2, lf=34, e=8, h=10, fa=8, sw=4, tw=-12, N=(2, 8, 4, -2), lg=0, FL=(.05, -.10, 0, 0), FR=(-.05, .06, 0, 0), jw=10, t1=10), 20: dict(z=-.06, pit=-12, sp=-14, lf=56, e=12, h=14, fa=10, N=(-14, -4, 8, 4), hp=-6, jw=26, cr=-18, t1=22, tf=20, FL=Z4, FR=Z4), 26: dict(z=.02, pit=-6, lf=44, jw=14), 31: dict(z=-.10, pit=2, sp=4, f=.4, lf=10, e=0, h=0, fa=0, sw=0, tw=0, N=(6, 6, 0, -4), hp=0, jw=0, cr=4, t1=4, tf=6), 36: dict(P0)}, bird, extra=ex(.35, 36))
# noi gian: cup nguoi gom khoi, ngua co hu, canh giuong het co
keyed("CL_Phase2Enrage", 36, {0: dict(P0), 7: dict(z=-.22, sp=20, pit=6, f=.55, lf=-4, N=(22, 18, 8, 6), hp=14, t1=6, jw=0), 13: dict(z=.04, pit=-10, sp=-16, f=0, lf=46, e=10, h=12, fa=10, sw=8, tw=-12, N=(-22, -16, 2, 0), hp=-20, jw=34, cr=-22, cs=10, t1=22, tf=24), 17: dict(z=.09, pit=-14, sp=-20, lf=58, e=14, h=18, fa=14, N=(-26, -18, 0, -2), hp=-24, jw=42, cr=-26), 21: dict(lf=50, jw=36, hr=8), 25: dict(z=.08, lf=57, jw=42, hr=-6), 30: dict(z=-.02, pit=0, sp=0, f=.35, lf=14, e=2, h=0, fa=0, sw=0, tw=0, N=(0, 2, 0, -2), hp=0, hr=0, jw=6, cr=0, cs=0, t1=4, tf=6), 36: dict(P0)}, bird, extra=ex(.4, 36))
OBS = [o for o in sc.objects if o.type == 'MESH' and o.parent == arm]
def look(k):
    for o in OBS:
        n = "T_ChimLac" if "Body" in o.name else "T_LongVu"; pure = bpy.data.materials["M_ChimLac" if "Body" in o.name else "M_LongVu"]; m = bpy.data.materials.get("C_" + n)
        if k and not m:
            m = pure.copy(); m.name = "C_" + n; tr = m.node_tree; p = next(x for x in tr.nodes if x.type == 'BSDF_PRINCIPLED')
            for s0, sock in (("_D", "Base Color"), ("_E", "Emission Color")):
                i = tr.nodes.new("ShaderNodeTexImage"); i.image = bpy.data.images.load(TX + n + "_HacSuong" + s0 + ".png"); tr.links.new(i.outputs[0], p.inputs[sock])
            p.inputs["Emission Strength"].default_value = 1.2
        o.data.materials[0] = m if k else pure
D3 = (-.85, -1, .18)
L3 = [("Perched", (0, 6, 12, 18, 24, 30, 36, 42), 0, 4.2), ("Fly", (0, 4, 8, 11, 15, 19, 22, 26), 0, 5.8), ("Land", (0, 4, 8, 11, 14, 17, 20, 24), 0, 5.8), ("WingSlash", (0, 8, 14, 18, 20, 22, 26, 36), 1, 5.8), ("DiveSwoop", (0, 8, 14, 20, 23, 28, 34, 44), 1, 5.8), ("Storm", (0, 8, 18, 24, 28, 33, 38, 50), 0, 5.8), ("Hurt", (0, 2, 3, 5, 7, 9, 11, 14), 1, 5.8), ("Stunned", (0, 6, 11, 17, 22, 28, 34, 39), 1, 5.2), ("Purify", (0, 8, 14, 22, 28, 34, 42, 58), 0, 5.8),
    ("CL_Waiting", (0, 10, 20, 30, 40, 50), 1, 4.2), ("CL_Takeoff", (0, 10, 17, 20, 22, 27, 31, 36), 1, 5.8), ("CL_FlyToPerch", (0, 4, 8, 11, 15, 19, 22, 26), 1, 5.8), ("CL_Gust", (0, 10, 14, 17, 20, 23, 26, 32), 1, 5.8), ("CL_Landed", (0, 5, 11, 18, 25, 32, 39, 45), 1, 5.8), ("CL_FocusCrash", (0, 3, 5, 8, 11, 13, 16, 18), 1, 5.8), ("CL_Stunned", (0, 10, 38, 60, 86, 119), 1, 5.8), ("CL_StunRecovery", (0, 7, 11, 14, 20, 26, 31, 36), 1, 5.8), ("CL_Phase2Enrage", (0, 7, 10, 13, 17, 21, 30, 36), 1, 5.8)]
NM = lambda n: n if n.startswith("CL_") else "ChimLac_" + n
if ONLY != "nostrip":
    for n, f, k, w in L3: look(k); strip(NM(n), f, (0, .1, 1.7), D3, w, size=(270, 240), only=ONLY)
    stack(["ChimLac_" + n for n, *_ in L3 if not n.startswith("CL_")], "chimlac_anim"); stack([n for n, *_ in L3 if n.startswith("CL_")], "chimlac_cl"); look(0)
    for n, f, k, d, nm in (("Perched", 0, 0, (0, -1, .03), "front"), ("Perched", 0, 0, (-1, 0, .03), "side"), ("WingSlash", 18, 1, (-.8, -1, .12), "hacsuong"), ("DiveSwoop", 34, 0, (-.9, -1, .2), "bay")):
        look(k); setact(next(a for a in CL if a.name == "ChimLac_" + n)); sc.frame_set(f); studio((700, 620), 24); shot(f"{QA}/cl_{nm}.png", (0, .15, 1.6), d, 4.3 if n == "Perched" else 5.6)
    sheet([f"{QA}/cl_{n}.png" for n in ("front", "side", "hacsuong", "bay")], QA + "/chimlac_sheet.png", 2); look(0)
done("ChimLac", OBS)
