# -*- coding: utf-8 -*-
"""Thu vien hinh hoc cho luot cai tao hang dong (numpy + bpy). Toa do UNITY (x phai, y len, z truoc);
tam giac co phap tuyen huong ra theo quy tac ban tay phai tren so toa do Unity, doi sang Blender khi xuat."""
import bpy, bmesh, math, random, os
import numpy as np
from mathutils import Vector, Matrix

ROOT = r"D:/Phat_trien_game_nang_cao/DA_Game3D_New/DA_Game3D"
OUT = ROOT + "/Assets/_Project/Art/Chapter03_04/Models/Rework"
os.makedirs(OUT, exist_ok=True)
F32 = np.float32


def ss(a, b, x):
    t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)


def smax(a, b, k):
    h = np.maximum(k - np.abs(a - b), 0) / k; return np.maximum(a, b) + h * h * k * .25


def smin(a, b, k): return -smax(-a, -b, k)


_T = {}


def noise(x, y, z, f, seed):
    """value noise 3D, -1..1"""
    if seed not in _T: _T[seed] = np.random.default_rng(seed).random((32, 32, 32)).astype(F32) * 2 - 1
    T = _T[seed]
    X, Y, Z = x * f + 17.3, y * f + 5.1, z * f + 9.7
    i, j, k = np.floor(X).astype(np.int32), np.floor(Y).astype(np.int32), np.floor(Z).astype(np.int32)
    u, v, w = X - i, Y - j, Z - k
    u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v); w = w * w * (3 - 2 * w)
    i0, j0, k0, i1, j1, k1 = i & 31, j & 31, k & 31, (i + 1) & 31, (j + 1) & 31, (k + 1) & 31
    a = T[i0, j0, k0] * (1 - u) + T[i1, j0, k0] * u; b = T[i0, j1, k0] * (1 - u) + T[i1, j1, k0] * u
    c = T[i0, j0, k1] * (1 - u) + T[i1, j0, k1] * u; d = T[i0, j1, k1] * (1 - u) + T[i1, j1, k1] * u
    return (a * (1 - v) + b * v) * (1 - w) + (c * (1 - v) + d * v) * w


_V = {}


def cells(x, y, z, f, seed):
    """Worley 3D: d1, d2 (don vi o), gia tri ngau nhien moi o"""
    if seed not in _V:
        r = np.random.default_rng(seed); _V[seed] = (r.random((16, 16, 16, 3)).astype(F32), r.random((16, 16, 16)).astype(F32))
    P, R = _V[seed]
    X, Y, Z = x * f + 3.3, y * f + 8.8, z * f + 1.7
    i, j, k = np.floor(X).astype(np.int32), np.floor(Y).astype(np.int32), np.floor(Z).astype(np.int32)
    d1 = np.full(X.shape, 9, F32); d2 = d1.copy(); val = np.zeros(X.shape, F32)
    for a in (-1, 0, 1):
        for b in (-1, 0, 1):
            for c in (-1, 0, 1):
                I, J, K = i + a, j + b, k + c; q = P[I & 15, J & 15, K & 15]
                d = np.sqrt((I + q[..., 0] - X) ** 2 + (J + q[..., 1] - Y) ** 2 + (K + q[..., 2] - Z) ** 2)
                n = d < d1
                d2 = np.where(n, d1, np.minimum(d2, d)); d1 = np.where(n, d, d1); val = np.where(n, R[I & 15, J & 15, K & 15], val)
    return d1, d2, val


def nets(F, org, h):
    """Surface nets. F<0 la khong khi; phap tuyen huong vao khong khi."""
    s = F < 0
    c = np.zeros(tuple(n - 1 for n in F.shape), np.int8)
    for a in (0, 1):
        for b in (0, 1):
            for d in (0, 1):
                c += s[a:F.shape[0] - 1 + a, b:F.shape[1] - 1 + b, d:F.shape[2] - 1 + d]
    act = (c > 0) & (c < 8)
    ids = np.full(act.shape, -1, np.int32); I, J, K = np.nonzero(act); ids[I, J, K] = np.arange(len(I))
    acc = np.zeros((len(I), 3)); cnt = np.zeros(len(I))
    cor = [(a, b, d) for a in (0, 1) for b in (0, 1) for d in (0, 1)]
    for p in cor:
        for ax in range(3):
            if p[ax]: continue
            q = list(p); q[ax] = 1
            fa = F[I + p[0], J + p[1], K + p[2]]; fb = F[I + q[0], J + q[1], K + q[2]]
            m = (fa < 0) != (fb < 0); t = np.where(m, fa / np.where(m, fa - fb, 1), 0)
            for e in range(3): acc[:, e] += np.where(m, p[e] + (t if e == ax else 0), 0)
            cnt += m
    V = (acc / cnt[:, None] + np.stack([I, J, K], 1)) * h + np.asarray(org)
    Q = []
    for ax in range(3):
        b, d = (ax + 1) % 3, (ax + 2) % 3
        sl = [slice(None)] * 3; sl2 = list(sl); sl[ax] = slice(0, -1); sl2[ax] = slice(1, None)
        s0, s1 = s[tuple(sl)], s[tuple(sl2)]
        ch = s0 != s1
        g = np.stack(np.nonzero(ch), 1)
        ok = (g[:, b] > 0) & (g[:, d] > 0) & (g[:, b] < F.shape[b] - 1) & (g[:, d] < F.shape[d] - 1); g = g[ok]
        def cell(db, dd):
            e = g.copy(); e[:, b] += db; e[:, d] += dd; return ids[e[:, 0], e[:, 1], e[:, 2]]
        q = np.stack([cell(-1, -1), cell(0, -1), cell(0, 0), cell(-1, 0)], 1)
        air_next = s1[g[:, 0], g[:, 1], g[:, 2]]
        Q.append(np.where(air_next[:, None], q, q[:, ::-1]))
    Q = np.concatenate(Q); Q = Q[(Q >= 0).all(1)]
    # chia tu giac theo duong cheo ngan
    a, b, c_, d = [V[Q[:, i]] for i in range(4)]
    sw = np.linalg.norm(a - c_, axis=1) > np.linalg.norm(b - d, axis=1)
    T1 = np.where(sw[:, None], Q[:, [0, 1, 3]], Q[:, [0, 1, 2]]); T2 = np.where(sw[:, None], Q[:, [1, 2, 3]], Q[:, [0, 2, 3]])
    return V, np.concatenate([T1, T2])


def trilin(F, org, h, P):
    q = (np.asarray(P, float) - org) / h
    for e in range(3): q[:, e] = np.clip(q[:, e], 0, F.shape[e] - 1.001)
    i = q.astype(int); t = q - i; r = 0
    for a in (0, 1):
        for b in (0, 1):
            for c in (0, 1):
                w = (t[:, 0] if a else 1 - t[:, 0]) * (t[:, 1] if b else 1 - t[:, 1]) * (t[:, 2] if c else 1 - t[:, 2])
                r = r + w * F[i[:, 0] + a, i[:, 1] + b, i[:, 2] + c]
    return r


def fnormals(V, T):
    n = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); L = np.linalg.norm(n, axis=1, keepdims=True)
    return n / np.maximum(L, 1e-9), L[:, 0] / 2


def vnormals(V, T):
    n = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]); r = np.zeros_like(V)
    for e in range(3): np.add.at(r, T[:, e], n)
    return r / np.maximum(np.linalg.norm(r, axis=1, keepdims=True), 1e-9)


def boxuv(V, T, tile, N=None, off=(0, 0)):
    if N is None: N = fnormals(V, T)[0]
    ax = np.argmax(np.abs(N) * np.array([1, .9, 1]), 1); P = V[T]
    u = np.where(ax[:, None] == 0, P[..., 2], P[..., 0]); v = np.where(ax[:, None] == 1, P[..., 2], P[..., 1])
    return np.stack([u / tile + off[0], v / tile + off[1]], -1)


class Acc:
    """Gom hinh theo vat lieu thanh mot mesh."""
    def __init__(self, name): self.name = name; self.V, self.T, self.UV, self.M, self.n, self.mats = [], [], [], [], 0, []

    def add(self, V, T, mat, uv=None, tile=2.0, off=(0, 0)):
        if len(T) == 0: return
        V = np.asarray(V, float); T = np.asarray(T, int)
        if uv is None: uv = boxuv(V, T, tile, off=off)
        if mat not in self.mats: self.mats.append(mat)
        self.V.append(V); self.T.append(T + self.n); self.UV.append(uv); self.M.append(np.full(len(T), self.mats.index(mat))); self.n += len(V)

    @property
    def tris(self): return sum(len(t) for t in self.T)

    def object(self):
        if not self.V: return None
        return make_object(self.name, np.concatenate(self.V), np.concatenate(self.T), np.concatenate(self.UV), np.concatenate(self.M), self.mats)


def make_object(name, V, T, UV, M, mats, pivot=(0, 0, 0)):
    me = bpy.data.meshes.new(name); P = V - np.asarray(pivot, float)
    B = np.stack([-P[:, 0], -P[:, 2], P[:, 1]], 1); R = T[:, ::-1]; U = UV[:, ::-1]
    me.vertices.add(len(B)); me.vertices.foreach_set("co", B.astype(F32).ravel())
    me.loops.add(len(R) * 3); me.loops.foreach_set("vertex_index", R.astype(np.int32).ravel())
    me.polygons.add(len(R)); me.polygons.foreach_set("loop_start", np.arange(0, len(R) * 3, 3, dtype=np.int32))
    me.polygons.foreach_set("material_index", M.astype(np.int32)); me.polygons.foreach_set("use_smooth", np.ones(len(R), bool))
    me.uv_layers.new(name="UVMap").data.foreach_set("uv", U.astype(F32).ravel())
    for m in mats: me.materials.append(bpy.data.materials.get(m) or bpy.data.materials.new(m))
    me.update(); me.validate()
    ob = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(ob); return ob


def decimate(V, T, ratio):
    me = bpy.data.meshes.new("_d"); me.from_pydata([tuple(v) for v in V], [], [tuple(int(i) for i in t) for t in T])
    ob = bpy.data.objects.new("_d", me); bpy.context.scene.collection.objects.link(ob)
    m = ob.modifiers.new("d", "DECIMATE"); m.ratio = ratio; m.use_collapse_triangulate = True
    ev = ob.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh()
    ev.calc_loop_triangles()
    nv = np.empty(len(ev.vertices) * 3, F32); ev.vertices.foreach_get("co", nv)
    nt = np.empty(len(ev.loop_triangles) * 3, np.int32); ev.loop_triangles.foreach_get("vertices", nt)
    bpy.data.objects.remove(ob, do_unlink=True); bpy.data.meshes.remove(me)
    return nv.reshape(-1, 3).astype(float), nt.reshape(-1, 3)


def export(fname, obs):
    obs = [o for o in obs if o]
    for o in bpy.context.selected_objects: o.select_set(False)
    for o in obs: o.select_set(True)
    bpy.context.view_layer.objects.active = obs[0]
    bpy.ops.export_scene.fbx(filepath=f"{OUT}/{fname}.fbx", use_selection=True, axis_forward='-Z', axis_up='Y', apply_unit_scale=True,
                             apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, object_types={'MESH'}, mesh_smooth_type='OFF', add_leaf_bones=False)
    print("EXPORT", fname, [(o.name, len(o.data.polygons)) for o in obs], flush=True)


# ------------------------------------------------------------------ mau hinh (template)
def from_bm(bm):
    bmesh.ops.triangulate(bm, faces=bm.faces); bm.verts.index_update()
    V = np.array([v.co[:] for v in bm.verts]); T = np.array([[v.index for v in f.verts] for f in bm.faces]); bm.free(); return V, T


def hull(pts, bevel=0.0):
    bm = bmesh.new()
    for p in pts: bm.verts.new(p)
    r = bmesh.ops.convex_hull(bm, input=bm.verts)
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context='VERTS')
    bmesh.ops.dissolve_limit(bm, angle_limit=.12, verts=bm.verts, edges=bm.edges)
    if bevel: bmesh.ops.bevel(bm, geom=list(bm.edges), offset=bevel, offset_type='OFFSET', segments=1, profile=.6, affect='EDGES', clamp_overlap=True)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return from_bm(bm)


def stone_tpl(seed):
    """Vien da khoi don vi [-.5,.5]^3, mat truoc +z, goc sut khong deu."""
    r = random.Random(seed); pts = []
    for sx in (-1, 1):
        for sy in (-1, 1):
            for sz in (-1, 1):
                c = r.choice([.05, .07, .10, .16, .24]) if sz > 0 else .05
                a = [c * r.uniform(.6, 1.4) * .5, c * r.uniform(.8, 1.8) * .5, c * r.uniform(.6, 1.6) * .5]
                p = [sx * .5, sy * .5, sz * .5]
                for e in range(3):
                    q = list(p)
                    for g in range(3):
                        if g != e: q[g] -= np.sign(p[g]) * a[g] * r.uniform(.5, 1)
                    pts.append([x + r.uniform(-.012, .012) for x in q])
    # bung nhe mat truoc
    for _ in range(3): pts.append([r.uniform(-.3, .3), r.uniform(-.28, .28), .5 + r.uniform(.02, .06)])
    return hull(pts, .028)


def boulder_tpl(seed, flat=.72):
    r = random.Random(seed); pts = []
    for i in range(22):
        a, z = r.uniform(0, 6.283), r.uniform(-1, 1); q = math.sqrt(1 - z * z); k = r.uniform(.82, 1.0)
        pts.append((math.cos(a) * q * k, z * flat * k, math.sin(a) * q * k * r.uniform(.8, 1)))
    return hull(pts, .06)


def tube(P, R, seg=6):
    P = np.asarray(P, float); n = len(P); V = []
    d = np.gradient(P, axis=0); d /= np.maximum(np.linalg.norm(d, axis=1, keepdims=True), 1e-6)
    up = np.array([.31, .2, .93]); a = np.cross(d, up); a /= np.maximum(np.linalg.norm(a, axis=1, keepdims=True), 1e-6); b = np.cross(d, a)
    for i in range(n):
        for j in range(seg):
            t = 6.28318 * j / seg; V.append(P[i] + (a[i] * math.cos(t) + b[i] * math.sin(t)) * R[i])
    T = []
    for i in range(n - 1):
        for j in range(seg):
            k = (j + 1) % seg; A, B, C, D = i * seg + j, i * seg + k, (i + 1) * seg + k, (i + 1) * seg + j; T += [(A, B, C), (A, C, D)]
    V = np.array(V); T = np.array(T)
    c = P[np.repeat(np.arange(n - 1), seg * 2)]; N, _ = fnormals(V, T)
    if ((V[T].mean(1) - c) * N).sum() < 0: T = T[:, ::-1]
    return V, T


def stalactite_tpl(seed, seg=9, ring=10):
    """Goc tai y=0, mui tai y=-1, ban kinh goc ~.2 (don vi dai 1)."""
    r = random.Random(seed); P, R = [], []; lob = [r.uniform(0, 6.28) for _ in range(3)]
    V, T = [], []
    for i in range(ring):
        t = i / (ring - 1); rad = .20 * (1 - t) ** (1.15 + r.uniform(-.05, .05)) * (1 + .16 * math.sin(t * 19 + lob[0]) * (1 - t)) + (.10 * (1 - t / .12) if t < .12 else 0) + .004
        ox, oz = .03 * math.sin(t * 3 + lob[1]), .03 * math.cos(t * 2.4 + lob[2])
        for j in range(seg):
            a = 6.28318 * j / seg + i * .13; k = 1 + .16 * math.sin(3 * a + lob[0]) + .07 * r.uniform(-1, 1)
            V.append((ox + math.cos(a) * rad * k, .06 - t * 1.06, oz + math.sin(a) * rad * k))
    for i in range(ring - 1):
        for j in range(seg):
            k = (j + 1) % seg; A, B, C, D = i * seg + j, i * seg + k, (i + 1) * seg + k, (i + 1) * seg + j; T += [(A, B, C), (A, C, D)]
    V = np.array(V); T = np.array(T); N, _ = fnormals(V, T)
    if (N * (V[T].mean(1) * [1, 0, 1])).sum() < 0: T = T[:, ::-1]
    return V, T


def moss_tpl(seed, seg=13, ring=5):
    """Dom reu ban kinh 1, cao 1, mep chim xuong."""
    r = random.Random(seed); ph = [r.uniform(0, 6.28) for _ in range(4)]; V = [(0, 1.0, 0)]; T = []
    for i in range(1, ring + 1):
        t = i / ring
        for j in range(seg):
            a = 6.28318 * j / seg; k = 1 + .24 * math.sin(2 * a + ph[0]) + .16 * math.sin(5 * a + ph[1]) + .08 * r.uniform(-1, 1)
            h = (1 - t ** 2.4) * (.72 + .28 * math.sin(4 * a * t + ph[2]) + .22 * r.uniform(-1, 1)) if i < ring else -.5
            V.append((math.cos(a) * t * k, h, math.sin(a) * t * k))
    for j in range(seg):
        T.append((0, 1 + (j + 1) % seg, 1 + j))
        for i in range(ring - 1):
            A, B, C, D = 1 + i * seg + j, 1 + i * seg + (j + 1) % seg, 1 + (i + 1) * seg + (j + 1) % seg, 1 + (i + 1) * seg + j; T += [(A, B, C), (A, C, D)]
    V = np.array(V); T = np.array(T); N, _ = fnormals(V, T)
    if N[:, 1].sum() < 0: T = T[:, ::-1]
    return V, T


def fern(r, size, outward=None):
    """Bui duong xi: 6-9 la cong. Tra V,T,UV (o [0,.5]x[.5,1] cua atlas)."""
    V, T, U = [], [], []; n = r.randint(6, 9); base = r.uniform(0, 6.28)
    for i in range(n):
        a = base + 6.283 * i / n + r.uniform(-.25, .25)
        if outward is not None: a = outward + (i / (n - 1) - .5) * 2.7 + r.uniform(-.15, .15)
        L = size * r.uniform(.7, 1.1); W = L * .30; d = np.array([math.cos(a), 0, math.sin(a)]); s = np.array([-d[2], 0, d[0]]); lift = r.uniform(.45, .95)
        b = len(V); S = 5
        for k in range(S + 1):
            t = k / S; p = d * L * (t * .92) + np.array([0, L * (lift * t - (lift + .30) * t * t * .95), 0])
            for q in (-1, 0, 1): V.append(p + s * W * q + np.array([0, (-.05 * L if q else 0), 0])); U.append((.25 + .24 * q, .5 + .5 * (t * .97 + .02)))
        for k in range(S):
            for q in range(2): A = b + k * 3 + q; T += [(A, A + 1, A + 4), (A, A + 4, A + 3)]
    V = np.array(V); T = np.array(T); U = np.array(U); return V, T, U[T]


# ------------------------------------------------------------------ da giac loi
def clip(poly, n, c):
    """giu phan n.p <= c"""
    o = []
    for i in range(len(poly)):
        a, b = poly[i], poly[(i + 1) % len(poly)]; da, db = a[0] * n[0] + a[1] * n[1] - c, b[0] * n[0] + b[1] * n[1] - c
        if da <= 0: o.append(a)
        if (da < 0 < db) or (db < 0 < da): t = da / (da - db); o.append((a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t))
    return o


def area(p): return abs(sum(p[i][0] * p[(i + 1) % len(p)][1] - p[(i + 1) % len(p)][0] * p[i][1] for i in range(len(p)))) / 2 if len(p) > 2 else 0


def centroid(p): return (sum(q[0] for q in p) / len(p), sum(q[1] for q in p) / len(p))


def inset(p, d):
    c = centroid(p); o = list(p)
    for i in range(len(p)):
        a, b = p[i], p[(i + 1) % len(p)]; nx, ny = b[1] - a[1], a[0] - b[0]; L = math.hypot(nx, ny)
        if L < 1e-6: continue
        nx /= L; ny /= L; k = nx * a[0] + ny * a[1]
        if nx * c[0] + ny * c[1] > k: nx, ny, k = -nx, -ny, -k
        o = clip(o, (nx, ny), k - d)
        if len(o) < 3: return []
    return o


def minus_rect(p, r):
    x0, x1, z0, z1 = r; o = []; rest = p
    for n, c in (((1, 0), x0), ((-1, 0), -x1), ((0, 1), z0), ((0, -1), -z1)):
        if len(rest) < 3: break
        a = clip(rest, n, c)
        if area(a) > .03: o.append(a)
        rest = clip(rest, (-n[0], -n[1]), -c)
    return o


def voronoi2(x0, x1, z0, z1, sp, r):
    """Voronoi tren hinh chu nhat, diem luoi lech."""
    P = []; nx, nz = max(1, round((x1 - x0) / sp)), max(1, round((z1 - z0) / sp)); dx, dz = (x1 - x0) / nx, (z1 - z0) / nz
    for i in range(-1, nx + 1):
        for j in range(-1, nz + 1):
            if r.random() < .16: continue
            P.append((x0 + (i + .5 + (j % 2) * .35 + r.uniform(-.36, .36)) * dx, z0 + (j + .5 + r.uniform(-.36, .36)) * dz))
    A = np.array(P); O = []
    for p in P:
        d = np.hypot(A[:, 0] - p[0], A[:, 1] - p[1]); q = [(x0, z0), (x1, z0), (x1, z1), (x0, z1)]
        for k in np.argsort(d)[1:22]:
            o = A[k]; n = (o[0] - p[0], o[1] - p[1]); q = clip(q, n, (o[0] ** 2 + o[1] ** 2 - p[0] ** 2 - p[1] ** 2) / 2)
            if len(q) < 3: break
        if len(q) > 2 and area(q) > .03: O.append(q)
    return O


def seg_sd(px, py, a, b):
    ax, ay = a; bx, by = b; dx, dy = bx - ax, by - ay; t = np.clip(((px - ax) * dx + (py - ay) * dy) / (dx * dx + dy * dy), 0, 1)
    return np.hypot(px - ax - t * dx, py - ay - t * dy)


MOUNT = [((-.44, -.10), (-.17, .28)), ((-.17, .28), (-.06, .12)), ((-.06, .12), (.10, .44)), ((.10, .44), (.44, -.10)), ((-.44, -.10), (-.12, -.10)), ((.12, -.10), (.44, -.10)),
         ((-.20, -.21), (.20, -.21)), ((-.13, -.31), (.13, -.31)), ((.13, -.31), (0, -.46)), ((0, -.46), (-.13, -.31))]


def mount_sd(u, v):
    d = 9.0
    for a, b in MOUNT: d = np.minimum(d, seg_sd(u, v, a, b))
    return d
