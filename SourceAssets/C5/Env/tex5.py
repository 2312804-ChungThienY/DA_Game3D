# -*- coding: utf-8 -*-
"""python tex5.py : texture rieng cua Chuong 5 (san trong dong, mat be, khoi rune, vong an, xoay vet nut). Dung lai but phap cua C1C2/Env/tex12.py"""
import os, sys
H = os.path.dirname(os.path.abspath(__file__)); src = open(H + "/../../C1C2/Env/tex12.py", encoding="utf8").read().split("\natlas(); A = arena()")[0]
exec(compile(src.replace("__file__", repr(H + "/../../C1C2/Env/tex12.py")), "tex12", "exec"))
OUT = os.path.abspath(H + "/../../../Assets/_Project/Art/Chapter05/Env/Textures") + "/"; os.makedirs(OUT, exist_ok=True)
from PIL import Image, ImageDraw, ImageFilter
def ren(a, b):
    for k in ("_D", "_N", "_M", "_E"):
        if os.path.exists(OUT + "T_C12_" + a + k + ".png"): os.replace(OUT + "T_C12_" + a + k + ".png", OUT + "T_C5_" + b + k + ".png")
# --- san dau truong: 14 tia, hoi van, nguoi mua long chim, huou, chim lac bay nguoc kim dong ho (Hinh 3)
D = Disc(4096); D.sun(.10, .245, 14); D.ring(.265, .013); D.dots(.288, 42, .009); D.ring(.310, .011); D.fret(.325, .385, 28, .010); D.ring(.402, .014); D.deer(.462, 14, .090); D.ring(.525, .013); D.saw(.538, .572, 90); D.ring(.588, .011); D.birds(.685, 14, .118); D.ring(.782, .015); D.swirl(.818, 52, .027, .008); D.ring(.852, .013); D.fret(.868, .930, 56, .010); D.ring(.955, .020)
stone_set("AD", D.im, (172, 156, 124), (104, 72, 36), 5.0, 7, 2048, rings=((.255, 14), (.395, 14), (.58, 28), (.78, 28))); ren("AD", "ArenaDrum"); m = np.asarray(D.im.resize((1024, 1024), Image.LANCZOS)); Image.fromarray(m).save(OUT + "T_C5_ArenaDrum_E.png")
# --- be trung tam Tien Sanh: vien hoi van vuong + mat trong
n = 2048; D = Disc(n); D.sun(.11, .27, 12); D.ring(.295, .014); D.dots(.322, 40, .009); D.ring(.35, .012); D.birds(.455, 8, .135); D.ring(.56, .014); D.fret(.578, .645, 32, .010); D.ring(.668, .016); d = D.d
for a, w in ((.06, 14), (.235, 14), (.255, 8)): d.rectangle([a * n / 2, a * n / 2, n - a * n / 2, n - a * n / 2], outline=255, width=w)
q = .155 * n / 2; k_ = 20
for e in range(4):
    for k in range(k_):
        P = [(u * .86, v) for u, v in [(0, 0), (0, 1), (.82, 1), (.82, .22), (.34, .22), (.34, .64), (.58, .64)]]; L = (n - .12 * n) / k_; pts = [(.06 * n + (k + u) * L, .075 * n / 2 + v * q * .92) for u, v in P]
        for _ in range(e): pts = [(n - y, x) for x, y in pts]
        d.line(pts, fill=255, width=12, joint="curve")
for x, y in ((.36, .36), (1.64, .36), (.36, 1.64), (1.64, 1.64)): d.line([(x * n / 2 + math.cos(t) * t * 7, y * n / 2 + math.sin(t) * t * 7) for t in np.linspace(.6, 11, 60)], fill=255, width=12)
stone_set("PS", D.im, (150, 142, 120), (70, 60, 42), 4.5, 17, 2048); ren("PS", "PlatformSun")
# --- khoi rune An Nui: khung, dinh nui ba bac, xoan vuong hai ben
n = 1024; im = Image.new("L", (n, n), 0); d = ImageDraw.Draw(im); d.rectangle([50, 50, n - 50, n - 50], outline=255, width=18); d.rectangle([84, 84, n - 84, n - 84], outline=255, width=8)
def sq(cx, cy, r, w, hand=1):
    P = [(cx - r, cy + r)]; R = r
    for dx, dy in ((0, -2), (2, 0), (0, 2), (-1.45, 0), (0, -1.35), (.8, 0), (0, .65)): P.append((P[-1][0] + dx * r * hand if hand > 0 else P[-1][0] + dx * r, P[-1][1] + dy * r))
    if hand < 0: P = [(2 * cx - x, y) for x, y in P]
    d.line(P, fill=255, width=w, joint="curve")
sq(512, 400, 190, 40); sq(250, 780, 90, 24); sq(774, 780, 90, 24, -1)
d.line([(370, 870), (512, 690), (654, 870)], fill=255, width=26, joint="curve"); d.line([(430, 870), (512, 770), (594, 870)], fill=255, width=20, joint="curve")
stone_set("RN", im, (136, 130, 112), (58, 50, 70), 6.0, 27, 1024); ren("RN", "Rune"); g = np.asarray(im.filter(ImageFilter.GaussianBlur(2))).astype(float) / 255; g2 = np.asarray(im.filter(ImageFilter.GaussianBlur(16))).astype(float) / 255; Image.fromarray((np.clip(g + g2 * .35, 0, 1) * 255).astype(np.uint8)).save(OUT + "T_C5_Rune_E.png")
# --- vong an: dai ky hieu Dong Son (xoan, chim, thoi, song, mat troi) - lap theo u, alpha = net
n, h = 4096, 256; im = Image.new("L", (n, h), 0); d = ImageDraw.Draw(im)
for y in (14, 34, h - 34, h - 14): d.line([(0, y), (n, y)], fill=255, width=7)
for k in range(24):
    x = (k + .5) * n / 24; y = h / 2; t = k % 6
    if t == 0: d.line([(x + math.cos(a) * a * 5.6, y + math.sin(a) * a * 5.6) for a in np.linspace(.5, 10.5, 50)], fill=255, width=9)
    elif t == 1: d.polygon([(x + u * 66, y - v * 70 + 8) for u, v in BIRD], fill=255)
    elif t == 2: d.polygon([(x, y - 62), (x + 48, y), (x, y + 62), (x - 48, y)], outline=255, width=10); d.ellipse([x - 12, y - 12, x + 12, y + 12], fill=255)
    elif t == 3: [d.line([(x - 60 + j * 4, y + o + 14 * math.sin(j * .65)) for j in range(31)], fill=255, width=9) for o in (-32, 0, 32)]
    elif t == 4: d.ellipse([x - 20, y - 20, x + 20, y + 20], fill=255); [d.polygon([(x + math.cos(a - .16) * 28, y + math.sin(a - .16) * 28), (x + math.cos(a) * 62, y + math.sin(a) * 62), (x + math.cos(a + .16) * 28, y + math.sin(a + .16) * 28)], fill=255) for a in np.arange(10) * .6283]
    else: d.line([(x - 50, y + 56), (x - 50, y - 50), (x + 46, y - 50), (x + 46, y + 34), (x - 14, y + 34), (x - 14, y - 12), (x + 14, y - 12)], fill=255, width=10, joint="curve")
def glow(im, name, c=(255, 206, 110), r=10, body=0.0):
    a = np.asarray(im).astype(float) / 255; b = np.asarray(im.filter(ImageFilter.GaussianBlur(r))).astype(float) / 255; al = np.clip(a + b * .55 + body, 0, 1); rgb = np.array(c)[None, None] * (.45 + .55 * a[..., None]); Image.fromarray(np.dstack([rgb, al * 255]).clip(0, 255).astype(np.uint8), "RGBA").save(OUT + name)
glow(im, "T_C5_SealRing.png", body=.10)
D = Disc(1024); D.sun(.14, .34, 12); D.ring(.40, .02); D.birds(.56, 6, .20); D.ring(.72, .02); D.fret(.75, .86, 18, .018); D.ring(.92, .04); m = Image.new("L", (1024, 1024), 0); ImageDraw.Draw(m).ellipse([10, 10, 1014, 1014], fill=110); a = np.asarray(D.im).astype(float) / 255; mm = np.asarray(m).astype(float) / 255; Image.fromarray(np.dstack([np.array((255, 206, 110))[None, None] * (.22 + .78 * a[..., None]), np.clip(a + mm, 0, 1) * 255]).clip(0, 255).astype(np.uint8), "RGBA").save(OUT + "T_C5_Seal.png")
# --- xoay vet nut: canh tay xoan log, loi den
n = 1024; yy, xx = np.mgrid[0:n, 0:n] / n * 2 - 1; r = np.hypot(xx, yy); a = np.arctan2(yy, xx); f = fbm(n, 5, 6, 5); f2 = fbm(n, 9, 14, 4); s = a * 5 + 9.5 * np.log(r + .06) + f * 5; arm = np.clip(.5 + .5 * np.sin(s), 0, 1) ** 2.2; arm2 = np.clip(.5 + .5 * np.sin(a * 9 + 12 * np.log(r + .06) + f2 * 6), 0, 1) ** 4
e = np.clip((r - .20) / .22, 0, 1); al = np.clip((1.0 - r) / .30, 0, 1) ** .8 * np.clip(.35 + arm * .8 + (1 - e), 0, 1); c0, c1, c2 = np.array([10, 4, 20]), np.array([92, 44, 170]), np.array([196, 140, 255])
col = c0 * (1 - (arm * e)[..., None]) + c1 * (arm * e)[..., None]; col = col + (c2 - col) * np.clip(arm2 * e * np.exp(-((r - .42) / .24) ** 2) * 1.1, 0, 1)[..., None]; Image.fromarray(np.dstack([col, al * 255]).clip(0, 255).astype(np.uint8), "RGBA").save(OUT + "T_C5_Rift.png"); print("xong", sorted(os.listdir(OUT)))
