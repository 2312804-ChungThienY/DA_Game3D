import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import ca; from ca import *
sc, arm, S = load("HacAnh"); ONLY = sys.argv[sys.argv.index("--") + 1] if len(sys.argv) > sys.argv.index("--") + 1 else ""
def ghost(s, c):
    """b0..b2 cui hong/lung; HL HR = vi tri ban tay trong he nguc (x huong ra ngoai); WL WR = xoay co tay (Rx Ry Rz); SL SR = keo dai cang tay"""
    g = lambda k, d=0.: c.get(k, d); s.loc["Pelvis"] = (g("x"), g("y"), g("z")); s.rot["Pelvis"] = Rz(g("yaw")) @ Ry(g("rol")) @ Rx(g("b0")); k = g("sc", 1.); s.scl["Pelvis"] = (k, k, k)
    for i in (1, 2): s.rot[f"Spine_0{i}"] = Rz(g("tw") / 2) @ Ry(g("rl") / 2) @ Rx(g(f"b{i}"))
    s.rot["Neck"] = Rz(g("hdy") * .4) @ Rx(g("nk")); s.rot["Head"] = Rz(g("hdy") * .6) @ Ry(g("hdr")) @ Rx(g("hd"))
    for i in (1, 2, 3): s.rot[f"Tail_0{i}"] = Rz(g(f"v{i}")) @ Ry(g(f"u{i}")) @ Rx(g(f"t{i}") - (g("b0") if i == 1 else 0))
    s.loc["Mask"] = c.get("ml", (0, 0, 0)); s.rot["Mask"] = Rx(g("mx")) @ Ry(g("my")); k = g("ms", 1.); s.scl["Mask"] = (k, k, k)
    for q, sg in (("L", 1), ("R", -1)):
        p = f"Shoulder_{q}"; s.rot[p] = Ry(-sg * g("sh" + q)) @ Rz(sg * g("sf" + q)); s.solve(p); D, P = s.D["Spine_02"], s.P["Spine_02"]; h = np.array(c.get("H" + q, (.456, -.098, .665)), float) * [sg, 1, 1]; w = np.array(c.get("W" + q, (0, 0, 0)), float); pl = np.array(c.get("P" + q, (.5, 1, -.1)), float) * [sg, 1, 1]
        s.ik(f"UpperArm_{q}", f"ForeArm_{q}", f"Hand_{q}", P + D @ (h - s.H["Spine_02"]), D @ Rz(sg * w[2]) @ Ry(sg * w[1]) @ Rx(w[0]), D @ pl); k = g("S" + q, 1.); s.scl[f"ForeArm_{q}"] = (k, k, k)
def wave(c, t, T, a=1., n=1):
    for i in (1, 2, 3): c[f"t{i}"] = c.get(f"t{i}", 0) + a * (5 + 6 * i) * sin(t, T, -.16 * i, n); c[f"u{i}"] = c.get(f"u{i}", 0) + a * (4 + 5 * i) * sin(t, T, .25 - .16 * i, n); c[f"v{i}"] = c.get(f"v{i}", 0) + a * 5 * i * sin(t, T, .1 - .16 * i, n)
    return c
R = (.456, -.098, .665); Z = (0, 0, 0)
N = dict(x=0, y=0, z=0, yaw=0, rol=0, b0=0, b1=2, b2=0, tw=0, rl=0, nk=0, hd=0, hdy=0, hdr=0, t1=0, t2=0, t3=0, u1=0, HL=R, HR=R, WL=Z, WR=Z, SL=1, SR=1, shL=0, shR=0, sfL=0, sfR=0, PL=(.5, 1, -.1), PR=(.5, 1, -.1))
def idle(s, t):
    T = 30; w = sin(t, T); ghost(s, wave(dict(N, z=.028 * w, b1=2 + 2 * w, b2=2 * sin(t, T, -.1), nk=-1.5 * w, hd=2 * sin(t, T, -.15), hdr=2.5 * sin(t, T, .2), HL=(.456 + .012 * w, -.11 + .015 * sin(t, T, -.1), .675 + .02 * sin(t, T, -.12)), HR=(.456 + .012 * sin(t, T, .2), -.11 + .015 * sin(t, T, .1), .675 + .02 * sin(t, T, .12)), WL=(7 * sin(t, T, -.2), 0, 4 * w), WR=(7 * sin(t, T, .05), 0, 4 * w), shL=2 * w, shR=2 * w), t, T, .62))
clip("HacAnh_Idle", 30, idle, True)
def flt(s, t):
    T = 45; w = sin(t, T); ghost(s, wave(dict(N, z=.035 * sin(t, T, .1, 2) * .6 + .02 * w, y=-.02 * w, b0=14 + 1.5 * w, b1=13 + 2 * sin(t, T, -.08), b2=7 + 2 * sin(t, T, -.16), tw=6 * sin(t, T, .25), rl=4 * sin(t, T, .25), nk=-13, hd=-17 - 2 * sin(t, T, -.1), hdr=3 * sin(t, T, .3), t1=30, t2=20, t3=14,
        HL=(.43, .02 + .07 * w, .70 + .03 * sin(t, T, .2)), HR=(.43, .02 - .07 * w, .70 - .03 * sin(t, T, .2)), WL=(18 + 10 * sin(t, T, -.1), 0, 0), WR=(18 - 10 * sin(t, T, -.1), 0, 0)), t, T, .7))
clip("HacAnh_Float", 45, flt, True)
ex = lambda a, T=30: (lambda c, t: wave(c, t, T, a))
keyed("HacAnh_Turn", 15, {0: dict(N), 4: dict(yaw=10, tw=22, hdy=30, b1=6, rl=-6, u1=-14, t2=10, HL=(.46, .06, .70), HR=(.42, -.18, .72)), 8: dict(yaw=12, tw=18, hdy=20, b1=8, rl=-8, u1=-20, t2=18, HL=(.46, .08, .72), HR=(.40, -.20, .74)), 12: dict(yaw=3, tw=-5, hdy=-4, b1=3, rl=3, u1=10, t2=-6, HL=(.46, -.12, .68), HR=(.46, -.06, .68)), 15: dict(N)}, ghost, extra=ex(.3))
# vuot: F1-12 co lay da, F13-18 quet ngang truoc mat, F19-36 hoi
UP = (.43, .02, 1.42)
keyed("HacAnh_Attack", 36, {0: dict(N),
    5: dict(y=.05, z=-.03, b0=-2, b1=-3, b2=-4, tw=-16, hdy=12, nk=3, hd=2, t1=8, HR=(.56, .12, 1.02), WR=(-60, 0, -10), HL=(.50, -.10, .92), WL=(-50, 0, 0), shR=8, shL=4, PR=(1, .6, -.3), PL=(1, .5, -.4)),
    10: dict(y=.10, z=.05, b0=-5, b1=-7, b2=-7, tw=-34, rl=-5, hdy=26, hdr=-6, nk=5, hd=4, t1=16, t2=10, HR=UP, WR=(-150, 0, -15), HL=(.55, -.20, 1.08), WL=(-120, 0, 20), shR=20, shL=8, SR=1.04, PR=(1, .3, -.5), PL=(1, .4, -.6)),
    12: dict(y=.11, z=.06, b0=-6, b1=-8, b2=-8, tw=-40, rl=-6, hdy=30, hdr=-7, nk=6, hd=5, t1=18, t2=12, HR=(.45, .06, 1.44), WR=(-160, 0, -20), HL=(.55, -.20, 1.10), WL=(-125, 0, 20), shR=22, SR=1.06, PR=(1, .3, -.5)),
    14: dict(y=-.08, z=.0, b0=6, b1=10, b2=6, tw=-4, rl=2, hdy=6, hdr=0, nk=-4, hd=-6, t1=4, t2=0, HR=(.46, -.42, 1.12), WR=(-95, 0, 20), HL=(.52, .02, .98), WL=(-60, 0, 10), shR=10, sfR=10, SR=1.22, PR=(1, .3, -.2)),
    16: dict(y=-.22, z=-.05, b0=12, b1=15, b2=8, tw=32, rl=7, hdy=-22, hdr=5, nk=-9, hd=-12, t1=-8, t2=-6, HR=(-.02, -.56, .98), WR=(-70, 0, 70), HL=(.54, .22, .92), WL=(10, 0, 0), shR=2, sfR=22, SR=1.30, PR=(1, .2, 0)),
    18: dict(y=-.25, z=-.07, b0=13, b1=16, b2=9, tw=52, rl=10, hdy=-38, hdr=8, nk=-9, hd=-12, t1=-4, t2=2, HR=(-.36, -.40, .84), WR=(-40, 0, 105), HL=(.56, .28, .95), WL=(24, 0, 0), sfR=26, SR=1.18, PR=(.9, -.1, 0)),
    23: dict(y=-.17, z=-.05, b0=9, b1=10, b2=6, tw=38, rl=6, hdy=-26, nk=-5, hd=-7, t1=10, t2=14, HR=(-.22, -.34, .72), WR=(-10, 0, 70), HL=(.52, .16, .78), WL=(16, 0, 0), sfR=14, SR=1.05, PR=(.8, .3, 0)),
    30: dict(y=-.05, z=-.01, b0=3, b1=5, b2=2, tw=10, rl=1, hdy=-7, nk=-1, hd=-2, t1=4, t2=4, HR=(.30, -.20, .68), WR=(4, 0, 16), HL=(.47, -.02, .68), WL=(6, 0, 0), sfR=3, SR=1, PR=(.5, 1, -.1), PL=(.5, 1, -.1)), 36: dict(N)}, ghost, extra=ex(.35, 36))
# choang: om mat na, loang choang
FC = (.120, -.40, 1.27); SP = dict(N, y=.02, z=-.06, b0=3, b1=11, b2=9, nk=3, hd=5, HL=FC, HR=(.125, -.40, 1.22), WL=(-158, 10, 26), WR=(-158, 10, 26), PL=(1, -.1, -.9), PR=(1, -.1, -.9), t1=-8, shL=6, shR=6)
def stunp(t):
    T = 60; w = sin(t, T); d = dict(SP); d.update(z=-.06 + .02 * sin(t, T, .1, 2), x=.035 * w, rol=5 * w, rl=7 * sin(t, T, -.06), b1=11 + 3 * sin(t, T, .2, 2), tw=9 * sin(t, T, .2), hdr=10 * sin(t, T, -.1), hdy=7 * sin(t, T, .2), hd=5 + 4 * sin(t, T, 0, 2)); return d
keyed("HacAnh_StunHit", 10, {0: dict(N), 3: dict(y=.12, z=.02, b0=-8, b1=-12, b2=-10, nk=-10, hd=-12, hdr=12, tw=14, HL=(.56, -.10, 1.10), HR=(.56, -.06, 1.02), WL=(-90, 0, -20), WR=(-90, 0, -20), PL=(1, .4, -.5), PR=(1, .4, -.5), t1=16), 6: dict(y=.08, z=-.04, b0=2, b1=6, b2=6, nk=2, hd=2, hdr=2, tw=2, HL=(.34, -.30, 1.18), HR=(.34, -.30, 1.14), WL=(-140, 5, 5), WR=(-140, 5, 5)), 10: {**stunp(0)}}, ghost, extra=lambda c, t: wave(c, t, 60, .5 * t / 10))
clip("HacAnh_StunLoop", 120, lambda s, t: ghost(s, wave(stunp(t), t, 60, .5)), True)
keyed("HacAnh_StunRecover", 20, {0: {**stunp(0)}, 6: dict(x=0, z=-.09, b0=5, b1=16, b2=12, nk=8, hd=9, rl=0, rol=0, tw=0, hdr=0, hdy=0, HL=FC, HR=(.125, -.40, 1.22)), 12: dict(y=.03, z=.04, b0=-4, b1=-8, b2=-6, nk=-8, hd=-10, hdr=-6, HL=(.50, -.22, .98), HR=(.50, -.22, .98), WL=(-80, 0, -10), WR=(-80, 0, -10), PL=(1, .6, -.4), PR=(1, .6, -.4), t1=10), 20: dict(N)}, ghost, extra=lambda c, t: wave(c, t, 60, .5 * (1 - t / 20)))
keyed("HacAnh_Hurt", 12, {0: dict(N), 3: dict(y=.13, z=.02, b0=-6, b1=-11, b2=-9, nk=-8, hd=-12, hdr=13, tw=16, rl=-5, HL=(.54, -.16, .90), HR=(.52, -.02, .86), WL=(-50, 0, 0), WR=(-40, 0, 0), t1=14, t2=10), 7: dict(y=.05, z=-.02, b0=2, b1=6, b2=3, nk=3, hd=3, hdr=-4, tw=-4, rl=2, HL=(.46, -.16, .72), HR=(.46, -.12, .72), WL=(-10, 0, 0), WR=(-10, 0, 0), t1=-6), 12: dict(N)}, ghost, extra=ex(.3, 12))
# chet: F1-12 giat nguoc, mat na nut -> F13 vo, than khoi tan dan len tren
keyed("HacAnh_Death", 45, {0: dict(N, ml=Z, mx=0, my=0, ms=1, sc=1), 5: dict(y=.12, z=.05, b0=-8, b1=-15, b2=-13, nk=-15, hd=-18, hdr=10, tw=12, HL=(.60, .02, 1.16), HR=(.60, .02, 1.10), WL=(-95, 0, -20), WR=(-95, 0, -20), PL=(1, .5, -.5), PR=(1, .5, -.5), t1=18, t2=10), 12: dict(y=.06, z=.02, b0=2, b1=6, b2=8, nk=8, hd=10, hdr=-8, tw=-12, HL=(.36, -.26, 1.00), HR=(.36, -.26, .96), WL=(-100, 0, 10), WR=(-100, 0, 10), t1=-6, ms=1, sc=1), 14: dict(ms=.02),
    22: dict(y=.04, z=-.02, b0=5, b1=14, b2=14, nk=14, hd=12, hdr=8, tw=10, HL=(.44, -.10, .74), HR=(.44, -.10, .72), WL=(0, 0, 0), WR=(0, 0, 0), PL=(.5, 1, -.1), PR=(.5, 1, -.1), t1=-16, t2=-14, sc=.98), 34: dict(y=.05, z=.04, b0=6, b1=18, b2=18, nk=16, hd=18, tw=-8, HL=(.40, -.06, .70), HR=(.40, -.06, .70), t1=-24, t2=-22, sc=.92), 45: dict(y=.06, z=.12, b0=6, b1=20, b2=20, nk=16, hd=18, tw=0, HL=(.36, -.04, .70), HR=(.36, -.04, .70), t1=-26, t2=-24, ms=.02, sc=.80)}, ghost, extra=ex(.35, 45))
OBS = [o for o in sc.objects if o.type == 'MESH' and o.parent == arm]; print([(o.name, len(o.data.polygons)) for o in OBS])
T3 = ((0, .03, .85), (.62, -1, .10), 2.2)
if ONLY != "nostrip":
    for n, f in (("Idle", (0, 4, 8, 12, 16, 20, 24, 28)), ("Float", (0, 6, 12, 18, 24, 30, 36, 42)), ("Attack", (0, 6, 12, 14, 16, 18, 24, 30)), ("StunHit", (0, 2, 3, 5, 6, 8, 9, 10)), ("StunLoop", (0, 8, 16, 24, 32, 40, 48, 56)), ("Death", (0, 5, 9, 12, 18, 24, 34, 45))): strip("HacAnh_" + n, f, T3[0], (-.62, -1, .10) if n == "Attack" else T3[1], T3[2], size=(260, 260), only=ONLY)
    stack(["HacAnh_" + n for n in ("Idle", "Float", "Attack", "StunHit", "StunLoop", "Death")], "hacanh_anim")
done("HacAnh", OBS)
