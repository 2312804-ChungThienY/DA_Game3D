# -*- coding: utf-8 -*-
"""Texture hieu ung tu ve (numpy + PIL). python fx_tex.py"""
import os, math, numpy as np; from PIL import Image
O = os.path.abspath(os.path.dirname(os.path.abspath(__file__)) + "/../../../Assets/_Project/Art/Chapter03_04/Folk/FX"); rg = np.random.default_rng(4); os.makedirs(O, exist_ok=True)


def grid(n): a = (np.arange(n) + .5) / n * 2 - 1; return np.meshgrid(a, a)
def ss(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)


def noise(n, f):
    s = np.zeros((n, n)); w = 1
    for o in range(5): k = f * 2 ** o; im = Image.fromarray((rg.random((k, k)) * 255).astype('uint8')).resize((n, n), Image.BICUBIC); s += w * (np.asarray(im) / 255. - .5); w *= .55
    return s


def save(n, a, rgb=None):
    a = np.clip(a, 0, 1); c = np.ones(a.shape + (3,)) if rgb is None else np.clip(rgb, 0, 1); Image.fromarray((np.dstack([c, a]) * 255).astype('uint8'), 'RGBA').save(f"{O}/T_FX_{n}.png")


x, y = grid(256); r = np.hypot(x, y); n1 = noise(256, 4)
save("Dust", ss(.95, .15, r + n1 * .75) * .9 * ss(.98, .55, r), np.repeat((.82 + .35 * n1)[..., None], 3, 2))
save("Glow", np.exp(-r * r * 9) * ss(1, .7, r) + .8 * np.exp(-r * r * 90))

x, y = grid(512); r = np.hypot(x, y); a = np.arctan2(y, x); n5 = noise(512, 6)
save("Ring", (np.exp(-((r - .80 + n5 * .05) / .035) ** 2) + .55 * np.exp(-((r - .62 + n5 * .07) / .03) ** 2) + .25 * np.exp(-((r - .45 + n5 * .08) / .03) ** 2)) * (.65 + .9 * n5) * ss(1, .93, r))

# vet nut: cac nhanh gay khuc toa ra tu tam
c = np.full((512, 512), 9.)


def seg(p, q, w0, w1):
    d = q - p; t = np.clip(((x - p[0]) * d[0] + (y - p[1]) * d[1]) / (d @ d), 0, 1); np.minimum(c, np.hypot(x - p[0] - d[0] * t, y - p[1] - d[1] * t) - (w0 + (w1 - w0) * t), out=c)


for i in range(9):
    an = i * 2 * math.pi / 9 + rg.uniform(-.2, .2); p = np.array([math.cos(an), math.sin(an)]) * .06; L = rg.uniform(.62, .92); m = 6
    for j in range(m):
        an += rg.uniform(-.5, .5); q = p + np.array([math.cos(an), math.sin(an)]) * L / m; w = .020 * (1 - j / m); seg(p, q, w, .020 * (1 - (j + 1) / m))
        if j in (1, 3) and rg.random() < .75: b = an + rg.choice([-1, 1]) * rg.uniform(.6, 1); seg(p, p + np.array([math.cos(b), math.sin(b)]) * L * .24, w * .7, 0)
        p = q
core = ss(.008, -.004, c); halo = np.exp(-np.clip(c, 0, 9) / .035) * .55; save("Crack", (core + halo) * ss(1, .75, r), np.dstack([np.ones_like(core), .45 + .5 * core, .08 + .6 * core]))

# vong cung vuot: cung tron o nua tren anh, dau day duoi nhon
th = a + math.pi / 2; th = np.arctan2(np.sin(th), np.cos(th)); u = th / 1.35; tp = np.clip(1 - u * u, 0, 1); hd = ss(-1, .7, u) * ss(1.02, .88, u)
def arc(R, w): return np.exp(-((r - R) / (w * (tp * hd) ** .6 + 1e-3)) ** 2) * hd * (np.abs(u) < 1)
claw = np.clip(arc(.86, .035) + arc(.74, .030) + arc(.63, .022) + .28 * arc(.75, .16), 0, 1); save("Claw", claw * ss(1, .95, r), np.dstack([np.ones_like(claw), .35 + .65 * claw, .05 + .75 * claw ** 2]))
w = np.clip(arc(.78, .13) * (.75 + 1.1 * noise(512, 10)) + .9 * arc(.88, .03) + .5 * arc(.66, .02), 0, 1); save("WaterArc", w * ss(1, .95, r), np.dstack([.45 + .55 * w, .85 + .15 * w, np.ones_like(w)]))

# giot nuoc + cot nuoc
x, y = grid(128); hi = np.exp(-((x + .15) ** 2 + (y - .1) ** 2) * 30); save("Drop", ss(.06, -.06, np.hypot(x * (1 + .9 * np.clip(-y, 0, 1)), y * .8) - .42 + .25 * np.clip(-y, 0, 1)), np.dstack([.62 + .38 * hi, .93 + .07 * hi, np.ones_like(x)]))
x, y = grid(512); h = (1 - y) / 2; s = np.zeros_like(x)
for i in range(13):
    cx = rg.uniform(-.55, .55); H = rg.uniform(.45, .97) * (1 - .5 * abs(cx)); lean = cx * .55; ph = rg.uniform(0, 6); t = np.clip(h / H, 0, 1); mx = cx * .55 + lean * t * t + .03 * np.sin(t * 7 + ph); W = .105 * (1 - t) ** .75 + .012
    s = np.maximum(s, ss(1.15, .75, np.abs(x - mx) / W) * (h < H)); s = np.maximum(s, ss(.035, .02, np.hypot(x - mx, h * 2 - H * 2 - .05)))

# cot nuoc: than cot soi doc, chan loe bot, ngon toe hat. Chan cham mep duoi anh (pivot o day)
g = np.random.default_rng(21); N = 512; X, Y = np.meshgrid((np.arange(N) + .5) / N * 2 - 1, 1 - (np.arange(N) + .5) / N)
def nz(fx, fy, o=4):
    s = np.zeros((N, N)); w = 1
    for q in range(o): im = Image.fromarray((g.random((max(2, fy * 2 ** q), fx * 2 ** q)) * 255).astype('uint8')).resize((N, N), Image.BICUBIC); s += w * (np.asarray(im) / 255. - .5); w *= .55
    return s
st = nz(14, 2); cl = nz(6, 6); w = .20 + .34 * (1 - Y) ** 5 + .16 * np.clip(Y - .45, 0, 1) ** 1.3 + .10 * cl + .07 * st * (.4 + Y); body = ss(1.06, .70, np.abs(X + .05 * np.sin(Y * 7) * Y) / np.maximum(w, .02))
top = ss(.10, -.12, Y - .74 - .42 * st - .20 * cl); al = body * top * (.62 + .55 * ss(-.15, .35, st) + .25 * ss(.25, 0, Y))
for _ in range(90):
    cy = g.uniform(.25, .97); cx = g.normal(0, .20 + .22 * cy); R = g.uniform(.006, .020); al = np.maximum(al, .95 * ss(R, R * .45, np.hypot(X - cx, (Y - cy) * 2 * .7)))
li = np.clip(.30 + 1.3 * ss(-.1, .4, st) * .6 + .5 * ss(.22, 0, Y) + .35 * ss(.5, .9, Y), 0, 1); al *= ss(1, .86, np.abs(X)) * ss(1, .95, Y) * ss(0, .02, Y)
save("Splash", al * .92, np.dstack([.36 + .60 * li, .80 + .19 * li, .90 + .10 * li]))
print(os.listdir(O))


# da trong (mat cat manh vo): lap lai duoc, 512 px
T = O[:-2] + "Textures"; N = 512; g = np.random.default_rng(11); fx = np.fft.fftfreq(N)[:, None] * N; fy = np.fft.fftfreq(N)[None] * N; k = np.hypot(fx, fy); k[0, 0] = 1
def per(p, lo=1): z = np.fft.ifft2(np.fft.fft2(g.standard_normal((N, N))) * (k >= lo) / k ** p).real; return (z - z.mean()) / z.std()
u, v = np.meshgrid(np.arange(N) / N, np.arange(N) / N); pt = g.random((70, 2)); d = np.full((2, N, N), 9.); lab = np.zeros((N, N), int)
wu = u + .018 * per(1.8, 3); wv = v + .018 * per(1.8, 3)
for i, (px, py) in enumerate(pt):
    e = np.hypot((wu - px + .5) % 1 - .5, (wv - py + .5) % 1 - .5); c = e < d[0]; d[1] = np.where(c, d[0], np.minimum(d[1], e)); lab = np.where(c, i, lab); d[0] = np.where(c, e, d[0])
tilt = g.normal(size=(70, 2)); facet = ((wu - pt[lab, 0] + .5) % 1 - .5) * tilt[lab, 0] + ((wv - pt[lab, 1] + .5) % 1 - .5) * tilt[lab, 1]; crack = np.exp(-((d[1] - d[0]) / .008) ** 2)
h = facet * 9 + .28 * per(1.6, 3) + .10 * per(.8, 20) - .5 * crack; l = np.clip(.50 + .045 * per(1.5, 2) + .035 * per(.7, 25) + .35 * facet - .16 * crack, 0, 1)
Image.fromarray((np.dstack([l * 1.02, l * .98, l * .90]).clip(0, 1) * 255).astype('uint8')).save(T + "/T_DaTrong_D.png")
gx = (np.roll(h, -1, 1) - np.roll(h, 1, 1)) * 1.6; gy = (np.roll(h, -1, 0) - np.roll(h, 1, 0)) * 1.6; q = np.sqrt(gx ** 2 + gy ** 2 + 1)
Image.fromarray(((np.dstack([-gx / q, gy / q, 1 / q]) * .5 + .5) * 255).astype('uint8')).save(T + "/T_DaTrong_N.png")
