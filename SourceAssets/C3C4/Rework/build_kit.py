# -*- coding: utf-8 -*-
"""blender -b --factory-startup --python build_kit.py
Khoi rune nguyen khoi deo tho (khac lom that, day ranh phat sang), phien san rune, be lua da co. Giu pivot + kich thuoc cua ban cu."""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from lib_cave import *

bpy.ops.wm.read_factory_settings(use_empty=True)
MS, MM, MG, MK = "M34R_Masonry", "M34R_Moss", "M34_RuneGlow", "M34R_Karst"
R = random.Random(77)


def box_sd(x, y, z, c, h):
    q = [np.abs(a - c[i]) - h[i] for i, a in enumerate((x, y, z))]
    return np.maximum(np.maximum(q[0], q[1]), q[2])


def grid(a, b, h):
    ax = [np.arange(a[i], b[i] + h, h, dtype=F32) for i in range(3)]; return np.meshgrid(*ax, indexing="ij")


def mesh(sd, a, h, ratio):
    V, T = nets(-sd.astype(F32), np.array(a, float), h); V, T = decimate(V, T, ratio); return V, T


def ribbons(frames, w, depth):
    """Dai phat sang nam trong ranh. frames: (goc, truc u, truc v, phap tuyen, scale)."""
    Vs, Ts = [], []
    for o, u, v, n, s in frames:
        o, u, v, n = [np.array(k, float) for k in (o, u, v, n)]
        for a, b in MOUNT:
            a, b = np.array(a) * s, np.array(b) * s; d = (b - a) / np.linalg.norm(b - a); p = np.array([-d[1], d[0]]) * w; a = a - d * w * .6; b = b + d * w * .6
            q = [a - p, b - p, b + p, a + p]; P = np.array([o + u * k[0] + v * k[1] - n * depth for k in q]); t = np.array([(0, 1, 2), (0, 2, 3)])
            if fnormals(P, t)[0][0] @ n < 0: t = t[:, ::-1]
            Ts.append(t + 4 * len(Vs)); Vs.append(P)
    return np.concatenate(Vs), np.concatenate(Ts)


def monolith(name, w, d, hh, seed, sides=True, ratio=.075, gs=.95, gy=-.60):
    h = .02; hw, hd = w / 2, d / 2; x, y, z = grid((-hw - .04, -hh - .04, -hd - .04), (hw + .04, .06, hd + .04), h)
    n1, n2 = noise(x, y, z, 1.1, seed), noise(x, y, z, 3.4, seed + 1); c1, c2, cv = cells(x, y * 1.2, z, 2.1, seed + 2)
    facet = .030 + .022 * n1 + .010 * n2 + (cv - .35) * .030 * ss(.9, .3, c1)              # mat deo: chi lom vao, khong vuot collider
    ex, ez = hw - np.abs(x), hd - np.abs(z); ety = -y
    side = np.minimum(ex, ez) - np.maximum(facet, .004); top = ety - np.maximum(.006 + .010 * n1 + .004 * n2, .002)
    k = .05 + .05 * np.maximum(noise(x, y, z, 1.7, seed + 3), 0); s = smin(side, top, k)
    s = smin(s, (ex + ez) * .7071 - (.05 + .075 * np.maximum(noise(x * .2, y, z * .2, 1.6, seed + 4), -.3)), .03)      # canh dung sut
    chip = noise(x, y, z, 2.3, seed + 5); edge = np.minimum(np.minimum(ex, ez) + ety, ex + ez); s = np.minimum(s, edge - .30 * ss(.30, .62, chip) * 1.0)
    a1, a2, _ = cells(x, y, z, .75, seed + 6); cr = np.abs(a2 - a1) + .10 * np.abs(n2); s = s - .045 * (1 - ss(.012, .05, cr)) * ss(.0, .25, noise(x, y, z, .8, seed + 7) + .22)   # vet nut
    W, D = .044, .095; fr = []
    if sides:
        for (n, u, e, half) in (((0, 0, 1), (1, 0, 0), ez, hd), ((0, 0, -1), (-1, 0, 0), ez, hd), ((1, 0, 0), (0, 0, -1), ex, hw), ((-1, 0, 0), (0, 0, 1), ex, hw)):
            U = x * u[0] + z * u[2]; on = (x * n[0] + z * n[2]) > 0; g = mount_sd(U / gs, (y - gy) / gs) * gs
            s = np.where(on, np.minimum(s, np.maximum(g - W, -1e9) * 1.0 + np.where(e < D + .035, 0, 9)), s); fr.append((np.array(n) * half + np.array([0, gy, 0]), u, (0, 1, 0), n, gs))
    tg = min(w, d) * .62 if sides else min(w, d) * .78; g = mount_sd(x / tg, z / tg) * tg; s = np.minimum(s, np.where(ety < .085, g - W * 1.2, 9))
    V, T = mesh(-s, (-hw - .04, -hh - .04, -hd - .04), h, ratio); V[:, 1] = np.minimum(V[:, 1], 0)
    V[:, 0] = np.clip(V[:, 0], -hw, hw); V[:, 2] = np.clip(V[:, 2], -hd, hd)
    out = []
    for lod, rr in ((0, 1), (1, .30)):
        A = Acc(f"{name}_LOD{lod}"); v, t = (V, T) if lod == 0 else decimate(V, T, rr); A.add(v, t, MS, uv=boxuv(v, t, 1.5))
        gv, gt = ribbons(fr, .033, .050 if lod == 0 else -.004) if fr else (np.zeros((0, 3)), np.zeros((0, 3), int))
        if len(gv): A.add(gv, gt, MG, uv=boxuv(gv, gt, 1))
        gv, gt = ribbons([((0, 0, 0), (1, 0, 0), (0, 0, 1), (0, 1, 0), tg)], .033, .021 if lod == 0 else -.004); A.add(gv, gt, MG, uv=boxuv(gv, gt, 1))
        if lod == 0:                                                                     # reu noc + canh, chua trong net khac
            for i in range(34 if sides else 20):
                q = R.random(); px = R.choice((-1, 1)) * (hw - R.uniform(.02, .16)) if q < .5 else R.uniform(-hw, hw) * .95; pz = R.choice((-1, 1)) * (hd - R.uniform(.02, .16)) if q >= .5 else R.uniform(-hd, hd) * .95
                if mount_sd(np.array([px / tg]), np.array([pz / tg]))[0] * tg < .10: continue
                r = min(R.uniform(.07, .17), hw - abs(px) + .02, hd - abs(pz) + .02); mv, mt = moss_tpl(i % 8); p = mv * [r, .020, r] + [px, -.022, pz]; A.add(p, mt, MM, uv=boxuv(p, mt, 1.3))
            if sides:
                for i in range(46):                                                     # reu ban tren mat dung, duoi vien noc va quanh vet nut
                    f = R.randrange(4); n, u = [((0, 0, 1), (1, 0, 0)), ((0, 0, -1), (-1, 0, 0)), ((1, 0, 0), (0, 0, -1)), ((-1, 0, 0), (0, 0, 1))][f]; n, u = np.array(n, float), np.array(u, float); hu, hn = (hw, hd) if f < 2 else (hd, hw)
                    pu = R.uniform(-hu, hu) * .95; py = R.choice([R.uniform(-.10, -.02), R.uniform(-2.3, -.1), R.uniform(-2.4, -1.4)])
                    if mount_sd(np.array([pu / gs]), np.array([(py - gy) / gs]))[0] * gs < .12: continue
                    r = min(R.uniform(.07, .20), hu - abs(pu) + .01); mv, mt = moss_tpl(i % 8); B = np.stack([u, n, np.cross(u, n)], 1); p = (mv * [r, .035, r * R.uniform(.7, 1.5)]) @ B.T + n * (hn - .048) + u * pu + [0, py, 0]
                    if fnormals(p, mt)[0].mean(0) @ n < 0: mt = mt[:, ::-1]
                    p[:, 0] = np.clip(p[:, 0], -hw, hw); p[:, 2] = np.clip(p[:, 2], -hd, hd); p[:, 1] = np.minimum(p[:, 1], 0); A.add(p, mt, MM, uv=boxuv(p, mt, 1.3))
        out.append(A.object())
    export(name, out)


for n, w, d in (("2x2", 2, 2), ("3x2", 3, 2), ("2p5x2", 2.5, 2)): monolith("R_RuneTile_" + n, w - .03, d - .03, 2.5, 11 + len(n))
monolith("R_FloorRune_2x2", 1.97, 1.97, .24, 61, sides=False, ratio=.16)

# ---------------------------------------------------------------- be lua: da tang deo thanh chau, chan om da tho
for var in (0, 1):
    h = .018; x, y, z = grid((-.56, -.06, -.56), (.56, 1.0, .56), h); sd = 70 + var * 9
    r = np.hypot(x, z); a = np.arctan2(z, x); n1, n2 = noise(x, y, z, 2.2, sd), noise(x, y, z, 5, sd + 1); c1, c2, v = cells(x, y, z, 2.6, sd + 2)
    pr = .30 + .13 * (1 - ss(0, .22, y)) + .19 * ss(.40, .78, y) + .045 * n1 + .015 * n2 + (v - .5) * .05; pr = pr * (1 + .05 * np.cos(a * 5 + sd))     # than be loe
    s = np.maximum(np.maximum(r - pr, y - (.86 + .05 * noise(x * 1.0, y * 0, z, 2.4, sd + 3))), -y - .05)
    bowl = np.hypot(r, (y - .93) * 1.15) - (.345 + .02 * n1); s = np.maximum(s, -bowl)
    for yy in (.60, .50): s = np.maximum(s, -(np.hypot(r - pr, (y - yy)) - .020))                              # hai vanh khac quanh than
    zz = np.abs((a * 7 / 6.28318) % 1 - .5) * 2; s = np.maximum(s, -(np.maximum(np.abs(y - .64 - .11 * zz) - .016, np.abs(r - pr) - .035)))   # rang nui
    for i in range(6):                                                                                       # da tho om chan be
        t = i * 1.05 + sd; q = .17 + .05 * math.sin(i * 2.3); s = smin(s, np.sqrt((x - math.cos(t) * .38) ** 2 + ((y - .06) * 1.15) ** 2 + (z - math.sin(t) * .38) ** 2) - q + (v - .5) * .05 + .03 * n2, .04)
    s = np.maximum(s, np.maximum(np.abs(x), np.abs(z)) - .53); V, T = mesh(s, (-.56, -.06, -.56), h, .085); A = Acc(f"R_FireBasin_{'AB'[var]}_LOD0"); A.add(V, T, MS, uv=boxuv(V, T, 1.1))
    for i in range(22):                                                                                      # than cui
        t, q = R.uniform(0, 6.28), R.uniform(0, .24); bv, bt = boulder_tpl(i % 6); k = R.uniform(.045, .085); p = bv * [k, k * .7, k] + [math.cos(t) * q, .645 + .05 * (1 - q * 3) + R.uniform(0, .03), math.sin(t) * q]; A.add(p, bt, "M34R_Ember" if i % 3 == 0 else "M34R_Coal", uv=boxuv(p, bt, 1))
    for i in range(16):
        t = R.uniform(0, 6.28); q = R.uniform(.36, .49); mv, mt = moss_tpl(i % 8); k = R.uniform(.06, .13); yy = .12 * R.random(); p = mv * [k, .045, k] + [math.cos(t) * q, yy, math.sin(t) * q]; A.add(p, mt, MM, uv=boxuv(p, mt, 1.2))
    export(f"R_FireBasin_{'AB'[var]}", [A.object()])
