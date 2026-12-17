# -*- coding: utf-8 -*-
"""python tex12.py : ve texture rieng cua C1/C2 (la, mat khac Dong Son, phien hoi van, song nuoc). Tu ve 100%, khong dung anh ngoai."""
import sys, math, random, os
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
ROOT = os.path.abspath(os.path.dirname(os.path.abspath(__file__)) + "/../../..")
OUT = ROOT + "/Assets/_Project/Art/Chapter01_02/Env/Textures/"; os.makedirs(OUT, exist_ok=True)


def fbm(n, seed, base=4, oct=6):
    r = np.random.default_rng(seed); o = np.zeros((n, n)); a = 1; s = 0
    for k in range(oct):
        m = base * 2 ** k
        if m > n: break
        g = r.random((m, m)); g = np.pad(g, ((1, 2), (1, 2)), mode="wrap"); im = Image.fromarray(g.astype(np.float32)); w = n / m; im = im.resize((int((m + 3) * w), int((m + 3) * w)), Image.BICUBIC); q = np.asarray(im)[int(1.5 * w):int(1.5 * w) + n, int(1.5 * w):int(1.5 * w) + n]; o += q * a; s += a; a *= .55
    return o / s


def normal(h, k):
    gx = np.roll(h, -1, 1) - np.roll(h, 1, 1); gy = np.roll(h, -1, 0) - np.roll(h, 1, 0); n = np.stack([-gx * k, gy * k, np.ones_like(h)], -1); n /= np.linalg.norm(n, axis=2, keepdims=True); return Image.fromarray(((n * .5 + .5) * 255).astype(np.uint8))


# ------------------------------------------------------------------ atlas la
def leaf(d, x, y, L, W, a, col, vein=None):
    ca, sa = math.cos(a), math.sin(a); P = []
    for t in np.linspace(0, 1, 9): P.append((t * L, W * math.sin(math.pi * t ** .75) * .5))
    P += [(t * L, -W * math.sin(math.pi * t ** .75) * .5) for t in np.linspace(1, 0, 9)]
    d.polygon([(x + u * ca - v * sa, y + u * sa + v * ca) for u, v in P], fill=col)
    if vein: d.line([(x, y), (x + L * .92 * ca, y + L * .92 * sa)], fill=vein, width=max(1, int(W * .06)))


def shade(c, k): return tuple(int(max(0, min(255, v * k))) for v in c) + (255,)


def atlas():
    S = 2048; im = Image.new("RGBA", (S, S), (46, 74, 34, 0)); d = ImageDraw.Draw(im); R = random.Random(5); H = S // 2
    # cum la cay: [.5,1]x[.5,1] -> anh: phai, tren
    cx, cy = H + H // 2, H // 2; G = [(58, 92, 38), (74, 116, 46), (96, 140, 54), (122, 164, 66)]
    for k in range(340):
        lay = k / 340; r = H * .40 * math.sqrt(R.random()) * (1.04 - .25 * lay); a = R.uniform(0, 6.283); x, y = cx + math.cos(a) * r, cy + math.sin(a) * r; L = H * R.uniform(.10, .155); c = G[min(3, int(lay * 3.2 + R.random() * .9))]; leaf(d, x - math.cos(a) * L * .4, y - math.sin(a) * L * .4, L, L * .5, a + R.uniform(-.8, .8), shade(c, R.uniform(.82, 1.12)), shade(c, .72))
    # la ban lon: [.5,1]x[0,.5] -> phai, duoi ; goc la o duoi
    x0, yb, yt = H + H // 2, S - 14, H + 14; n = 60; lf, rt = [], []
    for i in range(n + 1):
        t = i / n; w = H * .235 * math.sin(math.pi * min(1, (t * .93 + .07)) ** .8) ** .8 if t < 1 else 0; w *= 1 + .05 * math.sin(i * 1.9); y = yb + (yt - yb) * t; lf.append((x0 - w * 1.9, y)); rt.append((x0 + w * 1.9, y))
    d.polygon(lf + rt[::-1], fill=(62, 104, 44, 255))
    for i in range(2, n, 3):
        t = i / n; y = yb + (yt - yb) * t; w = (rt[i][0] - x0) * .93; d.line([(x0, y), (x0 - w, y - 60 * (1 - t * .6))], fill=(88, 136, 58, 255), width=5); d.line([(x0, y), (x0 + w, y - 60 * (1 - t * .6))], fill=(50, 88, 38, 255), width=5)
    d.line([(x0, yb), (x0, yt + 10)], fill=(128, 160, 82, 255), width=13)
    for i in range(6): k = R.randrange(14, n - 8); y = lf[k][1]; s = R.choice((0, 1)); e = lf[k] if s else rt[k]; d.polygon([(e[0], y - 14), (e[0], y + 14), (e[0] * .45 + x0 * .55, y + 22)], fill=(0, 0, 0, 0))
    # day leo lap doc: [0,.25]x[0,1]
    xc = S // 8
    for k in range(-2, 34):
        y = k * S / 32
        for yy in (y, ):
            d.line([(xc + 26 * math.sin(yy / S * 6.2832 * 2), yy), (xc + 26 * math.sin((yy + S / 32) / S * 6.2832 * 2), yy + S / 32)], fill=(70, 56, 38, 255), width=9)
    Q = [(R.uniform(0, S), R.choice((-1, 1)), R.uniform(.7, 1.15), R.random()) for _ in range(120)]; Q.sort(key=lambda q: q[3])
    for y, sd, k, l in Q:
        for o in (-S, 0, S):
            c = G[min(3, int(l * 3.6))]; x = xc + 26 * math.sin(y / S * 6.2832 * 2); a = math.pi / 2 - sd * (.95 + .35 * l); leaf(d, x + sd * 4, y + o, 118 * k, 84 * k, a, shade(c, .80 + .3 * l), shade(c, .68))
    # co dai: [.25,.5]x[0,1] (bui co hai ben duong)
    for k in range(60):
        x = S * .375 + R.uniform(-.05, .05) * S; a = -math.pi / 2 + (x - S * .375) / (S * .05) * .17 + R.uniform(-.05, .05); L = S * R.uniform(.18, .34); leaf(d, x, S - 4, L, 26, a, shade(G[R.randrange(4)], R.uniform(.8, 1.1)))
    a = np.asarray(im).astype(float); al = a[..., 3] / 255                        # lan mau ra ngoai vien alpha
    rgb = a[..., :3] * al[..., None]; w = al.copy(); B = [np.asarray(Image.fromarray((np.dstack([rgb, w * 255])).clip(0, 255).astype(np.uint8), "RGBA").filter(ImageFilter.GaussianBlur(r))).astype(float) for r in (6, 24)]
    out = a[..., :3].copy()
    for b in B[::-1]: m = b[..., 3:] > 3; q = b[..., :3] / np.maximum(b[..., 3:] / 255, .012); out = np.where((al[..., None] < .5) & m, q, out)
    g = .88 + .24 * fbm(S, 9, 8, 5)[..., None]; out = np.clip(out * g, 0, 255); Image.fromarray(np.dstack([out, a[..., 3]]).astype(np.uint8), "RGBA").resize((1024, 1024), Image.LANCZOS).save(OUT + "T_C12_Leaf.png")
    print("leaf")


# ------------------------------------------------------------------ mat khac Dong Son (toa do cuc)
BIRD = [(-1.0, .02), (-.62, .10), (-.50, .20), (-.36, .27), (-.20, .16), (-.02, .16), (.10, .62), (.34, .74), (.26, .18), (.46, .10), (1.0, .20), (.96, .02), (1.0, -.12), (.44, -.10), (.22, -.16), (.16, -.34), (.06, -.17), (-.16, -.12), (-.34, .02), (-.52, .04)]     # chim lac: mo dai, mao, canh, duoi xoe
CREST = [(-.40, .24), (-.18, .36), (.06, .34), (-.16, .24)]


class Disc:
    def __init__(s, n): s.n = n; s.im = Image.new("L", (n, n), 0); s.d = ImageDraw.Draw(s.im); s.c = n / 2
    def p(s, r, a): return (s.c + math.cos(a) * r * s.c, s.c - math.sin(a) * r * s.c)
    def ring(s, r, w, v=255): R = r * s.c; s.d.ellipse([s.c - R - w * s.c / 2, s.c - R - w * s.c / 2, s.c + R + w * s.c / 2, s.c + R + w * s.c / 2], outline=v, width=max(2, int(w * s.c)))
    def poly(s, P, v=255): s.d.polygon(P, fill=v)
    def pline(s, P, w, v=255): s.d.line(P, fill=v, width=max(2, int(w * s.c)), joint="curve")
    def sun(s, r0, r1, n):
        s.d.ellipse([s.c - r0 * s.c, s.c - r0 * s.c, s.c + r0 * s.c, s.c + r0 * s.c], fill=255)
        for k in range(n):
            a = 6.28318 * k / n; h = 3.14159 / n; s.poly([s.p(r0 * .92, a - h * .78), s.p(r1, a), s.p(r0 * .92, a + h * .78)])
            b = a + h; s.pline([s.p(r1 * .97, b - h * .42), s.p(r0 * 1.22, b), s.p(r1 * .97, b + h * .42)], .006); s.pline([s.p(r1 * .97, b - h * .2), s.p(r0 * 1.55, b), s.p(r1 * .97, b + h * .2)], .005)
    def dots(s, r, n, q, hollow=False):
        for k in range(n): x, y = s.p(r, 6.28318 * k / n); e = q * s.c; s.d.ellipse([x - e, y - e, x + e, y + e], fill=0 if hollow else 255, outline=255, width=max(2, int(e * .3)))
    def saw(s, r0, r1, n):
        for k in range(n): a = 6.28318 * k / n; h = 3.14159 / n; s.poly([s.p(r0, a - h), s.p(r1, a), s.p(r0, a + h)])
    def fret(s, r0, r1, n, w=.008):
        M = [(0, 0), (0, 1), (.82, 1), (.82, .22), (.34, .22), (.34, .64), (.58, .64)]
        for k in range(n): P = [s.p(r0 + (r1 - r0) * v, -6.28318 * (k + u * .92) / n) for u, v in M]; s.pline(P, w)
    def swirl(s, r, n, q, w=.007):
        for k in range(n):
            x, y = s.p(r, 6.28318 * k / n); s.pline([(x + math.cos(t) * q * s.c * t / 9.4, y + math.sin(t) * q * s.c * t / 9.4) for t in np.linspace(.6, 9.4, 40)], w)
            if n < 60: x1, y1 = s.p(r, 6.28318 * (k + .5) / n); s.pline([(x + (x1 - x) * t, y + (y1 - y) * t + 0) for t in (.45, 1.55)], w)
    def birds(s, r, n, size, flip=1):
        for k in range(n):
            a = 6.28318 * k / n
            for S_ in (BIRD, CREST): s.poly([s.p(r + v * size, a + flip * u * size / r) for u, v in S_])
            e = s.p(r + .165 * size, a - flip * .50 * size / r); q = .035 * size * s.c; s.d.ellipse([e[0] - q, e[1] - q, e[0] + q, e[1] + q], fill=0)
            s.pline([s.p(r + v * size, a + flip * u * size / r) for u, v in ((.48, .05), (.94, .10))], .004, 0); s.pline([s.p(r + v * size, a + flip * u * size / r) for u, v in ((.12, .30), (.26, .60))], .004, 0)
    def deer(s, r, n, size):
        B = [(-.75, .30), (-.55, .42), (-.42, .34), (-.30, .12), (.45, .12), (.62, .22), (.58, -.02), (.52, -.10), (.60, -.46), (.50, -.46), (.38, -.14), (-.14, -.14), (-.20, -.46), (-.30, -.46), (-.32, -.06), (-.48, .18)]
        for k in range(n):
            a = 6.28318 * k / n; s.poly([s.p(r + v * size, a + u * size / r) for u, v in B]); s.pline([s.p(r + v * size, a + u * size / r) for u, v in ((-.50, .40), (-.34, .66), (-.10, .74))], .007); s.pline([s.p(r + v * size, a + u * size / r) for u, v in ((-.36, .62), (-.42, .80))], .006)


def face(n=4096):
    D = Disc(n); D.sun(.085, .205, 14); D.ring(.225, .010); D.dots(.247, 56, .008); D.ring(.270, .010); D.swirl(.302, 30, .026); D.ring(.335, .012); D.fret(.350, .400, 36, .007); D.ring(.415, .012); D.deer(.468, 14, .072); D.ring(.525, .012); D.saw(.537, .565, 110); D.ring(.578, .007); D.birds(.655, 14, .098); D.ring(.735, .012); D.dots(.756, 120, .009, True); D.ring(.777, .009); D.swirl(.806, 64, .020, .006); D.ring(.836, .012); D.fret(.850, .905, 60, .008); D.ring(.920, .010); D.saw(.972, .935, 170); D.ring(.982, .016)
    return D.im


def arena(n=4096):
    """San khac dau truong: thua, net to de doc tu xa 10-20 m."""
    D = Disc(n); D.sun(.13, .33, 12); D.ring(.355, .016); D.dots(.383, 48, .010); D.ring(.410, .014); D.fret(.430, .505, 26, .013); D.ring(.525, .018); D.birds(.645, 10, .150); D.ring(.765, .018); D.swirl(.806, 40, .034, .010); D.ring(.850, .016); D.fret(.868, .938, 48, .012); D.ring(.962, .022)
    return D.im


def stone_set(name, mask, tint, line, kn=5.0, seed=3, size=2048, rings=(), carve=1):
    """mask: 255 = net khac. Da: net khac chim, dong reu; carve=-1: net noi."""
    m = np.asarray(mask.resize((size, size), Image.LANCZOS).filter(ImageFilter.GaussianBlur(size / 1400))).astype(float) / 255; b = np.asarray(mask.resize((size, size), Image.LANCZOS).filter(ImageFilter.GaussianBlur(size / 220))).astype(float) / 255
    f, f2 = fbm(size, seed), fbm(size, seed + 1, 32, 5); yy, xx = np.mgrid[0:size, 0:size] / size * 2 - 1; rr = np.hypot(xx, yy); a = np.arctan2(yy, xx)
    J = np.zeros((size, size))                                                   # mach ghep phien theo vong
    for i, (r0, cnt) in enumerate(rings):
        J = np.maximum(J, np.exp(-((rr - r0) / .0032) ** 2)); r1 = rings[i + 1][0] if i + 1 < len(rings) else 9
        if cnt: u = (a / 6.28318 * cnt + i * .37) % 1; dd = np.minimum(u, 1 - u) / cnt * 6.28318 * rr; J = np.maximum(J, np.exp(-(dd / .0034) ** 2) * ((rr > r0) & (rr < r1)))
    w = np.clip((f - .50) * 5, 0, 1); wear = np.clip((fbm(size, seed + 7, 6, 4) - .36) * 4.5, .35, 1); h = -carve * m * wear * 1.0 - J * 1.5 + (f2 - .5) * 1.1 + (f - .5) * 1.2
    base = np.array(tint)[None, None] * (.74 + .52 * f[..., None]) * (.86 + .30 * f2[..., None]); ln = np.array(line)[None, None]
    col = base * (1 - .28 * b[..., None]) ; col = col * (1 - (m * wear * .62)[..., None]) + ln * (m * wear * .62)[..., None]; mo = np.array([70, 92, 42])[None, None] * (.7 + .6 * f2[..., None]); k = np.clip(np.maximum(J * .9, (b * 1.3 + w - .85)) * np.clip((fbm(size, seed + 4, 5, 5) - .45) * 6, 0, 1), 0, .85)[..., None]
    col = col * (1 - k) + mo * k; Image.fromarray(np.clip(col, 0, 255).astype(np.uint8)).save(OUT + f"T_C12_{name}_D.png"); normal(h, kn).save(OUT + f"T_C12_{name}_N.png"); print(name)


def bronze_set(name, mask, seed=21, size=2048):
    """Mat dong: net noi sang, nen xanh patina."""
    m = np.asarray(mask.resize((size, size), Image.LANCZOS).filter(ImageFilter.GaussianBlur(1.2))).astype(float) / 255; f, f2 = fbm(size, seed), fbm(size, seed + 1, 24, 5); pat = np.clip((f - .42) * 4 + (f2 - .5) * 1.5, 0, 1) * (1 - m * .85); pat = np.clip(pat * .7 + .32 * (1 - m), 0, 1)
    go = np.array([201, 157, 82])[None, None] * (.72 + .5 * f2[..., None]) * (.78 + .35 * m[..., None]); pa = np.array([63, 118, 104])[None, None] * (.6 + .7 * f2[..., None]); col = go * (1 - pat[..., None] * .8) + pa * pat[..., None] * .8
    Image.fromarray(np.clip(col, 0, 255).astype(np.uint8)).save(OUT + f"T_C12_{name}_D.png"); normal(m * 1.1 + (f2 - .5) * .5, 4.5).save(OUT + f"T_C12_{name}_N.png")
    ms = np.zeros((size, size, 4), np.uint8); ms[..., 0] = (255 * (.86 - .55 * pat)).astype(np.uint8); ms[..., 3] = (255 * (.60 - .32 * pat + .06 * m)).astype(np.uint8); Image.fromarray(ms, "RGBA").save(OUT + f"T_C12_{name}_M.png")
    Image.fromarray(np.clip(m * 255, 0, 255).astype(np.uint8)).resize((1024, 1024)).save(OUT + f"T_C12_{name}_E.png"); print(name)


# ------------------------------------------------------------------ da cham hoa van lap (hoi van, song, rang cua) cho cot/be/khung cua
def trim():
    """Trim sheet 1024: 4 dai ngang, moi dai lap theo u. v tu tren: 0-.25 hoi van vuong, .25-.5 S cuon lien, .5-.75 rang cua + cham, .75-1 da tron."""
    n = 2048; im = Image.new("L", (n, n), 0); d = ImageDraw.Draw(im); q = n // 4; w = 20
    for k in range(4):
        x = k * q; M = [(.06, .86), (.06, .14), (.90, .14), (.90, .80), (.30, .80), (.30, .38), (.66, .38), (.66, .58), (.48, .58)]; d.line([(x + u * q, v * q) for u, v in M], fill=255, width=w, joint="curve")
    for y in (.03, .95): d.line([(0, y * q), (n, y * q)], fill=255, width=12)
    for k in range(4):
        x = k * q; y0 = q + q * .5
        for sg, ox in ((1, .27), (-1, .73)): P = [(x + q * ox + math.cos(t * sg + (0 if sg > 0 else math.pi)) * q * .025 * t, y0 + math.sin(t * sg + (0 if sg > 0 else math.pi)) * q * .025 * t) for t in np.linspace(.8, 10.2, 70)]; d.line(P, fill=255, width=15, joint="curve")
    for y in (1.05, 1.95): d.line([(0, y * q), (n, y * q)], fill=255, width=12)
    for k in range(16):
        x = k * n / 16; p = n / 16; d.polygon([(x, 2.36 * q), (x + p / 2, 2.12 * q), (x + p, 2.36 * q)], fill=255); d.polygon([(x, 2.64 * q), (x + p / 2, 2.88 * q), (x + p, 2.64 * q)], fill=255); d.ellipse([x + p * .25, 2.5 * q - p * .25, x + p * .75, 2.5 * q + p * .25], outline=255, width=12)
    for y in (2.04, 2.96): d.line([(0, y * q), (n, y * q)], fill=255, width=10)
    stone_set("Trim", im, (122, 120, 106), (60, 62, 52), 4.0, 31, 1024)


def seal():
    """Canh cua tron: hoi van cap doi theo vong, khe doc giua (H07)."""
    D = Disc(4096); D.ring(.965, .035); D.fret(.74, .90, 18, .020); D.ring(.69, .022); D.fret(.46, .64, 12, .022); D.ring(.41, .022); D.sun(.10, .30, 8); D.ring(.345, .018)
    for s in (-.012, .012): D.pline([(D.c + s * D.c, 0), (D.c + s * D.c, 4096)], .008)
    return D.im


def water():
    n = 1024; h = sum(fbm(n, 60 + k, 6 * (k + 1), 3) for k in range(3)); r = 1 - np.abs((h - h.min()) / (np.ptp(h)) * 2 - 1); normal(r * 1.6 + h, 5).save(OUT + "T_C12_Water_N.png"); print("water")


def bark():
    n = 1024; y, x = np.mgrid[0:n, 0:n] / n; f, f2 = fbm(n, 71), fbm(n, 72, 16, 5); g = np.zeros((n, n))
    for k, amp in ((9, 1), (17, .6), (31, .35)): g += amp * np.abs(np.sin(math.pi * (x * k + (f - .5) * 2.2 + .25 * np.sin(y * 6.28318 * 2 + k))))
    g /= 1.95; col = np.array([88, 70, 48])[None, None] * (.45 + .8 * g[..., None]) * (.8 + .4 * f2[..., None]); mo = np.clip((fbm(n, 75, 5) - .52) * 5, 0, .75)[..., None]; col = col * (1 - mo) + np.array([78, 98, 44])[None, None] * (.7 + .6 * f2[..., None]) * mo
    Image.fromarray(np.clip(col, 0, 255).astype(np.uint8)).save(OUT + "T_C12_Bark_D.png"); normal(g * 2 + f2, 4).save(OUT + "T_C12_Bark_N.png"); print("bark")


def crystal():
    n = 512; y = np.linspace(1, 0, n)[:, None] * np.ones((1, n)); x = np.ones((n, 1)) * np.linspace(0, 1, n); f = fbm(n, 81, 6, 5); e = np.exp(-(np.minimum(x, 1 - x) / .05) ** 2); s = np.exp(-((x - .32 + .2 * (y - .5)) / .045) ** 2) * .5 + np.exp(-((x - .7 + .1 * y) / .02) ** 2) * .35
    v = np.clip(.10 + .42 * y ** 1.8 + .42 * e + s * .6 + (f - .5) * .34, 0, 1) ** 1.25; Image.fromarray((v[..., None] * np.array([255, 255, 255])).astype(np.uint8)).save(OUT + "T_C12_Crystal_E.png"); print("crystal")



def fall():
    """Dai thac: soi trang doc, hai mep tan (RGBA). Va dam may mem."""
    n = 512; y, x = np.mgrid[0:n, 0:n] / n; f = fbm(n, 91, 6, 4); g = np.zeros((n, n))
    for k, a, p in ((5, 1, .3), (11, .8, 1.1), (23, .6, 2.2), (41, .4, .7)): g += a * (np.sin(6.28318 * (x * k + p) + 2.2 * np.sin(6.28318 * y + k) * .35 + (f - .5) * 3) * .5 + .5)
    g = np.clip(g / 2.8 * 1.5 - .25, 0, 1); ed = np.clip(np.minimum(x, 1 - x) / .16, 0, 1) ** .8; A_ = np.clip((.22 + .95 * g) * ed, 0, 1)
    rgb = np.array([200, 226, 222])[None, None] * (.72 + .32 * g[..., None]); Image.fromarray(np.dstack([np.clip(rgb, 0, 255), A_ * 255]).astype(np.uint8), "RGBA").save(OUT + "T_C12_Fall.png")
    r = np.hypot(x - .5, y - .5) * 2; c = np.clip((1 - r) * 1.5, 0, 1) ** 1.4 * np.clip(.35 + 1.1 * (fbm(n, 93, 4, 5) - .18), 0, 1); Image.fromarray(np.dstack([np.full((n, n, 3), 255), c * 255]).astype(np.uint8), "RGBA").save(OUT + "T_C12_Cloud.png"); print("fall, cloud")


if len(sys.argv) > 1: [globals()[k]() for k in sys.argv[1:]]; sys.exit()
atlas(); A = arena()
stone_set("ArenaC1", A, (120, 118, 104), (58, 62, 50), 4.5, 3, 2048, [(.355, 0), (.525, 18), (.765, 26), (.962, 0)])
stone_set("ArenaC2", A, (158, 150, 128), (92, 84, 62), 4.5, 13, 2048, [(.355, 0), (.525, 18), (.765, 26), (.962, 0)])
bronze_set("DrumFace", face()); stone_set("SealDoor", seal(), (112, 114, 104), (48, 52, 46), 5, 41, 1024); trim(); water(); bark(); crystal()
