"""Texture stylized tu tao cho C3/C4 (khong dung nguon ngoai). Chay: python make_textures.py <thu muc xuat>
Tat ca lap lien mach. Stone 1K (moi truong) va 2K (trum/tuong); Bronze, Scale 2K; Wood 1K."""
import sys, os
import numpy as np
from PIL import Image
OUT = sys.argv[1]
os.makedirs(OUT, exist_ok=True)
rng = np.random.default_rng(34)


def fbm(n, beta, seed, lo=1, hi=1e9):
    """Tileable noise by shaping a random spectrum; returned 0..1."""
    r = np.random.default_rng(seed)
    f = np.fft.fft2(r.standard_normal((n, n)))
    k = np.fft.fftfreq(n) * n
    kk = np.hypot(*np.meshgrid(k, k))
    amp = np.where((kk >= lo) & (kk <= hi), np.maximum(kk, 1) ** (-beta), 0)
    v = np.real(np.fft.ifft2(f * amp))
    v = (v - v.mean()) / v.std()
    return np.clip(v * 0.2 + 0.5, 0, 1)


def voronoi(n, cells, seed, warp=0.0):
    r = np.random.default_rng(seed)
    pts = r.random((cells, 2))
    y, x = np.mgrid[0:n, 0:n] / n
    if warp:
        x = x + (fbm(n, 1.8, seed + 1, 2, 40) - 0.5) * warp
        y = y + (fbm(n, 1.8, seed + 2, 2, 40) - 0.5) * warp
    d1 = np.full((n, n), 9.0); d2 = d1.copy(); idx = np.zeros((n, n), int)
    for i, (px, py) in enumerate(pts):
        dx = np.abs(x - px) % 1; dx = np.minimum(dx, 1 - dx)
        dy = np.abs(y - py) % 1; dy = np.minimum(dy, 1 - dy)
        d = np.hypot(dx, dy)
        near = d < d1
        d2 = np.where(near, d1, np.minimum(d2, d)); d1 = np.where(near, d, d1); idx = np.where(near, i, idx)
    return d1, d2, idx


def normal(h, strength):
    gx = (np.roll(h, -1, 1) - np.roll(h, 1, 1)) * strength * h.shape[0] / 1024
    gy = (np.roll(h, 1, 0) - np.roll(h, -1, 0)) * strength * h.shape[0] / 1024
    n = np.dstack([-gx, -gy, np.ones_like(h)])
    n /= np.linalg.norm(n, axis=2, keepdims=True)
    return n * 0.5 + 0.5


def save(name, a):
    if a.ndim == 2:
        a = np.dstack([a] * 3)
    Image.fromarray((np.clip(a, 0, 1) * 255 + 0.5).astype(np.uint8)).save(os.path.join(OUT, name))


def smooth(a, b, x):
    t = np.clip((x - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


# ---- da voi ve tay: mang sang toi lon, vet co, vet nut manh, mep am reu nhat
N = 2048
big = fbm(N, 1.9, 1, 1, 14)
mid = fbm(N, 1.5, 2, 5, 60)
fine = fbm(N, 0.9, 3, 60, 500)
d1, d2, idx = voronoi(N, 26, 5, 0.10)
facet = np.random.default_rng(6).random(26)[idx]
crack = 1 - smooth(0.0, 0.006, d2 - d1)
crack *= smooth(0.5, 0.62, fbm(N, 1.8, 8, 1, 10))
plane = np.floor(mid * 5) / 5 * 0.5 + mid * 0.5
v = 0.74 + (big - 0.5) * 0.30 + (plane - 0.5) * 0.22 + (facet - 0.5) * 0.07 + (fine - 0.5) * 0.07 - crack * 0.22
pits = smooth(0.80, 0.9, fbm(N, 0.7, 11, 30, 160))
v -= pits * 0.10
warm = (fbm(N, 1.8, 12, 1, 12) - 0.5)
moss = smooth(0.60, 0.80, fbm(N, 1.6, 14, 2, 50)) * 0.35
rgb = np.dstack([v * (1 + warm * 0.09), v * (1 + warm * 0.02), v * (1 - warm * 0.10)])
rgb = rgb * (1 - moss[..., None]) + rgb * np.array([0.86, 1.0, 0.70]) * moss[..., None]
h = big * 0.9 + fbm(N, 2.2, 2, 3, 60) * 1.1 + facet * 0.12 + fine * 0.02 - crack * 0.5 - pits * 0.3
nrm = normal(h, 26)
save("T_C34_Stone_2K_D.png", rgb); save("T_C34_Stone_2K_N.png", nrm)
Image.open(os.path.join(OUT, "T_C34_Stone_2K_D.png")).resize((1024, 1024), Image.LANCZOS).save(os.path.join(OUT, "T_C34_Stone_D.png"))
Image.open(os.path.join(OUT, "T_C34_Stone_2K_N.png")).resize((1024, 1024), Image.LANCZOS).save(os.path.join(OUT, "T_C34_Stone_N.png"))

# ---- dong co phu patina (#C99D52 -> #4E6B58)
br, pa = np.array([201, 157, 82]) / 255, np.array([78, 107, 88]) / 255
m = smooth(0.36, 0.62, fbm(N, 1.5, 21, 2, 60) * 0.7 + fbm(N, 1.0, 22, 30, 300) * 0.3)
sh = 0.86 + (fbm(N, 1.6, 23, 2, 60) - 0.5) * 0.4
save("T_C34_Bronze_2K_D.png", (br * (1 - m[..., None]) + pa * m[..., None]) * sh[..., None])
save("T_C34_Bronze_2K_N.png", normal(fbm(N, 2.0, 24, 4, 120) * 1.2 + m * 0.12, 12))

# ---- vay ran nuoc: hang vay so le, mep dong, than patina luc lam
R = 16
y, x = np.mgrid[0:N, 0:N] / N
col = np.zeros((N, N, 3)); hh = np.zeros((N, N)); done = np.zeros((N, N), bool)
tint = np.random.default_rng(31).random((R + 2, R))
for off in (0, 1, 2):                       # hang tren che hang duoi
    row = np.floor(y * R).astype(int) + off
    cx = (np.floor(x * R - 0.5 * (row % 2)) + 0.5 + 0.5 * (row % 2)) / R
    cy = (row - 0.55) / R
    dx = (x - cx) * R; dy = (y - cy) * R
    d = np.sqrt((dx * 1.02) ** 2 + (dy * 0.78) ** 2)
    inside = (d < 0.74) & ~done & (dy > -0.6)
    t = tint[row % R, (np.floor(x * R - 0.5 * (row % 2)).astype(int)) % R]
    body = np.array([52, 128, 116]) / 255 * (0.72 + 0.45 * t)[..., None] * (0.72 + 0.5 * np.clip(d / 0.74, 0, 1))[..., None]
    rim = smooth(0.60, 0.68, d)[..., None]
    c = body * (1 - rim) + np.array([176, 146, 84]) / 255 * rim
    rib = 1 - 0.14 * np.exp(-(dx / 0.05) ** 2)
    col = np.where(inside[..., None], c * rib[..., None], col)
    hh = np.where(inside, 0.4 + 0.5 * (d / 0.74) - 0.25 * smooth(0.68, 0.74, d), hh)
    done |= inside
col = np.where(done[..., None], col, np.array([22, 52, 50]) / 255)
save("T_C34_Scale_2K_D.png", col * (0.9 + (fbm(N, 1.5, 33, 2, 60)[..., None] - 0.5) * 0.4))
save("T_C34_Scale_2K_N.png", normal(hh, 14))

# ---- go: van doc song nhe
n = 1024
y, x = np.mgrid[0:n, 0:n] / n
w = (fbm(n, 2.0, 41, 1, 10) - 0.5) * 0.10
g = np.sin((x + w) * 2 * np.pi * 14) * 0.5 + 0.5
f2 = np.repeat(fbm(n, 0.8, 42, 8, 300).mean(0, keepdims=True), n, 0)
f2 = (f2 - f2.min()) / np.ptp(f2)
v = 0.62 + g * 0.16 + (f2 - 0.5) * 0.28 + (fbm(n, 1.6, 43, 2, 30) - 0.5) * 0.2
save("T_C34_Wood_D.png", np.dstack([v, v * 0.93, v * 0.84])); save("T_C34_Wood_N.png", normal(v, 14))

# ---- tinh the: mat cat goc canh, soc doc sang toi; reu: cum nho
d1, d2, idx = voronoi(n, 40, 51, 0.0)
fc = np.random.default_rng(52).random(40)[idx]
st = np.repeat(fbm(n, 0.9, 53, 3, 60).mean(0, keepdims=True), n, 0); st = (st - st.min()) / np.ptp(st)
edge = 1 - smooth(0.0, 0.012, d2 - d1)
v = 0.22 + fc * 0.42 + st * 0.2 + edge * 0.32
save("T_C34_Crystal_D.png", np.dstack([v, v ** 1.25, v ** 0.95])); save("T_C34_Crystal_N.png", normal(fc * 0.4 + st * 0.3 + edge * 0.2, 10))
d1, d2, idx = voronoi(n, 420, 61, 0.05)
cl = 1 - smooth(0, 0.035, d1)
v = 0.18 + cl * 0.45 + (fbm(n, 1.4, 62, 2, 80) - 0.5) * 0.5
save("T_C34_Moss_D.png", np.dstack([v * 0.9, v, v * 0.92])); save("T_C34_Moss_N.png", normal(cl, 10))
print("ok")
