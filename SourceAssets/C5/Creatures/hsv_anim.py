# -*- coding: utf-8 -*-
"""13 clip cua Hac Suong Vuong theo bang 4.1 va Hinh 7: 30 FPS, khong root motion, moi clip bat dau tu khung 0 (= F01)."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from c5a import *
sc, arm, S = load("HacSuongVuong"); NOSTRIP = "nostrip" in sys.argv
RH = (.80, -.135, 1.70); king = Body(S, ("Spine_01", "Spine_02", "Spine_03"), "Spine_03", (), RH, finger=True, ring=True, cape=True)
PD = (.6, 1, -.1)
N = dict(x=0, y=0, z=0, yaw=0, rol=0, b0=0, b1=0, b2=0, b3=1, tw=0, rl=0, nk=0, hd=0, hdy=0, hdr=0, HL=(.78, -.16, 1.74), HR=(.78, -.16, 1.74), WL=(-6, 0, 0), WR=(-6, 0, 0), AL=0, AR=0, fL=10, fR=10, shL=0, shR=0, sfL=0, sfR=0, PL=PD, PR=PD, cs=0, cb=0, cb1=0, cb2=0, cb3=0, ln=0, core=1, l1=0, l2=0, ls1=0, ls2=0, rt=0, rr=0, rs=1, rd=0, rk=0, rq=0, rp=1, rx=0, ry=0, rz=0, rw=0, rf=.9, sc=1)
def life(T, a=.6, spin=0., m=1):
    def f(c, t):
        capewave(c, t, T, a, m)
        if spin: c["rr"] = c.get("rr", 0) + spin * t / T
    return f
mul = lambda a, b: f"{a}{b}"
def both(H=None, W=None, P=None, f=None, sh=None, sf=None, A=None):
    d = {}
    for k, v in (("H", H), ("W", W), ("P", P), ("f", f), ("sh", sh), ("sf", sf), ("A", A)):
        if v is not None: d[k + "L"] = d[k + "R"] = v
    return d
def idle(s, t):
    T = 48; w = sin(t, T); c = dict(N, z=.06 * w, b1=1.2 * sin(t, T, -.08), b2=1.5 * sin(t, T, -.12), b3=1 + 1.2 * sin(t, T, -.16), nk=-1.5 * w, hd=1.5 * sin(t, T, -.2), hdy=3 * sin(t, T, .2), core=1.08 + .16 * sin(t, T, 0, 2), rr=90 * t / T, rz=.02 * sin(t, T, .2),
        HL=(.78 + .02 * w, -.18 + .02 * sin(t, T, -.1), 1.74 + .03 * sin(t, T, -.14)), HR=(.78 + .02 * sin(t, T, .15), -.18 + .02 * sin(t, T, .1), 1.74 + .03 * sin(t, T, .1)), fL=12 + 8 * sin(t, T, -.2), fR=12 + 8 * sin(t, T, .05), shL=1.5 * w, shR=1.5 * w); king(s, capewave(c, t, T, .8))
clip("HSV_HoverIdle", 48, idle, True)
# 1-20 khoi dong trong co nen, 21-45 bon manh vong bay ve khop, 46-60 san sang
keyed("HSV_Awaken", 60, {0: dict(N, z=-.55, b0=10, b1=16, b2=16, b3=14, nk=18, hd=20, **both(H=(.22, -.42, 2.16), W=(-70, 0, 50), P=(1, .2, -.5), f=60), cb=-4, cs=-6, l1=-20, l2=70, core=.35, rd=1.5, rk=.8, rq=110, rz=-1.3, rs=.9, rr=-250),
    14: dict(z=-.45, b1=14, nk=16, hd=18, core=.6, rd=1.35, rq=90), 20: dict(z=-.30, b0=8, b1=10, b2=10, b3=10, hd=14, nk=12, **both(H=(.30, -.44, 2.22), f=40), l1=-10, l2=40, core=1.2, rd=1.1, rk=.6, rq=70, rz=-.8),
    34: dict(z=.10, b0=0, b1=-3, b2=-4, b3=-4, nk=0, hd=0, **both(H=(.74, -.36, 2.14), W=(-60, 0, -10), P=(1, .6, -.4), f=20), cs=8, cb=6, l1=4, l2=6, core=1.6, rd=.45, rk=.2, rq=24, rz=-.15, rs=1.05, rr=-70), 44: dict(z=.25, b1=-7, b2=-8, b3=-8, nk=-8, hd=-10, **both(H=(1.05, -.10, 2.40), W=(-70, 0, -30), P=(1, .6, -.5), f=6, sh=6), cs=20, cb=10, core=2.1, rd=0, rk=0, rq=0, rz=.05, rs=1.12, rr=0),
    50: dict(z=.22, hd=-12, cs=22, core=2.0, rs=1.06), 60: dict(N)}, king, extra=life(60, .5))
# Song dia chan: tele 0..21 co nen len cao, 22 dam hai nam xuong dat, 22..33 giu, hoi 34..59
UPF = both(H=(.26, -.28, 3.18), W=(-165, 0, 25), P=(1, .3, -.6), f=80, A=0, sh=16)
DN = dict(z=-1.16, y=-.22, b0=16, b1=14, b2=14, b3=12, nk=-14, hd=-14, l1=34, l2=48, cs=26, cb=20, cb1=10, cb2=22, cb3=10, ln=-40, rf=.8, rt=8, **both(H=(.46, -.92, .20), W=(-4, 0, 8), P=(1, .5, .3), f=86, A=1, sh=-6))
keyed("HSV_SongDiaChan", 60, {0: dict(N), 8: dict(z=-.22, b1=8, b2=9, b3=8, nk=8, hd=6, **both(H=(.34, -.52, 2.24), W=(-80, 0, 40), P=(1, .4, -.5), f=80), cs=-8, core=1.5, rs=.86, rz=-.10, l1=-8, l2=20), 17: dict(z=.42, y=.10, b0=-6, b1=-9, b2=-9, b3=-8, nk=-6, hd=2, **UPF, cs=14, cb=10, core=2.2, rs=.80, rr=60, l1=14, l2=16), 20: dict(z=.46, y=.11, b1=-10, b2=-10, core=2.3),
    22: dict(DN, core=2.6, rs=1.15, rr=90), 24: dict(DN, z=-1.12, rs=1.22, cs=32), 33: dict(DN, z=-1.13, core=1.6, rs=1.08, rr=90), 42: dict(z=-.62, y=-.10, b0=8, b1=12, b2=12, b3=8, nk=-2, hd=0, **both(H=(.56, -.52, 1.72), W=(-30, 0, 10), P=(1, .6, -.1), f=40, A=0, sh=0), l1=10, l2=24, cs=12, cb=8, cb1=4, cb2=8, cb3=4, ln=-14, rf=.9, rt=0, core=1.1, rs=1, rr=90), 52: dict(z=.06, y=0, b0=0, b1=1, b2=1, b3=2, l1=0, l2=0, cs=2, cb=0, cb1=0, cb2=0, cb3=0, ln=0, **both(H=(.76, -.22, 1.80), W=(-12, 0, 0), P=PD, f=14)), 60: dict(N, rr=90)}, king, extra=life(60, .35))
# Tia huy diet: tu luc o nguc 0..23, ban 24..43 (tay vang ra sau, nguc uon truoc), hoi
FIRE = dict(z=.10, y=.10, b0=-4, b1=-9, b2=-10, b3=-10, nk=10, hd=-16, cs=20, cb=20, cb1=6, cb2=8, l1=20, l2=22, core=3.0, rs=1.18, **both(H=(1.10, .22, 2.16), W=(-34, 0, -38), P=(.4, 1, -.6), f=-6, sh=4, sf=-10))
def shake(c, t):
    capewave(c, t, 66, .35); a = ss(22, 26, t) * (1 - ss(42, 47, t)); c["x"] = c.get("x", 0) + .018 * a * math.sin(t * 2.9); c["z"] = c.get("z", 0) + .014 * a * math.sin(t * 3.7); c["core"] = c["core"] + .35 * a * math.sin(t * 2.2)
keyed("HSV_TiaHuyDiet", 66, {0: dict(N), 8: dict(z=-.10, y=.05, b1=6, b2=7, b3=7, nk=8, hd=8, **both(H=(.30, -.50, 2.42), W=(-82, 0, 55), P=(1, .4, -.4), f=20), cs=-6, core=1.5, rs=.9, rr=30), 18: dict(z=-.16, y=.12, b0=-3, b1=3, b2=2, b3=2, nk=10, hd=6, **both(H=(.22, -.48, 2.48), W=(-88, 0, 62), P=(1, .5, -.4), f=34, sh=6), core=2.4, rs=.78, rr=120, cs=-8, cb=4), 22: dict(z=-.12, y=.14, b1=-2, b2=-3, core=2.7, rs=.76, rr=160),
    25: dict(FIRE, rr=180), 43: dict(FIRE, y=.22, rr=270, core=2.6), 50: dict(z=-.04, y=.10, b0=3, b1=8, b2=9, b3=8, nk=4, hd=8, cs=4, cb=6, cb1=0, cb2=0, l1=6, l2=8, core=.8, rs=.96, rr=300, **both(H=(.72, -.28, 1.82), W=(-14, 0, 0), P=PD, f=18, sh=0, sf=0)), 66: dict(N, rr=360)}, king, extra=shake)
# Ta khi an mon: dang rong ao choang 0..17, xa 18..31
SPD = dict(z=.26, b1=-5, b2=-6, b3=-7, nk=-6, hd=-8, cs=30, cb=6, cb1=2, l1=6, l2=10, ls1=10, core=1.8, rs=1.12, **both(H=(1.20, -.14, 2.46), W=(-95, 40, -62), P=(.5, .7, -1), f=-4, sh=8))
keyed("HSV_TaKhiAnMon", 54, {0: dict(N), 7: dict(z=-.12, b1=7, b2=8, b3=7, nk=8, hd=8, cs=-8, **both(H=(.24, -.46, 2.14), W=(-60, 0, 55), P=(1, .5, -.3), f=40), core=1.3), 16: dict(SPD, rr=45), 18: dict(SPD, z=.30, core=2.2, rr=50), 23: dict(SPD, z=.14, b1=2, b2=2, b3=0, nk=-4, hd=-4, cs=36, **both(H=(1.10, -.36, 2.06), W=(-70, 20, -40), f=-10, sh=2), rr=65), 31: dict(SPD, z=.18, cs=33, **both(H=(1.12, -.30, 2.14), W=(-76, 24, -44)), rr=80), 42: dict(z=.04, b1=2, b2=2, b3=2, nk=0, hd=0, cs=10, cb=2, cb1=0, l1=2, l2=2, ls1=2, core=1.1, rs=1, **both(H=(.92, -.24, 1.88), W=(-24, 0, -10), P=PD, f=10, sh=0), rr=88), 54: dict(N, rr=90)}, king, extra=life(54, .5))
# Phan than: khoanh tay ep toi, bung ra thanh ba
def split(c, t): capewave(c, t, 48, .5); a = ss(8, 18, t) * (1 - ss(20, 27, t)); c["x"] = c.get("x", 0) + .10 * a * math.sin(t * 2.6)
keyed("HSV_PhanThan", 48, {0: dict(N), 9: dict(z=-.14, b1=8, b2=10, b3=9, nk=12, hd=14, HL=(-.10, -.46, 2.34), HR=(-.10, -.40, 2.22), WL=(-80, 0, 80), WR=(-80, 0, 80), PL=(1, .3, -.2), PR=(1, .3, -.2), fL=30, fR=30, cs=-12, core=1.6, rs=.84), 18: dict(z=-.20, b1=10, b2=11, hd=16, core=2.2, rs=.74, rr=90, sc=.96), 23: dict(z=.22, b1=-7, b2=-8, b3=-8, nk=-10, hd=-14, HL=(1.16, -.30, 2.52), HR=(1.16, -.30, 2.52), WL=(-110, 0, -40), WR=(-110, 0, -40), PL=(.8, .8, -.8), PR=(.8, .8, -.8), fL=-6, fR=-6, cs=32, cb=8, core=2.4, rs=1.25, rr=150, sc=1.04), 30: dict(z=.18, hd=-12, cs=26, rs=1.12, rr=165, sc=1), 48: dict(N, rr=180)}, king, extra=split)
# Bao vong trong: xoay nguoi, vong ha ngang than; 19 phong manh (manh trong rig thu nho, vat phong trong Unity thay), 38..55 thu ve
def storm(c, t):
    capewave(c, t, 56, .4, 2); c["yaw"] = 720 * (ss(6, 46, t) if t < 46 else 1); c["yaw"] = c["yaw"] % 360
ST = dict(z=-.10, y=0, b0=4, b1=2, b2=2, b3=2, nk=-4, hd=-6, HL=(1.12, -.30, 2.30), HR=(1.02, .16, 1.96), WL=(-86, 0, -30), WR=(-30, 0, -50), PL=(.6, .8, -.8), PR=(.6, .8, -.8), fL=-4, fR=-4, cs=30, cb=8, l1=4, l2=8, ls1=-6, core=2.0)
keyed("HSV_BaoVong", 56, {0: dict(N), 8: dict(z=.10, b1=4, b2=4, nk=4, hd=4, **both(H=(.50, -.46, 2.10), W=(-60, 0, 40), P=(1, .5, -.3), f=40), core=1.5, rt=-40, rz=-.5, ry=-.25, rs=1.15, rr=60), 17: dict(ST, rt=-82, rz=-1.15, ry=-.50, rs=1.65, rr=330, rp=1), 19: dict(ST, rt=-84, rz=-1.18, ry=-.52, rs=1.95, rr=390, rp=1), 21: dict(ST, rp=.01, rs=2.3, rr=420), 36: dict(ST, HL=(1.10, .10, 2.20), HR=(1.10, -.24, 2.20), rp=.01, rt=-60, rz=-.7, ry=-.35, rs=2.0, rr=560), 39: dict(z=.06, b0=0, b1=-3, b2=-4, b3=-4, nk=0, hd=0, rp=.2, rt=-45, rz=-.5, ry=-.25, rs=1.8, rr=600, core=1.8), 46: dict(z=.10, **both(H=(.98, -.30, 2.30), W=(-80, 0, -20), P=(1, .6, -.5), f=4), cs=14, cb=4, rp=1, rt=-12, rz=-.1, ry=-.05, rs=1.15, rr=680, l1=2, l2=2, ls1=0), 56: dict(N, rr=720)}, king, extra=storm)
# Choang: guc quy, tay phai om mat na, nam tay trai chong dat; 4 s lap
def stunp(t, T=120):
    w = sin(t, T, 0, 2); q = sin(t, T, .2, 2); return dict(N, z=-1.10 + .025 * w, y=.02, b0=5, b1=11 + 1.5 * w, b2=12 + 1.5 * q, b3=9, rl=-5, tw=-6, nk=5, hd=7 + 2 * w, hdr=-7 + 2.5 * q, hdy=-6,
        HL=(.56, -.74, .22), AL=1, WL=(6, 0, 6), fL=86, PL=(1, .7, .4), HR=(.17, -.56, 2.70 + .006 * w), WR=(-166, -14, 18), fR=30, PR=(1, -.2, -.9), shR=8, l1=-52, l2=116, ls1=8, cs=14, cb=-24, cb1=2, cb2=26, cb3=24, ln=-40, core=2.5 + .5 * sin(t, T, 0, 6), rf=.72, rt=-14 + 2 * q, rz=-.06 + .03 * w, rd=.06 + .02 * q, rk=.05, rq=6 + 3 * w, rr=6 * q)
clip("HSV_Stun", 120, lambda s, t: king(s, capewave(stunp(t), t, 120, .22, 2)), True)
ROAR = dict(z=.34, y=-.06, b0=-3, b1=-9, b2=-10, b3=-10, rl=0, tw=0, nk=-14, hd=-22, hdr=0, hdy=0, **both(H=(1.08, .02, 2.18), W=(-50, 20, -40), P=(.6, 1, -.6), f=-8, sh=6, A=0), cs=32, cb=14, cb1=0, cb2=0, cb3=0, ln=0, l1=10, l2=14, ls1=4, core=2.6, rf=.9, rt=0, rz=0, rd=0, rk=0, rq=0, rs=1.3, rr=60)
keyed("HSV_StunRecover", 30, {0: stunp(0), 4: dict(z=-1.16, b1=15, b2=15, hd=12), 12: dict(ROAR), 20: dict(ROAR, z=.30, hd=-20, rs=1.2, rr=75), 30: dict(N, rr=90)}, king, extra=life(30, .3))
for nm, sg in (("L", 1), ("R", -1)):
    def stf(s, t, sg=sg):
        T = 24; w = sin(t, T); c = dict(N, z=.04 * w + .02, rol=-9 * sg * -1, rl=5 * sg, hdy=-8 * sg, b1=3, lu1=16 * sg, lu2=14 * sg, HL=(.80 + .06 * sg, -.22, 1.82 + .03 * w), HR=(.80 - .06 * sg, -.22, 1.82 - .03 * w), WL=(-20, 0, 0), WR=(-20, 0, 0), cs=5, rx=.05 * sg, rr=90 * t / T, core=1.1 + .1 * w); king(s, capewave(c, t, T, .6))
    clip(f"HSV_Strafe{nm}", 24, stf, True)
keyed("HSV_Backstep", 22, {0: dict(N), 5: dict(z=-.12, b0=10, b1=5, nk=-8, hd=-6, **both(H=(.62, -.50, 2.0), W=(-60, 0, 20), P=(1, .6, -.3), f=20), l1=10, l2=10, cs=-4, cb=-2), 12: dict(z=.16, y=.10, b0=-12, b1=-4, nk=10, hd=6, **both(H=(.86, -.52, 2.12), W=(-78, 0, 0), f=0), l1=-30, l2=-22, cs=16, cb=-10, rr=60), 22: dict(N, rr=90)}, king, extra=life(22, .3))
keyed("HSV_Hurt", 14, {0: dict(N), 3: dict(y=.14, z=.04, b0=-5, b1=-8, b2=-9, b3=-8, nk=-8, hd=-12, hdr=10, tw=14, HL=(.94, -.30, 2.02), HR=(.92, -.02, 1.96), WL=(-40, 0, -10), WR=(-40, 0, -10), core=1.8, rd=.07, rq=8, cs=10), 8: dict(y=.04, z=-.04, b0=2, b1=5, b2=4, b3=3, nk=4, hd=4, hdr=-3, tw=-3, rd=.02, rq=2, core=1.2), 14: dict(N)}, king, extra=life(14, .2))
# Tan ra: giat nguoc, uon nguc, tay buong mo long ban tay; mat na + vong vo o khung 24 (Unity doi sang manh roi), than bay len va tan
keyed("HSV_Death", 65, {0: dict(N), 6: dict(y=.18, z=.05, b0=-6, b1=-12, b2=-13, b3=-12, nk=-14, hd=-20, hdr=8, tw=10, **both(H=(1.06, -.10, 2.30), W=(-90, 0, -30), P=(1, .6, -.6), f=0), core=2.6, rd=.10, rq=14, cs=20, cb=10), 16: dict(y=.04, z=-.26, b0=6, b1=12, b2=12, b3=10, nk=12, hd=14, hdr=-4, tw=-6, **both(H=(.22, -.44, 2.46), W=(-90, 0, 60), P=(1, .5, -.4), f=50), core=3.0, rd=.16, rq=24, cs=2, cb=6, l1=-10, l2=26),
    24: dict(y=.06, z=.16, b0=-4, b1=-9, b2=-10, b3=-12, nk=-10, hd=-14, hdr=0, tw=0, **both(H=(.98, -.34, 1.96), W=(-96, 40, -30), P=(.8, 1, -.5), f=-6), core=4.0, rd=.9, rq=120, rp=1, cs=26, cb=8, l1=8, l2=10), 30: dict(rp=.01, rd=1.4, core=3.6), 45: dict(z=.44, b1=-10, b2=-10, hd=-18, **both(H=(1.02, -.30, 2.02), W=(-100, 44, -34)), core=2.8, sc=.94, cs=24), 65: dict(z=.95, y=.05, b1=-8, b2=-8, b3=-8, nk=-12, hd=-20, **both(H=(.98, -.22, 2.10), W=(-104, 44, -30)), core=.1, sc=.74, cs=20, l1=12, l2=16)}, king, extra=life(65, .6))
OBS = [o for o in sc.objects if o.type == 'MESH' and o.parent == arm]; print([(o.name, len(o.data.polygons)) for o in OBS])
if not NOSTRIP:
    A = (.62, -1, .14); V = {"": A}
    strips(["HSV_" + n for n in ("HoverIdle", "Awaken", "SongDiaChan", "TiaHuyDiet", "TaKhiAnMon", "PhanThan", "BaoVong")], [(0, 6, 12, 18, 24, 30, 36, 42), (0, 12, 20, 28, 34, 44, 50, 59), (0, 8, 15, 20, 22, 28, 42, 52), (0, 8, 18, 22, 25, 34, 50, 60), (0, 7, 12, 17, 23, 30, 42, 50), (0, 9, 18, 21, 23, 28, 36, 47), (0, 8, 14, 18, 20, 30, 42, 50)], (0, 0, 1.95), V, 5.2, "hsv_anim1")
    strips(["HSV_" + n for n in ("Stun", "StunRecover", "StrafeL", "Backstep", "Hurt", "Death")], [(0, 15, 30, 45, 60, 75, 90, 105), (0, 4, 8, 12, 16, 20, 25, 30), (0, 3, 6, 9, 12, 15, 18, 21), (0, 3, 5, 8, 12, 15, 18, 22), (0, 1, 3, 5, 7, 9, 11, 14), (0, 6, 16, 22, 24, 30, 45, 64)], (0, 0, 1.95), V, 5.2, "hsv_anim2")
done("HacSuongVuong", OBS)
