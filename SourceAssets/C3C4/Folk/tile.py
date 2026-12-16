# -*- coding: utf-8 -*-
"""Khoi Da Nang Dong Son - Tan Vien. Moi mat la mot truong do cao h(u,v): vua sinh luoi noi that, vua sinh normal map.
Goc toa do: tam mat tren o muc 0. Khe Rune la vat lieu thu hai."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from enemy_lib import *
bpy.ops.wm.read_factory_settings(use_empty=True)
pi = math.pi


# ------------------------------------------------------------- 2D
def grid2(w, h, W, Hh): return np.meshgrid((np.arange(W) + .5) / W * w - w / 2, (np.arange(Hh) + .5) / Hh * h)      # x: -w/2..w/2, y: 0..h (0 = day)


def seg(x, y, a, b, ra, rb=None):
    rb = ra if rb is None else rb; dx, dy = b[0] - a[0], b[1] - a[1]
    t = np.clip(((x - a[0]) * dx + (y - a[1]) * dy) / max(dx * dx + dy * dy, 1e-12), 0, 1)
    return np.hypot(x - a[0] - dx * t, y - a[1] - dy * t) - (ra + (rb - ra) * t)


def line(x, y, P, r): return np.min([seg(x, y, a, b, r) for a, b in zip(P[:-1], P[1:])], 0)
def sm(d, e): return ss(e, -e, d)
def n2(x, y, f, s): return noise(x, y, np.zeros_like(x) + s * .37, f, int(s))


def blur(a, r):
    for ax in (0, 1):
        b = np.pad(a, [(r, r) if i == ax else (0, 0) for i in (0, 1)], mode='edge'); c = np.cumsum(np.insert(b, 0, 0, ax), ax); k = 2 * r + 1
        a = (c.take(range(k, c.shape[ax]), ax) - c.take(range(0, c.shape[ax] - k), ax)) / k
    return a


def poly(x, y, P):
    d = np.full(x.shape, 9.); s = np.ones(x.shape, bool); n = len(P)
    for i in range(n):
        (ax, ay), (bx, by) = P[i], P[(i + 1) % n]; d = np.minimum(d, seg(x, y, (ax, ay), (bx, by), 0)); c = (ay > y) != (by > y)
        if ay != by: s ^= c & (x < (bx - ax) * (y - ay) / (by - ay) + ax)
    return np.where(s, d, -d)


def lac(x, y):
    """chim Lac bay, than dai 1, mo dai ve +x: canh ban rong xe long, mao, duoi xoe"""
    S = [((-.13, 0), (.10, .0), .050, .046), ((.10, .005), (.22, .055), .036, .026), ((.23, .06), (.245, .062), .038, .034), ((.26, .062), (.56, .03), .021, .004), ((.23, .09), (.07, .155), .016, .006)]
    d = np.min([seg(x, y, *s) for s in S], 0)
    up = poly(x, y, [(.08, .03), (-.10, .03), (-.29, .33), (-.20, .35), (-.17, .38), (-.07, .38)]); dn = poly(x, y, [(.05, -.03), (-.11, -.03), (-.25, -.27), (-.17, -.28), (-.14, -.31), (-.05, -.31)]); tl = poly(x, y, [(-.14, .03), (-.50, .10), (-.46, .035), (-.50, 0), (-.46, -.035), (-.50, -.10), (-.14, -.03)])
    for k in (.33, .66):
        up = np.maximum(up, -seg(x, y, (.08 - .18 * k, .09), (-.07 - .22 * k, .40), .0085)); dn = np.maximum(dn, -seg(x, y, (.05 - .16 * k, -.09), (-.05 - .20 * k, -.33), .0085))
    for q in (-.035, .035): tl = np.maximum(tl, -seg(x, y, (-.24, q * .5), (-.52, q * 1.2), .007))
    return np.maximum(np.min([d, up, dn, tl], 0), -(np.hypot(x - .24, y - .066) - .012))


def lacstand(x, y): return np.min([seg(x, y, *s) for s in (((-.12, 0), (.08, .04), .07, .05), ((.08, .06), (.12, .22), .03, .022), ((.12, .24), (.32, .20), .026, .004), ((.10, .26), (-.02, .33), .012, .004), ((-.12, 0), (-.34, .07), .04, .02), ((-.02, -.04), (-.02, -.24), .012), ((.04, -.03), (.05, -.24), .012))], 0)


def deer(x, y): return np.min([seg(x, y, *s) for s in (((-.16, .02), (.14, .03), .062, .055), ((.14, .05), (.22, .18), .032, .024), ((.21, .19), (.32, .16), .026, .012), ((.20, .21), (.10, .34), .010), ((.16, .27), (.22, .36), .009),
    ((-.16, 0), (-.20, -.24), .018, .011), ((-.10, 0), (-.08, -.24), .018, .011), ((.10, 0), (.08, -.24), .018, .011), ((.15, 0), (.20, -.24), .018, .011), ((-.20, .05), (-.28, .09), .013, .005))], 0)


def man(x, y): return np.min([np.hypot(x - .02, y - .20) - .038] + [seg(x, y, *s) for s in (((0, -.02), (.01, .14), .042, .036), ((0, .24), (-.10, .40), .024, .010), ((.02, .24), (.06, .40), .018, .006), ((0, .10), (.17, .07), .018),
    ((.17, -.10), (.17, .30), .009), ((-.01, .10), (-.15, 0), .018, .012), ((0, -.04), (.09, -.25), .026, .016), ((0, -.04), (-.10, -.25), .026, .016))], 0)


def house(x, y): return np.min([np.hypot(x, y - .06) - .04] + [line(x, y, P, r) for P, r in (([(-.34, .30), (-.2, .16), (.2, .16), (.34, .30)], .022), ([(-.17, .14), (-.17, -.24)], .016), ([(.17, .14), (.17, -.24)], .016), ([(-.22, -.02), (.22, -.02)], .016), ([(0, .16), (0, .30)], .02))], 0)


def drum(x, y, R):
    """mat trong Ngoc Lu: h 0..1. Doi xung quay 180 do nhu trong that (hai nua nguoi/nha, huou/chim)."""
    r = np.hypot(x, y) / R; a = np.arctan2(y, x); e = .0045; h = np.zeros_like(r)
    def up(m, v=1.0): np.maximum(h, m * v, out=h)
    th = (a * 14 / (2 * pi)) % 1 - .5; ray = r * np.abs(th) * 2 * pi / 14; R1 = .215
    up(sm(ray - .046 * np.clip(1 - r / R1, 0, 1) ** .85, e) * (r < R1)); up(sm(r - .075, .02))
    bv = np.abs(np.abs(th) - .5) * 2 * pi / 14 * r; up(sm(np.abs(bv - (r - .10) * .32) - .0035, e * .7) * (r > .115) * (r < R1 - .012), .6)      # hoa van giua cac tia
    for q, w in ((.232, .006), (.252, .003), (.292, .003), (.308, .006), (.555, .006), (.572, .003), (.612, .003), (.628, .006), (.842, .006), (.858, .003), (.898, .003), (.914, .006), (.945, .004)): up(sm(np.abs(r - q) - w, e), .85)
    def dots(q, n, s): b = (a * n / (2 * pi)) % 1 - .5; d = np.hypot(r - q, b * 2 * pi / n * q); up(sm(np.abs(d - s) - .0022, e * .7), .75); up(sm(d - s * .28, e * .7), .75)
    def comb(q0, q1, n): b = np.abs((a * n / (2 * pi)) % 1 - .5) * 2; up(sm(b - .5, .25) * sm(np.abs(r - (q0 + q1) / 2) - (q1 - q0) / 2, e), .7)
    def zig(q0, q1, n): b = np.abs((a * n / (2 * pi)) % 1 - .5) * 2; m = (r - q0) / (q1 - q0); up(sm((m - (1 - b)) * .5, .12) * (m > 0) * (m < 1), .75)
    dots(.272, 40, .0125); comb(.318, .338, 110); comb(.530, .548, 170); dots(.592, 84, .0125); comb(.636, .656, 200); comb(.816, .834, 250); dots(.878, 120, .0125); zig(.922, .940, 130); zig(.955, .985, 84)
    def stamp(fn, q, ang, s, flip=1):
        b = (a - ang + pi) % (2 * pi) - pi; m = (np.abs(r - q) < s * .62) & (np.abs(b) * q < s * .7)
        if m.any(): h[m] = np.maximum(h[m], sm((fn(flip * b[m] * q / s, (r[m] - q) / s) - (.002 if fn is lac else .011)) * s, e))
    for k in range(2):
        for i in range(8): stamp(house if i == 0 else man, .432, k * pi + (i + .5) * pi / 8, .225 if i == 0 else .215, -1)
        for i in range(5): stamp(deer, .734, k * pi + (i + .5) * pi / 12, .192, -1)
        for i in range(7): stamp(lacstand if i == 0 else lac, .734, k * pi + (i + 5.5) * pi / 12, .212, -1)
    up(sm(np.abs(r - .992) - .008, e)); return h, r


RUNE_TRI = [[(-.060, -.040), (0, .062), (.060, -.040), (.022, -.040)], [(-.022, -.040), (-.060, -.040)], [(0, .004), (.018, -.012), (0, -.028), (-.018, -.012), (0, .004)]]
RUNE_BIG = [[(0, .075), (.052, .0), (0, -.075), (-.052, .0), (0, .075)], [(-.052, 0), (-.085, .060), (-.050, .130), (-.062, .185)], [(.0, .075), (.030, .125), (.012, .180)], [(.052, 0), (.085, -.060), (.050, -.130), (.066, -.185)], [(0, -.075), (-.030, -.125), (-.010, -.185)], [(0, .018), (.013, 0), (0, -.018), (-.013, 0), (0, .018)]]


RUNE_HOOK = [[(-.004, -.050), (.040, -.085), (.052, .020), (.004, .085), (-.052, .028), (-.040, -.030), (.0, .0)]]


def rune_lines(G, c, s, rt=0): ca, sa = math.cos(rt), math.sin(rt); return [[(c[0] + s * (p[0] * ca - p[1] * sa), c[1] + s * (p[0] * sa + p[1] * ca)) for p in P] for P in G]


def joints(x, y, xs, y0, y1):
    """moi ghep da: khe mach + ca noi hinh H bac qua khe. Tra (khe am, ca noi)"""
    g = np.zeros_like(x); t = np.zeros_like(x); ym = (y0 + y1) / 2; hh = y1 - y0
    for q in xs:
        inb = (y > y0) & (y < y1); bow = np.maximum(np.abs(x - q) - .058, np.abs(y - ym) - hh * (.14 + .16 * np.clip(np.abs(x - q) / .058, 0, 1)))
        g = np.maximum(g, sm(np.abs(x - q + .006 * np.sin(y * 60)) - .007, .004) * inb * (bow > 0)); g = np.maximum(g, sm(np.abs(bow) - .005, .004)); t = np.maximum(t, sm(bow + .006, .004))
    return g, t


def stone(x, y, s, amp=1.0):
    h = .0045 * n2(x, y, 2.6, s) + .0028 * n2(x, y, 7, s + 1) + .0014 * n2(x, y, 20, s + 2) + .0007 * n2(x, y, 55, s + 3); c1, c2, v = cells(x, y, x * 0 + s, 1.7, s)
    return (h - .010 * np.clip(1 - (c2 - c1) / .028, 0, 1) * (n2(x, y, 1.6, s + 7) > .05)) * amp


class Panel:
    """h do noi (m), bz 0..1 dong, ms 0..1 reu, gl khoang cach toi rune"""
    def __init__(s, w, hh, W, H):
        s.w, s.hh, s.W, s.H = w, hh, W, H; s.x, s.y = grid2(w, hh, W, H); s.h = np.zeros((H, W)); s.bz = np.zeros((H, W)); s.ms = np.zeros((H, W)); s.gl = np.full((H, W), 9.); s.runes = []; s.seed = 1; s.tint = np.ones((H, W)); s.bh = None

    def rune(s, G, c, sz, rt=0, w=.010, depth=.020):
        L = rune_lines(G, c, sz, rt); d = np.min([line(s.x, s.y, P, w) for P in L], 0); s.h -= depth * sm(d - .004, .006); s.gl = np.minimum(s.gl, d); s.runes += [(P, w * 2.1) for P in L]

    def color(s):
        px = s.w / s.W; x, y = s.x, s.y
        cav = np.clip((s.h - blur(s.h, max(2, int(.018 / px)))) / .010, -1, 1); cv2 = np.clip((s.h - blur(s.h, max(3, int(.06 / px)))) / .030, -1, 1)
        k = 1 + .75 * np.clip(cav, -.8, .9) + .5 * cv2; k *= 1 + .22 * n2(x, y, 3.1, s.seed + 20) + .14 * n2(x, y, 12, s.seed + 21) + .12 * n2(x, y, 45, s.seed + 22)
        C = lin("#3B3E3C")[None, None] * 1.75 * s.tint[..., None] * np.clip(k, .22, 2.2)[..., None]; warm = np.clip(n2(x, y, 2.2, s.seed + 30), 0, 1)[..., None]; C = C * (1 - .25 * warm) + lin("#6B6252") * .55 * np.clip(k, .3, 1.8)[..., None] * .25 * warm
        pat = np.clip(.30 - cav * .9 + .55 * n2(x, y, 5, s.seed + 31), 0, .80)[..., None]; B = lin("#A38346") * np.clip(1.05 + .75 * cav, .25, 2.0)[..., None]; B = B * (1 - pat) + lin("#3F5A48") * .75 * pat; 
        if s.bh is not None: B = (lin("#A38346") * 1.35 * (1 - .55 * pat)) * s.bh[..., None] + (lin("#4A4A34") * (1 - pat) + lin("#34483C") * pat) * (1 - s.bh[..., None]); B = B * np.clip(1 + .5 * cav, .4, 1.6)[..., None]
        b = s.bz[..., None]; C = C * (1 - b) + B * b
        q = np.clip(.45 + .6 * n2(x, y, 26, 50) + .5 * cav, 0, 1)[..., None]; M = lin("#2E532C") * (1 - q) + lin("#5F7A35") * q
        n = n2(x, y, 4.2, s.seed + 40) + .55 * n2(x, y, 14, s.seed + 41) + .25 * n2(x, y, 40, 43); m = ss(.10, .34, n - 1.0 + 1.25 * s.ms) * ss(.0, .03, s.gl); s.h = s.h + .006 * m * (1 + n2(x, y, 60, 44)); C = C * (1 - m[..., None]) + M * m[..., None]
        s.metal = s.bz * (1 - m) * (1 - .6 * pat[..., 0]); s.smooth = .16 + .34 * s.metal - .08 * m
        s.emit = (np.exp(-np.clip(s.gl, 0, 1) / .022) * .55)[..., None] * lin("#F59E0B"); hot = sm(s.gl, .004)[..., None]; s.C = np.clip(C * (1 - hot) + lin("#7A4A10") * hot, 0, 1); return s

    def normal(s):
        gy, gx = np.gradient(s.h, s.hh / s.H, s.w / s.W); n = np.stack([-gx, -gy, np.ones_like(gx)], -1); return n / np.linalg.norm(n, axis=-1, keepdims=True) * .5 + .5


# ------------------------------------------------------------- cac mat
def rimtop(p, w, inner):
    """khung da vuong quanh mat tren: khoi goc cao hon, khe ghep va ca chu H"""
    x, y = p.x, p.y - 1.0; ax, ay = np.abs(x), np.abs(y); hw = w / 2; e = np.minimum(hw - ax, 1 - ay); fr = e < inner
    g1, t1 = joints(x, 1 - ay, (-(hw - .42), hw - .42), 0, inner); g2, t2 = joints(y, hw - ax, (-.58, .58), 0, inner); top = (1 - ay) < (hw - ax); g, t = np.where(top, g1, g2), np.where(top, t1, t2)
    corner = np.where(top, hw - ax < .42, 1 - ay < .42); h = np.where(fr, -.001 - .006 * (~corner) - .016 * g - .003 * t, 0); h -= .012 * ss(inner - .014, inner, e) * fr; p.ms = np.maximum(p.ms, fr * (.62 + .25 * g)); return e, fr, h


def top_drum():
    p = Panel(2, 2, 1024, 1024); p.seed = 3; e, fr, h = rimtop(p, 2, .155); x, y = p.x, p.y - 1; H, r = drum(x, y, .80); dr = r < 1.0; st = stone(x, y, 5, .7)
    p.h = np.where(fr, h + st, -.022 + st * .8); p.h = np.where(dr, -.0125 + .0075 * H + .0012 * n2(x, y, 9, 8), p.h); p.h -= .010 * sm(np.abs(r - 1.008) - .006, .004) * (~dr)
    p.bh = np.clip(H, 0, 1); p.bz = sm(r - 1.0, .004); p.ms = np.where(dr, .10 * ss(.7, 1, r), np.where(fr, p.ms, .52))
    for a, b in ((-1, -1), (1, -1), (1, 1), (-1, 1)): p.rune(RUNE_TRI, (a * .735, 1 + b * .735), 1.18, pi if b < 0 else 0, .0075, .012)
    p.h = p.h * ss(0, .012, np.minimum(1 - np.abs(x), 1 - np.abs(y))); return p


def top_peak(w, W):
    p = Panel(w, 2, W * 2, 1024); p.seed = 9; e, fr, h = rimtop(p, w, .16); x, y = p.x, p.y - 1; st = stone(x, y, 12); p.h = np.where(fr, h + st, -.024 + st * 1.3); p.ms = np.where(fr, p.ms, .62); k = w / 2
    for P in ([(-.28, -.26), (-.44, -.34), (-.40, -.46), (-.60 * k, -.62), (-.78 * k, -.76)], [(-.44, -.34), (-.58, -.32)], [(0.02, -.39), (-.03, -.46), (.05, -.56), (0, -.76)], [(.05, -.56), (.15, -.60)], [(-.03, -.46), (-.14, -.50)], [(.28, -.26), (.44, -.36), (.41, -.50), (.60 * k, -.64), (.78 * k, -.76)], [(.41, -.50), (.30, -.58)]): p.rune([P], (0, 1), 1.0, 0, .0085, .016)
    q = np.maximum(np.abs(x), np.abs(y + .14)); p.h = np.where((q > .16) & (q < .245), .004 + st * .5, p.h); p.h = np.where(q <= .155, -.075, p.h); p.h -= .012 * sm(np.abs(q - .245) - .005, .004)
    p.h = p.h * ss(0, .012, np.minimum(w / 2 - np.abs(x), 1 - np.abs(y))); return p


REL = {k: np.load(f"{HERE}/relief_{k}.npz") for k in ("ho", "nghe")}


def beast(p, name, cx, cy, size, depth):
    A = REL[name]; H = A["h"]; c = float(A["cell"]); sy, sz = H.shape[0] * c, H.shape[1] * c; s = size / sy; u = ((p.x - cx) / s + sy / 2) / c - .5; v = ((p.y - cy) / s + sz / 2) / c - .5
    i, j = np.floor(u).astype(int), np.floor(v).astype(int); ok = (i >= 0) & (j >= 0) & (i < H.shape[0] - 1) & (j < H.shape[1] - 1); I, J = np.clip(i, 0, H.shape[0] - 2), np.clip(j, 0, H.shape[1] - 2); fu, fv = u - i, v - j
    M = (H >= 0).astype(float); Z = np.where(H >= 0, H, 0); bl = lambda Q: (Q[I, J] * (1 - fu) + Q[I + 1, J] * fu) * (1 - fv) + (Q[I, J + 1] * (1 - fu) + Q[I + 1, J + 1] * fu) * fv
    m = ss(.3, .8, np.where(ok, bl(M), 0)); z = np.where(ok, bl(Z), 0) / max(Z.max(), 1e-6); det = np.clip(z - blur(z, 8), -.12, .12); return m, m * depth * (.35 + .65 * np.sqrt(np.clip(z, 0, 1)) + 2.2 * det)


def key_corner(x, y, cx, cy, sx, sy, s):      # gach goc kieu hoi van
    u, v = (x - cx) * sx / s, (y - cy) * sy / s; return np.min([line(u, v, [(0, 1), (0, 0), (1, 0)], .10), line(u, v, [(.28, .78), (.28, .28), (.78, .28), (.78, .52), (.52, .52)], .085)], 0) * s


def side1(w, W=512, HH=256):
    """than tang 1, cao 1 m (y=1 la mat tren): mu da, tam chim Lac + nui rang cua + rune, dai chan"""
    p = Panel(w, 1.0, W * 2, HH * 2); p.seed = 21 + int(w); x, y = p.x, p.y; hw = w / 2; st = stone(x, y, 15); cap = y > .83; base = y < .15; post = (np.abs(x) > hw - .20) & ~cap & ~base; mid = ~(cap | base | post)
    g1, t1 = joints(x, y, (-(hw - .42), hw - .42), .83, 1.0); g2, t2 = joints(x, y, (-(hw - .34), 0, hw - .34), 0, .15)
    h = np.where(cap, -.002 - .007 * (np.abs(x) < hw - .42) - .016 * g1, 0) + np.where(base, -.010 - .006 * (np.abs(x) < hw - .34) - .016 * g2, 0) + np.where(post, -.045, 0) + np.where(mid, -.085, 0)
    d = np.abs(y - .185) - .010
    for q, a in ((.36, .17), (.28, .13), (.20, .09)): t = np.abs(((x / (w / 4)) % 1) - .5) * 2; d = np.minimum(d, np.abs(y - (q - .05 + a * (1 - t))) - .0135)
    d = np.maximum(d, (1 - np.hypot(x / .17, (y - .5) / .30)) * .15)
    h = np.where(mid, h + .030 * sm(d, .006), h); bird = np.full_like(x, 9.)
    for cx, cy, f, rt in ([(-.53, .625, 1, .06), (.53, .625, -1, .06)] if w < 2.5 else [(-1.0, .625, 1, .06), (-.48, .64, 1, -.04), (1.0, .625, -1, .06), (.48, .64, -1, -.04)]):
        u, v = (x - cx) * f / .52, (y - cy) / .52; ca, sa = math.cos(rt), math.sin(rt); bird = np.minimum(bird, (lac(u * ca + v * sa, -u * sa + v * ca) - .002) * .52)
    m = sm(bird, .005) * mid; h += .026 * m; p.bz = .85 * m; p.h = h + st * np.where(mid, .8, 1.25); p.ms = np.where(cap, .64 + .2 * g1, np.where(base, .66, np.where(post, .50, .34))) - m * .5
    p.rune(RUNE_BIG, (0, .50), 1.18, 0, .0115, .024); p.h *= ss(0, .014, 1 - y); p.h = p.h - .012 * ss(.014, 0, 1 - y); return p


def side2(w, kind, W=512, HH=256):
    """than tang 2 + de chim, cao 1.5 m (y=1.5 la moc -1 m)"""
    p = Panel(w, 1.5, W * 2, HH * 2); p.seed = 31 + (kind == "ho") * 7; x, y = p.x, p.y; hw = w / 2; st = stone(x, y, 18 + len(kind)); cap = y > 1.40; mid = (y > .86) & (y <= 1.40); ledge = (y > .74) & (y <= .86); band = (y > .44) & (y <= .74); foot = y <= .44; post = np.abs(x) > hw - .17
    g1, _ = joints(x, y, (-(hw - .5), hw - .5), 1.40, 1.5); g2, _ = joints(x, y, (-(hw - .4), 0.1, hw - .4), .74, .86); g3, _ = joints(x, y, (-.45 * hw, .4 * hw), .05, .43)
    h = np.where(cap, -.006 - .014 * g1, 0) + np.where(ledge, -.002 - .006 * (np.abs(x) < hw - .4) - .016 * g2, 0) + np.where(mid, np.where(post, -.040, -.080), 0) + np.where(band, np.where(post, -.030, -.055), 0) + np.where(foot, -.008 - .014 * g3, 0)
    fr = np.min([key_corner(x, y, sx * (hw - .20), cy, -sx, sy, .13) for sx in (-1, 1) for cy, sy in ((.90, 1), (1.36, -1))], 0); h += np.where(mid & ~post, .022 * sm(fr, .005), 0); mask = np.zeros_like(x)
    for cx, sz in ([(0, 1.02 if kind == "ho" else .80)] if w < 2.5 else [(-.58, .98), (.58, .98)]): m, z = beast(p, kind, cx, 1.125, sz, .058); h += np.where(mid, z, 0); mask = np.maximum(mask, m)
    f = 5 if w < 2.5 else 7; t = np.abs(((x / (w / f)) % 1) - .5) * 2; b = ((x / (w / f) + .5) % 1 - .5) * w / f; d = np.abs(np.hypot(b, y - .685) - .022) - .006                        # song nui: rang cua kep, song uon, cham tron
    for q in (.50, .555, .61): d = np.minimum(d, np.abs(y - (q - .03 + .13 * (1 - t))) - .010)
    for q in (.47, .495): d = np.minimum(d, np.abs(y - q - .014 * np.sin(x * 2 * pi * f * 2 / w)) - .0065)
    h += np.where(band & ~post, .024 * sm(d, .005), 0); p.h = h + st * np.where(mid, .7, 1.2); p.ms = np.where(cap, .60, np.where(ledge, .74, np.where(foot, .58, .40))) - .35 * mask; p.tint = 1 + .22 * mask; return p


# ------------------------------------------------------------- dung khoi
def panel_mesh(p, nx, ny, place, tris, uvrect):
    """luoi nx*ny theo do cao -> giam luoi -> (V, T, UV). place(u 0..1, v 0..1, h) -> xyz"""
    U, V = np.meshgrid(np.linspace(0, 1, nx), np.linspace(0, 1, ny)); gi = lambda q, n: np.clip(q * n - .5, 0, n - 1.001)
    hb = blur(p.h, max(1, int(p.W / nx / 2))); i, j = gi(U, p.W), gi(V, p.H); I, J = i.astype(int), j.astype(int); a, b = i - I, j - J; h = (hb[J, I] * (1 - a) + hb[J, I + 1] * a) * (1 - b) + (hb[J + 1, I] * (1 - a) + hb[J + 1, I + 1] * a) * b
    P = np.stack([U.ravel(), V.ravel(), h.ravel() / p.w], 1); ii = np.arange(nx * ny).reshape(ny, nx); q = np.stack([ii[:-1, :-1], ii[:-1, 1:], ii[1:, 1:], ii[1:, :-1]], -1).reshape(-1, 4); asp = np.array([1, p.hh / p.w, 1])
    me = bpy.data.meshes.new("_p"); me.from_pydata((P * asp).tolist(), [], q.tolist()); ob = bpy.data.objects.new("_p", me); bpy.context.scene.collection.objects.link(ob); bpy.context.view_layer.objects.active = ob
    m = ob.modifiers.new("d", "DECIMATE"); m.ratio = tris / (2 * len(q)); m.use_collapse_triangulate = True; bpy.ops.object.modifier_apply(modifier="d"); me = ob.data; me.calc_loop_triangles(); X = verts(ob) / asp; T = np.empty(len(me.loop_triangles) * 3, np.int32); me.loop_triangles.foreach_get("vertices", T); bpy.data.objects.remove(ob)
    for k in (0, 1): X[X[:, k] < .004, k] = 0; X[X[:, k] > .996, k] = 1
    return place(X[:, 0], X[:, 1], X[:, 2] * p.w), T.reshape(-1, 3), np.stack([uvrect[0] + X[:, 0] * uvrect[2], uvrect[1] + X[:, 1] * uvrect[3]], 1)


def ribbon(P, w):
    P = np.array(P, float); closed = np.linalg.norm(P[0] - P[-1]) < 1e-6; n = len(P); L, R = [], []
    for i in range(n):
        a = P[i] - P[i - 1] if i else (P[0] - P[-2] if closed else P[1] - P[0]); b = P[i + 1] - P[i] if i < n - 1 else (P[1] - P[0] if closed else P[-1] - P[-2]); a, b = a / np.linalg.norm(a), b / np.linalg.norm(b)
        t = a + b; t /= max(np.linalg.norm(t), 1e-6); m = np.array([-t[1], t[0]]); k = w / 2 / max(abs(m @ np.array([-a[1], a[0]])), .45)
        if not closed and i in (0, n - 1): k *= .35
        L.append(P[i] + m * k); R.append(P[i] - m * k)
    T = []
    for i in range(n - 1): T += [(i, n + i, n + i + 1), (i, n + i + 1, i + 1)]
    return np.array(L + R), np.array(T)


class Build:
    def __init__(s): s.V, s.T, s.UV, s.N, s.M, s.n = [], [], [], [], [], 0
    def add(s, V, T, UV, N, mat):
        c = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); Nn = np.array(np.broadcast_to(N, V.shape)); flip = (c * Nn[T[:, 0]]).sum(1) < 0; T = np.where(flip[:, None], T[:, ::-1], T)
        s.V.append(V); s.T.append(T + s.n); s.UV.append(UV); s.N.append(Nn); s.M.append(np.full(len(T), mat)); s.n += len(V)
    def object(s, name, mats):
        V, T, UV, N, M = [np.concatenate(a) for a in (s.V, s.T, s.UV, s.N, s.M)]; me = bpy.data.meshes.new(name); me.from_pydata(V.tolist(), [], T.tolist()); me.uv_layers.new(name="UVMap").data.foreach_set("uv", UV[T.ravel()].astype(F32).ravel())
        me.polygons.foreach_set("material_index", M.astype(np.int32)); me.polygons.foreach_set("use_smooth", np.ones(len(T), bool)); [me.materials.append(m) for m in mats]; me.update(); me.normals_split_custom_set_from_vertices(N.tolist())
        ob = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(ob); return ob


def head():
    """dau nghe/ho phu o goc than tang 1, nhin ra -Y, tam (0,0,0)"""
    s = Sculpt((-.20, -.20, -.26), (.20, .16, .26), .0036); b = "Root"
    s.ell((0, .05, .03), (.145, .13, .17), bone=b, k=.03); s.ell((0, -.055, -.005), (.085, .065, .05), bone=b, k=.03); s.ell((0, -.112, .020), (.034, .026, .026), bone=b, k=.014); s.ell((.032, -.105, .012), (.022, .02, .017), bone=b, mir=1, k=.008)
    s.ell((.066, -.070, .068), (.034, .022, .019), (0, 14, 0), mat="eye", bone=b, mir=1, k=.004); s.chain([(.016, -.108, .072), (.06, -.100, .098), (.112, -.055, .118)], [.016, .022, .014], bone=b, mir=1, k=.006); s.ell((.095, -.035, .0), (.045, .045, .045), bone=b, mir=1, k=.02)
    s.ell((0, -.085, -.075), (.078, .07, .040), op=-1, mat="dark", bone=b, k=.008); s.chain([(0, -.122, -.022), (.05, -.110, -.028), (.095, -.062, -.052), (.098, -.04, -.095)], [.014, .016, .015, .012], bone=b, mir=1, k=.006)
    s.chain([(0, -.104, -.128), (.05, -.094, -.122), (.09, -.05, -.095)], [.016, .016, .012], bone=b, mir=1, k=.006); s.ell((0, -.05, -.145), (.075, .06, .035), bone=b, k=.02)
    for x, l in ((.056, .052), (.022, .026)): s.chain([(x, -.112 + x * .2, -.035), (x, -.116 + x * .2, -.035 - l)], [.012, .003], n=3, mat="tooth", bone=b, mir=1, k=.002)
    s.chain([(.048, -.10, -.118), (.05, -.104, -.085)], [.010, .003], n=3, mat="tooth", bone=b, mir=1, k=.002); s.chain([(.10, .0, .135), (.135, -.01, .18), (.142, .0, .225)], [.040, .032, .004], bone=b, mir=1, k=.012, sq=(1, .65))
    s.curl((.0, -.070, .150), (0, -.8, .55), .040, 1, 0, bone=b); s.curl((.066, -.050, .150), (.35, -.8, .5), .034, -1, 60, bone=b, mir=1)
    for i, (x, y, z) in enumerate(((.150, -.005, .065), (.158, .0, -.005), (.148, -.005, -.075), (.115, -.02, -.140), (.062, -.045, -.180))): s.curl((x, y, z), (.75, -.65, -.1 - .1 * i), .037, 1 if i % 2 else -1, i * 70, bone=b, mir=1)
    s.curl((0, -.06, -.195), (0, -.9, -.4), .036, 1, 0, bone=b); s.box((0, .16, 0), (.3, .06, .3), op=-1, mat=None, bone=b, k=.004, rd=.002); s.displace(lambda x, y, z: -.0016 * noise(x, y, z, 24, 3) - .001 * noise(x, y, z, 60, 4))
    mats = {"stone": (lin("#6A6D69"), 0, .16), "dark": (lin("#262624"), 0, .1), "tooth": (lin("#A9A593"), 0, .3), "eye": (lin("#9DA098"), 0, .2)}
    return finish("KhoiDaHoPhu", s, 640, mats, None, lambda P, N, cv: ss(.25, .5, noise(P[:, 0], P[:, 1], P[:, 2], 9, 5) + .5 * N[:, 2] - .1), 256, .032, aodist=.06)[1]


def loadpx(path):
    i = bpy.data.images.load(path); i.colorspace_settings.name = 'Non-Color'; i.alpha_mode = 'CHANNEL_PACKED'; w, h = i.size; a = np.empty(w * h * 4, F32); i.pixels.foreach_get(a); bpy.data.images.remove(i); return a.reshape(h, w, 4)


def half(a): return (a[::2, ::2] + a[1::2, ::2] + a[::2, 1::2] + a[1::2, 1::2]) / 4


def peaks(w):
    """chom da An Nui: nam ngon nui da nut vo, rune khac o mat truoc va sau. Chan o z=-0.35"""
    k = w / 2; s = Sculpt((-.98 * k, -.66, -.42), (.98 * k, .92, 1.02), .0085); rg = np.random.default_rng(7)
    def rock(x, y, r, h, lean=0., ny=9):
        N, D = [], []
        for tier, (r0, z0, r1, z1, m, o) in enumerate(((r, -.05, r * .70, h * .55, ny, 0), (r * .74, h * .50, r * .10, h * .98, ny - 2, .5))):
            for i in range(m):
                a = -pi / 2 + (i + o * (i % 2)) * 2 * pi / m + (rg.uniform(-.16, .16) if i else 0); j = rg.uniform(.90, 1.10) if i else 1; d2 = np.array([math.cos(a), math.sin(a)]); A = np.array([x, y]) + d2 * r0 * j; B = np.array([x + lean, y]) + d2 * r1 * j
                n = np.array([d2[0] * (z1 - z0), d2[1] * (z1 - z0), 0]); n[2] = -((B - A) @ n[:2]) / (z1 - z0); n /= np.linalg.norm(n); N.append(n); D.append(n @ np.array([A[0], A[1], z0]))
        N.append(np.array([.18, -.12, .97]) / np.linalg.norm([.18, -.12, .97])); D.append(N[-1] @ np.array([x + lean, y, h]))
        def f(X, Y, Z):
            g = None
            for n, d in zip(N, D): v = X * n[0] + Y * n[1] + Z * n[2] - d; g = v if g is None else np.maximum(g, v)
            return np.maximum(g, -(Z + .37)).astype(F32)
        s._add(f, (x - r * 1.4, y - r * 1.4, -.40), (x + r * 1.4, y + r * 1.4, h + .05), .006, "stone", "Root")
    for q in ((.0, .46, .36, .90, .02, 9), (-.45 * k, .44, .26, .58, -.03, 8), (.46 * k, .40, .27, .54, .03, 8), (-.70 * k, .22, .20, .30, -.02, 7), (.64 * k, -.04, .20, .31, .02, 7), (-.24, .24, .13, .24, 0, 7), (.27, .20, .13, .26, .01, 7), (-.60 * k, -.02, .12, .15, 0, 7), (.50 * k, -.28, .11, .13, 0, 7), (.24, .62, .24, .52, 0, 8), (-.24, .64, .23, .46, 0, 8)): rock(*q)
    s.G = s.F.copy(); s.displace(lambda x, y, z: -.010 * np.clip(noise(x, y, z, 5, 3), -.6, .6) - .005 * noise(x, y, z, 15, 4) - .003 * noise(x, y, z, 40, 5) + .011 * np.clip(1 - np.abs(noise(x, y, z * .5, 3.2, 9)) / .05, 0, 1))
    hi = s.mesh(min_part=900); P, N = verts(hi), vnorm(hi); lines = []
    for front in (1, -1):
        for G_, c, cy, sz, wd in ((RUNE_BIG, (.01, .46), .46, 1.15, .0125), (RUNE_HOOK, (-.46 * k, .33), .44, 1.15, .0105), (RUNE_HOOK, (.475 * k, .31), .40, 1.1, .0105), (RUNE_HOOK, (.645 * k, .12), -.04, .85, .0090))[:3 + (front > 0)]: lines += [(front, cy, L, wd) for L in rune_lines(G_, c, sz)]
    w_ = np.zeros(len(P))
    for fr, cy, L, wd in lines: ok = (N[:, 1] * fr < -.12) & ((P[:, 1] - cy) * fr < -.02) & (np.abs(P[:, 1] - cy) < .40); w_[ok] = np.maximum(w_[ok], sm(line(P[ok, 0], P[ok, 2], L, wd) - .002, .006))
    hi.data.vertices.foreach_set("co", (P - N * (.016 * w_)[:, None]).astype(F32).ravel()); hi.data.update(); mats = {"stone": (lin("#565A57"), 0, .16)}
    def base(P, N, C, M, G): q = ss(.3, .8, w_)[:, None]; G[:] = lin("#F59E0B") * q; C[:] = C * (1 - q) + lin("#7A4A10") * q
    mossf = lambda P, N, cv: ss(.12, .32, noise(P[:, 0], P[:, 1], P[:, 2], 4, 7) + .4 * noise(P[:, 0], P[:, 1], P[:, 2], 15, 8) - .62 + .55 * np.clip(N[:, 2], 0, 1) + .55 * ss(.35, -.05, P[:, 2]))
    return finish("KhoiDaAnNui_Nui" + ("3" if w > 2.5 else "2"), s, 1150, mats, base, mossf, 1024, .05, symmetric=False, hi=hi)[1]


def build(name, w, kind):
    S = 1024; A = {"D": np.zeros((S, S, 3)), "N": np.zeros((S, S, 3)) + [.5, .5, 1], "M": np.zeros((S, S, 4)), "E": np.zeros((S, S, 3))}; hw = w / 2
    def put(p, x0, y0, W, H, rows=None):
        for k, a in {"D": srgb(p.C), "N": p.normal(), "M": np.concatenate([np.repeat(p.metal[..., None], 3, 2), p.smooth[..., None]], 2), "E": srgb(p.emit)}.items():
            while a.shape[1] > W: a = half(a)
            if rows: a = a[rows[0]:rows[1]]
            if k == "N": a = a * 2 - 1; a = a / np.linalg.norm(a, axis=-1, keepdims=True) * .5 + .5
            A[k][y0:y0 + H, x0:x0 + W] = a
    B, B1 = Build(), Build()
    if kind == "drum": t = top_drum().color(); put(t, 0, 512, 1024, 512, (512, 1024))
    else: W = int(256 * w); t = top_peak(w, W).color(); put(t, 0, 512, W, 512)
    s1 = side1(w).color(); put(s1, 0, 256, 512, 256); sa = side2(w, "ho").color(); put(sa, 0, 0, 512, 256); sb = side2(w, "nghe").color(); put(sb, 512, 0, 512, 256); print("[PANEL]", name, flush=True)
    in_ = .012; q = 1 / 1024; pad = .6 * q; ptop = lambda u, v, h: np.stack([(u - .5) * (w - 2 * in_), (v - .5) * (2 - 2 * in_), h], 1)
    for bb, tt, ts1, ts2, nr in ((B, 1500, 1150, 900, 1), (B1, 180, 190, 150, 0)):
        if kind == "drum":
            V, T, UV = panel_mesh(t, 151, 151, ptop, tt, (0, 0, 1, 1))
            for sg in (1, -1):      # nua duoi dung lai texture nua tren, quay 180 do -> cat luoi theo y=0
                me = bpy.data.meshes.new("_"); me.from_pydata(V.tolist(), [], T.tolist()); bm = bmesh.new(); bm.from_mesh(me)
                bmesh.ops.bisect_plane(bm, geom=list(bm.verts) + list(bm.edges) + list(bm.faces), plane_co=(0, 0, 0), plane_no=(0, sg, 0), clear_inner=True); bmesh.ops.triangulate(bm, faces=bm.faces); bm.verts.index_update(); v = np.array([x.co[:] for x in bm.verts]); f = np.array([[x.index for x in y.verts] for y in bm.faces]); bm.free()
                uv = np.stack([.5 + sg * v[:, 0] / (w - 2 * in_), .5 + sg * v[:, 1] / (2 - 2 * in_)], 1); uv[:, 0] = np.clip(uv[:, 0], pad, 1 - pad); uv[:, 1] = np.clip(uv[:, 1], .5 + pad, 1 - pad); bb.add(v, f, uv, (0, 0, 1), 0)
        else: bb.add(*panel_mesh(t, 141, 131, ptop, tt, (pad, .5 + pad, W * q - 2 * pad, .5 - 2 * pad)), (0, 0, 1), 0)
        if nr:
            for P, wd in t.runes: v, f = ribbon(P, wd); bb.add(np.stack([v[:, 0] * (1 - in_), (v[:, 1] - 1) * (1 - in_), np.full(len(v), -.026 if kind == "drum" else -.031)], 1), f, v, (0, 0, 1), 1)
        for k in range(4):      # 0,2: mat dai w; 1,3: mat 2 m
            ang = k * pi / 2; n = np.array([math.sin(ang), -math.cos(ang), 0]); tg = np.array([math.cos(ang), math.sin(ang), 0]); a, o = (hw, 1.0) if k % 2 == 0 else (1.0, hw)
            def place(u, v, h, z0, hh): return tg * ((u - .5) * 2 * (a + h))[:, None] + n * (o + h)[:, None] + np.array([0, 0, 1.]) * (z0 + v * hh)[:, None]
            bb.add(*panel_mesh(s1, 131, 71, lambda u, v, h: place(u, v, h, -1.0, 1.0), ts1, (pad, .25 + pad, .5 - 2 * pad, .25 - 2 * pad)), n, 0)
            bb.add(*panel_mesh(sa if k % 2 == 0 else sb, 131, 81, lambda u, v, h: place(u, v, h, -2.5, 1.5), ts2, ((0 if k % 2 == 0 else .5) + pad, pad, .5 - 2 * pad, .25 - 2 * pad)), n, 0)
            if nr:
                for P, wd in s1.runes: v, f = ribbon(P, wd); bb.add(place(v[:, 0] / w + .5, v[:, 1], np.full(len(v), -.079), -1.0, 1.0), f, v, n, 1)
    me = HEAD.data; L = np.array([p.vertices[:] for p in me.polygons]).ravel(); huv = np.empty(len(me.loops) * 2, F32); me.uv_layers[0].data.foreach_get("uv", huv); huv = huv.reshape(-1, 2); hv, hn = verts(HEAD), vnorm(HEAD)
    for s in "DNME": A[s][256:512, 512:768] = loadpx(f"{ART}/Textures/T_KhoiDaHoPhu_{s}.png")[..., :A[s].shape[2]]
    for sx, sy in ((1, -1), (1, 1), (-1, 1), (-1, -1)):
        R = np.array(Matrix.Rotation(math.atan2(sx, -sy), 3, 'Z')); Vh = hv[L] * 1.12 @ R.T + np.array([sx * (hw - .075), sy * (1 - .075), -.49]); Vh[:, 0] = np.clip(Vh[:, 0], -hw, hw); Vh[:, 1] = np.clip(Vh[:, 1], -1.0, 1.0)
        B.add(Vh, np.arange(len(L)).reshape(-1, 3), np.stack([.5 + huv[:, 0] * .25, .25 + huv[:, 1] * .25], 1), hn[L] @ R.T, 0)
    tex = f"{ART}/Textures/T_{name}"; save(A["D"], tex + "_D.png"); save(A["N"], tex + "_N.png"); save(A["M"], tex + "_M.png", True); save(A["E"], tex + "_E.png")
    ms = pbr("M_" + name, tex, emit=1.0); mr = bpy.data.materials.get("M_KhoiDa_Rune") or bpy.data.materials.new("M_KhoiDa_Rune"); mr.use_nodes = True; p = next(n for n in mr.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    p.inputs["Base Color"].default_value = p.inputs["Emission Color"].default_value = (*lin("#F59E0B"), 1); p.inputs["Emission Strength"].default_value = 1.6; return [B.object(name + "_LOD0", [ms, mr]), B1.object(name + "_LOD1", [ms])]


def export_static(fname, obs):
    bpy.ops.object.select_all(action='DESELECT'); [o.select_set(True) for o in obs]; bpy.context.view_layer.objects.active = obs[0]
    bpy.ops.export_scene.fbx(filepath=f"{ART}/Models/{fname}.fbx", use_selection=True, axis_forward='-Z', axis_up='Y', apply_unit_scale=True, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, object_types={'MESH'}, mesh_smooth_type='OFF', add_leaf_bones=False, bake_anim=False)
    print("[EXPORT]", fname, [(o.name, len(o.data.polygons)) for o in obs], flush=True)


if sys.argv[-2:-1] == ['peak'] or 'peak' in sys.argv:
    q = peaks(2); studio((1000, 760)); shot(f"{QA}/wip_pk.png", (0, .2, .3), (.5, -1, .5), 2.4); sys.exit(0)
HEAD = head(); HEAD.hide_render = True; HEAD.hide_set(True); fm = []
for j, (n, w, k) in enumerate((("KhoiDa_TrongDong", 2, "drum"), ("KhoiDa_AnNui", 2, "peak"), ("KhoiDa_AnNui_3x2", 3, "peak"))):
    obs = build(n, w, k); export_static(n, obs)
    if k == "peak": pk = peaks(w); pk.name = n + "_Nui"; export_static(n + "_Nui", [pk]); pk.location = (j * 9, 0, 0); fm.append(pk)
    for o in obs: o.location = (j * 9, 0, 0)
    obs[1].hide_render = True; obs[1].hide_set(True)
bpy.ops.wm.save_as_mainfile(filepath=HERE + "/KhoiDaNang.blend")
studio((1100, 760)); bpy.ops.mesh.primitive_plane_add(size=60); fl = bpy.context.object; gm = bpy.data.materials.new("g"); gm.use_nodes = True; next(n for n in gm.node_tree.nodes if n.type == 'BSDF_PRINCIPLED').inputs['Base Color'].default_value = (.30, .28, .23, 1); fl.data.materials.append(gm)


def view(j, lv, tag, d=(.75, -1, .72), wid=3.6): fl.location.z = -lv; shot(f"{QA}/wip_tile_{tag}.png", (j * 9, 0, -.35 * lv), d, wid)


view(0, .032, "m0"); view(0, 1, "m1"); view(0, 2, "m2", wid=4.4); view(1, 2, "annui", wid=4.6); view(2, 2, "annui3", wid=5.2)
fl.hide_render = True; shot(f"{QA}/wip_tile_top.png", (0, 0, 0), (0, -.001, 1), 2.2); shot(f"{QA}/wip_tile_side.png", (0, 0, -1.25), (0, -1, 0), 3.6); shot(f"{QA}/wip_tile_side2.png", (0, 0, -1.25), (1, 0, 0), 3.6)
