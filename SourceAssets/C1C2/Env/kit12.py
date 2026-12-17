# -*- coding: utf-8 -*-
"""Thu vien dung kien truc + dao cu C1/C2 (toa do Unity, mat truoc = -z, goc o chan). Xuat LOD0 + LOD1 50%."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from base12 import *
MT, MB, MP, MG, MWD, MWR, MTI = "M12_Trim", "M12_Bronze", "M12_Patina", "M12_Gold", "M12_Wood", "M12_WoodRed", "M12_Tile"


def I3(): return np.eye(3)
def euler(x=0, y=0, z=0):
    x, y, z = [math.radians(v) for v in (x, y, z)]; cx, sx, cz, sz = math.cos(x), math.sin(x), math.cos(z), math.sin(z)
    return rotY(y) @ np.array([[1, 0, 0], [0, cx, -sx], [0, sx, cx]]) @ np.array([[cz, -sz, 0], [sz, cz, 0], [0, 0, 1]])


class Prop:
    def __init__(s, name, seed=1): s.name, s.acc, s.R, s.st = name, Acc(name), random.Random(seed), [(np.eye(3), np.zeros(3))]
    # ngan xep bien doi
    def push(s, o=(0, 0, 0), M=None): A, b = s.st[-1]; M = np.eye(3) if M is None else M; s.st.append((A @ M, A @ np.asarray(o, float) + b)); return s
    def pop(s): s.st.pop()
    def raw(s, V, T, mat, uv=None, tile=1.6, off=None):
        V = np.asarray(V, float); T = np.asarray(T, int)
        if uv is None: uv = boxuv(V, T, tile, off=off or (s.R.random(), s.R.random()))
        A, b = s.st[-1]; s.acc.add(V @ A.T + b, T if np.linalg.det(A) > 0 else T[:, ::-1], mat, uv=uv)

    def solid(s, pts, mat, bevel=.03, tile=1.6): V, T = hull(pts, bevel); s.raw(V, T, mat, tile=tile)
    def box(s, c, d, mat=MS, bevel=.04, M=None, tile=1.6, wear=0.0):
        c, h = np.asarray(c, float), np.asarray(d, float) / 2; P = np.array([(x, y, z) for x in (-1, 1) for y in (-1, 1) for z in (-1, 1)]) * h
        if wear: P = P + np.array([[s.R.uniform(-wear, wear) for _ in range(3)] for _ in range(8)])
        if M is not None: P = P @ np.asarray(M).T
        s.solid((P + c).tolist(), mat, min(bevel, min(d) * .3), tile)

    def band(s, c, d, row, M=None, mat=MT, sides=(0, 1, 2, 3), rep=None):
        """Hop co 4 mat ben an theo dai hoa van `row` (0 hoi van, 1 S cuon, 2 rang cua, 3 tron) cua trim."""
        c, h = np.asarray(c, float), np.asarray(d, float) / 2; M = np.eye(3) if M is None else np.asarray(M)
        for k in range(4):
            a = k * math.pi / 2; n = np.array([-math.sin(a), 0, -math.cos(a)]); r = np.array([math.cos(a), 0, -math.sin(a)]); w = h[0] if k % 2 == 0 else h[2]; q = h[2] if k % 2 == 0 else h[0]; P = np.array([n * q - r * w - UP * h[1], n * q + r * w - UP * h[1], n * q + r * w + UP * h[1], n * q - r * w + UP * h[1]]) @ M.T + c
            rr = row if k in sides else 3; u = max(1, round(2 * w / (2 * h[1]))) * .25 if rep is None else rep * .25; v1 = 1 - rr * .25; v0 = v1 - .25; uv = np.array([(0, v0 + .004), (u, v0 + .004), (u, v1 - .004), (0, v1 - .004)]); t = np.array([(0, 1, 2), (0, 2, 3)]); N = fnormals(P, t)[0][0]
            if (N * (M @ n)).sum() < 0: t = t[:, ::-1]
            s.raw(P, t, mat, uv=uv[t])
        for e in (-1, 1):
            P = np.array([(-h[0], e * h[1], -h[2]), (h[0], e * h[1], -h[2]), (h[0], e * h[1], h[2]), (-h[0], e * h[1], h[2])]) @ M.T + c; t = np.array([(0, 2, 1), (0, 3, 2)]) if e > 0 else np.array([(0, 1, 2), (0, 2, 3)]); s.raw(P, t, MS if mat == MT else mat)

    def lathe(s, prof, n, mat, c=(0, 0, 0), M=None, tile=1.0, phase=0.0, caps=True, lobes=None):
        """prof: [(ban kinh, cao)] tu duoi len; lobes=(so canh, bien do, tu hang)."""
        V = []; m = len(prof); M = np.eye(3) if M is None else np.asarray(M)
        for i, (r, y) in enumerate(prof):
            for j in range(n): a = 6.28318 * j / n + phase; k = 1 + (lobes[1] * abs(math.cos(a * lobes[0] / 2)) if lobes and i >= lobes[2] else 0); V.append((math.cos(a) * r * k, y, math.sin(a) * r * k))
        T = []
        for i in range(m - 1):
            for j in range(n): q = (j + 1) % n; a, b, cc, d = i * n + j, i * n + q, (i + 1) * n + q, (i + 1) * n + j; T += [(a, cc, b), (a, d, cc)]
        L = [0]
        for i in range(1, m): L.append(L[-1] + math.hypot(prof[i][0] - prof[i - 1][0], prof[i][1] - prof[i - 1][1]))
        rm = max(p[0] for p in prof); V = np.array(V); T = np.array(T); U = np.array([(j / n * max(1, round(6.28 * rm / tile)), L[i] / tile) for i in range(m) for j in range(n)]); uv = U[T]; wrap = (T % n).max(1) - (T % n).min(1) > n / 2; k = max(1, round(6.28 * rm / tile)); uu = uv[wrap]; uu[..., 0] = np.where(uu[..., 0] < k * .5, uu[..., 0] + k, uu[..., 0]); uv[wrap] = uu; ok = fnormals(V, T)[1] > 1e-7; s.raw(V @ M.T + np.asarray(c), T[ok], mat, uv=uv[ok])
        for i, e in ((0, 1), (m - 1, -1)) if caps else ():
            if prof[i][0] > .01: P = V[i * n:(i + 1) * n]; t = np.array([(0, j, j + 1) if e > 0 else (0, j + 1, j) for j in range(1, n - 1)]); s.raw(P @ M.T + np.asarray(c), t, mat, tile=tile)

    def cyl(s, a, b, r0, r1, mat, n=10, tile=1.0):
        a, b = np.asarray(a, float), np.asarray(b, float); L = np.linalg.norm(b - a); s.lathe([(r0, 0), (r1, L)], n, mat, a, rot_to(b - a), tile)

    def disc(s, c, r, mat, n=48, M=None, uvr=1.0, thick=.0, rim=None, roll=0.0):
        """Dia phang mat -z, UV mat trong phu kin anh tron."""
        M = np.eye(3) if M is None else np.asarray(M); c = np.asarray(c, float); A = [6.28318 * i / n for i in range(n)]; V = np.array([(0, 0, 0)] + [(math.cos(a) * r, math.sin(a) * r, 0) for a in A]); T = np.array([(0, 1 + (i + 1) % n, 1 + i) for i in range(n)]); uv = np.array([(.5, .5)] + [(.5 + .5 * uvr * math.cos(a + roll), .5 + .5 * uvr * math.sin(a + roll)) for a in A])
        if fnormals(V, T)[0][0][2] > 0: T = T[:, ::-1]
        s.raw(V @ M.T + c, T, mat, uv=uv[T])
        if thick: s.lathe([(r * .999, 0), (r * 1.0, thick)], n, rim or mat, c, M @ np.array([[1., 0, 0], [0, 0, -1], [0, 1, 0]]), caps=False)

    def ring(s, c, r0, r1, depth, n, a0=0, a1=360, mat=MS, bevel=.03, gap=.012, M=None, key=None, jitter=.02, zf=None):
        """Vong/vom xep da (voussoir) trong mat phang xy, day theo z tu c.z ra sau."""
        c = np.asarray(c, float); M = np.eye(3) if M is None else np.asarray(M)
        for i in range(n):
            g = gap / ((r0 + r1) / 2); u, v = math.radians(a0 + (a1 - a0) * i / n) + g, math.radians(a0 + (a1 - a0) * (i + 1) / n) - g; R1 = r1 * (1 + s.R.uniform(-jitter, jitter)); dz = s.R.uniform(0, .04); top = key and i == n // 2
            if top: R1 = r1 * 1.16; dz = -.10
            P = [np.array([math.cos(a) * r, math.sin(a) * r, z]) @ M.T + c for a in (u, (u + v) / 2, v) for r in (r0, R1) for z in (dz, depth)]; s.solid([p.tolist() for p in P], mat, bevel)
            if top and key:
                m = (u + v) / 2; s.push(np.array([math.cos(m) * (r0 + R1) / 2, math.sin(m) * (r0 + R1) / 2, dz - .012]) @ M.T + c, M @ euler(z=math.degrees(m) - 90)); w = (r1 - r0) * .5; s.band((0, 0, 0), (w * 1.2, w * 1.2, .03), 0, rep=1); s.pop()

    def tube(s, P, R, mat, seg=6): v, t = tube(P, np.broadcast_to(np.asarray(R, float), (len(P),)), seg); uv = np.stack([(t % seg) / seg, (t // seg) * .25], -1).astype(float); s.raw(v, t, mat, uv=uv)
    def torus(s, c, r, w, mat, n=28, seg=6, M=None): M = np.eye(3) if M is None else np.asarray(M); P = [np.array([math.cos(6.28318 * i / n) * r, math.sin(6.28318 * i / n) * r, 0]) @ M.T + c for i in range(n + 1)]; s.tube(P, w, mat, seg)

    def plate(s, poly, z0, z1, mat, tile=1.0, uv01=False):
        """Da giac 2D (x, y) dun day z0 (truoc) -> z1; chap nhan da giac lom."""
        from mathutils.geometry import tessellate_polygon
        n = len(poly); V = [(x, y, z0) for x, y in poly] + [(x, y, z1) for x, y in poly]; F = tessellate_polygon([[Vector((x, y, 0)) for x, y in poly]]); T = [tuple(f) for f in F]; V = np.array(V, float); T0 = np.array(T)
        N = fnormals(V, T0)[0]; T0[N[:, 2] > 0] = T0[N[:, 2] > 0][:, ::-1]; T1 = T0[:, ::-1] + n; ar = sum(poly[i][0] * poly[(i + 1) % n][1] - poly[(i + 1) % n][0] * poly[i][1] for i in range(n)); E = []
        for i in range(n): j = (i + 1) % n; q = [(i, j, j + n), (i, j + n, i + n)]; E += q if ar > 0 else [t[::-1] for t in q]
        T = np.concatenate([T0, T1, np.array(E)]); s.raw(V, T, mat, tile=tile)

    def stairs(s, c, w, n, rise, run, mat=MS, side=True):
        """Bac thang huong len theo +z; c = chan giua mep truoc."""
        c = np.asarray(c, float)
        for i in range(n):
            x = -w / 2
            while x < w / 2 - .05: L = min(s.R.uniform(.9, 1.5), w / 2 - x); L = w / 2 - x if w / 2 - x - L < .4 else L; s.box(c + [x + L / 2, rise * (i + .5) - .02, run * (i + .5) + .12], (L - .015, rise + .04, run + .24), mat, .03, wear=.008); x += L
        if side:
            for e in (-1, 1):
                q = rise * n; l = run * n; X = c[0] + e * (w / 2 + .22); P = [(X + d, c[1] + y, c[2] + z) for d in (-.2, .2) for y, z in ((-.1, -.25), (.42, -.25), (q + .42, l), (-.1, l), (q + .42, l + .3), (-.1, l + .3))]; s.solid(P, mat, .04); s.box((X, c[1] + .40, c[2] - .30), (.52, .80, .5), mat, .05); s.band((X, c[1] + .42, c[2] - .30), (.54, .34, .52), 0, rep=1)

    def wallblocks(s, x0, x1, y0, y1, z, depth, skip=None, course=.62, mat=MS):
        """Tuong da xep khoi lon, so le; skip(x0,x1,y0,y1)->True thi bo."""
        y = y0; k = 0
        while y < y1 - .1:
            h = min(course * s.R.uniform(.9, 1.12), y1 - y); x = x0 - (k % 2) * s.R.uniform(.2, .5)
            while x < x1:
                w = s.R.uniform(.8, 1.5); a, b = max(x, x0), min(x + w, x1); x += w
                if b - a < .12 or (skip and skip(a, b, y, y + h)): continue
                dz = s.R.uniform(-.05, .05); s.box(((a + b) / 2, y + h / 2, z + depth / 2 + dz), (b - a - .015, h - .015, depth), mat, .05, wear=.015)
            y += h; k += 1

    def export(s, lod=.5, pivot=True):
        V = np.concatenate(s.acc.V); ob = s.acc.object(); obs = [ob]; ob.name = s.name + ("_LOD0" if lod else "")
        if lod:
            m = ob.modifiers.new("d", "DECIMATE"); m.ratio = lod; me = bpy.data.meshes.new_from_object(ob.evaluated_get(bpy.context.evaluated_depsgraph_get())); ob.modifiers.clear(); o1 = bpy.data.objects.new(s.name + "_LOD1", me); bpy.context.scene.collection.objects.link(o1); obs.append(o1)
        lib_cave.export("K_" + s.name, obs); b0, b1 = V.min(0), V.max(0); say(s.name, s.acc.tris, "tris", (b1 - b0).round(2).tolist()); INV.append((s.name, s.acc.tris, (b1 - b0).round(2).tolist()))
        for o in obs: o.location = (len(INV) % 8 * 14, -(len(INV) // 8) * 14, 0)


INV = []
BIRD = [(-1.0, .02), (-.62, .10), (-.50, .20), (-.36, .27), (-.20, .16), (-.02, .16), (.10, .62), (.34, .74), (.26, .18), (.46, .10), (1.0, .20), (.96, .02), (1.0, -.12), (.44, -.10), (.22, -.16), (.16, -.34), (.06, -.17), (-.16, -.12), (-.34, .02), (-.52, .04)]


def bird(p, c, size, flip=1, mat=MG, t=.06, ang=0.0):
    ca, sa = math.cos(ang), math.sin(ang); f = lambda P: [(c[0] + (u * flip * ca - v * sa) * size, c[1] + (u * flip * sa + v * ca) * size) for u, v in P]
    p.plate(f(BIRD), c[2], c[2] + t, mat)
    for q in ([(.12, .24), (.26, .60), (.22, .62), (.08, .26)], [(.50, .00), (.94, .06), (.94, .09), (.50, .04)], [(-.18, .02), (.14, .02), (.14, .06), (-.18, .06)]): p.plate(f(q), c[2] - .012, c[2], MP)


def sunburst(p, c, r, rays=14, mat=MG, t=.05, ray=1.65):
    p.disc((c[0], c[1], c[2] - .05), r, "M12_DrumFace", 40, thick=.10, rim=MB); p.torus((c[0], c[1], c[2] - .02), r * 1.04, r * .05, MB, 36, 5)
    for k in range(rays):
        a = 6.28318 * k / rays + .11; L = r * ray * (1 if k % 2 == 0 else .82); h = 3.14159 / rays * .62; q = [(c[0] + math.cos(a - h) * r * 1.1, c[1] + math.sin(a - h) * r * 1.1), (c[0] + math.cos(a) * L, c[1] + math.sin(a) * L), (c[0] + math.cos(a + h) * r * 1.1, c[1] + math.sin(a + h) * r * 1.1)]; p.plate(q, c[2], c[2] + t, mat)


def pilaster(p, x, z, w, d, h, mat=MS):
    """Tru cong: be bac, than khoi co o hoa van, dau tru."""
    p.box((x, .20, z), (w * 1.34, .40, d * 1.2), mat, .05); p.box((x, .52, z), (w * 1.16, .26, d * 1.1), mat, .04); y = .65; n = max(2, round((h - 1.15) / .95)); s = (h - 1.25) / n
    for i in range(n):
        p.box((x, y + s / 2, z), (w, s - .015, d), mat, .05, wear=.012)
        if i % 2 == 0: p.band((x, y + s / 2, z - .012), (w * .74, w * .74, d + .02), (0, 1)[i // 2 % 2], sides=(0, 1, 3), rep=1)
        y += s
    p.band((x, h - .46, z), (w * 1.08, .26, d * 1.06), 2); p.box((x, h - .20, z), (w * 1.40, .30, d * 1.22), mat, .06)


def roof_tier(p, cx, cz, y0, ex, ez, rx, rz, H, up, rib=.36, tile=MTI, ridge="M12_Tile"):
    """Mot tang mai cong Viet: 4 mai, dau dao vuon len; ex,ez nua be diem mai; rx,rz nua be dinh."""
    def P(side, u, t):
        e = [(-ex, -ez, ex, -ez), (ex, -ez, ex, ez), (ex, ez, -ex, ez), (-ex, ez, -ex, -ez)][side]; r = [(-rx, -rz, rx, -rz), (rx, -rz, rx, rz), (rx, rz, -rx, rz), (-rx, rz, -rx, -rz)][side]
        a = np.array([e[0] + (e[2] - e[0]) * u, e[1] + (e[3] - e[1]) * u]); b = np.array([r[0] + (r[2] - r[0]) * u, r[1] + (r[3] - r[1]) * u]); q = a + (b - a) * t; k = abs(2 * u - 1) ** 5 * (1 - t) ** 2.2; o = a * .06 * k; return np.array([cx + q[0] + o[0], y0 + H * (t ** 1.45 * .85 + .15 * t) + up * k, cz + q[1] + o[1]])
    nu, nt = 14, 6
    for side in range(4):
        G = np.array([[P(side, i / nu, j / nt) for j in range(nt + 1)] for i in range(nu + 1)]); V = np.concatenate([G.reshape(-1, 3), G.reshape(-1, 3) - [0, .14, 0]]); m = (nu + 1) * (nt + 1); T = []
        for i in range(nu):
            for j in range(nt): a, b, c, d = i * (nt + 1) + j, (i + 1) * (nt + 1) + j, (i + 1) * (nt + 1) + j + 1, i * (nt + 1) + j + 1; T += [(a, c, b), (a, d, c), (a + m, b + m, c + m), (a + m, c + m, d + m)]
            a, b = i * (nt + 1), (i + 1) * (nt + 1); T += [(a, b, b + m), (a, b + m, a + m)]
        T = np.array(T); N = fnormals(V, T)[0]
        if N[0][1] < 0: T = T[:, ::-1]
        k = np.tile([0, 0, 1, 1] * nt + [2, 2], nu); p.raw(V, T[k == 0], tile, tile=.9); p.raw(V, T[k > 0], MWR, tile=1.2)
        Lw = np.linalg.norm(P(side, 1, 0) - P(side, 0, 0)); n = max(3, int(Lw / rib))
        for i in range(n):                                       # ngoi ong chay doc mai
            u = (i + .5) / n; q = np.array([P(side, u, t) + [0, .035, 0] for t in np.linspace(0, 1, 5)]); p.tube(q, .062, tile, 5); w = P(side, u, 0); p.lathe([(.075, 0), (.075, .03)], 7, MB if False else tile, w + [0, .02, 0], rot_to(P(side, u, 0) - P(side, u, .1)))
    for k in range(4):                                           # bo nac bon goc, dau vuon cong
        q = np.array([P(k, 0, t) + [0, .10, 0] for t in np.linspace(1, 0, 8)]); d = q[-1] - q[-2]; d[1] = 0; d /= np.linalg.norm(d); tip = [q[-1] + d * .22 + UP * .14, q[-1] + d * .36 + UP * .36, q[-1] + d * .34 + UP * .58, q[-1] + d * .20 + UP * .66]; p.tube(np.concatenate([q, tip]), np.concatenate([np.full(8, .12), [.11, .085, .055, .02]]), ridge, 6)
    return P


def arch_gate(name, w, spring, seed, facade=True, relief=True, seal=False, depth=1.7):
    """w: nua be rong long cua; spring: cao chan vom."""
    p = Prop(name, seed); zf = -.95; pw = .62 + w * .14
    for e in (-1, 1): pilaster(p, e * (w + pw / 2 + .02), zf + depth / 2, pw, depth, spring + .12)
    n = 11 if w > 2 else 9; p.ring((0, spring + .1, zf - .02), w + .0, w + pw * .92, depth, n, 0, 180, key=True)
    for i in range(n):                                   # hoi van tren tung vien vom
        a = math.radians(180 * (i + .5) / n)
        if i == n // 2: continue
        r = w + pw * .46; p.push((math.cos(a) * r, spring + .1 + math.sin(a) * r, zf - .035), euler(z=math.degrees(a) - 90)); q = pw * .52; p.band((0, 0, 0), (q, q, .03), i % 2, rep=1, sides=(0,)); p.pop()
    top = spring + .1 + w + pw * .92
    if facade:
        X = w + pw + 1.9; Y = top + (3.1 if relief else 1.0); R0 = w + pw * .9
        def skip(a, b, c, d):
            for x in (a, b, (a + b) / 2):
                for y in (c, d):
                    if abs(x) < w + pw + .02 and y < spring + .1: return True
                    if math.hypot(x, y - spring - .1) < R0 * .93 and y > spring: return True
                    if abs(x) > X - .35 * noise(np.array([x * 1.]), np.array([y * 1.]), np.array([0.]), .9, 5)[0] - .6 * max(0, (y - Y + 2.4)) / 2.4: return True
            return False
        p.wallblocks(-X, X, 0, Y, zf + .28, .9, skip)
    if relief:
        cy = top + 1.35; sunburst(p, (0, cy, zf + .10), .92 + w * .10, 14, MG)
        for e in (-1, 1): bird(p, (e * (w + pw * 1.15 + .25), cy - .95, zf + .12), 1.05, e, MG, .10, -e * .42)
    for e in (-1, 1): p.box((e * (w + pw / 2), .06, zf + depth / 2), (pw * 1.7, .14, depth * 1.35), MS, .04)
    p.export(); return top


def finish_kit(blend, inv):
    json.dump(INV, open(HERE + "/data/" + inv, "w"), indent=0); bpy.ops.wm.save_as_mainfile(filepath=HERE + "/" + blend, compress=True)
