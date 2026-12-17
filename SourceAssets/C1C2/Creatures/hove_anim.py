import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import ca; from ca import *
sc, arm, S = load("HoVeDa"); ONLY = sys.argv[sys.argv.index("--") + 1] if len(sys.argv) > sys.argv.index("--") + 1 else ""
Z4 = (0, 0, 0, 0, 0); HR0 = (1.10, -.06, 1.36)
def golem(s, c):
    """HL/HR vi tri co tay trong he nguc, GL/GR vi tri the gioi, gw = trong so the gioi; FL/FR = (dx,dy,dz,ngua ban chan,xoay) tu the dung"""
    g = lambda k, d=0.: c.get(k, d); s.loc["Pelvis"] = (g("x"), g("y"), g("z")); s.rot["Pelvis"] = Rz(g("yaw")) @ Ry(g("rol")) @ Rx(g("pit"))
    s.rot["Spine_01"] = Rz(g("tw") * .25) @ Ry(g("rl") * .4) @ Rx(g("b") * .30); s.rot["Spine_02"] = Rz(g("tw") * .30) @ Ry(g("rl") * .3) @ Rx(g("b") * .35); s.rot["Chest"] = Rz(g("tw") * .45) @ Ry(g("rl") * .3) @ Rx(g("b") * .35); s.rot["Belt"] = Rx(g("b") * .06)
    s.rot["Neck"] = Rz(g("hdy") * .4) @ Rx(g("nk")); s.rot["Head"] = Rz(g("hdy") * .6) @ Ry(g("hdr")) @ Rx(g("hd")); s.rot["Shell"] = Rx(g("sh"))
    for q, sg in (("L", 1), ("R", -1)):
        v = np.array(c.get("F" + q, Z4), float); s.solve("Pelvis"); n = f"Foot_{q}"; s.ik(f"Thigh_{q}", f"Shin_{q}", n, s.H[n] + v[:3], Rz(v[4]) @ Rx(v[3]), (sg * .22 + g("kn" + q) * sg, -1, 0)); s.rot[f"Toe_{q}"] = Rx(-max(0, v[3]) * .55 if v[3] < 60 else 0)
        s.rot[f"Shoulder_{q}"] = Ry(-sg * g("su" + q)) @ Rz(sg * g("sf" + q)); s.solve(f"Shoulder_{q}"); D, P = s.D["Chest"], s.P["Chest"]; w = np.array(c.get("W" + q, (0, 0, 0)), float); n = f"Hand_{q}"
        a = P + D @ (np.array(c.get("H" + q, HR0), float) * [sg, 1, 1] - s.H["Chest"]); k = g("gw" + q, g("gw")); b = np.array(c.get("G" + q, (0, 0, 0)), float) * [sg, 1, 1]; R_ = Rz(sg * w[2]) @ Ry(sg * w[1]) @ Rx(w[0]); Dk = np.array(Matrix(D.tolist()).to_quaternion().slerp(Quaternion(), float(np.clip(k, 0, 1))).to_matrix())
        s.ik(f"UpperArm_{q}", f"ForeArm_{q}", n, a * (1 - k) + b * k, Dk @ R_, D @ (np.array(c.get("P" + q, (.35, 1, -.1)), float) * [sg, 1, 1])); m = Matrix(s.rot[f"UpperArm_{q}"].tolist()).to_quaternion(); s.rot[f"Pauldron_{q}"] = np.array(Quaternion().slerp(m, .34).to_matrix())
def step(t, T, a, n, y0, y1, lift):
    p = (t - a) % T
    if p < n: u = p / n; return (0, y0 + (y1 - y0) * u, 0, 22 * max(0, (u - .72) / .28) ** 2, 0)
    u = (p - n) / (T - n); h = u * u * (3 - 2 * u); return (.03 * math.sin(pi * u), y1 + (y0 - y1) * h, lift * math.sin(pi * u ** .85) + .02 * (1 - u), 22 * (1 - u) ** 2 - 16 * math.sin(pi * u) * (u > .5) * u, 0)
P0 = (.35, 1, -.1)
N = dict(x=0, y=0, z=-.05, yaw=0, rol=0, pit=0, b=4, tw=0, rl=0, nk=0, hd=-2, hdy=0, hdr=0, sh=0, HL=(1.12, -.12, 1.40), HR=(1.12, -.12, 1.40), WL=(-6, 0, 0), WR=(-6, 0, 0), PL=P0, PR=P0, FL=(.06, .0, 0, 0, 6), FR=(-.06, .0, 0, 0, -6), gw=0, GL=(.5, -1.2, .5), GR=(.5, -1.2, .5), suL=0, suR=0, sfL=0, sfR=0)
def idle(s, t):
    T = 45; w = sin(t, T); ghost = dict(N, z=-.055 + .014 * w, b=4 + 1.6 * w, nk=-1.0 * w, hd=-2 - .8 * sin(t, T, -.1), hdy=3 * sin(t, T, .2), suL=1.8 * w, suR=1.8 * w, HL=(1.13 + .014 * w, -.12, 1.40 + .016 * sin(t, T, -.08)), HR=(1.13 + .014 * w, -.12, 1.40 + .016 * sin(t, T, -.08)), tw=1.2 * sin(t, T, .25)); golem(s, ghost)
clip("HoVe_Idle", 45, idle, True)
def walk(s, t):
    T = 36; V = .038; n = 22; a = sin(t, T, .02); dn = .5 + .5 * math.cos(4 * pi * (t - 2) / T)
    golem(s, dict(N, z=-.10 - .045 * dn, x=.065 * sin(t, T, -.02), rol=-3.5 * sin(t, T, -.02), yaw=5 * sin(t, T, .25), tw=-10 * sin(t, T, .25), b=9 + 2.5 * dn, rl=2 * sin(t, T, .0), nk=-2, hd=-5 - 2 * dn, hdy=4 * sin(t, T, .25), sh=.8 * dn, FL=tuple(np.array(step(t, T, 0, n, -V * n / 2, V * n / 2, .20)) + [.02, 0, 0, 0, 4]), FR=tuple(np.array(step(t, T, 18, n, -V * n / 2, V * n / 2, .20)) * [-1, 1, 1, 1, 1] + [-.02, 0, 0, 0, -4]),
        HL=(1.12, -.10 + .30 * sin(t, T, .25), 1.42 + .05 * abs(a)), HR=(1.12, -.10 - .30 * sin(t, T, .25), 1.42 + .05 * abs(a)), WL=(-8 - 14 * sin(t, T, .25), 0, 0), WR=(-8 + 14 * sin(t, T, .25), 0, 0), suL=2 * dn, suR=2 * dn))
clip("HoVe_Walk", 36, walk, True)
F = lambda *v: tuple(v) + (0,) * (5 - len(v)); fl, fr = N["FL"], N["FR"]
keyed("HoVe_Turn", 24, {0: dict(N), 5: dict(hdy=24, tw=10, yaw=3, z=-.09), 8: dict(hdy=26, tw=12, yaw=5, x=.05, rol=-3, FR=(-.02, -.06, .15, 6, 8), FL=fl), 12: dict(hdy=14, tw=6, yaw=5, x=0, rol=0, FR=(.0, -.14, 0, 0, 10), z=-.11), 17: dict(hdy=2, tw=-5, yaw=-1, x=-.05, rol=3, FL=(.02, .05, .14, 6, -4), FR=(-.0, -.12, 0, 0, 6)), 21: dict(tw=-2, yaw=0, x=0, rol=0, FL=fl, z=-.09, FR=(-.04, -.05, .05, 0, 0)), 24: dict(N)}, golem)
# DAP DAT F1-24 gong, F25 cham dat, F25-32 hit, F33-62 hoi. Chi dung nam dam.
SL = (.16, -.06, 0, 0, 12); SR_ = (-.16, -.06, 0, 0, -12)
keyed("HoVe_Slam", 62, {0: dict(N), 6: dict(z=-.22, b=16, pit=4, nk=4, hd=-4, HL=(1.02, -.52, 1.50), HR=(1.02, -.52, 1.50), WL=(-40, 0, 10), WR=(-40, 0, 10), FL=(.12, 0, .04, 0, 10), FR=(-.06, 0, 0, 0, -6)),
    12: dict(z=-.10, y=.05, b=-4, pit=-3, nk=-4, hd=-4, HL=(1.24, -.42, 2.62), HR=(1.24, -.42, 2.62), WL=(-120, 0, 0), WR=(-120, 0, 0), PL=(1, .3, -.5), PR=(1, .3, -.5), FL=SL, FR=(-.12, 0, .04, 0, -10), suL=10, suR=10),
    18: dict(z=.02, y=.10, b=-15, pit=-6, nk=-8, hd=-8, HL=(.92, .02, 3.66), HR=(.92, .02, 3.66), WL=(-165, 0, 0), WR=(-165, 0, 0), PL=(1, -.2, -.1), PR=(1, -.2, -.1), FL=SL, FR=SR_, suL=20, suR=20, sh=-2), 21: dict(z=.03, y=.12, b=-18, pit=-7, nk=-10, hd=-8, HL=(.90, .10, 3.64), HR=(.90, .10, 3.64), WL=(-172, 0, 0), WR=(-172, 0, 0), gw=0),
    23: dict(z=-.14, y=-.05, b=14, pit=6, nk=0, hd=-8, HL=(.80, -.95, 3.10), HR=(.80, -.95, 3.10), WL=(-110, 0, 0), WR=(-110, 0, 0), gw=0, GL=(.52, -1.50, 1.9), GR=(.52, -1.50, 1.9)),
    25: dict(z=-.70, y=.10, b=48, pit=28, nk=-14, hd=-26, gw=1, GL=(.52, -1.10, .40), GR=(.52, -1.10, .40), WL=(-12, 0, 0), WR=(-12, 0, 0), PL=(1, .5, .2), PR=(1, .5, .2), suL=-6, suR=-6, sh=0), 27: dict(z=-.75, y=.10, b=52, pit=30, nk=-12, hd=-22, gw=1, GL=(.52, -1.10, .37), GR=(.52, -1.10, .37), sh=2.5), 32: dict(z=-.74, y=.10, b=50, pit=29, nk=-14, hd=-26, gw=1, GL=(.52, -1.10, .37), GR=(.52, -1.10, .37), sh=0),
    40: dict(z=-.48, y=0, b=42, pit=18, nk=-12, hd=-18, gw=.85, GL=(.60, -1.10, .62), GR=(.60, -1.10, .62), HL=(1.0, -.50, 1.45), HR=(1.0, -.50, 1.45), FL=SL, FR=SR_), 50: dict(z=-.22, b=20, pit=7, nk=-3, hd=-8, gw=0, HL=(1.10, -.30, 1.42), HR=(1.10, -.30, 1.42), WL=(-14, 0, 0), WR=(-14, 0, 0), PL=P0, PR=P0, FL=SL, FR=(-.10, 0, .05, 0, -8), suL=0, suR=0), 56: dict(z=-.10, b=9, pit=2, nk=0, hd=-3, FL=(.10, 0, .04, 0, 9), FR=fr, HL=(1.12, -.16, 1.40), HR=(1.12, -.16, 1.40)), 62: dict(N)}, golem)
# DAM CAN: tay phai vung cung 120 do
keyed("HoVe_Punch", 48, {0: dict(N), 8: dict(z=-.14, yaw=-12, tw=-26, hdy=26, b=7, HR=(1.42, .18, 1.95), WR=(-60, 0, -20), PR=(.8, .9, -.6), HL=(1.0, -.55, 1.95), WL=(-70, 0, 30), PL=(1, .4, -.5), FR=(-.16, .30, .06, 0, -24), suR=6),
    15: dict(z=-.20, y=.14, yaw=-24, tw=-44, hdy=44, hdr=-4, b=6, rl=-5, HR=(1.62, .46, 2.32), WR=(-85, 0, -42), PR=(.6, 1, -.6), HL=(.86, -.74, 2.15), WL=(-85, 0, 40), FR=(-.18, .48, 0, 0, -34), FL=(.10, -.10, 0, 0, 8), suR=12), 18: dict(z=-.21, y=.15, yaw=-26, tw=-48, hdy=46, hdr=-4, b=5, HR=(1.62, .52, 2.34), WR=(-88, 0, -48), FR=(-.18, .48, 0, 0, -34)),
    20: dict(z=-.22, y=-.06, yaw=0, tw=-8, hdy=8, hdr=0, b=12, rl=2, HR=(1.52, -.82, 2.60), WR=(-90, 0, 0), PR=(1, .3, -.3), HL=(1.10, -.30, 1.95), FL=(.10, -.34, 0, 0, 4), suR=8, sfR=10), 22: dict(z=-.25, y=-.22, yaw=20, tw=34, hdy=-30, b=16, rl=5, HR=(.60, -1.22, 2.66), WR=(-90, 0, 44), PR=(1, .1, 0), HL=(1.30, .22, 1.85), WL=(-50, 0, 0), PL=(.8, .9, -.5), sfR=22), 24: dict(z=-.26, y=-.26, yaw=30, tw=50, hdy=-46, b=17, rl=7, HR=(.02, -1.20, 2.62), WR=(-88, 0, 74), PR=(1, 0, .1), HL=(1.36, .34, 1.80), FR=(-.18, .48, 0, 14, -22), sfR=28),
    29: dict(z=-.26, y=-.24, yaw=30, tw=46, hdy=-40, b=18, rl=6, HR=(-.02, -1.08, 2.40), WR=(-76, 0, 76), FR=(-.17, .46, .0, 16, -20), FL=(.10, -.34, 0, 0, 4)), 37: dict(z=-.17, y=-.10, yaw=10, tw=16, hdy=-12, b=11, rl=1, HR=(.92, -.62, 1.62), WR=(-30, 0, 22), PR=P0, HL=(1.18, -.04, 1.50), WL=(-14, 0, 0), PL=P0, sfR=6, suR=0, FR=(-.12, .20, .12, 10, -14)), 43: dict(z=-.11, y=-.02, yaw=2, tw=2, hdy=-2, b=6, HR=(1.12, -.22, 1.42), WR=(-10, 0, 0), FR=fr, FL=(.08, -.12, .08, 0, 5)), 48: dict(N)}, golem)
# CHOANG: quy goi, hai nam dam chong dat, lo loi nguc
KL, KR = (.10, .66, .10, 84, 4), (-.10, .66, .10, 84, -4); KN = dict(N, z=-.80, y=.10, pit=16, b=16, nk=10, hd=10, FL=KL, FR=KR, gw=1, GL=(.92, -.78, .47), GR=(.92, -.78, .47), WL=(-4, 0, 0), WR=(-4, 0, 0), PL=(1, .5, .1), PR=(1, .5, .1))
def kn(t, T=90.):
    w = sin(t, T); w2 = sin(t, T, 0, 3); return dict(KN, z=-.80 + .012 * w2, x=.03 * w, rl=3.5 * w, b=16 + 2.2 * w2, hdr=9 * sin(t, T, .1), hdy=6 * sin(t, T, .3, 2), nk=10 + 2 * w2, hd=10 + 3 * sin(t, T, .1, 2), suL=2 * w2, suR=2 * w2)
keyed("HoVe_StunHit", 12, {0: dict(N), 3: dict(z=-.04, y=.14, b=-16, pit=-5, nk=-8, hd=-12, hdr=8, HL=(1.40, -.16, 2.0), HR=(1.40, -.10, 1.9), WL=(-30, 0, -20), WR=(-30, 0, -20), gw=0, FR=(-.08, .12, .05, 0, -8), GL=(1.2, -.4, 1.3), GR=(1.2, -.4, 1.3)), 7: dict(z=-.46, y=.12, b=4, pit=6, nk=2, hd=2, hdr=0, FL=(.08, .38, .20, 50, 4), FR=(-.08, .38, .20, 50, -4), gw=.5, GL=(1.02, -.72, .85), GR=(1.02, -.72, .85)), 10: dict(z=-.86, b=24, pit=19, nk=14, hd=14, FL=KL, FR=KR, gw=1, GL=(.92, -.78, .45), GR=(.92, -.78, .45)), 12: kn(0)}, golem)
clip("HoVe_StunLoop", 90, lambda s, t: golem(s, kn(t)), True)
keyed("HoVe_StunRecover", 24, {0: kn(0), 6: dict(z=-.74, b=24, pit=20, nk=4, hd=-4, rl=0, x=0, hdr=0, hdy=0, gw=1, FL=KL, FR=KR), 13: dict(z=-.48, y=.02, b=26, pit=14, nk=-4, hd=-12, gw=.7, GL=(.92, -.74, .60), GR=(.92, -.74, .60), FL=(.10, -.16, 0, 0, 8), FR=(-.10, .40, .14, 48, -6), HL=(1.10, -.40, 1.40), HR=(1.10, -.40, 1.40)), 19: dict(z=-.16, b=8, pit=3, nk=-4, hd=-8, gw=0, PL=P0, PR=P0, FL=(.08, -.08, 0, 0, 7), FR=(-.06, .06, .08, 8, -6), HL=(1.18, -.10, 1.50), HR=(1.18, -.10, 1.50)), 24: dict(N)}, golem)
keyed("HoVe_Hurt", 14, {0: dict(N), 4: dict(y=.16, z=-.07, b=-14, pit=-5, tw=16, rl=-5, nk=-8, hd=-14, hdr=8, HL=(1.42, -.30, 1.85), HR=(1.36, .04, 1.75), WL=(-40, 0, -10), WR=(-20, 0, -10), FR=(-.10, .26, .0, 6, -12), FL=fl), 9: dict(y=.06, z=-.13, b=10, pit=2, tw=-4, rl=2, nk=3, hd=2, hdr=-2, HL=(1.16, -.28, 1.45), HR=(1.16, -.24, 1.45), WL=(-12, 0, 0), WR=(-12, 0, 0), FR=(-.08, .14, .07, 4, -8)), 14: dict(N)}, golem)
# DO VO 60 khung: loang choang -> khuyu goi -> ngoi bet do ve sau
keyed("HoVe_Death", 60, {0: dict(N), 6: dict(y=.18, z=-.06, b=-18, pit=-6, nk=-12, hd=-16, rl=6, HL=(1.46, -.10, 2.1), HR=(1.40, .0, 1.95), WL=(-40, 0, -20), WR=(-30, 0, -20), FR=(-.10, .28, 0, 6, -14)), 16: dict(y=.06, z=-.26, b=20, pit=8, nk=10, hd=10, rl=-6, tw=-10, HL=(1.04, -.42, 1.40), HR=(1.04, -.36, 1.40), WL=(-10, 0, 0), WR=(-10, 0, 0), FL=(.14, -.12, 0, 0, 14), FR=(-.12, .20, 0, 4, -16)),
    24: dict(y=.16, z=-.50, b=10, pit=-2, nk=2, hd=-2, rl=7, tw=8, HL=(1.30, -.10, 1.55), HR=(1.30, -.10, 1.50), FL=(.16, -.22, 0, 0, 16)), 33: dict(y=.52, z=-1.16, b=6, pit=-14, nk=-8, hd=-14, rl=-4, tw=0, HL=(1.30, .05, 1.60), HR=(1.30, .05, 1.60), FL=(.20, -.62, .03, -26, 20), FR=(-.22, -.46, .03, -22, -24), knL=.4, knR=.4), 37: dict(y=.54, z=-1.12, b=18, pit=-10, nk=14, hd=14, rl=6, HL=(1.20, -.30, 1.42), HR=(1.20, -.30, 1.40), FL=(.20, -.66, .0, -30, 20), FR=(-.22, -.50, 0, -26, -24)), 46: dict(y=.56, z=-1.18, b=26, pit=-10, nk=20, hd=16, rl=14, hdr=10, HL=(1.12, -.40, 1.36), HR=(1.22, -.10, 1.40)), 60: dict(y=.56, z=-1.19, b=28, pit=-10, nk=22, hd=17, rl=16, hdr=12, HL=(1.12, -.40, 1.35), HR=(1.22, -.10, 1.40), FL=(.20, -.66, .0, -30, 20), FR=(-.22, -.50, 0, -26, -24), knL=.4, knR=.4)}, golem)
# ---------------------------------------------------------------- HO SO ML-AGENTS BOSS MAN 1: 9 clip bo sung (SG_*)
DK_L, DK_R = (.12, .74, .10, 84, 6), (-.12, .74, .10, 84, -6)
DM = dict(N, z=-.98, y=.10, pit=8, b=34, nk=24, hd=26, hdr=5, rl=3, tw=-3, FL=DK_L, FR=DK_R, knL=.16, knR=.16, gw=1, GL=(.40, -.62, .86), GR=(.46, -.78, .74), WL=(-30, 0, 34), WR=(-34, 0, 40), PL=(1, .5, -.2), PR=(1, .5, -.2), suL=-6, suR=-6, sh=2)
clip("SG_Dormant", 2, lambda s, t: golem(s, DM), True)
# F20: loi nguc bung sang; rung, ru bui; dung len bang chan trai, uon nguc, ve the
keyed("SG_Awaken", 45, {0: dict(DM), 5: dict(x=.015, b=33, hdr=7, rl=1), 8: dict(x=-.02, b=31, hdr=0, rl=5, suL=-2, suR=-8), 11: dict(x=.02, b=29, hdr=6, rl=1, suL=-7, suR=-1), 14: dict(x=0, z=-1.02, b=33, pit=9, nk=22, hd=24, rl=2, GL=(.62, -.86, .52), GR=(.66, -.90, .50), WL=(-8, 0, 20), WR=(-8, 0, 20)),
    20: dict(z=-.92, y=.14, b=8, pit=8, nk=-6, hd=-14, hdr=0, rl=0, tw=0, GL=(.98, -.56, .62), GR=(.98, -.56, .62), WL=(-4, 0, 0), WR=(-4, 0, 0), suL=8, suR=8, sh=0, FL=DK_L, FR=DK_R, knL=.1, knR=.1), 25: dict(z=-.70, y=.04, b=30, pit=18, nk=-4, hd=-8, FL=(.14, -.22, .06, 0, 10), FR=DK_R, gw=1, GL=(.94, -.80, .52), GR=(.94, -.80, .52), knL=0, suL=0, suR=0),
    31: dict(z=-.34, y=.0, b=24, pit=10, nk=-4, hd=-10, gw=.3, FL=(.14, -.22, 0, 0, 10), FR=(-.10, .34, .13, 40, -8), knR=0, HL=(1.14, -.44, 1.36), HR=(1.14, -.44, 1.36), PL=P0, PR=P0), 38: dict(z=-.10, y=.05, b=-14, pit=-5, nk=-10, hd=-14, gw=0, FL=(.12, -.16, 0, 0, 10), FR=(-.12, .04, 0, 0, -12), HL=(1.46, -.12, 1.62), HR=(1.46, -.12, 1.62), WL=(-30, 0, -14), WR=(-30, 0, -14), suL=10, suR=10, sh=-1), 41: dict(z=-.12, b=-12, hdr=2), 45: dict(N)}, golem)
def lat(t, T, a, n, x0, x1, lift):
    p = (t - a) % T
    if p < n: return (x0 + (x1 - x0) * p / n, 0, 0, 0, 0)
    u = (p - n) / (T - n); h = u * u * (3 - 2 * u); return (x1 + (x0 - x1) * h, -.03 * math.sin(pi * u), lift * math.sin(pi * u), 8 * math.sin(pi * u), 0)
def strafe(sg):
    # di ngang 2,0 m/s: chan tru dung yen tren san (0,0667 m moi khung), than nghieng ve huong chay, guong mat van huong toi An
    def go(s, t):
        T = 24; n = 14; V = 2.0 / 30; r = V * n / 2; lead, trail = ("FL", "FR") if sg > 0 else ("FR", "FL"); dn = .5 + .5 * math.cos(4 * pi * (t - 2) / T); w = sin(t, T, .05)
        L = np.array(lat(t, T, 0, n, sg * r, -sg * r, .17)); Q = np.array(lat(t, T, 12, n, sg * r, -sg * r, .17)); c = dict(N, z=-.17 - .05 * dn, x=sg * .03 * w, rol=sg * (5 + 2 * w), rl=sg * 4, b=13 + 2 * dn, yaw=-sg * 4, tw=sg * (6 + 3 * w), hdy=-sg * 4, hdr=-sg * 4, nk=-3, hd=-6, sh=.8 * dn)
        c[lead] = tuple(L + [sg * .10, 0, 0, 0, sg * 16]); c[trail] = tuple(Q + [-sg * .02, 0, 0, 0, -sg * 4]); a, b = ("HL", "HR") if sg > 0 else ("HR", "HL")
        c[a] = (1.26 + .04 * w, -.34, 1.62 + .05 * w); c[b] = (1.06 - .04 * w, -.56, 1.66 - .05 * w); c["WL"] = c["WR"] = (-38, 0, 8); c["suL"] = c["suR"] = 3 + 2 * dn; golem(s, c)
    return go
clip("SG_Strafe_L", 24, strafe(1), True); clip("SG_Strafe_R", 24, strafe(-1), True)
def back(s, t):
    T = 22; V = 1.7 / 30; n = 13; dn = .5 + .5 * math.cos(4 * pi * (t - 2) / T); a = sin(t, T, .25); r = V * n / 2
    golem(s, dict(N, z=-.14 - .045 * dn, x=.05 * sin(t, T, -.02), rol=-3 * sin(t, T, -.02), yaw=-4 * a, tw=7 * a, b=-1 + 2 * dn, nk=-2, hd=2, hdy=-3 * a, FL=tuple(np.array(step(t, T, 0, n, r, -r, .15)) * [1, 1, 1, 0, 1] + [.05, 0, 0, 0, 8]), FR=tuple(np.array(step(t, T, 11, n, r, -r, .15)) * [-1, 1, 1, 0, 1] + [-.05, 0, 0, 0, -8]),
        HL=(1.10, -.52 + .08 * a, 1.74), HR=(1.10, -.52 - .08 * a, 1.74), WL=(-52, 0, 16), WR=(-52, 0, 16), suL=4, suR=4))
clip("SG_Backstep", 22, back, True)
keyed("SG_TurnYaw", 22, {0: dict(N), 4: dict(hdy=26, tw=11, yaw=3, z=-.10), 7: dict(hdy=26, tw=13, yaw=6, x=.06, rol=-3, FR=(-.02, -.08, .16, 6, 9), FL=fl), 11: dict(hdy=14, tw=6, yaw=5, x=0, rol=0, FR=(.0, -.15, 0, 0, 11), z=-.12), 15: dict(hdy=2, tw=-5, yaw=-1, x=-.06, rol=3, FL=(.02, .06, .15, 6, -4), FR=(-.0, -.12, 0, 0, 6)), 19: dict(tw=-2, yaw=0, x=0, rol=0, FL=fl, z=-.10, FR=(-.04, -.05, .05, 0, 0)), 22: dict(N)}, golem)
# YEU 4 giay: thân trễ xuống, tho gap, thinh thoang giat (nut sang do shader)
def weak(s, t):
    T = 120; w = sin(t, T, 0, 4); j = math.exp(-((t % 60 - 22) / 3.2) ** 2); golem(s, dict(N, z=-.19 + .022 * w - .05 * j, x=.03 * sin(t, T), b=19 + 2.6 * w + 7 * j, pit=4, nk=6 + 2 * w, hd=3 - 12 * j, hdr=5 * sin(t, T, .2, 2), hdy=6 * sin(t, T, .1) + 10 * j, rl=3 * sin(t, T, .1), HL=(1.12, -.40 - .06 * j, 1.40 + .02 * w), HR=(1.12, -.46 + .12 * j, 1.36 + .02 * w), WL=(-20, 0, 8), WR=(-20, 0, 8), FL=(.13, -.06, 0, 0, 12), FR=(-.13, .08, 0, 0, -14), suL=-3 + 2 * w - 4 * j, suR=-3 + 2 * w))
clip("SG_Weakened_Loop", 120, weak, True)
# CHOANG dung 60 khung: khung bat -> quy goi F12 -> lac lu toi het
STH = {0: dict(N), 3: dict(z=-.04, y=.14, b=-16, pit=-5, nk=-8, hd=-12, hdr=8, HL=(1.40, -.16, 2.0), HR=(1.40, -.10, 1.9), WL=(-30, 0, -20), WR=(-30, 0, -20), gw=0, FR=(-.08, .12, .05, 0, -8), GL=(1.2, -.4, 1.3), GR=(1.2, -.4, 1.3)), 7: dict(z=-.46, y=.12, b=4, pit=6, nk=2, hd=2, hdr=0, FL=(.08, .38, .20, 50, 4), FR=(-.08, .38, .20, 50, -4), gw=.5, GL=(1.02, -.72, .85), GR=(1.02, -.72, .85)), 10: dict(z=-.86, b=24, pit=19, nk=14, hd=14, FL=KL, FR=KR, gw=1, GL=(.92, -.78, .45), GR=(.92, -.78, .45))}
for q in range(12, 61, 6): STH[q] = kn((q - 12) * 90 / 48.)
keyed("SG_Stunned", 60, STH, golem)
# GAM MIEN CHOANG 24 khung: bat day, dang hai nam dam, uon nguc (vong vang do VFX)
keyed("SG_ImmunityRoar", 24, {0: kn(0), 4: dict(z=-.78, b=30, pit=22, nk=10, hd=8, rl=0, x=0, hdr=0, hdy=0, gw=1, FL=KL, FR=KR), 8: dict(z=-.36, y=.02, b=14, pit=8, nk=-4, hd=-8, gw=.4, GL=(1.0, -.60, .95), GR=(1.0, -.60, .95), FL=(.18, -.10, 0, 0, 14), FR=(-.16, .26, .10, 30, -12), HL=(1.20, -.36, 1.60), HR=(1.20, -.36, 1.60)), 12: dict(z=-.16, y=.07, b=-16, pit=-6, nk=-12, hd=-18, gw=0, PL=P0, PR=P0, FL=(.20, -.04, 0, 0, 16), FR=(-.20, .04, 0, 0, -16), HL=(1.48, -.28, 1.96), HR=(1.48, -.28, 1.96), WL=(-74, 0, -8), WR=(-74, 0, -8), suL=12, suR=12, sh=-2), 17: dict(z=-.17, b=-15, hdr=3, nk=-11, hd=-16, HL=(1.50, -.26, 1.98), HR=(1.50, -.26, 1.98)), 24: dict(N)}, golem)
for a, f in (("HoVe_Slam", 25), ("HoVe_Slam", 29), ("HoVe_StunLoop", 20)):
    setact(next(x for x in CL if x.name == a)); sc.frame_set(f); print("[CHECK]", a, f, "fist", [round(v, 2) for v in arm.pose.bones["Hand_R"].head], [round(v, 2) for v in arm.pose.bones["Hand_R"].tail])
OBS = [o for o in sc.objects if o.type == 'MESH' and o.parent == arm]
L3 = [("Idle", (0, 6, 12, 18, 24, 30, 36, 42), 0), ("Walk", (0, 5, 9, 14, 18, 23, 27, 32), 1), ("Slam", (0, 8, 14, 21, 23, 25, 32, 48), 0), ("Punch", (0, 8, 18, 20, 22, 24, 30, 40), 0), ("StunHit", (0, 2, 3, 5, 7, 9, 10, 12), 0), ("StunLoop", (0, 11, 22, 33, 44, 55, 66, 77), 0), ("Hurt", (0, 2, 4, 6, 8, 10, 12, 14), 0), ("Death", (0, 6, 16, 24, 33, 37, 46, 60), 0),
      ("SG_Dormant", (0,), 0), ("SG_Awaken", (0, 8, 14, 20, 25, 31, 38, 45), 0), ("SG_Strafe_L", (0, 3, 6, 9, 12, 15, 18, 21), 0), ("SG_Strafe_R", (0, 3, 6, 9, 12, 15, 18, 21), 0), ("SG_Backstep", (0, 3, 6, 9, 11, 14, 17, 20), 1), ("SG_TurnYaw", (0, 4, 7, 9, 11, 15, 19, 22), 0), ("SG_Weakened_Loop", (0, 15, 22, 30, 60, 75, 90, 105), 0), ("SG_Stunned", (0, 3, 7, 10, 12, 24, 40, 60), 0), ("SG_ImmunityRoar", (0, 4, 8, 10, 12, 17, 20, 24), 0)]
NM = lambda n: n if n.startswith("SG_") else "HoVe_" + n
if ONLY != "nostrip":
    for n, f, side in L3: strip(NM(n), f, (0, -.1, 1.75), (1, -.35, .10) if side else (-.65, -1, .14), 4.6, size=(260, 240), only=ONLY)
    stack(["HoVe_" + n for n, f, e in L3 if not n.startswith("SG_")], "hoveda_anim"); stack([n for n, f, e in L3 if n.startswith("SG_")], "hoveda_sg")
done("HoVeDa", OBS)
