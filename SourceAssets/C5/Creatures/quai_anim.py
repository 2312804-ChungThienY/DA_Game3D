# -*- coding: utf-8 -*-
"""Clip bang 4.2: Hac Anh Ho Truc, Tan Anh Khac Co, Vu Anh Linh Mach. 30 FPS, khong root motion. sh run.sh quai_anim.py HoTruc|TanAnh|VuAnh"""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from c5a import *
WHO = sys.argv[sys.argv.index("--") + 1]
ex = lambda fn, a, T, m=1: (lambda c, t: fn(c, t, T, a, m))
if WHO == "HoTruc":
    sc, arm, S = load("HacAnhHoTruc"); RH = (.616, -.122, .875); bd = Body(S, ("Spine_01", "Spine_02"), "Spine_02", ("Tail_01", "Tail_02", "Tail_03", "Tail_04", "Tail_05"), RH, finger=True, weapon=True); PD = (.6, 1, -.1)
    def wv(c, t, T, a=1., m=1):
        tailwave(c, t, T, a, 4, m)
        for q, p in (("C", 0), ("L", .2), ("R", -.15)): c["w" + q] = 12 * a * sin(t, T, p, m)
        return c
    def go(s, c):
        bd(s, c)
        for q in "CLR": s.rot["Wisp_" + q] = Rx(c.get("w" + q, 0)) @ Rz(.6 * c.get("w" + q, 0))
        s.loc["Mask"] = c.get("ml", Z3); k = c.get("ms", 1.); s.scl["Mask"] = (k, k, k); k = c.get("ws", 1.); s.scl["Weapon"] = (k, k, k)
    # H = co tay (he nguc); G = huong can riu (the gioi): Rx(+) nga truoc, Rx(-) nga sau
    N = dict(x=0, y=0, z=0, yaw=0, rol=0, b0=2, b1=4, b2=4, tw=0, rl=0, nk=-4, hd=-4, hdy=0, hdr=0, HL=(.52, -.36, 1.20), HR=(.60, -.18, .95), WR=(-10, 0, 0), G=(34, 22, 0), PL=(1, .8, -.5), PR=PD, fR=14, shL=0, shR=0, sfL=0, sfR=0, t1=0, t2=0, t3=0, u1=0, two=0, gap=.3, sc=1)
    def idle(s, t):
        T = 36; w = sin(t, T); go(s, wv(dict(N, z=.04 * w, b1=4 + 1.6 * w, b2=4 + 1.6 * sin(t, T, -.1), hd=-4 + 2 * sin(t, T, -.15), hdy=4 * sin(t, T, .2), HL=(.52, -.36 + .015 * w, 1.20 + .025 * sin(t, T, -.1)), HR=(.60, -.18 + .02 * sin(t, T, .1), .95 + .025 * sin(t, T, .1)), G=(34 + 3 * sin(t, T, -.1), 22, 0), fR=14 + 10 * sin(t, T, .1)), t, T, .7))
    clip("HoTruc_Idle", 36, idle, True)
    def move(s, t):
        T = 30; w = sin(t, T); go(s, wv(dict(N, z=.035 * sin(t, T, .1, 2), b0=16, b1=10 + 2 * w, b2=8, tw=5 * sin(t, T, .25), nk=-12, hd=-16, t1=34, t2=20, t3=12, HL=(.56, -.20 + .05 * w, 1.16), HR=(.56, .0 - .07 * w, .98), WR=(16, 0, 0), G=(-20 + 4 * w, 24, 0)), t, T, .7))
    clip("HoTruc_Move", 30, move, True)
    # chem xeo: tele 0..15, quet 16..23 tu vai trai xuong hong phai, hoi 24..41
    keyed("HoTruc_ChemXeo", 42, {0: dict(N), 6: dict(y=.05, b1=0, b2=-2, tw=14, hdy=-12, HL=(.62, .02, 1.46), G=(-10, 30, 10), shL=6, t1=8, HR=(.50, -.34, 1.16), WR=(-60, 0, 10)), 13: dict(y=.12, z=.05, b0=-4, b1=-6, b2=-6, tw=36, rl=4, hdy=-30, nk=2, hd=0, HL=(.50, .06, 1.92), G=(-58, 28, 20), PL=(1, .3, -.2), shL=18, t1=16, t2=8, HR=(.44, -.48, 1.30), WR=(-80, 0, 10), PR=(1, .4, -.5)), 16: dict(y=.06, tw=30, HL=(.50, -.10, 1.96), G=(-20, 26, 16), shL=16),
        18: dict(y=-.14, z=-.02, b0=8, b1=8, b2=6, tw=4, hdy=-4, nk=-6, hd=-8, HL=(.34, -.66, 1.62), G=(62, 6, -8), shL=6, t1=0), 20: dict(y=-.26, z=-.07, b0=14, b1=14, b2=10, tw=-26, rl=-6, hdy=20, nk=-10, hd=-12, HL=(.04, -.72, 1.20), G=(104, -10, -38), PL=(1, .2, -.3), shL=0, sfL=16, t1=-8, HR=(.62, .16, 1.10), WR=(14, 0, 0)), 23: dict(y=-.28, z=-.08, tw=-44, rl=-8, hdy=32, HL=(-.22, -.56, .96), G=(128, -18, -72), sfL=24, t1=-4, t2=6), 30: dict(y=-.18, b0=9, b1=10, b2=8, tw=-28, hdy=20, HL=(.02, -.52, .98), G=(110, 0, -50), sfL=12), 42: dict(N)}, go, extra=ex(wv, .35, 42))
    # bo doc: hai tay, tele 0..19, bo 20..27
    keyed("HoTruc_BoDoc", 48, {0: dict(N), 7: dict(y=.04, b1=0, b2=-2, HL=(.28, -.42, 1.44), G=(0, 4, 0), two=1, PR=(1, .4, -.5), PL=(1, .4, -.5), tw=-8), 16: dict(y=.16, z=.16, b0=-8, b1=-10, b2=-10, tw=-4, nk=6, hd=4, HL=(.14, -.12, 2.10), G=(-72, 4, 0), shL=16, shR=16, t1=20, t2=12, PL=(1, -.1, -.2), PR=(1, -.1, -.2)), 20: dict(y=.14, z=.18, b1=-11, b2=-11, HL=(.14, -.10, 2.12), G=(-80, 4, 0)), 22: dict(y=-.12, z=.02, b0=8, b1=8, b2=8, nk=-6, hd=-8, HL=(.12, -.74, 1.78), G=(42, 2, 0), shL=8, shR=8, t1=0), 24: dict(y=-.28, z=-.16, b0=20, b1=20, b2=16, tw=0, nk=-18, hd=-18, HL=(.10, -.70, 1.02), G=(112, 0, 0), shL=0, shR=0, t1=14, t2=16, PL=(1, .4, -.2), PR=(1, .4, -.2)), 28: dict(y=-.28, z=-.17, G=(114, 0, 0)), 36: dict(y=-.16, z=-.06, b0=12, b1=12, b2=10, HL=(.22, -.58, 1.06), G=(92, 8, 0), two=.6), 48: dict(N)}, go, extra=ex(wv, .35, 48))
    # do don 0..11, phan cong 12..25
    keyed("HoTruc_Counter", 26, {0: dict(N), 3: dict(y=.06, b1=3, b2=2, HL=(.40, -.50, 1.52), G=(4, -78, 0), two=1, gap=.46, PL=(1, .4, -.6), PR=(1, .4, -.6), hd=2), 11: dict(y=.10, b1=2, b2=0, HL=(.40, -.46, 1.50), G=(4, -82, 0), two=1, gap=.46), 14: dict(y=.06, tw=24, hdy=-18, HL=(.58, -.10, 1.50), G=(-10, 46, 20), two=0, HR=(.56, -.30, 1.10), WR=(-40, 0, 0)), 18: dict(y=-.30, b0=12, b1=10, b2=8, tw=-34, hdy=26, nk=-8, hd=-10, HL=(-.06, -.74, 1.34), G=(88, -8, -60), sfL=20, t1=-6, PL=(1, .2, -.3)), 20: dict(y=-.30, tw=-42, HL=(-.16, -.62, 1.26), G=(96, -8, -84)), 26: dict(N)}, go, extra=ex(wv, .2, 26))
    keyed("HoTruc_Hurt", 12, {0: dict(N), 3: dict(y=.16, z=.03, b0=-6, b1=-10, b2=-10, nk=-8, hd=-12, hdr=12, tw=14, HL=(.66, -.22, 1.26), G=(10, 46, 0), HR=(.66, -.04, 1.10), WR=(-40, 0, 0), t1=14, t2=10), 7: dict(y=.04, z=-.03, b0=4, b1=8, b2=6, nk=2, hd=2, hdr=-4, tw=-4, t1=-6), 12: dict(N)}, go, extra=ex(wv, .3, 12))
    def stun(t):
        T = 60; w = sin(t, T); return dict(N, z=-.10 + .025 * sin(t, T, .1, 2), x=.05 * w, rol=5 * w, rl=8 * sin(t, T, -.06), b0=6, b1=14 + 3 * sin(t, T, .2, 2), b2=12, tw=8 * sin(t, T, .2), nk=6, hd=10 + 4 * sin(t, T, 0, 2), hdr=12 * sin(t, T, -.1), HL=(.60, -.24, .98), G=(118 + 4 * w, 12, 0), HR=(.17, -.44, 1.84), WR=(-160, 0, 26), PR=(1, -.1, -.9), fR=30, shR=6, t1=-8)
    clip("HoTruc_Stun", 120, lambda s, t: go(s, wv(stun(t), t, 60, .5)), True)
    keyed("HoTruc_Death", 45, {0: dict(N, ms=1, ws=1), 6: dict(y=.16, z=.06, b0=-8, b1=-14, b2=-14, nk=-14, hd=-18, hdr=8, HL=(.78, -.04, 1.50), G=(-20, 70, 0), HR=(.78, .0, 1.46), WR=(-95, 0, -20), PR=(1, .5, -.5), t1=18, t2=10, ms=1), 14: dict(y=.06, z=.0, b0=4, b1=10, b2=10, nk=10, hd=12, hdr=-6, HL=(.56, -.34, 1.10), G=(80, 30, 0), HR=(.40, -.40, 1.46), WR=(-120, 0, 20), t1=-8, ms=1, ws=1), 16: dict(ms=.01), 24: dict(z=.02, b1=16, b2=16, nk=14, hd=14, HL=(.58, -.20, .96), G=(110, 20, 0), HR=(.58, -.16, 1.0), WR=(0, 0, 0), t1=-18, t2=-14, ws=1, sc=.98), 30: dict(ws=.01), 45: dict(y=.06, z=.22, b0=6, b1=20, b2=20, nk=16, hd=18, t1=-26, t2=-24, sc=.72, ms=.01, ws=.01)}, go, extra=ex(wv, .4, 45))
    OUT, TG, WD = "HacAnhHoTruc", (0, -.1, 1.25), 3.2; ST = (("Idle", (0, 4, 9, 13, 18, 22, 27, 31)), ("Move", (0, 4, 8, 12, 15, 19, 23, 27)), ("ChemXeo", (0, 6, 13, 16, 18, 20, 23, 32)), ("BoDoc", (0, 7, 16, 20, 22, 24, 30, 40)), ("Counter", (0, 3, 8, 12, 14, 17, 20, 24)), ("Stun", (0, 8, 16, 24, 32, 40, 48, 56)), ("Death", (0, 6, 11, 14, 18, 24, 34, 44))); PRE = "HoTruc_"
elif WHO == "TanAnh":
    sc, arm, S = load("TanAnhKhacCo"); RH = (.358, -.066, .583); bd = Body(S, ("Spine_01", "Spine_02"), "Spine_02", ("Tail_01", "Tail_02"), RH); PD = (.6, 1, -.3)
    def go(s, c):
        bd(s, c); g = lambda k, d=0.: c.get(k, d); s.loc["Orbit"] = np.array((g("x"), g("y"), g("z"))) * .7 + np.array((0, g("oy"), g("oz"))); s.rot["Orbit"] = Rx(g("ot")) @ Ry(g("or")); k = g("os", 1.); s.scl["Orbit"] = (k, k, k)
        for i in (1, 2, 3): s.rot[f"Shard_{i}"] = Rz(g("sq") * (1 + .2 * i)) @ Ry(-g("or") * .0); k = g("sp", 1.); s.scl[f"Shard_{i}"] = (k, k, k)
        k = g("hs", 1.); s.scl["Head"] = (k, k, k)
    wv = lambda c, t, T, a=1., m=1: tailwave(c, t, T, a, 2, m)
    N = dict(x=0, y=0, z=0, yaw=0, rol=0, b0=0, b1=4, b2=4, tw=0, rl=0, nk=-2, hd=-3, hdy=0, hdr=0, HL=(.60, -.20, .98), HR=(.32, -.22, .74), WL=(-70, 0, -40), WR=(-40, 0, 40), PL=(.6, 1, -.5), PR=(1, .9, 0), shL=0, shR=0, sfL=0, sfR=0, t1=0, t2=0, u1=0, os=1, ot=0, oy=0, oz=0, sq=0, sp=1, hs=1, sc=1)
    N["or"] = 0
    def idle(s, t):
        T = 36; w = sin(t, T); c = dict(N, z=.035 * w, b1=4 + 2 * w, hd=-3 + 2 * sin(t, T, -.12), hdr=3 * sin(t, T, .2), HL=(.60 + .01 * w, -.20, .98 + .025 * sin(t, T, -.1)), HR=(.32, -.22, .74 + .02 * sin(t, T, .12)), WL=(-70 + 8 * sin(t, T, -.2), 0, -40), sq=14 * w); c["or"] = 120 * t / T; go(s, wv(c, t, T, .8))
    clip("TanAnh_Idle", 36, idle, True)
    def og(*K):        # goc quay vong manh theo moc
        return {k: {"or": v} for k, v in K}
    def mix(K, *O):
        for k, v in og(*O).items(): K.setdefault(k, {}).update(v)
        return K
    AIM = dict(y=.04, b1=0, b2=-2, tw=-16, hdy=14, HL=(.34, -.58, 1.08), WL=(-92, 0, 0), HR=(.30, -.10, .98), WR=(-70, 0, 50), PR=(1, .6, .2), shL=6, os=.72, ot=-70, oy=-.50, oz=.02)
    keyed("TanAnh_Aim", 18, mix({0: dict(N), 8: dict(AIM, y=.03), 18: dict(AIM)}, (0, 0), (8, 90), (18, 240)), go, extra=ex(wv, .3, 18))
    keyed("TanAnh_PhongTia", 32, mix({0: dict(AIM), 8: dict(AIM, y=.10, b1=-6, b2=-7, tw=-34, hdy=28, HL=(.42, -.16, 1.18), WL=(-110, 0, -20), PL=(1, .6, -.3), shL=12, os=.5, sq=60, t1=10), 11: dict(AIM, y=.12, tw=-38, hdy=32, HL=(.44, -.10, 1.20), WL=(-115, 0, -24), PL=(1, .6, -.3), os=.44, sq=90), 13: dict(AIM, y=-.10, b0=6, b1=10, b2=8, tw=20, hdy=-16, HL=(.12, -.74, 1.10), WL=(-94, 0, 6), shL=8, sfL=12, os=1.1, sq=150, t1=-8), 19: dict(AIM, y=-.06, b0=4, b1=7, b2=6, tw=16, hdy=-12, HL=(.14, -.70, 1.12), WL=(-100, 0, 4), os=1.0, sq=170), 25: dict(AIM, y=.08, b1=-2, b2=-4, tw=-6, HL=(.36, -.40, 1.16), WL=(-120, 0, -10), os=.9, ot=-30, oy=-.2, sq=180), 32: dict(N, sq=180)}, (0, 0), (8, 200), (13, 330), (19, 420), (32, 480)), go, extra=ex(wv, .3, 32))
    keyed("TanAnh_Melee", 18, mix({0: dict(N), 5: dict(y=.06, b1=-4, b2=-5, tw=24, hdy=-18, HL=(.56, .04, 1.18), WL=(-110, 0, -30), PL=(1, .5, -.4), shL=10, t1=8), 8: dict(y=-.16, b0=10, b1=12, b2=8, tw=-22, hdy=16, HL=(.06, -.62, .92), WL=(-60, 0, 50), PL=(1, .2, -.2), sfL=16, t1=-6, os=1.15), 11: dict(y=-.16, tw=-34, HL=(-.16, -.46, .80), WL=(-40, 0, 80), sfL=20), 18: dict(N)}, (0, 0), (8, 80), (18, 120)), go, extra=ex(wv, .3, 18))
    def stun(t):
        T = 45; w = sin(t, T); d = dict(N, z=-.08 + .02 * sin(t, T, .1, 2), x=.04 * w, rol=6 * w, rl=8 * sin(t, T, -.06), b1=13, b2=12, tw=8 * sin(t, T, .2), nk=8, hd=10 + 4 * sin(t, T, 0, 2), hdr=13 * sin(t, T, -.1), HL=(.15, -.34, 1.22), HR=(.15, -.34, 1.14), WL=(-155, 10, 20), WR=(-155, 10, 20), PL=(1, 0, -.9), PR=(1, 0, -.9), oz=-.42 + .02 * w, os=.95, ot=76, sq=20 + 10 * w); d["or"] = 120 * t / 90; return d
    clip("TanAnh_Stun", 90, lambda s, t: go(s, wv(stun(t), t, 45, .5)), True)
    keyed("TanAnh_Death", 38, mix({0: dict(N), 5: dict(y=.12, z=.05, b0=-6, b1=-12, b2=-12, nk=-12, hd=-16, hdr=10, HL=(.58, -.04, 1.14), HR=(.58, -.04, 1.08), WL=(-95, 0, -20), WR=(-95, 0, -20), t1=16, os=1.15, sq=40), 12: dict(y=.04, z=.0, b1=12, b2=12, nk=12, hd=14, hdr=-6, HL=(.16, -.34, 1.18), HR=(.16, -.34, 1.10), WL=(-150, 0, 20), WR=(-150, 0, 20), t1=-8, os=1.25, sq=110, hs=1), 14: dict(hs=.01), 22: dict(b1=16, b2=16, HL=(.36, -.12, .80), HR=(.36, -.12, .78), WL=Z3, WR=Z3, oz=-.5, os=1.5, sq=260, sp=1, sc=.95), 30: dict(sp=.01, oz=-.8), 38: dict(z=.16, b1=20, b2=20, t1=-20, t2=-16, sc=.70, hs=.01, sp=.01)}, (0, 0), (38, 160)), go, extra=ex(wv, .4, 38))
    OUT, TG, WD = "TanAnhKhacCo", (0, -.05, .95), 2.3; ST = (("Idle", (0, 4, 9, 13, 18, 22, 27, 31)), ("Aim", (0, 2, 5, 8, 10, 13, 15, 18)), ("PhongTia", (0, 5, 8, 11, 13, 17, 22, 28)), ("Melee", (0, 3, 5, 7, 8, 10, 13, 17)), ("Stun", (0, 6, 12, 18, 24, 30, 36, 42)), ("Death", (0, 5, 9, 12, 15, 22, 29, 37))); PRE = "TanAnh_"
else:
    sc, arm, S = load("VuAnhLinhMach")
    def go(s, c):
        g = lambda k, d=0.: c.get(k, d); s.loc["Body"] = (g("x"), g("y"), g("z")); s.rot["Body"] = Rz(g("yaw")) @ Ry(g("rol")) @ Rx(g("b0")); k = g("sc", 1.); s.scl["Body"] = (k, k, k); s.rot["Mask"] = Rx(g("mx")) @ Ry(g("my")); k = g("ms", 1.); s.scl["Mask"] = (k, k, k); s.loc["Mask"] = (0, g("mp"), 0)
        for i in (1, 2, 3): s.rot[f"Back_{i}"] = Rz(g(f"a{i}")) @ Rx(g(f"e{i}")); k = g("bs", 1.); s.scl[f"Back_{i}"] = (1, k, 1) if i == 1 else (1, 1, 1)
        for i in (1, 2): s.rot[f"Top_{i}"] = Rx(g(f"p{i}")) @ Ry(g(f"q{i}"))
        for q, sg in (("L", 1), ("R", -1)): s.rot["Side_" + q] = Rz(sg * g("s")) @ Ry(sg * g("sv"))
    def wv(c, t, T, a=1., m=1):
        for i in (1, 2, 3): c[f"a{i}"] = c.get(f"a{i}", 0) + a * (6 + 5 * i) * sin(t, T, -.17 * i, m); c[f"e{i}"] = c.get(f"e{i}", 0) + a * (4 + 4 * i) * sin(t, T, .25 - .17 * i, m)
        for i in (1, 2): c[f"p{i}"] = c.get(f"p{i}", 0) + a * 9 * i * sin(t, T, -.2 * i, m); c[f"q{i}"] = c.get(f"q{i}", 0) + a * 8 * i * sin(t, T, .2 - .2 * i, m)
        c["s"] = c.get("s", 0) + a * 12 * sin(t, T, .1, m); c["sv"] = c.get("sv", 0) + a * 10 * sin(t, T, .35, m); return c
    N = dict(x=0, y=0, z=0, yaw=0, rol=0, b0=0, sc=1, mx=0, my=0, ms=1, mp=0, p1=0, p2=0, s=0, bs=1, a1=0, e1=0)
    clip("VuAnh_Idle", 24, lambda s, t: go(s, wv(dict(N, z=.05 * sin(t, 24), rol=4 * sin(t, 24, .2), mx=3 * sin(t, 24, -.1)), t, 24, 1.)), True)
    keyed("VuAnh_Dash", 22, {0: dict(N), 5: dict(y=.16, z=.04, b0=-18, sc=.92, mx=6, p1=-20, p2=-10, s=-20, bs=.8, e1=-10), 8: dict(y=-.10, z=.0, b0=16, sc=1.06, mx=-8, p1=-50, p2=-40, s=34, bs=1.45, e1=-8), 16: dict(y=-.12, b0=14, p1=-52, s=36, bs=1.4, sc=1.04), 22: dict(N)}, go, extra=ex(wv, .5, 22, 2))
    keyed("VuAnh_Dodge", 16, {0: dict(N), 3: dict(x=.06, rol=26, yaw=-14, s=20, p1=-20, a1=24), 6: dict(x=-.05, rol=-30, yaw=14, a1=-26, p1=-26), 10: dict(x=.05, rol=26, yaw=-12, a1=22), 16: dict(N)}, go, extra=ex(wv, .5, 16))
    keyed("VuAnh_Death", 38, {0: dict(N), 5: dict(y=.14, z=.10, b0=-26, mx=-10, my=12, s=30, p1=-20, sc=1.08), 12: dict(y=.04, z=-.04, b0=12, mx=14, my=-14, sc=.98, ms=1, mp=-.02), 14: dict(ms=.01), 24: dict(z=.12, b0=-8, sc=.86, bs=1.2, p1=10, s=24), 38: dict(z=.36, b0=-12, sc=.30, bs=1.3, p1=16, s=40, ms=.01)}, go, extra=ex(wv, .9, 38, 2))
    OUT, TG, WD = "VuAnhLinhMach", (0, .15, .55), 2.0; ST = (("Idle", (0, 3, 6, 9, 12, 15, 18, 21)), ("Dash", (0, 3, 5, 7, 8, 12, 16, 20)), ("Dodge", (0, 2, 3, 5, 6, 8, 10, 13)), ("Death", (0, 5, 9, 12, 15, 24, 31, 37))); PRE = "VuAnh_"
OBS = [o for o in sc.objects if o.type == 'MESH' and o.parent == arm]; print([(o.name, len(o.data.polygons)) for o in OBS])
if "nostrip" not in sys.argv: strips([PRE + n for n, f in ST], [f for n, f in ST], TG, {"": (.62, -1, .12)}, WD, OUT + "_anim", size=(240, 240))
done(OUT, OBS)
