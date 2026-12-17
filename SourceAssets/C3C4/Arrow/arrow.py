# -*- coding: utf-8 -*-
"""ArrowSlab_C3_* / ArrowSlab_C4_*: phien da 1 x 0,12 x 1 m khac mui ten chi duong.
Toa do Unity: x phai, y len, z = huong mui ten. Goc o muc san: mat tren +0,025, day -0,095.
Ranh khac lom that (3,5 cm, net phu 2,4 cm). Slot: 0 da, 1 day ranh phat sang, 2 reu."""
import sys, os
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE + "/../Folk", HERE + "/../Rework"]
from enemy_lib import *
from lib_cave import noise, cells, ss, make_object, decimate, moss_tpl, fnormals
import random
HERE = os.path.dirname(os.path.abspath(__file__))   # enemy_lib ghi de HERE
OUT = ROOT + "/Assets/_Project/Art/Chapter03_04/Arrow"; QA2 = ROOT + "/docs/qa/c34_arrow_passage"
for d in (OUT + "/Models", OUT + "/Textures", QA2): os.makedirs(d, exist_ok=True)
pi = math.pi; S = 1024; TOP, BOT = .025, -.095
bpy.ops.wm.read_factory_settings(use_empty=True)
X, Y = np.meshgrid((np.arange(S) + .5) / S - .5, (np.arange(S) + .5) / S - .5)


def seg(x, y, a, b):
    dx, dy = b[0] - a[0], b[1] - a[1]; t = np.clip(((x - a[0]) * dx + (y - a[1]) * dy) / max(dx * dx + dy * dy, 1e-12), 0, 1); return np.hypot(x - a[0] - dx * t, y - a[1] - dy * t)
def line(x, y, P): return np.min([seg(x, y, a, b) for a, b in zip(P[:-1], P[1:])], 0)
def n2(f, s): return noise(X, Y, np.zeros_like(X) + s * .37, f, int(s))
def sm(d, e): return ss(e, -e, d)


def blur(a, r):
    for ax in (0, 1):
        b = np.pad(a, [(r, r) if i == ax else (0, 0) for i in (0, 1)], mode='edge'); c = np.cumsum(np.insert(b, 0, 0, ax), ax); k = 2 * r + 1
        a = (c.take(range(k, c.shape[ax]), ax) - c.take(range(0, c.shape[ax] - k), ax)) / k
    return a


# ------------------------------------------------------------- hoa van: (duong, nua be rong, do sau)
A, B, C = (.0165, .035), (.0115, .026), (.0090, .022)
def close(P): return P + [P[0]]
def mv(P, dx=0, dy=0, s=1, fx=1, rot=0): c, n = math.cos(rot), math.sin(rot); return [(dx + s * (fx * x * c - y * n), dy + s * (fx * x * n + y * c)) for x, y in P]
def spiral(cx, cy, r, turns, a0, sg=1, n=26): return [(cx + r * (1 - .86 * t) * math.cos(a0 + sg * turns * 2 * pi * t), cy + r * (1 - .86 * t) * math.sin(a0 + sg * turns * 2 * pi * t)) for t in np.linspace(0, 1, n)]
def chev(cx, cy, w, h, rot=0): return mv([(-w, -h), (0, 0), (w, -h)], cx, cy, rot=rot)
def wav(x0, x1, y, a, k, ph=0, n=33): return [(x, y + a * math.sin(ph + k * 2 * pi * (x - x0) / (x1 - x0))) for x in np.linspace(x0, x1, n)]
KEY = [[(0, 1), (0, 0), (1, 0)], [(.30, .95), (.30, .30), (.95, .30), (.95, .66), (.62, .66)]]      # goc hoi van


def c3_straight():
    L = [(close([(-.085, -.37), (-.085, .04), (-.215, .04), (0, .385), (.215, .04), (.085, .04), (.085, -.37), (0, -.305)]), A), ([(-.125, .092), (0, .290), (.125, .092)], B), ([(-.060, .092), (0, .185), (.060, .092)], B)]
    return L + [(chev(0, y, .046, .040), B) for y in (-.215, -.135, -.055, .025)]


def c3_turn():
    L = [(close([(-.235, -.39), (-.235, .215), (.085, .215), (.085, .335), (.405, .130), (.085, -.075), (.085, .045), (-.065, .045), (-.065, -.39), (-.150, -.325)]), A), ([(.135, .245), (.318, .130), (.135, .015)], B), ([(.135, .185), (.220, .130), (.135, .075)], B)]
    L += [(chev(-.150, y, .046, .040), B) for y in (-.235, -.155, -.075)] + [(chev(x, .130, .046, .040, -pi / 2), B) for x in (.000, .075)] + [([(-.190, .015), (-.190, .170), (-.060, .170)], B), ([(-.145, .050), (-.145, .128), (-.065, .128)], C)]
    for sx, sy in ((-1, 1), (1, 1), (1, -1), (-1, -1)): L += [([(sx * (.445 - .115 * a), sy * (.445 - .115 * b)) for a, b in P], C) for P in KEY if not (sx < 0 and sy < 0 and P is KEY[1])]
    return L


def mountains(s=1.0, y=0.0):
    L = []
    for y0, k in ((-.365, 1.0), (-.125, .90), (.105, .78)):
        f = lambda P: [(p[0] * k * s, (y0 + p[1] * k) * s + y) for p in P]
        L += [(f([(-.150, .052), (-.178, .012), (-.275, .012), (0, .232), (.275, .012), (.178, .012), (.150, .052)]), A), (f([(-.098, .046), (0, .128), (.098, .046)]), B)]
    return L


def head4(y=0): return [([(-.070, .020), (-.225, .020), (0, .390), (.225, .020), (.070, .020)], A), ([(-.140, .070), (0, .300), (.140, .070)], B)]


def c4_straight():
    L = head4() + [(spiral(0, .125, .060, 1.35, -pi / 2), C)]
    for i, x in enumerate((-.105, -.035, .035, .105)): e = -.355 + .045 * abs(i - 1.5); L.append(([(x * (1 - .25 * ss(-.1, .05, y)) + .020 * math.sin((y + .36) * 17), y) for y in np.linspace(e, .045 if i in (1, 2) else -.020, 24)], B))
    return L + [(spiral(-.175, -.300, .058, 1.3, 0, 1), C), (spiral(.185, -.215, .058, 1.3, pi, -1), C), (spiral(0, -.415, .045, 1.2, pi / 2, 1), C)]


def c4_turn():
    L = [([(.060, .235), (.060, .365), (.415, .110), (.060, -.145), (.060, -.015)], A), ([(.115, .265), (.325, .110), (.115, -.045)], B), (spiral(.165, .110, .060, 1.35, pi), C)]
    for i, (r, w) in enumerate(((.265, B), (.338, B), (.411, B), (.484, A))): L.append(([(.060 - r * .80 * math.cos(t) + .010 * math.sin(t * 7 + i), -.385 + (r + .085) * math.sin(t)) for t in np.linspace(.06 + .05 * (3 - i), pi / 2, 26)], w))
    return L + [(spiral(-.245, .285, .070, 1.4, -.6, 1), C), (spiral(.085, -.275, .075, 1.4, pi * .9, -1), C), (spiral(-.060, .345, .048, 1.2, pi, 1), C)]


def c4_raft():
    L = [(close([(-.080, -.135), (-.080, .085), (-.205, .085), (0, .400), (.205, .085), (.080, .085), (.080, -.135)]), A), (close([(0, .300), (.050, .205), (0, .110), (-.050, .205)]), B), (close([(0, .235), (.016, .205), (0, .175), (-.016, .205)]), C)]
    L += [(chev(0, y, .040, .036), C) for y in (.060, .005, -.050)] + [(spiral(0, -.105, .022, .9, 0, 1, 14), C)]
    for s in (-1, 1): L += [([(0, -.205), (s * .18, -.192), (s * .285, -.140), (s * .315, -.030), (s * .400, -.030), (s * .400, .020), (s * .355, .020)], A), ([(s * .115, -.135), (s * .225, -.120), (s * .262, -.060)], B), (spiral(s * .165, -.060, .040, 1.1, pi / 2, s, 18), C)]
    return L + [(wav(-.37, .37, -.275, .020, 3, pi / 2), B), (wav(-.33, .33, -.345, .020, 3, pi / 2), B), (wav(-.24, .24, -.412, .018, 2, pi / 2), C)]


GLY = [[[(-1, -1), (-1, 1), (.4, 1)], [(-.2, .2), (1, .2), (1, -1), (-.2, -1)]], [[(0, -1), (0, 1)], [(-1, .5), (1, .5)], [(-1, -.2), (1, -.2)]], [[(-1, 1), (1, 1), (1, 0), (-1, 0), (-1, -1), (1, -1)]], [[(-1, -1), (0, .9), (1, -1)], [(-.2, -.6), (.2, -.6)]],
       [[(-1, 1), (-1, -1), (1, -1), (1, 1)], [(0, .3), (0, 1)]], [[(-1, 0), (0, 1), (1, 0), (0, -1), (-1, 0)]], [[(-1, 1), (1, 1)], [(0, 1), (0, -1), (1, -1)]], [[(-1, .6), (0, 1), (1, .6)], [(-1, -.2), (0, .2), (1, -.2)], [(-1, -1), (0, -.6), (1, -1)]]]


def c4_reveal():
    L = [([(-.075, -.200), (-.075, .060), (-.205, .060), (0, .395), (.205, .060), (.075, .060), (.075, -.200)], A), ([(-.125, .108), (0, .305), (.125, .108)], B), (close([(0, .215), (.038, .145), (0, .075), (-.038, .145)]), B)]
    for s in (-1, 1): L += [([(s * .075, -.200)] + spiral(s * .135, -.215, .062, 1.3, pi if s > 0 else 0, s), A), ([(s * .030, .020), (s * .030, -.175)], C), (spiral(s * .052, -.315, .042, 1.1, pi / 2, -s, 18), C)]
    L += [(close([(0, -.335), (.034, -.395), (0, -.455), (-.034, -.395)]), B), (spiral(0, -.235, .034, 1.1, 0, 1, 18), C)]
    for k, G in enumerate(GLY): L += [([(p[0] * .040 + (-.385 if k < 4 else .385), p[1] * .052 + .345 - .225 * (k % 4)) for p in P], C) for P in G]
    return L


KINDS = {"ArrowSlab_C3_Straight": (c3_straight, 3), "ArrowSlab_C3_Turn90": (c3_turn, 3), "ArrowSlab_C3_StepHint": (mountains, 3), "ArrowSlab_C3_Subtle": (lambda: mountains(.80, -.015), 3),
         "ArrowSlab_C4_Straight": (c4_straight, 4), "ArrowSlab_C4_Turn": (c4_turn, 4), "ArrowSlab_C4_RaftHint": (c4_raft, 4), "ArrowSlab_C4_LanternReveal": (c4_reveal, 4)}


# ------------------------------------------------------------- mat da
def outline(sd):
    """bien da sut goc: khoang cach vao trong (m), am = ngoai phien"""
    r = random.Random(sd); w = lambda t, s: .012 * noise(t, t * 0 + s, t * 0, 3.2, sd + 3) + .007 * noise(t, t * 0 + s, t * 0, 9, sd + 4)
    e = np.minimum(np.minimum(.494 + w(Y, 1) - .012 - X, .494 + w(Y, 2) - .012 + X), np.minimum(.494 + w(X, 3) - .012 - Y, .494 + w(X, 4) - .012 + Y))
    for sx in (-1, 1):
        for sy in (-1, 1): a = r.uniform(.6, 1.0); c = r.uniform(.035, .095); n = math.hypot(1, a); e = np.minimum(e, ((.5 - sx * X) + a * (.5 - sy * Y)) / n - c + .012 * n2(9, sd + 6))
    return e


def surface(name, L, ch, sd):
    sub = name.endswith("Subtle"); e = outline(sd); d = np.full_like(X, 9.); cut = np.zeros_like(X); rag = .0030 * n2(26, sd + 8) + .0022 * n2(60, sd + 9)
    for P, (w, dep) in L: q = line(X, Y, P) - w; d = np.minimum(d, q); cut = np.maximum(cut, dep * sm(q + rag + .0015, .0032))
    st = .0050 * n2(2.6, sd) + .0034 * n2(7, sd + 1) + (.0018 if ch == 3 else .0008) * n2(20, sd + 2) + (.0010 if ch == 3 else .0003) * n2(55, sd + 5) + (.0005 * n2(140, sd + 6) if ch == 3 else 0)
    c1, c2, v = cells(X, Y, X * 0 + sd, 2.3, sd); crack = np.clip(1 - (c2 - c1) / .030, 0, 1) * (n2(1.9, sd + 7) > -.12)
    h = np.minimum(st - .012 * crack * ss(-.006, .010, d) + (v - .5) * .006, .004)
    chip = np.clip(-n2(8, sd + 11) - .25, 0, 1) * ss(.10, .02, e); h -= .030 * ss(.030 + .035 * chip, 0, e) ** 1.4 + .018 * chip
    if sub: f = np.maximum(np.abs(X), np.abs(Y)) + .006 * n2(6, sd + 12); h -= .014 * sm(f - .375, .006); h += .0 * h
    h -= cut * (.80 if sub else 1)
    # reu: khe nut, bon goc, mep; khong lap day ranh
    corner = ss(.80, .97, np.abs(X) + np.abs(Y)); ms = corner * .85 + .45 * crack + .42 * ss(.12, .0, e) + (.34 if sub else 0) + (.06 if ch == 4 else 0)
    n = n2(4.2, sd + 14) + .55 * n2(14, sd + 15) + .25 * n2(40, sd + 16); m = ss(.10, .34, n - 1.0 + 1.35 * ms) * ss(.004, .022, d); h += .006 * m * (1 + n2(60, 44))
    px = 1 / S; cav = np.clip((h - blur(h, 18)) / .010, -1, 1); cv2 = np.clip((h - blur(h, 60)) / .030, -1, 1); k = 1 + .75 * np.clip(cav, -.8, .9) + .45 * cv2; k *= 1 + .24 * n2(3.1, sd + 20) + .16 * n2(12, sd + 21) + .17 * n2(45, sd + 22) + .12 * n2(130, sd + 23)
    base = lin("#4A4A42") if ch == 3 else lin("#3F4B4E"); col = base * 1.55 * np.clip(k, .22, 2.2)[..., None]; warm = np.clip(n2(2.2, sd + 30), 0, 1)[..., None]; col = col * (1 - .3 * warm) + (lin("#7A6A50") if ch == 3 else lin("#4D6663")) * .9 * np.clip(k, .3, 1.8)[..., None] * .3 * warm
    sed = sm(d + .004, .006)[..., None] * .55; col = col * (1 - sed) + (lin("#5A4228") if ch == 3 else lin("#24474A")) * sed      # lop bun lang trong ranh
    q = np.clip(.45 + .6 * n2(26, 50) + .5 * cav, 0, 1)[..., None]; M = lin("#2E532C") * (1 - q) + lin("#5F7A35") * q; col = col * (1 - m[..., None]) + M * m[..., None]
    smooth = (.20 if ch == 3 else .76) + (.04 if ch == 3 else .05) * n2(5, sd + 33); smooth = smooth * (1 - m) + (.08 if ch == 3 else .30) * m
    glow = (np.exp(-np.clip(d, 0, 1) / .016) * (.06 if sub else .34))[..., None] * ss(-.006, .002, d)[..., None] * (lin("#F28C28") if ch == 3 else lin("#3CE3E6")) * (1 - .7 * m[..., None])
    gy, gx = np.gradient(h, px, px); N = np.stack([-gx, -gy, np.ones_like(gx)], -1); N = N / np.linalg.norm(N, axis=-1, keepdims=True) * .5 + .5
    t = OUT + "/Textures/T_" + name; save(srgb(col), t + "_D.png"); save(N, t + "_N.png"); save(np.concatenate([np.zeros((S, S, 3)), np.clip(smooth, 0, 1)[..., None]], 2), t + "_M.png", True); save(srgb(glow), t + "_E.png"); return h, e, cut


def samp(a, x, y): i = np.clip(((y + .5) * S).astype(int), 0, S - 1); j = np.clip(((x + .5) * S).astype(int), 0, S - 1); return a[i, j]


def ribbon(P, w):
    P = np.array(P, float); cl = np.linalg.norm(P[0] - P[-1]) < 1e-6; n = len(P); L, R = [], []
    for i in range(n):
        a = P[i] - P[i - 1] if i else (P[0] - P[-2] if cl else P[1] - P[0]); b = P[i + 1] - P[i] if i < n - 1 else (P[1] - P[0] if cl else P[-1] - P[-2]); a, b = a / max(np.linalg.norm(a), 1e-9), b / max(np.linalg.norm(b), 1e-9)
        t = a + b; t = t / max(np.linalg.norm(t), 1e-6); m = np.array([-t[1], t[0]]); k = w / max(abs(m @ np.array([-a[1], a[0]])), .42); L.append(P[i] + m * k); R.append(P[i] - m * k)
    T = []
    for i in range(n - 1): T += [(i, n + i, n + i + 1), (i, n + i + 1, i + 1)]
    return np.array(L + R), np.array(T)


def up(V, T): N, _ = fnormals(V, T); return np.where((N[:, 1] < 0)[:, None], T[:, ::-1], T)


def mesh(name, L, h, e, sd, lod, scale_y):
    """lod 0: luoi lay do cao that; lod 1: mat phang + net sang"""
    n = 211 if lod == 0 else 25; g = np.linspace(-.497, .497, n); U, V_ = np.meshgrid(g, g); ee = samp(e, U, V_); hb = samp(blur(h, 1 if lod == 0 else 14), U, V_)
    if lod: hb = np.maximum(hb, -.012 if n else 0)
    # keo diem ngoai bien ve sat bien
    k = np.where(ee < 0, ee, 0); r = np.maximum(np.hypot(U, V_), 1e-6); U2, V2 = U + U / r * k * 1.15, V_ + V_ / r * k * 1.15; hb = np.where(ee <= .002, np.minimum(hb, -.026), hb)
    P = np.stack([U2.ravel(), TOP + hb.ravel(), V2.ravel()], 1); ii = np.arange(n * n).reshape(n, n); a, b, c, d = ii[:-1, :-1].ravel(), ii[:-1, 1:].ravel(), ii[1:, 1:].ravel(), ii[1:, :-1].ravel(); T = np.concatenate([np.stack([a, c, b], 1), np.stack([a, d, c], 1)])
    rim = np.concatenate([ii[0, :-1], ii[:-1, -1], ii[-1, :0:-1], ii[:0:-1, 0]]); R = P[rim].copy()
    if lod == 0: P, T = decimate(P, T, .058)
    T = up(P, T); Vs, Ts, Us, Ns, Ms = [P], [T], [np.stack([P[:, 0] + .5, P[:, 2] + .5], 1)], [np.tile([0, 1., 0], (len(P), 1))], [np.zeros(len(T), int)]; off = len(P)
    R = R[::(6 if lod == 0 else 4)]; m = len(R); R[:, 1] = np.minimum(R[:, 1], TOP - .020); lowr = R * [1.004, 0, 1.004] + [0, BOT, 0]; W = np.concatenate([R + [0, .004, 0], lowr]); j = np.arange(m); w = np.concatenate([np.stack([j, j + m, (j + 1) % m + m], 1), np.stack([j, (j + 1) % m + m, (j + 1) % m], 1)]); N, _ = fnormals(W, w)
    if (N * W[w].mean(1) * [1, 0, 1]).sum() < 0: w = w[:, ::-1]
    nn = W * [1, 0, 1]; nn /= np.linalg.norm(nn, axis=1, keepdims=True); uv = np.stack([W[:, 0], W[:, 2]], 1); uv[m:] *= .90; uv = uv * .985 + .5
    Vs.append(W); Ts.append(w + off); Us.append(uv); Ns.append(nn); Ms.append(np.zeros(len(w), int)); off += len(W)
    for Q, (hw, dep) in L:
        v, t = ribbon(Q, hw * (1.02 if lod == 0 else 1)); dep *= scale_y; y = TOP - dep + .0035 + np.array(samp(blur(h, 3), v[:, 0], v[:, 1])) * 0 if lod == 0 else np.full(len(v), TOP + .002)
        if lod == 0: y = TOP - dep + np.full(len(v), .0055)
        q = np.stack([v[:, 0], y, v[:, 1]], 1); t = up(q, t); Vs.append(q); Ts.append(t + off); Us.append(v * 2.0 + .5); Ns.append(np.tile([0, 1., 0], (len(q), 1))); Ms.append(np.ones(len(t), int)); off += len(q)
    if lod == 0:
        rr = random.Random(sd)
        for sx in (-1, 1):
            for sy in (-1, 1):
                for _ in range(rr.randint(1, 3)):
                    mv_, mt = moss_tpl(rr.randrange(40), 15, 4); rad = rr.uniform(.040, .085); s = rr.uniform(0, .16); along = rr.random() < .5; x, z = sx * (.455 - (s if along else 0)), sy * (.455 - (0 if along else s)); q = mv_ * [rad, rr.uniform(.012, .022), rad] + [x, TOP - .022, z]
                    from lib_cave import vnormals
                    Vs.append(q); Ts.append(mt + off); Us.append(np.stack([q[:, 0], q[:, 2]], 1) / 1.3 + rr.random()); Ns.append(vnormals(q, mt)); Ms.append(np.full(len(mt), 2)); off += len(q)
    V, T, UV, N, M = [np.concatenate(q) for q in (Vs, Ts, Us, Ns, Ms)]; order = np.argsort(M, kind="stable"); return V, T[order], UV, N, M[order]


def obj(name, D, mats, mirror=False):
    V, T, UV, N, M = D
    if mirror: V, N, T = V * [-1, 1, 1], N * [-1, 1, 1], T[:, ::-1]
    o = make_object(name, V, T, UV[T], M, mats); nb = np.stack([-N[:, 0], -N[:, 2], N[:, 1]], 1)
    o.data.normals_split_custom_set_from_vertices(nb.tolist()); return o


def export_static(fname, obs):
    bpy.ops.object.select_all(action='DESELECT'); [o.select_set(True) for o in obs]; bpy.context.view_layer.objects.active = obs[0]
    bpy.ops.export_scene.fbx(filepath=f"{OUT}/Models/{fname}.fbx", use_selection=True, axis_forward='-Z', axis_up='Y', apply_unit_scale=True, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, object_types={'MESH'}, mesh_smooth_type='OFF', add_leaf_bones=False, bake_anim=False)
    print("[EXPORT]", fname, [(o.name, len(o.data.polygons), [round(v, 3) for v in o.dimensions]) for o in obs], flush=True)


def simple(name, hexc, e): m = bpy.data.materials.get(name) or bpy.data.materials.new(name); m.use_nodes = True; p = next(n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED'); p.inputs["Base Color"].default_value = p.inputs["Emission Color"].default_value = (*lin(hexc), 1); p.inputs["Emission Strength"].default_value = e


# anh nhieu cho day ranh: lop tram tich lam anh sang khong deu
q = np.clip(.80 + .30 * noise(X, Y, X * 0, 8, 70) + .22 * noise(X, Y, X * 0, 24, 71), .35, 1)[::4, ::4]; save(np.repeat(q[..., None], 3, 2), OUT + "/Textures/T_Arrow_Sediment.png")
simple("M_Arrow_Glow_C3", "#F28C28", 1.5); simple("M_Arrow_Glow_C3_Subtle", "#5B4630", .12); simple("M_Arrow_Glow_C4", "#3CE3E6", 1.4); simple("M_Arrow_Glow_C4_Reveal", "#3CE3E6", 2.0); simple("M34R_Moss", "#3E6230", 0)
show = []
for i, (name, (fn, ch)) in enumerate(KINDS.items()):
    L = fn(); sd = 100 + i * 17; h, e, cut = surface(name, L, ch, sd); sy = .80 if name.endswith("Subtle") else 1; mats = ["M_" + name, "M_Arrow_Glow_C%d%s" % (ch, "_Subtle" if name.endswith("Subtle") else "_Reveal" if name.endswith("Reveal") else ""), "M34R_Moss"]
    if name.endswith("Subtle"): L = [(P, (w, d + .012)) for P, (w, d) in L]
    tex = OUT + "/Textures/T_" + name; pbr("M_" + name, tex, emit=1.0); D0, D1 = mesh(name, L, h, e, sd, 0, sy), mesh(name, L, h, e, sd, 1, sy); a, b = obj(name + "_LOD0", D0, mats), obj(name + "_LOD1", D1, mats[:2]); export_static(name, [a, b]); b.hide_render = True
    if "Turn" in name: c, d = obj(name + "_L_LOD0", D0, mats, True), obj(name + "_L_LOD1", D1, mats[:2], True); export_static(name + "_L", [c, d]); c.hide_render = d.hide_render = True
    col, row = i % 4, i // 4; a.location = (col * 1.3, -row * 1.45, 0); a.rotation_euler = (0, 0, pi); show.append(a)      # mui ten huong len trong anh chup tu tren
bpy.ops.wm.save_as_mainfile(filepath=HERE + "/ArrowSlabs.blend")
studio((1800, 1000), 32, .55, 2.6); bpy.ops.mesh.primitive_plane_add(size=40, location=(2, -.7, -.03)); fl = bpy.context.object; gm = bpy.data.materials.new("g"); gm.use_nodes = True; next(n for n in gm.node_tree.nodes if n.type == 'BSDF_PRINCIPLED').inputs['Base Color'].default_value = (.16, .15, .12, 1); fl.data.materials.append(gm)
shot(QA2 + "/blender_tren.png", (1.95, -.72, 0), (0, -.001, 1), 5.4); shot(QA2 + "/blender_nghieng.png", (1.95, -.72, 0), (.35, -1, .85), 5.4)
