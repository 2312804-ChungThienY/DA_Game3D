"""Texture 1K tu sinh cho luot cai tao hang dong C3/C4 (khong dung nguon ngoai).
Chay: python make_rework_textures.py <Assets/_Project/Art/Chapter03_04/Textures>"""
import sys, os, math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
OUT = sys.argv[1]
N = 1024


def fbm(n, beta, seed, lo=1, hi=1e9, ax=1.0, ay=1.0):
    r = np.random.default_rng(seed)
    f = np.fft.fft2(r.standard_normal((n, n)))
    k = np.fft.fftfreq(n) * n
    kx, ky = np.meshgrid(k * ax, k * ay)
    kk = np.hypot(kx, ky)
    amp = np.where((kk >= lo) & (kk <= hi), np.maximum(kk, 1) ** (-beta), 0)
    v = np.real(np.fft.ifft2(f * amp)); v = (v - v.mean()) / v.std()
    return np.clip(v * 0.2 + 0.5, 0, 1)


def voronoi(n, cells, seed, warp=0.0, sx=1.0):
    r = np.random.default_rng(seed); pts = r.random((cells, 2))
    y, x = np.mgrid[0:n, 0:n] / n
    x = x + (fbm(n, 1.8, seed + 1, 2, 40) - 0.5) * warp; y = y + (fbm(n, 1.8, seed + 2, 2, 40) - 0.5) * warp
    d1 = np.full((n, n), 9.0); d2 = d1.copy(); idx = np.zeros((n, n), int)
    for i, (px, py) in enumerate(pts):
        dx = np.abs(x - px) % 1; dx = np.minimum(dx, 1 - dx) * sx
        dy = np.abs(y - py) % 1; dy = np.minimum(dy, 1 - dy)
        d = np.hypot(dx, dy); near = d < d1
        d2 = np.where(near, d1, np.minimum(d2, d)); d1 = np.where(near, d, d1); idx = np.where(near, i, idx)
    return d1, d2, idx


def normal(h, s):
    gx = (np.roll(h, -1, 1) - np.roll(h, 1, 1)) * s; gy = (np.roll(h, 1, 0) - np.roll(h, -1, 0)) * s
    n = np.dstack([-gx, -gy, np.ones_like(h)]); n /= np.linalg.norm(n, axis=2, keepdims=True)
    return n * 0.5 + 0.5


def ss(a, b, x):
    t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)


def save(name, a):
    if a.ndim == 2: a = np.dstack([a] * 3)
    Image.fromarray((np.clip(a, 0, 1) * 255 + .5).astype(np.uint8)).save(os.path.join(OUT, name)); print(name)


def rgb(h): return np.array([int(h[i:i + 2], 16) for i in (1, 3, 5)]) / 255


def mix(a, b, m): return a * (1 - m[..., None]) + b * m[..., None]


def paint(h):
    """Tô tay: sườn sáng phía trên-trái, khe tối."""
    b = np.asarray(Image.fromarray((np.clip(h, 0, 1) * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(9)), float) / 255
    return np.clip((h - b) * 2.2, -0.35, 0.3)


# ---- đá karst: mảng lớn, lỗ rỗ phong hóa, vết nứt, ám nâu + vệt rêu rất nhạt
big = fbm(N, 2.0, 1, 1, 12); mid = fbm(N, 1.5, 2, 4, 50); fine = fbm(N, .9, 3, 50, 400)
d1, d2, idx = voronoi(N, 34, 5, .14)
facet = np.random.default_rng(6).random(34)[idx]
crack = (1 - ss(0, .010, d2 - d1)) * ss(.42, .60, fbm(N, 1.8, 8, 1, 9))
p1, _, pi = voronoi(N, 170, 11, .05)
rad = np.random.default_rng(12).random(170)[pi] ** 2 * .030 + .004
pit = (1 - ss(rad * .55, rad, p1)) * ss(.52, .66, fbm(N, 1.7, 13, 1, 8))
h = .5 + (big - .5) * .5 + (mid - .5) * .55 + (facet - .5) * .16 + (fine - .5) * .10 - crack * .30 - pit * .34
v = .60 + (big - .5) * .30 + (facet - .5) * .12 + (fine - .5) * .10 + paint(h) * .65 - crack * .20 - pit * .22
warm = ss(.45, .75, fbm(N, 1.8, 14, 1, 10)); cool = ss(.52, .78, fbm(N, 1.8, 15, 1, 10))
c = v[..., None] * np.array([.98, .96, .91])
c = mix(c, c * np.array([1.12, .95, .76]), warm * .75); c = mix(c, c * np.array([.84, .97, 1.0]), cool * .6)
mo = ss(.60, .78, fbm(N, 1.5, 16, 2, 60)) * .45
c = mix(c, c * np.array([.74, .98, .52]), mo)
save("T_C34R_Karst_D.png", c); save("T_C34R_Karst_N.png", normal(h, 9))

# ---- đá khối đẽo: vết đục, mẻ, hoen ố
tool = fbm(N, .8, 21, 10, 90, 1.0, 3.2)
big = fbm(N, 1.9, 22, 1, 10); d1, d2, idx = voronoi(N, 16, 24, .12)
crack = (1 - ss(0, .007, d2 - d1)) * ss(.50, .62, fbm(N, 1.8, 25, 1, 8))
chip = ss(.66, .74, fbm(N, 1.3, 26, 4, 60))
h = .5 + (big - .5) * .4 + (tool - .5) * .28 + (fbm(N, 1.2, 27, 6, 120) - .5) * .35 - crack * .4 - chip * .22
v = .66 + (big - .5) * .28 + paint(h) * .6 - crack * .24 - chip * .08
stain = ss(.5, .8, fbm(N, 1.7, 28, 1, 30, 2.6, .5))
c = v[..., None] * np.array([1.0, .965, .89])
c = mix(c, c * np.array([.80, .70, .58]), stain * .55); c = mix(c, c * np.array([.78, 1.0, .58]), ss(.62, .8, fbm(N, 1.5, 29, 2, 40)) * .45)
save("T_C34R_Masonry_D.png", c); save("T_C34R_Masonry_N.png", normal(h, 8))

# ---- nhũ chảy: nếp rủ dọc, vòng tích tụ ngang, màu kem
y, x = np.mgrid[0:N, 0:N] / N
wp = (fbm(N, 2.2, 31, 1, 10) - .5) * .16 + (fbm(N, 2.0, 32, 4, 30) - .5) * .03
def drip(seed, n):   # nep ru theo x, uon theo truong warp, lap lien mach
    k = np.random.default_rng(seed).random(n); t = ((x + wp) % 1) * n; i = np.floor(t).astype(int) % n; f = t - np.floor(t); f = f * f * (3 - 2 * f); return k[i] * (1 - f) + k[(i + 1) % n] * f
dr, dr2 = drip(33, 26), drip(35, 70); grit = fbm(N, 1.1, 36, 12, 300); blot = fbm(N, 1.9, 34, 1, 14)
h = .5 + (dr - .5) * .55 + (dr2 - .5) * .16 + (grit - .5) * .35 + (blot - .5) * .3
v = .70 + (dr - .5) * .13 + (dr2 - .5) * .05 + (blot - .5) * .22 + (grit - .5) * .16 + paint(h) * .25
c = v[..., None] * np.array([1.0, .95, .85]); c = mix(c, c * np.array([.82, .78, .70]), ss(.5, .85, blot) * .6); c = mix(c, c * np.array([.75, .95, .62]), ss(.60, .8, fbm(N, 1.6, 37, 2, 30)) * .4)
save("T_C34R_Flowstone_D.png", c); save("T_C34R_Flowstone_N.png", normal(h, 7))

# ---- rêu nhung #224825 -> #4D7C38
d1, d2, idx = voronoi(N, 620, 41, .06); cl = 1 - ss(0, .032, d1)
fib = fbm(N, 1.0, 42, 24, 300); big = fbm(N, 1.7, 43, 1, 14)
h = cl * .55 + (fib - .5) * .6 + (big - .5) * .4 + .3
t = np.clip(cl * .62 + (big - .5) * 1.2 + (fib - .5) * .45 + .10, 0, 1)
c = mix(np.ones((N, N, 3)) * rgb("#224825"), rgb("#4D7C38"), t)
c = mix(c, rgb("#7FA046"), ss(.80, 1.05, t + (fib - .5) * .5) * .6) * (.80 + .4 * fib)[..., None]
save("T_C34R_Moss_D.png", c); save("T_C34R_Moss_N.png", normal(h, 6))

# ---- đất ẩm lẫn sỏi
d1, d2, idx = voronoi(N, 520, 51, .02); r = np.random.default_rng(52).random(520)[idx]
peb = (1 - ss(.006 + r * .012, .010 + r * .016, d1)) * (r > .45)
big = fbm(N, 1.8, 53, 1, 12); fine = fbm(N, .9, 54, 20, 400)
h = .4 + (big - .5) * .4 + (fine - .5) * .35 + peb * .35
soil = mix(np.ones((N, N, 3)) * np.array([.30, .225, .155]), np.array([.43, .33, .235]), np.clip(big * 1.1 + (fine - .5) * .9, 0, 1))
c = mix(soil, (np.ones((N, N, 3)) * np.array([.50, .47, .41])) * (.75 + .5 * r)[..., None], peb)
c = mix(c, rgb("#3F6230") * (.7 + .6 * fine)[..., None], ss(.60, .74, fbm(N, 1.6, 55, 2, 40)) * .75) + paint(h)[..., None] * .25
save("T_C34R_Dirt_D.png", c); save("T_C34R_Dirt_N.png", normal(h, 7))

# ---- macro (detail albedo x2): vệt nước và mảng ám lớn phá lặp
m = .5 + (fbm(N, 1.7, 61, 1, 8) - .5) * .42 + (fbm(N, 1.5, 62, 3, 40, 2.8, .5) - .5) * .30
save("T_C34R_Macro.png", np.dstack([m * 1.02, m, m * .96]))

# ---- atlas thực vật RGBA: [0] dương xỉ, [1] rêu treo, [2] cỏ, [3] địa y
S = 4
img = Image.new("RGBA", (N * 2, N * 2), (0, 0, 0, 0)); d = ImageDraw.Draw(img); rnd = np.random.default_rng(71)
Q = N  # mỗi ô Q x Q ở độ phân giải x2


def leaf(px, py, ang, L, W, col):
    pts = []
    for s, sgn in [(t, 1) for t in np.linspace(0, 1, 8)] + [(t, -1) for t in np.linspace(1, 0, 8)]:
        w = W * math.sin(math.pi * min(1, s * .92 + .08)) ** .8 * sgn * (1 - .25 * s)
        pts.append((px + math.cos(ang) * L * s - math.sin(ang) * w, py + math.sin(ang) * L * s + math.cos(ang) * w))
    d.polygon(pts, fill=col)


def green(k): # k 0..1 tối->sáng
    a, b = np.array([38, 78, 36]), np.array([124, 164, 70]); x = a + (b - a) * k; return (int(x[0]), int(x[1]), int(x[2]), 255)


# dương xỉ: cuống từ đáy lên đỉnh ô
cx = Q // 2
for i in range(17):
    t = i / 16; y = Q - 30 - t * (Q - 70); L = Q * .47 * math.sin(math.pi * (t * .72 + .20)) ** .75 * (1 - t * .55)
    for s in (-1, 1):
        a = -math.pi / 2 + s * (1.28 - .45 * t)
        leaf(cx, y, a, L, Q * .0085, green(.25 + .5 * rnd.random() + .15 * t))
        n = 11
        for j in range(1, n):
            q = j / n; px, py = cx + math.cos(a) * L * q, y + math.sin(a) * L * q
            for s2 in (-1, 1): leaf(px, py, a + s2 * 1.1, Q * .034 * (1 - q * .65) * (1 - t * .35), Q * .0085, green(.2 + .6 * rnd.random()))
d.line([(cx, Q - 2), (cx, 40)], fill=(70, 92, 44, 255), width=9)
# rêu treo: sợi từ mép trên xuống
for i in range(150):
    x = Q + 20 + rnd.random() * (Q - 40); L = Q * (.25 + .72 * rnd.random() * (1 - abs((x - 1.5 * Q) / Q) * 1.1)); y = 0; w = 5 + rnd.random() * 9
    k = .1 + .6 * rnd.random()
    while y < L:
        nx = min(2 * Q - 6, max(Q + 6, x + rnd.normal() * 5)); ww = w * (1 - y / L * .75); d.line([(x, y), (nx, y + 16)], fill=green(k * (1 - y / L * .4)), width=max(2, int(ww)))
        if rnd.random() < .7: r0 = ww * (.7 + rnd.random()); d.ellipse([nx - r0, y, nx + r0, y + r0 * 1.8], fill=green(min(1, k + .12)))
        x = nx; y += 14
# cỏ
for i in range(46):
    x0 = Q * (.28 + .44 * rnd.random()); bend = np.clip(rnd.normal() * .22 + (x0 / Q - .5) * .9, -.32, .32); L = Q * (.45 + .5 * rnd.random()); w = 13 + rnd.random() * 9; k = rnd.random()
    P = []; R = []
    for t in np.linspace(0, 1, 12):
        x = x0 + bend * L * t * t * .8; y = 2 * Q - L * t; ww = w * (1 - t) ** .7
        P.append((x - ww, y)); R.append((x + ww, y))
    d.polygon(P + R[::-1], fill=green(.15 + .7 * k))
# địa y xám xanh: đĩa có mép răng
for i in range(26):
    a, rr = rnd.random() * 6.283, Q * .33 * rnd.random() ** .6; X = 1.5 * Q + math.cos(a) * rr; Y = 1.5 * Q + math.sin(a) * rr; R0 = Q * (.05 + .09 * rnd.random())
    for lv, colr in ((1, (112, 136, 118)), (.78, (146, 168, 146)), (.45, (122, 146, 126))):
        pts = [(X + math.cos(b) * R0 * lv * (1 + .09 * math.sin(b * 5 + i) + .07 * math.sin(b * 11 + 2 * i) + .07 * rnd.random()), Y + math.sin(b) * R0 * lv * (1 + .09 * math.sin(b * 5 + i) + .07 * math.sin(b * 11 + 2 * i) + .07 * rnd.random())) for b in np.linspace(0, 6.283, 40)[:-1]]
        d.polygon(pts, fill=colr + (255,))
im = img.resize((N, N), Image.LANCZOS); a = np.asarray(im, float) / 255
# tràn màu ra nền trong suốt để mip không viền đen
col = Image.fromarray((a[..., :3] * 255).astype(np.uint8)); al = a[..., 3]
bg = np.ones((N, N, 3)) * np.array([.26, .42, .2]); bg[N // 2:, N // 2:] = [.5, .58, .5]
al2 = np.clip(al * 1.15, 0, 1); rgbf = a[..., :3] * al2[..., None] + bg * (1 - al2[..., None])
Image.fromarray((np.dstack([rgbf, al]) * 255 + .5).astype(np.uint8), "RGBA").save(os.path.join(OUT, "T_C34R_Foliage.png")); print("T_C34R_Foliage.png")

# ---- muội khói: alpha tỏa từ đáy ô lên, mép loang
n = 512; y, x = np.mgrid[0:n, 0:n] / n; u = (x - .5) * 2; t = 1 - y
w = .28 + .55 * t ** .8 + (fbm(n, 1.6, 81, 2, 30) - .5) * .5
a = (1 - ss(.25, 1.0, np.abs(u) / w)) * ss(0, .08, t) * (1 - ss(.45, 1.0, t)) * (.75 + (fbm(n, 1.2, 82, 4, 80) - .5) * .9)
Image.fromarray((np.clip(np.dstack([np.full((n, n), .03)] * 3 + [a]), 0, 1) * 255).astype(np.uint8), "RGBA").save(os.path.join(OUT, "T_C34R_Soot.png"))
