# -*- coding: utf-8 -*-
"""Phan dung chung de dung hang C1/C2: vach karst, reu, da tang, thach nhu, re, day leo, duong xi, co, tinh the, cay hang, phien lat.
Muon lib_cave.py cua C3-C4 (numpy + bpy, toa do Unity). File nay khong chay truc tiep."""
import sys, os, json, math, random, time, heapq
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.abspath(HERE + "/../../C3C4/Rework"))
import lib_cave
from lib_cave import *
OUTDIR = ROOT + "/Assets/_Project/Art/Chapter01_02/Env/Models"
os.makedirs(OUTDIR, exist_ok=True); lib_cave.OUT = OUTDIR
T0 = time.time(); UP = np.array([0, 1., 0])
MK, MF, MS, MM, MD, ML, MFO, MR, MW = "M12_Karst", "M12_Flowstone", "M12_Masonry", "M12_Moss", "M12_Dirt", "M12_Leaf", "M12_Foliage", "M12_Root", "M12_Water"
KINDS = ("Cave", "Floor", "Moss", "Stalactites", "Boulders", "Roots", "Foliage", "Leaves", "Crystals", "Water", "Trees")


def say(*a): print("[%5.1fs]" % (time.time() - T0), *a, flush=True)


def edt(mask, h, rmax=26.0):
    """Khoang cach (m) toi o True gan nhat, cat o rmax."""
    n = int(rmax / h); big = 1e9; f = np.where(mask, 0, big).astype(np.float32)
    for ax in (0, 1):
        o = f.copy(); L = f.shape[ax]
        for k in range(1, min(n, L - 1) + 1):
            a = [slice(None)] * 2; b = list(a); a[ax] = slice(k, None); b[ax] = slice(0, L - k); a, b = tuple(a), tuple(b)
            np.minimum(o[a], f[b] + k * k, out=o[a]); np.minimum(o[b], f[a] + k * k, out=o[b])
        f = o
    return np.minimum(np.sqrt(f), n) * h


def flood(ok, seeds):
    cur = np.zeros(ok.shape, bool); cur |= seeds & ok
    while True:
        n = cur.copy(); n[1:] |= cur[:-1]; n[:-1] |= cur[1:]; n[:, 1:] |= cur[:, :-1]; n[:, :-1] |= cur[:, 1:]; n &= ok
        # quet theo hang de nhanh hon
        if (n == cur).all(): return cur
        cur = n


def rotY(a): c, s = math.cos(a), math.sin(a); return np.array([[c, 0, s], [0, 1, 0], [-s, 0, c]])


def rot_to(up, spin=0.0):
    up = np.asarray(up, float); up = up / np.linalg.norm(up); a = np.cross(up, [.13, .2, .97]); a /= np.linalg.norm(a); b = np.cross(a, up)
    M = np.stack([a, up, b], 1); return M @ rotY(spin)


def low_rock(seed):
    r = random.Random(seed + 70); return hull([(math.cos(a) * q * k, z * .72 * k, math.sin(a) * q * k) for a, z, k in [(r.uniform(0, 6.283), r.uniform(-1, 1), r.uniform(.85, 1)) for _ in range(13)] for q in [math.sqrt(1 - z * z)]])


class World:
    """Bo gom theo phong + ham trang tri. Can gan: F, lo, H (truong), floor_at(P), clear(x,y,z,r), room_of(P)."""
    def __init__(s, ch, rooms, seed=12):
        s.ch, s.rooms, s.R = ch, rooms, random.Random(seed); s.A = {k: [Acc(f"{k}_{n}") for n in rooms] for k in KINDS}
        s.BO = [boulder_tpl(i) for i in range(12)]; s.BL = [low_rock(i) for i in range(10)]; s.MO = [moss_tpl(i) for i in range(6)]; s.SL = [stalactite_tpl(i) for i in range(8)]

    def put(s, kind, V, T, mat, room=None, **k):
        if len(T) == 0: return
        s.A[kind][s.room_of(np.asarray(V).mean(0)) if room is None else room].add(V, T, mat, **k)

    def tris(s, kind): return sum(a.tris for a in s.A[kind])

    def split(s, kind, V, T, mat, uv):
        c = V[T].mean(1); r = s.rooms_of(c)
        for i in range(len(s.rooms)):
            m = r == i
            if m.any():
                u = np.unique(T[m]); q = np.full(len(V), -1); q[u] = np.arange(len(u)); s.A[kind][i].add(V[u], q[T[m]], mat, uv=uv[m])

    # ---------------- truong
    def f(s, P): return trilin(s.F, s.lo, s.H, P)
    def f1(s, x, y, z): return float(s.f(np.array([[x, y, z]]))[0])
    def grad(s, P, e=.15):
        P = np.asarray(P, float); I = np.eye(3); g = np.stack([s.f(P + I[k] * e) - s.f(P - I[k] * e) for k in range(3)], 1); return -g / np.maximum(np.linalg.norm(g, axis=1, keepdims=True), 1e-6)

    def shell(s, ratio, hide=None, keep=80):
        """Luoi vach; hide(V)->mask dinh thuoc san (da co mat san rieng)."""
        V, T = nets(s.F, s.lo, s.H); say("nets", len(V), len(T))
        if hide is not None: T = T[~hide(V)[T].all(1)]
        par = np.arange(len(V))
        for _ in range(400):
            old = par.copy(); m = par[T].min(1)
            for e in range(3): np.minimum.at(par, T[:, e], m)
            par = par[par]
            if (par == old).all(): break
        T = T[np.bincount(par[T[:, 0]], minlength=len(V))[par[T[:, 0]]] > keep]
        u = np.unique(T); r = np.full(len(V), -1); r[u] = np.arange(len(u)); V, T = V[u], r[T]; s.VF, s.TF = V, T
        V, T = decimate(V, T, ratio); s.V, s.T = V, T; s.N, s.AR = fnormals(V, T); s.C = V[T].mean(1); s.HF = s.C[:, 1] - s.floor_at(s.C); say("shell", len(T))
        uv = boxuv(V, T, 5.6, s.N); fl = s.flow(s.C) > .5; fl &= s.HF > -1
        for m, mat, k in ((~fl, MK, 1), (fl, MF, .8)): s.split("Cave", V, T[m], mat, uv[m] * k)
        s.fl = fl

    def flow(s, C): return ss(.36, .58, noise(C[:, 0], C[:, 1] * .3, C[:, 2], .22, 71))

    def cave_moss(s, wet=.1, ratio=.5):
        P, N = s.VF, vnormals(s.VF, s.TF); x, y, z = P.T; hf = y - s.floor_at(P)
        n = noise(x, y, z, .38, 41) + .5 * noise(x, y, z, 1.2, 42); cav = np.clip(s.f(P + N * .45) + .45, 0, .5); up = ss(.15, .75, N[:, 1])
        sc = up * 1.25 + .8 * (1 - ss(.1, 1.6, hf)) * ss(-.6, .1, hf) + .9 * cav + n * .75 - .80 + wet - .55 * ss(.2, .7, -N[:, 1]) - .25 * ss(6, 11, hf) * (1 - up) - (s.moss_off(P) if hasattr(s, "moss_off") else 0)
        th = np.clip(sc * .30, -.08, .12) * (1 + .35 * noise(x, y, z, 2.4, 43)); q = P + N * th[:, None]; t = s.TF[(th > 0)[s.TF].any(1)]
        u = np.unique(t); r = np.full(len(q), -1); r[u] = np.arange(len(u)); q, t = decimate(q[u], r[t], ratio); s.split("Moss", q, t, MM, boxuv(q, t, 1.4)); say("cave moss", s.tris("Moss"))

    # ---------------- vat le
    def boulder(s, x, y, z, r, sy=None, mat=MK, moss=.7):
        R = s.R; tp = s.BO[R.randrange(12)] if r > .55 else s.BL[R.randrange(10)]; sy = sy or r * R.uniform(.7, 1.0); loc = tp[0] * [r, sy, r * R.uniform(.75, 1.05)]; P = loc @ rotY(R.uniform(0, 6.28)).T + [x, y, z]
        s.put("Boulders", P, tp[1], mat, uv=boxuv(loc, tp[1], 2.2, off=(R.random(), R.random())))
        if R.random() < moss: s.moss((x + R.uniform(-.1, .1) * r, y + sy * .66, z), r * R.uniform(.5, .75), r * .20)

    def moss(s, p, r, h, M=None, mat=MM):
        tp = s.MO[s.R.randrange(6)]; P = tp[0] * [r, h, r] @ (rotY(s.R.uniform(0, 6.28)) if M is None else np.asarray(M)).T + np.asarray(p); s.put("Moss", P, tp[1], mat, uv=boxuv(P, tp[1], 1.2))

    def fern(s, p, size, out=None):
        v, t, uv = fern(s.R, size, out); s.put("Foliage", v + np.asarray(p), t, MFO, uv=uv)

    def card(s, c, r, u, w, h, rect, mat=MFO, kind="Foliage"):
        x0, y0, x1, y1 = rect; P = np.array([c - r * w / 2, c + r * w / 2, c + r * w / 2 + u * h, c - r * w / 2 + u * h]); t = np.array([(0, 1, 2), (0, 2, 3)]); s.put(kind, P, t, mat, uv=np.array([(x0, y0), (x1, y0), (x1, y1), (x0, y1)])[t])

    def grass(s, p, w, h):
        R = s.R
        for _ in range(2): a = R.uniform(0, 3.14); s.card(np.asarray(p) + [R.uniform(-.08, .08), -.02, R.uniform(-.08, .08)], np.array([math.cos(a), 0, math.sin(a)]), UP, w * 1.15, h * 1.5, (.255, .005, .495, .36), ML, "Leaves")

    def broadleaf(s, p, size):
        """Bui la ban / chuoi rung: la lon uon cong (o [.5,1]x[0,.5] cua M12_Leaf)."""
        R = s.R; n = R.randint(5, 8); base = R.uniform(0, 6.28)
        for i in range(n):
            a = base + 6.283 * i / n + R.uniform(-.3, .3); L = size * R.uniform(.75, 1.15); W = L * .34; d = np.array([math.cos(a), 0, math.sin(a)]); q = np.array([-d[2], 0, d[0]]); lift = R.uniform(.7, 1.3); V, U = [], []
            for k in range(6):
                t = k / 5; c = np.asarray(p) + d * L * t * .8 + UP * L * (lift * t - .95 * lift * t * t * .72)
                for e in (-1, 0, 1): V.append(c + q * W * e * .5 + UP * (.06 * L * abs(e))); U.append((.75 + .24 * e, .01 + .48 * t))
            T = [f for k in range(5) for e in range(2) for f in ((k * 3 + e, k * 3 + e + 1, k * 3 + e + 4), (k * 3 + e, k * 3 + e + 4, k * 3 + e + 3))]; T = np.array(T); s.put("Leaves", np.array(V), T, ML, uv=np.array(U)[T])

    def vine(s, top, length, w=.55):
        """Day thuong xuan buong xuong: 2 tam cheo, o [0,.5]x[0,1] (day la) cua M12_Leaf."""
        R = s.R; a = R.uniform(0, 3.14); n = max(2, int(length / 1.1)); sx, sz = R.uniform(-.12, .12), R.uniform(-.12, .12)
        for q in (0, 1.57):
            r = np.array([math.cos(a + q), 0, math.sin(a + q)]); V, U = [], []
            for k in range(n + 1):
                t = k / n; c = np.asarray(top, float) - UP * length * t + np.array([sx, 0, sz]) * math.sin(t * 3 + a) * length * .25; ww = w * (1 - .55 * t)
                V += [c - r * ww / 2, c + r * ww / 2]; v = 1 - (t * length / 2.2); U += [(.01, v), (.24, v)]
            U = np.array(U); U[:, 1] = U[:, 1] - math.floor(U[:, 1].min()); T = np.array([f for k in range(n) for f in ((2 * k, 2 * k + 1, 2 * k + 3), (2 * k, 2 * k + 3, 2 * k + 2))]); s.put("Leaves", np.array(V), T, ML, uv=U[T])

    def tube(s, P, R0, mat=MR, seg=6, kind="Roots"):
        v, t = tube(P, R0, seg); uv = np.stack([(t % seg) / seg, (t // seg) * .25], -1).astype(float); m = uv[..., 0].max(1) - uv[..., 0].min(1) > .6; uv[m, :, 0] = np.where(uv[m, :, 0] < .3, uv[m, :, 0] + 1, uv[m, :, 0]); s.put(kind, v, t, mat, uv=uv)

    def crystal(s, p, up, size, mat="M12_CrystalBlue", n=7):
        """Cum tinh the luc giac: mot thoi lon, cac thoi nho toa ra."""
        R = s.R; M = rot_to(up, R.uniform(0, 6.28))
        for i in range(n):
            a = 6.283 * i / max(1, n - 1) + R.uniform(-.3, .3); k = 1.0 if i == 0 else R.uniform(.32, .72); tl = 0.06 if i == 0 else R.uniform(.35, .75); L = size * k; w = L * R.uniform(.13, .18)
            ax = np.array([math.cos(a) * tl, 1, math.sin(a) * tl]); Q = M @ rot_to(ax, R.uniform(0, 1)); o = np.asarray(p) + M @ np.array([math.cos(a) * size * .13 * (i > 0), -.08 * size, math.sin(a) * size * .13 * (i > 0)])
            V, T = [], []
            for h, rr in ((0, .8), (.66, 1.0)):
                for j in range(6): b = 1.0472 * j; V.append((math.cos(b) * w * rr, h * L, math.sin(b) * w * rr * .9))
            V.append((w * .12, L, 0))
            for j in range(6): q = (j + 1) % 6; T += [(j, j + 6, q + 6), (j, q + 6, q), (j + 6, 12, q + 6)]
            V = np.array(V) @ Q.T + o; T = np.array(T); N, _ = fnormals(V, T)
            if (N * (V[T].mean(1) - V.mean(0))).sum() < 0: T = T[:, ::-1]
            # moi mat mot mang UV rieng -> canh sac, gradient doc than
            uv = np.array([[(0, .0), (0, .66), (1, .66)], [(0, 0), (1, .66), (1, 0)], [(0, .66), (.5, 1), (1, .66)]] * 6)
            V2 = V[T].reshape(-1, 3); s.put("Crystals", V2, np.arange(len(V2)).reshape(-1, 3), mat, uv=uv)

    def tree(s, p, h, crown, lean=(0, 0), roots=6, down=0.0):
        """Cay hang cach dieu: than xoan, re bam da, tan gom 5-8 cum la."""
        R = s.R; p = np.asarray(p, float); ph = R.uniform(0, 6.28); t = np.linspace(0, 1, 9); r0 = .055 * h
        ax = np.stack([p[0] + lean[0] * t ** 1.5 + .10 * h * np.sin(t * 4 + ph) * t, p[1] + h * .62 * t, p[2] + lean[1] * t ** 1.5 + .10 * h * np.cos(t * 3.4 + ph) * t], 1); s.tube(ax, r0 * (1.25 - .75 * t), MR + "Bark", 8, "Trees"); top = ax[-1]
        for i in range(roots):
            a = ph + 6.283 * i / roots + R.uniform(-.25, .25); L = R.uniform(.16, .30) * h + down * .4; q = np.linspace(0, 1, 8); rr = np.stack([p[0] + np.cos(a + .5 * q * R.uniform(-1, 1)) * (r0 * .6 + L * q), p[1] + .16 * h * (1 - q) ** 2.2 - .05 - down * q ** 2 + .03 * h * np.sin(q * 7 + i) * (1 - q), p[2] + np.sin(a + .5 * q * R.uniform(-1, 1)) * (r0 * .6 + L * q)], 1); s.tube(rr, r0 * .62 * (1 - .82 * q), MR + "Bark", 6, "Trees")
        n = R.randint(8, 10)
        for i in range(n):
            a = ph + 2.4 * i; d = crown * (.10 + .72 * (i / n) ** .6); c = top + [math.cos(a) * d, crown * (.62 - .80 * (i / n) ** 1.5 + R.uniform(-.1, .1)), math.sin(a) * d]; q = np.linspace(0, 1, 5)[:, None]; b = ax[6]
            s.tube(b * (1 - q) + c * q + UP * (-.12 * crown) * np.sin(q * 3.14), r0 * .34 * (1 - .75 * q[:, 0]), MR + "Bark", 5, "Trees"); s.clump(c, crown * R.uniform(.34, .46))

    def clump(s, c, r, cards=15):
        """Cum la: cac tam la huong ra ngoai tren mat cau det."""
        R = s.R
        for i in range(cards):
            y = 1 - 2 * (i + .5) / cards; a = i * 2.39996 + R.uniform(-.2, .2); q = math.sqrt(1 - y * y); n = np.array([math.cos(a) * q, y * .8, math.sin(a) * q]); n /= np.linalg.norm(n)
            if y < -.75: continue
            o = np.asarray(c) + n * r * [1, .85, 1] * R.uniform(.6, .95); nn = n * .7 + np.array([0, .55, 0]); nn /= np.linalg.norm(nn); M = rot_to(nn, R.uniform(0, 6.28)); w = r * R.uniform(.95, 1.3)
            P = o + np.array([(-.5, 0, -.5), (.5, 0, -.5), (.5, 0, .5), (-.5, 0, .5)]) * w @ M.T; P[[0, 2]] -= nn * w * .12; s.put("Leaves", P, np.array([(0, 2, 1), (0, 3, 2)]), ML, uv=np.array([(.5, .5), (1, .5), (1, 1), (.5, 1)])[np.array([(0, 2, 1), (0, 3, 2)])])

    # ---------------- rai
    def pick(s, mask, n, gap, tries=20000):
        R = s.R; mask = mask & ~s.novg(s.C) if hasattr(s, "novg") else mask; idx = np.nonzero(mask)[0]
        if not len(idx): return []
        w = s.AR[idx] / s.AR[idx].sum(); order = np.random.default_rng(R.randrange(1 << 30)).choice(idx, min(tries, len(idx)), replace=False, p=w); out = []; P = np.zeros((0, 3))
        for i in order:
            if len(out) >= n: break
            if len(P) and (((P - s.C[i]) ** 2).sum(1) < gap * gap).any(): continue
            out.append(i); P = np.vstack([P, s.C[i]])
        return out

    def stalactites(s, n, gap=.55, big=1.0, low=4.6, crystal=0):
        R = s.R; dn = (s.N[:, 1] < -.5) & (s.HF > low); cl = noise(s.C[:, 0], s.C[:, 1] * .2, s.C[:, 2], .30, 91); k = 0
        for i in s.pick(dn & (cl > -.15), n, gap):
            c = s.C[i]; L = R.choice([.6, .9, 1.3, 1.9, 2.8, 3.8]) * R.uniform(.8, 1.2) * big; L = min(L, (s.HF[i] - 3.4) * .62)
            if L < .35: continue
            wd = (.75 + .62 * L) * R.uniform(.85, 1.35); tp = s.SL[R.randrange(8)]; loc = tp[0] * [wd, L, wd]; P = loc @ rotY(R.uniform(0, 6.28)).T + c + [0, .16, 0]; s.put("Stalactites", P, tp[1], MF if s.fl[i] or R.random() < .4 else MK, uv=boxuv(loc, tp[1], 1.8, off=(R.random(), R.random()))); k += 1
        say("stalactites", k, s.tris("Stalactites"))

    def stalagmite(s, x, y, z, h, w=None):
        R = s.R; tp = s.SL[R.randrange(8)]; w = w or R.uniform(.9, 1.4) * (.5 + .5 * h); loc = tp[0] * [w, h, w]; s.put("Stalactites", loc * [1, -1, -1] + [x, y - .1, z], tp[1], MF, uv=boxuv(loc, tp[1], 1.8, off=(R.random(), 0)))

    def wall_ferns(s, n, lo=.8, hi=9):
        R = s.R; m = (np.abs(s.N[:, 1]) < .75) & (s.HF > lo) & (s.HF < hi) & (noise(*s.C.T, .4, 101) > .0)
        for i in s.pick(m, n, .9): s.fern(s.C[i] + s.N[i] * .02, R.uniform(.5, 1.1), math.atan2(s.N[i, 2], s.N[i, 0]))
        m = (s.N[:, 1] > .55) & (s.HF > lo)
        for i in s.pick(m, n, 1.0):
            q = R.random()
            if q < .55: s.fern(s.C[i], R.uniform(.6, 1.3))
            elif q < .75: s.broadleaf(s.C[i], R.uniform(.6, 1.1))
            else: s.grass(s.C[i], R.uniform(.5, .9), R.uniform(.35, .6))

    def hang_vines(s, n, lo=4.2, length=(1.4, 4.5), mask=None):
        R = s.R; m = (s.HF > lo) & (s.N[:, 1] < .2)
        if mask is not None: m &= mask
        for i in s.pick(m, n, 1.1):
            c = s.C[i] + s.N[i] * .12
            for _ in range(R.randint(1, 3)): s.vine(c + [R.uniform(-.5, .5), .1, R.uniform(-.5, .5)], min(R.uniform(*length), s.HF[i] - 2.9), R.uniform(.35, .7))

    def wall_roots(s, n, lo=3.4, hi=11, length=(3, 8), r0=(.05, .13), mask=None):
        R = s.R; m = (np.abs(s.N[:, 1]) < .8) & (s.HF > lo) & (s.HF < hi)
        if mask is not None: m &= mask
        for i in s.pick(m, n, 2.4):
            for _ in range(R.randint(2, 4)): s.root(s.C[i] + [R.uniform(-.3, .3), 0, R.uniform(-.3, .3)], R.uniform(*length), R.uniform(*r0))

    def root(s, p, length, r0, depth=0):
        R = s.R; P = [np.array(p, float)]; d = np.array([R.uniform(-.4, .4), -1, R.uniform(-.4, .4)]); st = .28; n = int(length / st)
        for k in range(n):
            d = d * .75 + np.array([R.gauss(0, .30), -.42, R.gauss(0, .30)]) * .6; d /= np.linalg.norm(d); q = (P[-1] + d * st)[None]
            for _ in range(3): q = q + s.grad(q) * np.clip(s.f(q) + .06, -.2, .2)[:, None]
            q = q[0]
            if q[1] < s.floor_at(q[None])[0] + .03: break
            P.append(q)
            if depth < 2 and R.random() < .13: s.root(q, length * R.uniform(.3, .6) * (1 - k / n), r0 * (1 - k / n) * .7, depth + 1)
        if len(P) > 3: s.tube(P, r0 * (1 - np.linspace(0, 1, len(P)) ** 1.4 * .85))

    def swags(s, n, lo=5, span=(2, 7)):
        """Day leo vong duoi vom."""
        R = s.R; dn = np.nonzero((s.HF > lo) & (s.N[:, 1] < .1))[0]; k = 0
        for _ in range(n * 120):
            if k >= n or not len(dn): break
            a, b = s.C[R.choice(dn)], s.C[R.choice(dn)]; d = np.linalg.norm(a - b)
            if not span[0] < d < span[1]: continue
            t = np.linspace(0, 1, 13)[:, None]; P = a * (1 - t) + b * t - UP * d * R.uniform(.5, 1.3) * t * (1 - t)
            if (s.f(P[2:-2]) > -.1).any() or (P[:, 1] - s.floor_at(P) < 4.0).any(): continue
            s.tube(P, np.full(13, R.uniform(.025, .06)), seg=5); k += 1
            for j in (3, 5, 7, 9):
                if R.random() < .6: s.vine(P[j], R.uniform(.5, 1.4), .4)

    # ---------------- phien lat
    def slab(s, poly, y, t=.16, gap=.03, mat=MS, uvtile=1.6, h=.0):
        R = s.R; q = inset(poly, gap * R.uniform(.6, 1.6))
        if len(q) < 3 or area(q) < .035: return
        b = inset(q, .03)
        if len(b) < 3: return
        c = centroid(q); tx, tz = R.uniform(-.012, .012), R.uniform(-.012, .012); dy = R.uniform(-.018, .012) + h; n = len(q); f = lambda p, o: (p[0], y + dy + o + (p[0] - c[0]) * tx + (p[1] - c[1]) * tz, p[1])
        m = len(b); V = [f(p, 0) for p in b] + [f(p, -.028) for p in q] + [(p[0], y - t, p[1]) for p in q]; T = [(0, i + 1, i) for i in range(1, m - 1)]
        # noi vien tren <-> canh vat (so dinh co the khac nhau sau inset)
        bi = [min(range(m), key=lambda j: (b[j][0] - p[0]) ** 2 + (b[j][1] - p[1]) ** 2) for p in q]
        for i in range(n):
            j = (i + 1) % n; T += [(m + i, m + j, m + n + j), (m + i, m + n + j, m + n + i), (bi[i], m + j, m + i)]
            if bi[i] != bi[j]: T.append((bi[i], bi[j], m + j))
        V = np.array(V); T = np.array(T); N, _ = fnormals(V, T); cc = V[T].mean(1) - [c[0], y - .05, c[1]]; bad = (N * cc).sum(1) < 0; T[bad] = T[bad][:, ::-1]
        a = R.uniform(0, 6.28); ca, sa = math.cos(a), math.sin(a); s.put("Floor", V, T, mat, uv=boxuv(V, T, uvtile) @ np.array([[ca, sa], [-sa, ca]]) + [R.random(), R.random()])

    def finish(s, extra=None):
        tot = 0
        for i, n in enumerate(s.rooms):
            c = {k: s.A[k][i].tris for k in KINDS if s.A[k][i].tris}; tot += sum(c.values()); say(n, sum(c.values()), c); export(f"E_{n}", [s.A[k][i].object() for k in KINDS])
        say("DONE total tris", tot)
