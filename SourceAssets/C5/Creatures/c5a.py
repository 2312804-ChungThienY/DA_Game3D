# -*- coding: utf-8 -*-
"""Bo dieu khien tu the dung chung cho ba sinh vat co tay cua chuong 5. Khung F01 trong PDF = chi so 0 o day.
Rx(+) = cui ve truoc; chuoi thong xuong: Rx(+) = vuot ra sau. Tay: H = vi tri co tay (he nguc, x huong ra ngoai), A=1 -> he the gioi."""
from c5 import *
Z3 = (0, 0, 0)
GRIP = np.array([[0, -1, 0], [0, 0, 1], [-1, 0, 0]], float)      # tay trai nam can: can dung, luoi huong truoc
WPN = Rx(90) @ Rz(-90)


class Body:
    def __init__(b, S, spines, chest, tails, rest, finger=False, ring=False, cape=False, weapon=False):
        b.S, b.sp, b.ch, b.tl, b.rest, b.fg, b.ring, b.cape, b.wp = S, spines, chest, tails, rest, finger, ring, cape, weapon

    def __call__(b, s, c):
        g = lambda k, d=0.: c.get(k, d); L0 = np.array((g("x"), g("y"), g("z"))); s.loc["Pelvis"] = L0; s.rot["Pelvis"] = Rz(g("yaw")) @ Ry(g("rol")) @ Rx(g("b0")); k = g("sc", 1.); s.scl["Pelvis"] = (k, k, k)
        n = len(b.sp)
        for i, nm in enumerate(b.sp): s.rot[nm] = Rz(g("tw") / n) @ Ry(g("rl") / n) @ Rx(g(f"b{i + 1}"))
        s.rot["Neck"] = Rz(g("hdy") * .4) @ Rx(g("nk")); s.rot["Head"] = Rz(g("hdy") * .6) @ Ry(g("hdr")) @ Rx(g("hd"))
        for i, nm in enumerate(b.tl, 1): s.rot[nm] = Rz(g(f"v{i}")) @ Ry(g(f"u{i}")) @ Rx(g(f"t{i}") - (g("b0") if i == 1 else 0))
        for q, sg in (("L", 1), ("R", -1)):
            p = f"Shoulder_{q}"; s.rot[p] = Ry(-sg * g("sh" + q)) @ Rz(sg * g("sf" + q)); s.solve(p); D, P = s.D[b.ch], s.P[b.ch]; h = np.array(c.get("H" + q, b.rest), float) * [sg, 1, 1]; w = np.array(c.get("W" + q, Z3), float); pl = np.array(c.get("P" + q, (.5, 1, -.1)), float) * [sg, 1, 1]
            A = g("A" + q); T = (P + D @ (h - s.H[b.ch])) * (1 - A) + h * A; F = Rz(sg * w[2]) @ Ry(sg * w[1]) @ Rx(w[0]); F = F if A > .5 else D @ F
            if b.wp and q == "L": G = np.array(c.get("G", Z3), float); F = Rz(G[2]) @ Ry(G[1]) @ Rx(G[0]) @ GRIP; s.rot["Weapon"] = WPN
            if b.wp and q == "R" and g("two") > 0: s.solve("Weapon"); e = s.D["Weapon"] @ np.array((0, 1, 0)); t2 = g("two"); T = T * (1 - t2) + (s.P["Weapon"] + e * g("gap", .30) + np.array((0, .03, .06))) * t2; F = F if t2 < .5 else Rx(-60) @ Ry(20)
            s.ik(f"UpperArm_{q}", f"ForeArm_{q}", f"Hand_{q}", T, F, pl if A > .5 else D @ pl)
            if b.fg: s.rot[f"Finger_{q}"] = Rx(82 if b.wp and q == "L" else g("f" + q, 8.))
        if b.cape:
            for nm, sg in (("C", 0), ("L", 1), ("R", -1)):
                for i in (1, 2, 3): s.rot[f"Cape_{nm}{i}"] = Ry(-sg * (g("cs") + g(f"cs{i}"))) @ Rx(g("cb") + g(f"cb{i}") + g(f"c{nm}{i}"))
            s.rot["Loin"] = Rx(g("ln") - g("b0")); k = g("core", 1.); s.scl["Core"] = (k, k, k)
            for q, sg in (("L", 1), ("R", -1)):
                for i in (1, 2): s.rot[f"Leg_0{i}_{q}"] = Ry(-sg * g(f"ls{i}") + g(f"lu{i}")) @ Rx(g(f"l{i}") + sg * g(f"ld{i}") - (g("b0") if i == 1 else 0))
        if b.ring:
            s.loc["RingRoot"] = L0 * g("rf", .9) + np.array((g("rx"), g("ry"), g("rz"))); s.rot["RingRoot"] = Rz(g("rw")) @ Rx(g("rt")) @ Ry(g("rr")); k = g("rs", 1.); s.scl["RingRoot"] = (k, k, k)
            for i in range(4):
                a = math.radians(45 + 90 * i); d = g("rd") * (1 + .25 * math.sin(i * 2.3 + 1)); s.loc[f"Ring_{i + 1}"] = (d * math.sin(a), g("rk") * math.sin(i * 1.9), d * math.cos(a)); s.rot[f"Ring_{i + 1}"] = Rx(g("rq") * (1 + .3 * i)) @ Rz(g("rq") * .7 * (-1) ** i); k = g("rp", 1.); s.scl[f"Ring_{i + 1}"] = (k, k, k)


def tailwave(c, t, T, a=1., n=3, m=1):
    for i in range(1, n + 1): c[f"t{i}"] = c.get(f"t{i}", 0) + a * (4 + 5 * i) * sin(t, T, -.15 * i, m); c[f"u{i}"] = c.get(f"u{i}", 0) + a * (3 + 4.5 * i) * sin(t, T, .25 - .15 * i, m); c[f"v{i}"] = c.get(f"v{i}", 0) + a * 4 * i * sin(t, T, .1 - .15 * i, m)
    return c


def capewave(c, t, T, a=1., m=1):
    for q, p in (("C", 0), ("L", .18), ("R", -.12)):
        for i in (1, 2, 3): c[f"c{q}{i}"] = c.get(f"c{q}{i}", 0) + a * (1.5 + 2.6 * i) * sin(t, T, p - .16 * i, m)
    for i in (1, 2): c[f"l{i}"] = c.get(f"l{i}", 0) + a * (3 + 5 * i) * sin(t, T, -.18 * i, m); c[f"lu{i}"] = c.get(f"lu{i}", 0) + a * (2 + 4 * i) * sin(t, T, .3 - .18 * i, m); c[f"ld{i}"] = c.get(f"ld{i}", 0) + a * 5 * i * sin(t, T, .12 - .15 * i, m)
    c["ln"] = c.get("ln", 0) + a * 4 * sin(t, T, -.2, m); return c


def strips(names, frames, tgt, d, w, out, only="", size=(260, 260)):
    import ca
    for n, f in zip(names, frames): strip(n, f, tgt, d if not isinstance(d, dict) else d.get(n, d[""]), w, size=size)
    stack(names, out)
    for n in names: os.remove(f"{QA}/strip_{n}.png")
