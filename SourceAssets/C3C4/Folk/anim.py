# -*- coding: utf-8 -*-
"""Clip 30 FPS cho Nghe / Ho / Ma Trao + manh vo. sh run.sh anim.py nghe|ho|matrao [strip]
Rx(+) = cui dau xuong / ham mo / duoi nang; Rx(-) = ngang len. Than nhin -Y."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from enemy_lib import *
WHO = sys.argv[sys.argv.index("--") + 1]; pi = math.pi
FILE = {"nghe": "Nghe", "ho": "Ho", "matrao": "MaTrao"}[WHO]
bpy.ops.wm.open_mainfile(filepath=f"{HERE}/{FILE}_model.blend"); sc = bpy.context.scene
arm = next(o for o in sc.objects if o.type == 'ARMATURE'); S = Poser(arm); CL = []
sin = lambda t, T, ph=0., n=1: math.sin(2 * pi * (n * t / T + ph))


def chans(K, period=None):
    """{khung: {kenh: so|bo}} -> ham t -> dict; kenh thieu o mot khung thi noi suy qua"""
    C = {}
    for f, d in K.items():
        for k, v in d.items(): C.setdefault(k, {})[f] = v
    return lambda t: {k: track(v, t, period) if len(v) > 1 else (np.array(v[next(iter(v))], float) if isinstance(v[next(iter(v))], tuple) else v[next(iter(v))]) for k, v in C.items()}


NS = [b for b in S.H if b.startswith("Spine")]; NT = sorted(b for b in S.H if b.startswith("Tail"))


def quad(s, c):
    """kenh: x y z pit yaw rol (xuong chau) sp sy (tong cong cot song) nk hd hdy hdr jw tl tc ty; FL FR HL HR = (dx,dy,dz,ngua ban chan); Fw Hw: 0 = dich theo mat dat, 1 = theo than"""
    g = lambda k, d=0.: c.get(k, d)
    s.loc["Pelvis"] = (g("x"), g("y"), g("z")); s.rot["Pelvis"] = Rz(g("yaw")) @ Ry(g("rol")) @ Rx(g("pit"))
    for n in NS: s.rot[n] = Rz(g("sy") / len(NS)) @ Ry(g("sr") / len(NS)) @ Rx(g("sp") / len(NS))
    s.rot["Neck"] = Rz(g("hdy") * .4) @ Rx(g("nk")); s.rot["Head"] = Rz(g("hdy") * .6) @ Ry(g("hdr")) @ Rx(g("hd")); s.rot["Jaw"] = Rx(g("jw"))
    for i, n in enumerate(NT): s.rot[n] = Rz(g("ty") * (.5 + .5 * i)) @ Rx(g("tl") * (1 if i == 0 else .35) + g("tc") * i / 2)
    if "Bell" in s.H: s.rot["Bell"] = Rx(g("bl") - .5 * (g("pit") + g("sp") + g("nk"))) @ Ry(g("br"))
    for a, par in (("F", NS[-1]), ("H", "Pelvis")):
        for q, sg in (("L", 1), ("R", -1)):
            v = np.array(c.get(a + q, c.get(a, (0, 0, 0, 0))), float); w = g(a + "w"); n = f"{a}Paw.{q}"; s.solve(par); D, P = s.D[par], s.P[par]
            if a in c and a + q not in c: v = v * [sg, 1, 1, 1]
            o = v[:3]; world = s.H[n] + o; body = P + D @ (s.H[n] - s.H[par] + o); fd = Quaternion().slerp(Matrix(D.tolist()).to_quaternion(), float(np.clip(w, 0, 1))); fd = np.array(fd.to_matrix()) @ Rx(v[3])
            pole = (sg * .15, 1, 0) if a == "F" else (sg * .12, -1, 0); s.ik(f"{a}Upper.{q}", f"{a}Lower.{q}", n, world * (1 - w) + body * w, fd, pole)


def step(t, T, a, n, y0, y1, lift, droop=38, up=0.):
    """ban chan: cham dat tu khung a trong n khung, truot deu y0->y1 (tuong doi than), roi vung ve"""
    p = (t - a) % T
    if p < n: u = p / n; return (0, y0 + (y1 - y0) * u, 0, 0)
    u = (p - n) / (T - n); e = (y1 - y0) / n * (T - n); h = u * u * (3 - 2 * u); y = y1 + (y0 - y1) * h + e * (u * (1 - u) ** 2 - u * u * (1 - u)) * .55
    return (0, y, lift * math.sin(pi * u) ** .85 + up, droop * math.sin(pi * min(1, u * 1.45)) - 14 * math.sin(pi * u) * (u > .6))


def clip(name, T, fn, loop=False): CL.append(S.clip(name, T, fn, loop)); print("[CLIP]", name, T, flush=True)
def keyed(name, T, K, fn=quad, loop=False, extra=None):
    f = chans(K, T if loop else None)
    def go(s, t): c = f(t); (extra(c, t) if extra else None); fn(s, c)
    clip(name, T, go, loop)


# ================================================================ NGHE
def nghe():
    f = chans({0: dict(z=-.03, pit=-2, sp=2, nk=6, hd=-4, jw=4, tl=-8, tc=-6), 3: dict(z=-.085, pit=-7, sp=8, nk=14, hd=-8, jw=2, tl=-20, tc=-14), 6: dict(z=.00, pit=-17, sp=-6, nk=-2, hd=2, jw=12, tl=-26, tc=-10),
               9: dict(z=.135, pit=-13, sp=-10, nk=-8, hd=6, jw=18, tl=-14, tc=8), 12: dict(z=.09, pit=2, sp=-4, nk=-4, hd=2, jw=12, tl=8, tc=20), 15: dict(z=-.035, pit=12, sp=6, nk=-8, hd=-8, jw=4, tl=20, tc=12), 19: dict(z=-.06, pit=7, sp=10, nk=0, hd=-8, jw=2, tl=8, tc=0)}, 24)
    def move(s, t):
        c = f(t); up = max(0, c["z"]); V = .054
        for k, a, n, y0, l in (("FL", 13, 10, -.27, .07), ("FR", 14.5, 10, -.25, .10), ("HL", 18, 12, -.27, .06), ("HR", 19, 12, -.28, .05)): c[k] = step(t, 24, a, n, y0, y0 + V * n, l, 45, 0); c[k] = (0, c[k][1], c[k][2] + up * (.8 if c[k][2] > 0 else 0), c[k][3])
        c["bl"] = 22 * sin(t, 24, -.2); c["br"] = 5 * sin(t, 24, .1, 2); quad(s, c)
    clip("Nghe_Move", 24, move, True)
    def idle(s, t): b = sin(t, 60); quad(s, dict(z=-.008 + .007 * b, sp=1.6 * b, nk=2 * sin(t, 60, -.12), hd=-2 * sin(t, 60, -.16), hdy=7 * sin(t, 60, .1), jw=5 + 4 * b, tl=3 * b, tc=6 * sin(t, 60, -.2), ty=7 * sin(t, 60, .3), bl=4 * sin(t, 60, -.25)))
    clip("Nghe_Idle", 60, idle, True)
    z4 = (0, 0, 0, 0)
    keyed("Nghe_Attack_Slam", 42, {
        0: dict(y=0, z=0, pit=0, sp=0, nk=0, hd=0, jw=4, tl=0, tc=0, ty=0, hdr=0, F=z4, H=z4, Fw=0, Hw=0, bl=0),
        5: dict(y=.06, z=-.07, pit=-6, sp=4, nk=8, hd=2, jw=2, tl=-14, tc=-8, F=(0, .02, 0, 0), H=z4, Fw=0),
        11: dict(y=.13, z=-.225, pit=-17, sp=-5, nk=-8, hd=4, jw=26, tl=26, tc=18, F=(.01, .13, 0, 0), H=(.05, -.02, 0, 0), Fw=0, Hw=0, bl=12),
        14: dict(y=.14, z=-.245, pit=-20, sp=-6, nk=-14, hd=2, jw=34, tl=30, tc=24, F=(.01, .14, .0, 0), H=(.05, -.02, 0, 0), Fw=0, Hw=0, bl=14),
        17: dict(y=-.02, z=.06, pit=-28, sp=-8, nk=-4, hd=12, jw=30, tl=0, tc=0, F=(.03, -.16, .22, 30), H=(.02, .02, .0, 26), Fw=.9, Hw=0, bl=-20),
        20: dict(y=-.22, z=.25, pit=-12, sp=-6, nk=2, hd=4, jw=36, tl=-12, tc=6, F=(.04, -.24, .30, -24), H=(.02, .20, -.02, 46), Fw=1, Hw=.9, bl=-26),
        22: dict(y=-.31, z=.11, pit=8, sp=4, nk=8, hd=0, jw=38, tl=10, tc=24, F=(.05, -.30, .16, -12), H=(.02, .12, .05, 34), Fw=.6, Hw=.8, bl=-10),
        23: dict(y=-.34, z=-.045, pit=17, sp=8, nk=12, hd=-10, jw=40, tl=24, tc=30, hdr=0, F=(.07, -.50, 0, 0), H=(.03, -.16, .0, 10), Fw=0, Hw=0, bl=20),
        25: dict(y=-.35, z=-.115, pit=20, sp=10, nk=16, hd=-12, jw=34, tl=34, tc=34, hdr=0, F=(.08, -.50, 0, 0), H=(.03, -.20, 0, 0), bl=26),
        29: dict(y=-.33, z=-.085, pit=15, sp=8, nk=12, hd=-6, jw=16, tl=20, tc=12, hdr=10, F=(.08, -.50, 0, 0), H=(.03, -.20, 0, 0), bl=-8),
        32: dict(y=-.25, z=-.05, pit=8, sp=4, nk=8, hd=-2, jw=10, hdr=-10, FL=(.04, -.30, .05, 20), FR=(-.08, -.50, 0, 0), HL=(.03, -.20, 0, 0), HR=(-.03, -.20, 0, 0)),
        35: dict(y=-.15, z=-.035, pit=3, nk=4, hdr=7, jw=8, tl=4, tc=0, FL=(0, -.05, 0, 0), FR=(-.04, -.28, .05, 20), HL=(.03, -.20, 0, 0), HR=(-.02, -.10, .05, 18), bl=6),
        38: dict(y=-.06, z=-.02, pit=1, nk=1, hdr=-3, jw=6, FL=z4, FR=z4, HL=(.02, -.10, .05, 18), HR=z4),
        42: dict(y=0, z=0, pit=0, sp=0, nk=0, hd=0, jw=4, tl=0, tc=0, hdr=0, FL=z4, FR=z4, HL=z4, HR=z4, bl=0)}, fn=paws)
    def stun(s, t):
        w = sin(t, 30); quad(s, dict(y=-.06, z=-.335 + .008 * w, pit=-62 + 3 * sin(t, 30, .2), rol=4 * w, sp=-6 + 4 * w, nk=-2 + 5 * sin(t, 30, -.1), hd=14 + 6 * sin(t, 30, .15), hdr=13 * sin(t, 30, .05), hdy=10 * sin(t, 30, .3), jw=24 + 7 * sin(t, 30, 0, 2), tl=48, tc=14 + 4 * w, ty=9 * sin(t, 30, .4), Fw=1, Hw=1,
            FL=(.10, -.16 - .10 * sin(t, 30, 0, 2), .20 + .12 * sin(t, 30, .25, 2), 35 + 25 * sin(t, 30, .1, 2)), FR=(-.10, -.16 + .10 * sin(t, 30, 0, 2), .16 - .12 * sin(t, 30, .25, 2), 35 - 25 * sin(t, 30, .1, 2)),
            HL=(.13, -.05 + .07 * sin(t, 30, .1, 2), .17 + .07 * sin(t, 30, .35, 2), -10 + 20 * sin(t, 30, .2, 2)), HR=(-.13, -.05 - .07 * sin(t, 30, .1, 2), .17 - .07 * sin(t, 30, .35, 2), -10 - 20 * sin(t, 30, .2, 2)), bl=18 * sin(t, 30, .3), br=14 * w))
    clip("Nghe_Stun", 30, stun, True)
    keyed("Nghe_Death", 30, {0: dict(y=0, z=0, pit=0, rol=0, sp=0, nk=0, hd=0, hdr=0, jw=4, tl=0, tc=0, F=z4, H=z4), 4: dict(y=.07, z=.0, pit=-14, rol=3, sp=-10, nk=-16, hd=-14, hdr=12, jw=34, tl=-16, tc=-14, F=(0, .02, .04, 20), H=z4), 9: dict(y=.05, z=-.10, pit=4, rol=-5, sp=8, nk=14, hd=12, hdr=-9, jw=20, tl=-26, tc=-20, F=(.03, .02, 0, 0), H=(.03, 0, 0, 0)),
        13: dict(z=-.24, pit=8, rol=-9, sp=10, nk=22, hd=14, hdr=-14, jw=10, tl=-34, F=(.12, -.10, 0, 0), H=(.09, -.10, 0, 0)), 19: dict(y=.03, z=-.345, pit=5, rol=-12, sp=6, nk=26, hd=10, hdr=-20, jw=14, tl=-46, tc=-22, F=(.16, -.16, 0, 0), H=(.12, -.16, 0, 0)), 30: dict(y=.03, z=-.35, pit=5, rol=-12, sp=6, nk=27, hd=10, hdr=-20, jw=12, tl=-48, tc=-22, F=(.16, -.16, 0, 0), H=(.12, -.16, 0, 0))}, fn=paws)
    keyed("Nghe_Hurt", 12, {0: dict(y=0, z=0, pit=0, sp=0, nk=0, hd=0, hdy=0, jw=4, tl=0, F=z4, H=z4), 3: dict(y=.07, z=-.03, pit=-8, sp=-6, nk=-12, hd=-8, hdy=14, jw=30, tl=-14, F=(0, .02, .02, 12), H=z4), 7: dict(y=.03, z=-.03, pit=2, sp=3, nk=4, hd=2, hdy=-5, jw=12, tl=4, F=z4, H=z4), 12: dict(y=0, z=0, pit=0, sp=0, nk=0, hd=0, hdy=0, jw=4, tl=0, F=z4, H=z4)})


def paws(s, c):
    """gop F/H doi xung voi FL.. rieng: sau khi da co khoa rieng thi dung khoa rieng"""
    quad(s, c)


# cac khoa F/H ap cho ca hai ben truoc khi noi suy
def expand(K):
    for d in K.values():
        for a in ("F", "H"):
            if a in d: v = d.pop(a); d[a + "L"] = v; d[a + "R"] = (-v[0], *v[1:])
    return K


_keyed = keyed
def keyed(name, T, K, fn=quad, loop=False, extra=None): _keyed(name, T, expand(K), fn, loop, extra)


# ================================================================ HO
def ho():
    z4 = (0, 0, 0, 0); low_ = dict(z=-.085, nk=12, hd=-8)
    def move(s, t):
        T = 20; V = .076; c = dict(low_); c.update(z=-.085 + .012 * sin(t, T, .05, 2), x=.018 * sin(t, T, .3), pit=2.2 * sin(t, T, .1, 2), yaw=5 * sin(t, T, .05), rol=3 * sin(t, T, .3), sy=-11 * sin(t, T, .05), sr=-5 * sin(t, T, .3), sp=3 * sin(t, T, .35, 2), hdy=5 * sin(t, T, .05), nk=12 + 2.5 * sin(t, T, .2, 2), jw=5 + 2 * sin(t, T, 0), tl=-6 + 3 * sin(t, T, .2, 2), tc=8, ty=13 * sin(t, T, -.15))
        for k, a, l in (("HL", 0, .085), ("FL", 4.5, .13), ("HR", 10, .085), ("FR", 14.5, .13)): y0 = -.40 if k[0] == "F" else -.40; c[k] = step(t, T, a, 10.5, y0, y0 + V * 10.5, l, 42)
        quad(s, c)
    clip("Ho_Move", 20, move, True)
    def idle(s, t): b = sin(t, 60); c = dict(low_); c.update(z=-.05 + .008 * b, sp=1.5 * b, nk=8 + 2 * sin(t, 60, -.1), hd=-6, hdy=9 * sin(t, 60, .15), jw=6 + 4 * b, tl=4 * b, tc=10 + 8 * sin(t, 60, -.15), ty=16 * sin(t, 60, .25)); quad(s, c)
    clip("Ho_Idle", 60, idle, True)
    R = dict(y=0, z=-.05, x=0, pit=0, yaw=0, rol=0, sp=0, sy=0, nk=8, hd=-6, hdy=0, hdr=0, jw=6, tl=0, tc=10, ty=0)
    keyed("Ho_Attack_Slash", 34, {
        0: dict(R, F=z4, H=z4, Fw=0, Hw=0),
        5: dict(y=.10, z=-.20, pit=2, sp=8, nk=4, hd=-12, jw=26, tl=30, tc=26, F=(.03, -.03, 0, 0), H=(.04, -.02, 0, 0)),
        10: dict(y=.16, z=-.25, pit=0, sp=12, nk=-2, hd=-10, hdy=0, sy=0, yaw=0, jw=40, tl=44, tc=34, ty=0, F=(.05, -.05, 0, 0), H=(.05, -.03, 0, 0), Fw=0, Hw=0),
        13: dict(y=-.02, z=.04, pit=-24, sp=-12, nk=2, hd=4, yaw=-8, sy=-14, jw=34, tl=6, tc=8, FL=(.04, -.20, .20, 25), FR=(-.20, -.02, .34, 20), HL=(.03, 0, 0, 24), HR=(-.03, 0, 0, 24), Fw=.8, Hw=0),
        16: dict(y=-.30, z=.17, pit=-18, sp=-14, nk=6, hd=6, yaw=-12, sy=-22, rol=6, jw=40, tl=-10, tc=0, FL=(.05, -.30, .20, 10), FR=(-.34, -.22, .52, -40), HL=(.02, .22, -.02, 46), HR=(-.02, .26, -.02, 50), Fw=1, Hw=.8),
        18: dict(y=-.42, z=.05, pit=-2, sp=-2, nk=6, hd=0, yaw=4, sy=8, rol=-4, jw=42, tl=8, tc=10, FL=(.05, -.36, .06, 0), FR=(.04, -.58, .34, -20), HL=(.02, .10, .04, 34), HR=(-.02, .14, .04, 36), Fw=.75, Hw=.5),
        20: dict(y=-.46, z=-.13, pit=12, sp=8, nk=6, hd=-6, yaw=12, sy=24, hdy=-10, rol=-6, jw=38, tl=24, tc=26, FL=(.06, -.52, 0, 0), FR=(.30, -.62, .02, 0), HL=(.04, -.22, 0, 6), HR=(-.04, -.18, 0, 6), Fw=0, Hw=0),
        22: dict(y=-.46, z=-.17, pit=13, sp=9, nk=8, hd=-8, yaw=12, sy=24, hdy=-12, rol=-5, jw=26, tl=28, tc=28, FL=(.06, -.52, 0, 0), FR=(.30, -.60, 0, 0), HL=(.04, -.24, 0, 0), HR=(-.04, -.20, 0, 0)),
        26: dict(y=-.34, z=-.14, pit=7, sp=6, yaw=5, sy=10, hdy=-5, rol=-2, jw=14, tl=12, tc=18, FL=(.06, -.52, 0, 0), FR=(.08, -.34, .08, 28), HL=(.03, -.12, .06, 22), HR=(-.04, -.20, 0, 0)),
        30: dict(y=-.14, z=-.09, pit=2, sp=2, yaw=1, sy=2, hdy=0, jw=8, tl=4, FL=(.03, -.24, .08, 28), FR=z4, HL=z4, HR=(-.02, -.08, .06, 22)),
        34: dict(R, F=z4, H=z4)})
    def stun(s, t):
        T = 24; w = sin(t, T); quad(s, dict(y=-.05, z=-.12 + .012 * sin(t, T, .1, 2), x=.03 * w, pit=13 + 2 * sin(t, T, .2, 2), rol=5 * w, yaw=3 * sin(t, T, .2), sp=7, sy=8 * sin(t, T, .1), nk=20 + 4 * sin(t, T, .1, 2), hd=8, hdy=20 * sin(t, T, .05, 2), hdr=16 * sin(t, T, .2, 2), jw=24 + 8 * sin(t, T, 0, 2), tl=-12, tc=-6, ty=12 * w,
            FL=(.10, .10 + .02 * w, 0, 10), FR=(-.11, -.07, 0, 0), HL=(.08, -.06, 0, 0), HR=(-.08, .02, 0, 0)))
    clip("Ho_Stun", 24, stun, True)
    keyed("Ho_Death", 28, {0: dict(R, F=z4, H=z4), 4: dict(y=.08, z=-.03, pit=-12, rol=4, sp=-10, nk=-14, hd=-12, hdr=10, jw=42, tl=-10, tc=-6, F=(0, 0, .05, 24), H=z4), 9: dict(y=.02, z=-.20, pit=10, rol=-5, sp=8, nk=16, hd=6, hdr=-8, jw=22, tl=-20, tc=-14, F=(.06, -.04, 0, 0), H=(.04, 0, 0, 0)),
        14: dict(y=-.04, z=-.40, pit=8, rol=-9, sp=8, nk=24, hd=8, hdr=-14, jw=12, tl=-22, F=(.16, -.16, 0, 0), H=(.12, -.12, 0, 0)), 19: dict(y=-.05, z=-.50, pit=2, rol=-12, sp=4, nk=26, hd=4, hdr=-18, jw=16, tl=-10, tc=-4, F=(.22, -.24, 0, 0), H=(.18, -.20, 0, 0)), 28: dict(y=-.05, z=-.505, pit=2, rol=-12, sp=4, nk=27, hd=4, hdr=-18, jw=13, tl=-10, tc=-4, F=(.22, -.24, 0, 0), H=(.18, -.20, 0, 0))})
    keyed("Ho_Hurt", 12, {0: dict(R, F=z4, H=z4), 3: dict(y=.09, z=-.07, pit=-7, sp=-8, nk=-8, hd=-14, hdy=-16, jw=40, tl=-12, F=(0, .02, .03, 14), H=z4), 7: dict(y=.04, z=-.07, pit=3, sp=3, nk=12, hd=-4, hdy=6, jw=16, tl=6, F=z4, H=z4), 12: dict(R, F=z4, H=z4)})


# ================================================================ MA TRAO
def ghost(s, c):
    """kenh: x y z; b1 b2 b3 (cui tung dot song) tw (van quanh Z) rl; nk hd hdy hdr; t1..t4 (duoi hat ve sau) u1..u4 (duoi sang ben); AL AR = lech ban tay so voi than; WL WR = gap co tay; CL CR = vuot xoe; SL SR = co gian cang tay"""
    g = lambda k, d=0.: c.get(k, d); s.loc["Root"] = (g("x"), g("y"), g("z")); s.rot["Root"] = Rz(g("ry")) @ Rx(g("rx"))
    for i in (1, 2, 3): s.rot[f"Spine{i}"] = Rz(g("tw") / 3) @ Ry(g("rl") / 3) @ Rx(g(f"b{i}"))
    s.rot["Neck"] = Rz(g("hdy") * .4) @ Rx(g("nk")); s.rot["Head"] = Rz(g("hdy") * .6) @ Ry(g("hdr")) @ Rx(g("hd"))
    for i in (1, 2, 3, 4): s.rot[f"TailWater{i}"] = Rz(g(f"v{i}")) @ Ry(g(f"u{i}")) @ Rx(g(f"t{i}"))
    for q, sg in (("L", 1), ("R", -1)):
        p = f"Shoulder.{q}"; s.rot[p] = Ry(-sg * g("sh" + q)) @ Rz(sg * g("sf" + q)); s.solve(p); n = f"Hand.{q}"; D, P = s.D["Spine3"], s.P["Spine3"]; o = np.array(c.get("A" + q, (0, 0, 0)), float) * [sg, 1, 1]
        w = np.array(c.get("W" + q, (0, 0, 0)), float); s.ik(f"ArmUpper.{q}", f"ArmLower.{q}", n, P + D @ (s.H[n] - s.H["Spine3"] + o), D @ Rz(sg * w[2]) @ Ry(sg * w[1]) @ Rx(w[0]), (sg * .3, 1, 0)); s.rot[f"Claw.{q}"] = Rx(g("C" + q)); k = g("S" + q, 1.); s.scl[f"ArmLower.{q}"] = (k, k, k)


def matrao():
    def wave(c, t, T, a=1., n=1):
        for i in (1, 2, 3, 4): c[f"t{i}"] = c.get(f"t{i}", 0) + a * (5 + 5 * i) * sin(t, T, -.13 * i, n); c[f"u{i}"] = c.get(f"u{i}", 0) + a * (4 + 3 * i) * sin(t, T, .22 - .13 * i, n)
        return c
    def move(s, t):
        T = 30; w = sin(t, T); ghost(s, wave(dict(z=.035 * sin(t, T, .1), y=-.02 * w, b1=36 + 2 * w, b2=18 + 3 * sin(t, T, -.08), b3=8 + 3 * sin(t, T, -.16), tw=4 * sin(t, T, .25), rl=4 * sin(t, T, .25), nk=-24 - 2 * w, hd=-26 - 3 * sin(t, T, -.1), hdr=4 * sin(t, T, .3), t1=24, t2=20, t3=8, t4=-14,
            AL=(.02, .16 + .05 * sin(t, T, .0), -.02 + .03 * sin(t, T, .2)), AR=(.02, .16 + .05 * sin(t, T, .35), -.02 + .03 * sin(t, T, .55)), WL=(28 + 10 * sin(t, T, -.1), 0, 0), WR=(28 + 10 * sin(t, T, .25), 0, 0), CL=10 + 8 * sin(t, T, -.2), CR=10 + 8 * sin(t, T, .15)), t, T, .85))
    clip("MaTrao_Move", 30, move, True)
    def idle(s, t):
        T = 60; w = sin(t, T); ghost(s, wave(dict(z=.03 * w, b1=3 + 2 * w, b2=3 * sin(t, T, -.08), b3=2 * sin(t, T, -.16), tw=5 * sin(t, T, .25), nk=-2, hd=-3 + 3 * sin(t, T, -.1), hdy=8 * sin(t, T, .2), hdr=5 * sin(t, T, .4), AL=(.01, .03 * w, .03 * sin(t, T, .1)), AR=(.01, .03 * sin(t, T, .4), .03 * sin(t, T, .5)), WL=(10 * w, 0, 0), WR=(10 * sin(t, T, .4), 0, 0), CL=8 * sin(t, T, -.1), CR=8 * sin(t, T, .3)), t, T, .7))
    clip("MaTrao_Idle", 60, idle, True)
    o3 = (0, 0, 0); N = dict(x=0, y=0, z=0, b1=3, b2=0, b3=0, tw=0, rl=0, nk=-2, hd=-3, hdy=0, hdr=0, t1=0, t2=0, t3=0, t4=0, AL=o3, AR=o3, WL=o3, WR=o3, CL=0, CR=0, SL=1, SR=1, shR=0, sfR=0, shL=0)
    ex = lambda a: (lambda c, t: wave(c, t, 30, a))
    keyed("MaTrao_Attack_Swipe", 36, {
        0: dict(N), 6: dict(y=.05, b1=-4, b2=-5, b3=-4, tw=-22, rl=-5, nk=4, hd=4, hdy=14, t1=12, t2=8, AR=(.14, .22, .22), WR=(-20, 0, -10), CR=-16, AL=(-.02, -.06, .05), SR=1.05, shR=10),
        12: dict(y=.10, z=.05, b1=-8, b2=-8, b3=-6, tw=-44, rl=-8, nk=8, hd=6, hdy=30, hdr=-6, t1=18, t2=10, t3=6, AR=(.20, .38, .40), WR=(-40, 0, -20), CR=-26, AL=(-.06, -.12, .10), WL=(-16, 0, 0), SR=1.1, shR=18, sfR=-14),
        14: dict(y=-.06, z=.0, b1=10, b2=6, b3=4, tw=-6, rl=0, nk=0, hd=-4, hdy=8, hdr=0, t1=4, AR=(.18, -.26, .50), WR=(-50, 0, 10), CR=-20, SR=1.35, shR=12, sfR=6),
        16: dict(y=-.20, z=-.05, b1=20, b2=10, b3=8, tw=34, rl=8, nk=-8, hd=-12, hdy=-22, hdr=6, t1=-6, t2=6, AR=(-.22, -.46, .46), WR=(-30, 0, 46), CR=-8, SR=1.5, shR=0, sfR=20, AL=(.10, .18, .0)),
        18: dict(y=-.22, z=-.06, b1=20, b2=10, b3=8, tw=52, rl=10, nk=-8, hd=-12, hdy=-36, hdr=8, t1=0, t2=10, AR=(-.50, -.26, .34), WR=(-6, 0, 70), CR=8, SR=1.3, sfR=22, AL=(.12, .20, .0)),
        24: dict(y=-.14, z=-.03, b1=12, b2=6, b3=4, tw=34, rl=5, hdy=-22, nk=-4, hd=-8, t1=10, t2=12, AR=(-.36, -.06, -.02), WR=(20, 0, 40), CR=14, SR=1.1, shR=0, sfR=10),
        30: dict(y=-.04, b1=5, b2=2, b3=1, tw=10, hdy=-6, AR=(-.10, 0, 0), WR=(10, 0, 10), CR=6, SR=1), 36: dict(N)}, fn=ghost, extra=ex(.45))
    keyed("MaTrao_Emerge", 30, {0: dict(N, z=-1.75, b1=26, b2=24, b3=20, nk=18, hd=16, AL=(-.14, .10, .10), AR=(-.14, .10, .10), CL=24, CR=24, t1=-10), 15: dict(z=-1.60, b1=26, b2=24, b3=20, nk=18, hd=16, AL=(-.14, .10, .10), AR=(-.14, .10, .10), CL=24, CR=24, t1=-10, tw=0),
        20: dict(z=-.72, b1=14, b2=12, b3=8, nk=10, hd=8, tw=22, AL=(-.04, .02, .30), AR=(-.04, .02, .30), CL=6, CR=6, t1=-16, t2=-10), 24: dict(z=.04, b1=-8, b2=-9, b3=-8, nk=-14, hd=-12, tw=6, AL=(.16, .04, .46), AR=(.16, .04, .46), WL=(-40, 0, 0), WR=(-40, 0, 0), CL=-24, CR=-24, t1=-10, t2=-8), 27: dict(z=.06, b1=-2, b2=-4, nk=-8, hd=-6, AL=(.10, .0, .20), AR=(.10, .0, .20), CL=-10, CR=-10, t1=4), 30: dict(N)}, fn=ghost, extra=lambda c, t: wave(c, t, 30, .35 * t / 30))
    keyed("MaTrao_Death", 30, {0: dict(N), 5: dict(y=.10, z=.05, b1=-14, b2=-14, b3=-12, nk=-16, hd=-18, hdr=12, tw=14, AL=(.22, .10, .34), AR=(.22, .10, .34), WL=(-50, 0, 0), WR=(-50, 0, 0), CL=-28, CR=-28, t1=14), 11: dict(y=.06, z=-.10, b1=10, b2=12, b3=12, nk=14, hd=14, hdr=-8, tw=-18, AL=(.04, .04, .06), AR=(.04, .04, .06), CL=10, CR=10, t1=-8),
        20: dict(y=.0, z=-.85, b1=26, b2=26, b3=22, nk=24, hd=20, tw=20, AL=(-.05, .05, .0), AR=(-.05, .05, .0), CL=24, CR=24, t1=-20, t2=-18), 30: dict(N, z=-1.7, b1=30, b2=30, b3=26, nk=26, hd=22, CL=26, CR=26, t1=-24, t2=-20)}, fn=ghost, extra=ex(.4))
    keyed("MaTrao_Hurt", 12, {0: dict(N), 3: dict(y=.10, b1=-8, b2=-10, b3=-8, nk=-10, hd=-12, hdr=10, tw=14, AL=(.12, .06, .16), AR=(.12, .06, .16), CL=-18, CR=-18), 7: dict(y=.03, b1=6, b2=3, b3=2, hdr=-4, tw=-4, AL=(.02, 0, 0), AR=(.02, 0, 0)), 12: dict(N)}, fn=ghost, extra=ex(.3))
    keyed("MaTrao_ArmorBreak", 12, {0: dict(N), 4: dict(y=.06, z=.03, b1=-10, b2=-10, b3=-12, nk=-12, hd=-14, AL=(.26, .06, .30), AR=(.26, .06, .30), WL=(-40, 0, 0), WR=(-40, 0, 0), CL=-26, CR=-26, shL=14, shR=14), 8: dict(y=.02, b1=4, b2=4, b3=4, nk=4, hd=4, AL=(.06, .02, .05), AR=(.06, .02, .05), CL=0, CR=0), 12: dict(N)}, fn=ghost, extra=ex(.3))
    def stun(s, t):
        T = 30; w = sin(t, T); ghost(s, wave(dict(z=-.10 + .02 * w, b1=16, b2=14 + 3 * w, b3=12, nk=16, hd=12 + 4 * w, hdr=14 * sin(t, T, .1), hdy=8 * sin(t, T, .3), tw=10 * sin(t, T, .2), rl=8 * w, AL=(-.04, .06 + .04 * w, -.04), AR=(-.04, .06 - .04 * w, -.04), CL=22, CR=22), t, T, .5))
    clip("MaTrao_Stun", 30, stun, True)


OBS = [o for o in sc.objects if o.type == 'MESH' and (o.parent == arm)]
{"nghe": nghe, "ho": ho, "matrao": matrao}[WHO]()


# dai khung hinh de doi chieu Hinh 3
W = {"nghe": (1.9, (0, -.05, .52)), "ho": (2.7, (0, -.08, .58)), "matrao": (2.3, (0, .05, .80))}[WHO]; only = sys.argv[-1] if "strip" in sys.argv[-1] else ""
if "nostrip" not in sys.argv:
    studio((300, 230 if WHO != "matrao" else 300), samples=10); bpy.ops.mesh.primitive_plane_add(size=30); pl = bpy.context.object; pl.name = "_floor"; pl.hide_render = WHO == "matrao"
    for o in OBS:
        if o.name.startswith("Giap"): o.hide_render = True
    os.makedirs(QA + "/strip", exist_ok=True)
    for a in CL:
        arm.animation_data.action = a
        try: arm.animation_data.action_slot = a.slots[0]
        except Exception: pass
        T = int(a.frame_range[1]); fr = {"Nghe_Attack_Slam": [0, 8, 14, 18, 20, 23, 25, 32, 37], "Ho_Attack_Slash": [0, 6, 10, 13, 16, 18, 20, 24, 29], "MaTrao_Attack_Swipe": [0, 6, 12, 14, 15, 16, 18, 24, 30]}.get(a.name, [round(T * i / (8 if a.name.split("_")[1] in ("Move", "Stun", "Idle") else 7)) for i in range(8)])
        d = (1, -.25, .12) if WHO != "matrao" else (.8, -.8, .12)
        for f in fr: sc.frame_set(f); shot(f"{QA}/strip/{a.name}_{f:02d}.png", W[1], d, W[0])
    bpy.data.objects.remove(pl)
    for o in OBS: o.hide_render = False
sc.frame_set(0); lo = next(o for o in OBS if o.name in ("NgheDa", "HoDa", "MaTrao"))
if WHO != "matrao": sys.path.insert(0, HERE); import manh; manh.shatter(lo, 13 if WHO == "nghe" else 14, 5, lo.name + "_Manh")
export_rig({"nghe": "NgheDa", "ho": "HoDa", "matrao": "MaTrao"}[WHO], arm, OBS, CL)
bpy.ops.wm.save_as_mainfile(filepath=f"{HERE}/{FILE}_anim.blend")
