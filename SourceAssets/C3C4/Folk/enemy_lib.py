# -*- coding: utf-8 -*-
"""Dieu khac bang truong khoang cach -> luoi cao -> giam luoi -> UV -> bake 1K -> rig -> clip 30 FPS.
Toa do Blender: than nhin ve -Y, +X la ben trai, +Z len. 1 BU = 1 m."""
import bpy, bmesh, math, os, sys, random
import numpy as np
from mathutils import Matrix, Vector, Euler, Quaternion
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE + "/../Rework"); sys.path.insert(0, HERE)
from lib_cave import nets, noise, cells, ss, trilin
ROOT = os.path.abspath(HERE + "/../../..").replace("\\", "/")
ART = ROOT + "/Assets/_Project/Art/Chapter03_04/Folk"
QA = ROOT + "/docs/qa/c34_enemy_tile"
for d in (ART + "/Models", ART + "/Textures", QA): os.makedirs(d, exist_ok=True)
F32 = np.float32


def lin(h):
    c = np.array([int(h[i:i + 2], 16) / 255 for i in (1, 3, 5)]); return np.where(c <= .04045, c / 12.92, ((c + .055) / 1.055) ** 2.4)


def rot(e): return np.array(Euler([math.radians(a) for a in e]).to_matrix())


def spline(P, n):
    """Catmull-Rom qua cac diem (n diem deu theo tham so)."""
    P = np.asarray(P, float)
    if len(P) < 3: t = np.linspace(0, 1, n)[:, None]; return P[0] * (1 - t) + P[-1] * t
    Q = np.vstack([2 * P[0] - P[1], P, 2 * P[-1] - P[-2]]); o = []
    for u in np.linspace(0, len(P) - 1, n):
        i = min(int(u), len(P) - 2); t = u - i; a, b, c, d = Q[i:i + 4]
        o.append(.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3))
    return np.array(o)


class Prim:
    def __init__(s, f, lo, hi, k, mat, bone, op, glow): s.f, s.lo, s.hi, s.k, s.mat, s.bone, s.op, s.glow = f, np.asarray(lo, float), np.asarray(hi, float), k, mat, bone, op, glow


class Sculpt:
    def __init__(s, lo, hi, h):
        s.lo, s.h = np.array(lo, float), h; s.ax = [np.arange(lo[i], hi[i] + h, h, dtype=F32) for i in range(3)]
        s.F = np.full([len(a) for a in s.ax], 9, F32); s.P = []; s.fine = False; s.xf = None; s.pad = .03; s.G = s.F.copy()   # G: truong khong chi tiet nho, dung cho luoi thap

    def _add(s, f, lo, hi, k, mat, bone, op=1, glow=0):
        pad = k + s.pad; p = Prim(f, np.array(lo) - pad, np.array(hi) + pad, k, mat, bone, op, glow); s.P.append(p)
        sl = []
        for i in range(3):
            a = int(np.searchsorted(s.ax[i], p.lo[i])); b = int(np.searchsorted(s.ax[i], p.hi[i]))
            if b <= a: return
            sl.append(slice(a, b))
        X, Y, Z = np.meshgrid(*[s.ax[i][sl[i]] for i in range(3)], indexing='ij', sparse=True)
        d = f(X, Y, Z) * op
        for F in (s.F,) if s.fine else (s.F, s.G):
            cur = F[tuple(sl)]; h = np.maximum(k - np.abs(cur - d), 0) / max(k, 1e-5); F[tuple(sl)] = np.minimum(cur, d) - h * h * k * .25 if op == 1 else np.maximum(cur, d) + h * h * k * .25

    def both(s, fn, mir, bone):
        """fn(sign, bone)"""
        if not mir: fn(1, bone); return
        for q, n in ((1, ".L"), (-1, ".R")):
            def m(b): return b[:-1] + n if isinstance(b, str) and b.endswith("*") else [m(x) for x in b] if isinstance(b, (list, tuple)) else b
            fn(q, m(bone))

    def ell(s, c, r, e=(0, 0, 0), k=.03, mat="stone", bone="Root", mir=False, op=1, glow=0):
        r = np.array(r, float); M = rot(e)
        if s.xf: c = s.xf[0] + (np.array(c) - s.xf[0]) * s.xf[1]; r = r * s.xf[1]
        def go(q, b):
            C = np.array([c[0] * q, c[1], c[2]]); R = M.copy()
            if q < 0: R[0, 1:] *= -1; R[1:, 0] *= -1
            def f(X, Y, Z):
                x, y, z = X - C[0], Y - C[1], Z - C[2]; g = [(x * R[0, i] + y * R[1, i] + z * R[2, i]) for i in range(3)]
                a = np.sqrt(sum((g[i] / r[i]) ** 2 for i in range(3))); bb = np.sqrt(sum((g[i] / r[i] ** 2) ** 2 for i in range(3)))
                return (a * (a - 1) / np.maximum(bb, 1e-4)).astype(F32)
            s._add(f, C - r.max(), C + r.max(), k, mat, b, op, glow)
        s.both(go, mir, bone)

    def box(s, c, r, e=(0, 0, 0), rd=.02, k=.01, mat="stone", bone="Root", mir=False, op=1, cut=0, glow=0):
        """hop bo goc; cut = vat canh theo mat phang (y,z) thanh bat giac"""
        r = np.array(r, float); M = rot(e)
        def go(q, b):
            C = np.array([c[0] * q, c[1], c[2]]); R = M.copy()
            if q < 0: R[0, 1:] *= -1; R[1:, 0] *= -1
            def f(X, Y, Z):
                x, y, z = X - C[0], Y - C[1], Z - C[2]; g = [np.abs(x * R[0, i] + y * R[1, i] + z * R[2, i]) - r[i] + rd for i in range(3)]
                o = np.sqrt(sum(np.maximum(v, 0) ** 2 for v in g)) + np.minimum(np.maximum(np.maximum(g[0], g[1]), g[2]), 0) - rd
                if cut: o = np.maximum(o, (g[1] + g[2] + cut) * .7071 - rd)
                return o.astype(F32)
            L = np.linalg.norm(r); s._add(f, C - L, C + L, k, mat, b, op, glow)
        s.both(go, mir, bone)

    def chain(s, pts, rad, n=None, k=.03, mat="stone", bone="Root", mir=False, op=1, sq=None, glow=0, smooth=True):
        """ong thuon qua cac diem. sq=(truc 0..2, he so) lam det theo mot truc. bone co the la danh sach theo chieu dai."""
        pts = np.asarray(pts, float)
        if s.xf: pts = s.xf[0] + (pts - s.xf[0]) * s.xf[1]; rad = [q * s.xf[1] for q in rad]
        n = n or max(2, (len(pts) - 1) * 5 + 1)
        if smooth: P = spline(pts, n); R = np.interp(np.linspace(0, 1, n), np.linspace(0, 1, len(rad)), rad)
        else: P = pts; R = np.asarray(rad, float)
        def go(q, b):
            A = P * [q, 1, 1]; w = np.ones(3)
            if sq: w[sq[0]] = 1 / sq[1]
            c0 = A.mean(0)
            def f(X, Y, Z):
                best = None; x, y, z = X * w[0], Y * w[1], Z * w[2]; B = A * w
                for i in range(len(B) - 1):
                    a, d = B[i], B[i + 1] - B[i]; L = max(float(d @ d), 1e-10)
                    t = np.clip(((x - a[0]) * d[0] + (y - a[1]) * d[1] + (z - a[2]) * d[2]) / L, 0, 1)
                    v = np.sqrt((x - a[0] - d[0] * t) ** 2 + (y - a[1] - d[1] * t) ** 2 + (z - a[2] - d[2] * t) ** 2) - (R[i] + (R[i + 1] - R[i]) * t)
                    best = v if best is None else np.minimum(best, v)
                return (best * (min(1, sq[1]) if sq else 1)).astype(F32)
            f.pts = A
            m = R.max() * (max(1, sq[1]) if sq else 1); s._add(f, A.min(0) - m, A.max(0) + m, k, mat, b, op, glow)
        s.both(go, mir, bone)

    def spiral(s, c, nrm, R, turns=1.6, tr=None, start=0, hand=1, lift=0, k=.006, mat="stone", bone="Root", mir=False, op=1, tail=None, glow=0, n=26, dome=0):
        """gan/ranh xoan oc nam tren mat phang phap tuyen nrm"""
        N = np.array(nrm, float); N /= np.linalg.norm(N); up = np.array([0, 0, 1.]); U = np.cross(up, N)
        if np.linalg.norm(U) < .1: U = np.array([1., 0, 0])
        U /= np.linalg.norm(U); V = np.cross(N, U); tr = tr or R * .24; P, Q = [], []
        for i in range(n):
            t = i / (n - 1); a = math.radians(start) + hand * t * turns * 2 * math.pi; r = R * (1 - t * .9)
            P.append(np.array(c) + (U * math.cos(a) + V * math.sin(a)) * r + N * (lift + dome * (1 - (r / R) ** 2))); Q.append(tr * (1 - .3 * t))
        if tail is not None: P = list(spline([np.array(x) for x in tail] + [P[0]], 8)[:-1]) + P; Q = list(np.linspace(.15 * tr, tr, 7)) + Q
        o = s.fine; s.fine = True; s.chain(P, Q, k=k, mat=mat, bone=bone, mir=mir, op=op, glow=glow, smooth=False); s.fine = o

    def curl(s, c, nrm, R, hand=1, start=0, mat="stone", bone="Head", mir=False, turns=1.5):
        N = np.array(nrm, float); N /= np.linalg.norm(N); C = np.array(c)
        s.chain([C - N * R * .3, C + N * R * .05], [R * .93, R * .84], k=.012, mat=mat, bone=bone, mir=mir, n=2)
        s.spiral(C + N * R * .12, N, R * .80, turns, R * .25, start, hand, lift=R * .45, dome=R * .32, k=.004, mat=mat, bone=bone, mir=mir, n=20)

    # ---- sau khi dung
    def displace(s, d):
        band = np.abs(s.F) < .06; X, Y, Z = np.meshgrid(*s.ax, indexing='ij', sparse=False); s.F[band] += d(X[band], Y[band], Z[band]).astype(F32)

    def mesh(s, min_part=200, coarse=False):
        V, T = nets(-(s.G if coarse else s.F), s.lo, s.h)
        me = bpy.data.meshes.new("hi"); me.from_pydata(V.tolist(), [], T.tolist()); bm = bmesh.new(); bm.from_mesh(me)
        seen = set(); drop = []
        for v in bm.verts:
            if v in seen: continue
            st = [v]; isl = [v]; seen.add(v)
            while st:
                for e in st.pop().link_edges:
                    for w in e.verts:
                        if w not in seen: seen.add(w); st.append(w); isl.append(w)
            if len(isl) < min_part: drop += isl
        bmesh.ops.delete(bm, geom=drop, context='VERTS'); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(me); bm.free()
        me.polygons.foreach_set("use_smooth", np.ones(len(me.polygons), bool)); ob = bpy.data.objects.new("hi", me); bpy.context.scene.collection.objects.link(ob); return ob

    def dist(s, P, ops=(1,)):
        D = np.full((len(s.P), len(P)), 9, F32)
        for i, p in enumerate(s.P):
            if p.op not in ops: continue
            m = ((P >= p.lo) & (P <= p.hi)).all(1)
            if m.any(): D[i, m] = p.f(P[m, 0], P[m, 1], P[m, 2])
        return D

    def convex(s, P, r=3):
        """>0 canh loi, <0 khe lom (theo do cong truong khoang cach)"""
        G = s.F.clip(-.08, .08)
        for a in range(3):
            c = np.cumsum(np.concatenate([np.repeat(G.take([0], a), r + 1, a), G, np.repeat(G.take([-1], a), r, a)], a), a); n = G.shape[a]
            G = (c.take(range(2 * r + 1, 2 * r + 1 + n), a) - c.take(range(0, n), a)) / (2 * r + 1)
        return trilin(G, s.lo, s.h, P) / (s.h * r)

    def weights(s, P, bones, soft=.018):
        D = s.dist(P); W = np.zeros((len(P), len(bones))); bi = {b: i for i, b in enumerate(bones)}; mn = D.min(0)
        for i, p in enumerate(s.P):
            if p.op != 1: continue
            a = np.exp(-np.clip((D[i] - mn) / soft, 0, 30))
            if isinstance(p.bone, str): W[:, bi[p.bone]] += a; continue
            A = p.f.pts; L = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(A, axis=0), axis=1))]); L /= L[-1]; best = np.full(len(P), 9.); t = np.zeros(len(P))
            for j in range(len(A) - 1):
                d = A[j + 1] - A[j]; u = np.clip((P - A[j]) @ d / max(d @ d, 1e-9), 0, 1); q = np.linalg.norm(P - A[j] - u[:, None] * d, axis=1); m = q < best
                best[m] = q[m]; t[m] = (L[j] + (L[j + 1] - L[j]) * u)[m]
            g = t * len(p.bone) - .5; lo = np.clip(np.floor(g), 0, len(p.bone) - 1).astype(int); hi = np.clip(lo + 1, 0, len(p.bone) - 1); f = np.clip(g - lo, 0, 1); f = np.where(g < 0, 0, f * f * (3 - 2 * f))
            ids = np.array([bi[b] for b in p.bone]); r = np.arange(len(P)); np.add.at(W, (r, ids[lo]), a * (1 - f)); np.add.at(W, (r, ids[hi]), a * f)
        return W / np.maximum(W.sum(1, keepdims=True), 1e-9)


def verts(ob):
    a = np.empty(len(ob.data.vertices) * 3, F32); ob.data.vertices.foreach_get("co", a); return a.reshape(-1, 3).astype(float)


def vnorm(ob):
    a = np.empty(len(ob.data.vertices) * 3, F32); ob.data.vertices.foreach_get("normal", a); return a.reshape(-1, 3).astype(float)


def attr(ob, name, V):
    a = ob.data.color_attributes.new(name, 'FLOAT_COLOR', 'POINT'); c = np.ones((len(V), 4), F32); c[:, :V.shape[1]] = V; a.data.foreach_set("color", c.ravel())


def low(hi, tris, name, symmetric=True, voxel=0):
    ob = hi.copy(); ob.data = hi.data.copy(); ob.name = ob.data.name = name; bpy.context.scene.collection.objects.link(ob)
    bpy.context.view_layer.objects.active = ob; 
    if voxel: m = ob.modifiers.new('v', 'REMESH'); m.mode = 'VOXEL'; m.voxel_size = voxel; m.use_smooth_shade = True; bpy.ops.object.modifier_apply(modifier='v')
    n = len(ob.data.polygons)
    if n > tris * 12:      # giam nhanh truoc de luoi deu hon
        m = ob.modifiers.new("d0", "DECIMATE"); m.ratio = tris * 8 / n; m.use_collapse_triangulate = True; bpy.ops.object.modifier_apply(modifier="d0")
    m = ob.modifiers.new("d", "DECIMATE"); m.ratio = tris / len(ob.data.polygons); m.use_collapse_triangulate = True; m.use_symmetry = symmetric; m.symmetry_axis = 'X'
    bpy.ops.object.modifier_apply(modifier="d")
    for a in list(ob.data.color_attributes): ob.data.color_attributes.remove(a)
    ob.data.polygons.foreach_set('use_smooth', np.ones(len(ob.data.polygons), bool)); return ob


def unwrap(ob, angle=66, margin=.006):
    bpy.ops.object.select_all(action='DESELECT'); ob.select_set(True); bpy.context.view_layer.objects.active = ob
    bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.uv.smart_project(angle_limit=math.radians(angle), island_margin=margin, area_weight=.3, correct_aspect=True, scale_to_bounds=False)
    bpy.ops.object.mode_set(mode='OBJECT')


def emitmat(name, attrname):
    m = bpy.data.materials.new(name); m.use_nodes = True; t = m.node_tree; t.nodes.clear(); o = t.nodes.new("ShaderNodeOutputMaterial"); e = t.nodes.new("ShaderNodeEmission"); a = t.nodes.new("ShaderNodeVertexColor"); a.layer_name = attrname
    t.links.new(a.outputs[0], e.inputs[0]); t.links.new(e.outputs[0], o.inputs[0]); return m


def bake(hi, lo, name, size=1024, ext=.03, ao=True, strength=1.0, extra=("Glow", "Mask"), aodist=.25):
    """tra dict anh numpy (tuyen tinh)"""
    sc = bpy.context.scene; sc.render.engine = 'CYCLES'; sc.cycles.device = 'CPU'; sc.cycles.samples = 4; sc.render.bake.margin = 12
    lm = bpy.data.materials.new(name + "_bake"); lm.use_nodes = True; nt = lm.node_tree; tx = nt.nodes.new("ShaderNodeTexImage"); nt.nodes.active = tx; lo.data.materials.clear(); lo.data.materials.append(lm)
    out = {}
    def run(kind, key, mat, samples):
        im = bpy.data.images.new(name + key, size, size, alpha=False, float_buffer=True, is_data=True); tx.image = im; sc.cycles.samples = samples
        hi.data.materials.clear(); hi.data.materials.append(mat)
        bpy.ops.object.select_all(action='DESELECT'); hi.select_set(True); lo.select_set(True); bpy.context.view_layer.objects.active = lo
        bpy.ops.object.bake(type=kind, use_selected_to_active=True, cage_extrusion=ext, max_ray_distance=ext * 2.2, normal_space='TANGENT', use_clear=True, margin=12)
        a = np.empty(size * size * 4, F32); im.pixels.foreach_get(a); out[key] = a.reshape(size, size, 4)[..., :3].copy()
    lo.hide_render = False; hi.hide_render = False
    grey = bpy.data.materials.new("grey"); grey.use_nodes = True
    run('EMIT', 'Col', emitmat("eC", "Col"), 2)
    for e in extra: run('EMIT', e, emitmat("e" + e, e), 2)
    run('NORMAL', 'N', grey, 4)
    if ao:
        sc.world = sc.world or bpy.data.worlds.new("w"); sc.world.light_settings.distance = aodist; lo.hide_render = False
        run('AO', 'AO', grey, 48)
    return out


def srgb(a): a = np.clip(a, 0, 1); return np.where(a <= .0031308, a * 12.92, 1.055 * a ** (1 / 2.4) - .055)


def save(a, path, rgba=False):
    h, w = a.shape[:2]; im = bpy.data.images.new("s", w, h, alpha=rgba, float_buffer=False, is_data=True); b = np.ones((h, w, 4), F32); b[..., :a.shape[2]] = a
    im.pixels.foreach_set(b.ravel()); im.filepath_raw = path; im.file_format = 'PNG'; im.save(); bpy.data.images.remove(im)


def pbr(name, tex, alpha=1, rough=.75, emit=1.3):
    m = bpy.data.materials.new(name); m.use_nodes = True; t = m.node_tree; p = next(n for n in t.nodes if n.type == 'BSDF_PRINCIPLED')
    def img(s, data):
        i = bpy.data.images.load(tex + s + ".png", check_existing=False); i.colorspace_settings.name = 'Non-Color' if data else 'sRGB'; n = t.nodes.new("ShaderNodeTexImage"); n.image = i; return n
    d = img("_D", False); t.links.new(d.outputs[0], p.inputs["Base Color"])
    n = img("_N", True); nm = t.nodes.new("ShaderNodeNormalMap"); t.links.new(n.outputs[0], nm.inputs["Color"]); t.links.new(nm.outputs[0], p.inputs["Normal"])
    if os.path.exists(tex + "_M.png"):
        k = img("_M", True); sp = t.nodes.new("ShaderNodeSeparateColor"); t.links.new(k.outputs[0], sp.inputs[0]); t.links.new(sp.outputs[0], p.inputs["Metallic"])
        iv = t.nodes.new("ShaderNodeMath"); iv.operation = 'SUBTRACT'; iv.inputs[0].default_value = 1; t.links.new(k.outputs[1], iv.inputs[1]); t.links.new(iv.outputs[0], p.inputs["Roughness"])
    else: p.inputs["Roughness"].default_value = rough
    if os.path.exists(tex + "_E.png"): e = img("_E", False); t.links.new(e.outputs[0], p.inputs["Emission Color"]); p.inputs["Emission Strength"].default_value = emit
    p.inputs["Alpha"].default_value = alpha; return m


def studio(size=(900, 900), samples=32, sky=.9, sun=3.2):
    sc = bpy.context.scene; sc.render.engine = 'CYCLES'; sc.cycles.samples = samples; sc.cycles.use_denoising = True; sc.render.resolution_x, sc.render.resolution_y = size; sc.render.film_transparent = False
    sc.view_settings.view_transform = 'Standard'; sc.cycles.transparent_max_bounces = 16
    w = sc.world or bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; b = next(n for n in w.node_tree.nodes if n.type == 'BACKGROUND'); b.inputs[0].default_value = (.93, .89, .8, 1); b.inputs[1].default_value = sky
    for n, e, s in (("Key", (48, 0, 40), sun), ("Rim", (60, 0, 200), sun * .4)):
        if n in bpy.data.objects: continue
        l = bpy.data.lights.new(n, 'SUN'); l.energy = s; l.angle = .2; o = bpy.data.objects.new(n, l); o.rotation_euler = [math.radians(x) for x in e]; sc.collection.objects.link(o)


def shot(path, target, direction, width, persp=False):
    sc = bpy.context.scene; c = bpy.data.objects.get("cam")
    if not c: c = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(c)
    d = Vector(direction).normalized(); c.data.type = 'ORTHO'; c.data.ortho_scale = width; c.location = Vector(target) + d * 8; c.rotation_euler = (-d).to_track_quat('-Z', 'Y').to_euler(); sc.camera = c
    sc.render.filepath = path; bpy.ops.render.render(write_still=True)


# ------------------------------------------------------------------ rig
def rig(name, bones):
    """bones: [(ten, cha, dau, duoi)] toa do armature"""
    ar = bpy.data.armatures.new(name); ob = bpy.data.objects.new(name, ar); bpy.context.scene.collection.objects.link(ob); bpy.ops.object.select_all(action='DESELECT'); bpy.context.view_layer.objects.active = ob; ob.select_set(True)
    bpy.ops.object.mode_set(mode='EDIT')
    for n, p, h, t in bones:
        b = ar.edit_bones.new(n); b.head, b.tail = h, t; b.roll = 0
        if p: b.parent = ar.edit_bones[p]
    bpy.ops.object.mode_set(mode='OBJECT'); return ob


def mirror_bones(B):
    o = []
    for n, p, h, t in B:
        if not n.endswith("*") and not (p or "").endswith("*"): o.append((n, p, h, t)); continue
        for q, s in ((1, ".L"), (-1, ".R")): o.append((n[:-1] + s if n.endswith("*") else n, p[:-1] + s if p and p.endswith("*") else p, (h[0] * q, h[1], h[2]), (t[0] * q, t[1], t[2])))
    return o


def skin(ob, arm, W, bones, limit=4, smooth=2):
    me = ob.data
    if smooth:
        E = np.empty(len(me.edges) * 2, np.int32); me.edges.foreach_get("vertices", E); E = E.reshape(-1, 2)
        for _ in range(smooth):
            A = np.zeros_like(W); c = np.zeros(len(W)); np.add.at(A, E[:, 0], W[E[:, 1]]); np.add.at(A, E[:, 1], W[E[:, 0]]); np.add.at(c, E.ravel(), 1); W = .5 * W + .5 * A / np.maximum(c, 1)[:, None]
    o = np.argsort(-W, 1)[:, limit:]; np.put_along_axis(W, o, 0, 1); W[W < .02] = 0; W /= W.sum(1, keepdims=True)
    for i, b in enumerate(bones):
        g = ob.vertex_groups.new(name=b)
        for v in np.nonzero(W[:, i])[0]: g.add([int(v)], float(W[v, i]), 'REPLACE')
    ob.parent = arm; m = ob.modifiers.new("Armature", 'ARMATURE'); m.object = arm
    return W


def Rx(a): return np.array(Matrix.Rotation(math.radians(a), 3, 'X'))
def Ry(a): return np.array(Matrix.Rotation(math.radians(a), 3, 'Y'))
def Rz(a): return np.array(Matrix.Rotation(math.radians(a), 3, 'Z'))


class Poser:
    """FK + IK hai khuc theo truc armature. rot[b] = xoay cuc bo (so voi cha) viet trong truc armature."""
    def __init__(s, arm):
        s.arm = arm; s.b = [b for b in arm.data.bones]; s.H = {b.name: np.array(b.head_local) for b in s.b}; s.T = {b.name: np.array(b.tail_local) for b in s.b}; s.R = {b.name: np.array(b.matrix_local.to_3x3()) for b in s.b}
        s.par = {b.name: b.parent.name if b.parent else None for b in s.b}
        for p in arm.pose.bones: p.rotation_mode = 'QUATERNION'

    def start(s): s.rot, s.loc, s.D, s.P, s.scl = {}, {}, {}, {}, {}

    def solve(s, name):
        if name in s.D: return
        p = s.par[name]
        if p: s.solve(p); D, P = s.D[p], s.P[p] + s.D[p] @ (s.H[name] - s.H[p])
        else: D, P = np.eye(3), s.H[name].copy()
        s.P[name] = P + D @ np.array(s.loc.get(name, (0, 0, 0)), float); s.D[name] = D @ s.rot.get(name, np.eye(3))

    def ik(s, up, lw, ft, target, footD, pole):
        """dua khop ft toi target; pole = huong khuyu (truc armature)"""
        s.solve(s.par[up]); pa = s.par[up]; h = s.P[pa] + s.D[pa] @ (s.H[up] - s.H[pa]); a = np.linalg.norm(s.H[lw] - s.H[up]); b = np.linalg.norm(s.H[ft] - s.H[lw]); t = np.array(target, float); v = t - h; L = np.linalg.norm(v)
        M = (a + b) * .995
        if L > M: v = v / L * M; L = M
        m = abs(a - b) * 1.05
        if L < m: v = v / max(L, 1e-6) * m; L = m
        u = v / L; c = (a * a + L * L - b * b) / (2 * L); hh = math.sqrt(max(a * a - c * c, 0)); q = np.array(pole, float); q = q - u * (q @ u); q /= max(np.linalg.norm(q), 1e-6); k = h + u * c + q * hh
        def frame(d, n): d = d / np.linalg.norm(d); x = np.cross(n, d); x /= max(np.linalg.norm(x), 1e-6); return np.stack([d, x, np.cross(d, x)], 1)
        rp = s.H[lw] - s.H[up]; rq = s.H[ft] - s.H[lw]
        wu = frame(k - h, q) @ frame(rp, np.array(pole, float)).T; wl = frame(h + v - k, q) @ frame(rq, np.array(pole, float)).T
        s.rot[up] = s.D[pa].T @ wu; s.rot[lw] = wu.T @ wl; s.rot[ft] = wl.T @ footD
        for n in (up, lw, ft): s.D.pop(n, None); s.solve(n)

    def key(s, fr):
        for b in s.b:
            n = b.name; pb = s.arm.pose.bones[n]; R = s.R[n]; m = R.T @ s.rot.get(n, np.eye(3)) @ R; q = Matrix(m).to_quaternion()
            if n in s.last and s.last[n].dot(q) < 0: q.negate()
            s.last[n] = q.copy(); pb.rotation_quaternion = q; pb.location = Vector(R.T @ np.array(s.loc.get(n, (0, 0, 0)), float)); pb.scale = s.scl.get(n, (1, 1, 1))
            pb.keyframe_insert("rotation_quaternion", frame=fr); pb.keyframe_insert("location", frame=fr); pb.keyframe_insert("scale", frame=fr)

    def clip(s, name, frames, fn, loop):
        """fn(s, t) voi t = chi so khung 0..frames; khung cuoi cua clip lap = khung dau"""
        ac = bpy.data.actions.new(name); ac.use_fake_user = True; s.arm.animation_data_create(); s.arm.animation_data.action = ac; s.last = {}
        for i in range(frames + 1):
            s.start(); fn(s, i % frames if loop else i); [s.solve(b.name) for b in s.b]; s.key(i)
        ac.frame_range = (0, frames); ac.use_frame_range = True; return ac


def track(keys, t, period=None):
    """noi suy muot cac khoa {khung: so|vector}"""
    ks = sorted(keys); v = [np.atleast_1d(np.array(keys[k], float)) for k in ks]
    if period: ks = [ks[-1] - period] + ks + [ks[0] + period]; v = [v[-1]] + v + [v[0]]
    if t <= ks[0]: r = v[0]
    elif t >= ks[-1]: r = v[-1]
    else:
        i = max(j for j in range(len(ks)) if ks[j] <= t); i = min(i, len(ks) - 2); u = (t - ks[i]) / (ks[i + 1] - ks[i])
        def sl(j):
            if 0 < j < len(ks) - 1:
                a, b = v[j] - v[j - 1], v[j + 1] - v[j]; m = (v[j + 1] - v[j - 1]) / (ks[j + 1] - ks[j - 1]); return np.where(a * b <= 0, 0, m)
            return np.zeros_like(v[j])
        h = ks[i + 1] - ks[i]; u2, u3 = u * u, u ** 3; r = (2 * u3 - 3 * u2 + 1) * v[i] + (u3 - 2 * u2 + u) * h * sl(i) + (-2 * u3 + 3 * u2) * v[i + 1] + (u3 - u2) * h * sl(i + 1)
    return float(r[0]) if len(r) == 1 else r


def export_rig(fname, arm, obs, actions):
    sc = bpy.context.scene; sc.render.fps = 30
    arm.animation_data.action = None
    for t in list(arm.animation_data.nla_tracks): arm.animation_data.nla_tracks.remove(t)
    for p in arm.pose.bones: p.matrix_basis = Matrix()
    for a in actions:
        t = arm.animation_data.nla_tracks.new(); t.name = a.name; st = t.strips.new(a.name, 0, a); st.name = a.name
        try:
            if a.slots: st.action_slot = a.slots[0]
        except Exception as e: print("[slot]", e)
    bpy.ops.object.select_all(action='DESELECT')
    for o in [arm] + obs: o.hide_set(False); o.select_set(True)
    bpy.context.view_layer.objects.active = arm
    bpy.ops.export_scene.fbx(filepath=f"{ART}/Models/{fname}.fbx", use_selection=True, axis_forward='-Z', axis_up='Y', apply_unit_scale=True, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=False, object_types={'MESH', 'ARMATURE', 'EMPTY'},
                             mesh_smooth_type='OFF', use_tspace=False, add_leaf_bones=False, primary_bone_axis='Y', secondary_bone_axis='X', armature_nodetype='NULL', bake_anim=True, bake_anim_use_all_bones=True, bake_anim_use_nla_strips=True, bake_anim_use_all_actions=False, bake_anim_force_startend_keying=True, bake_anim_step=1, bake_anim_simplify_factor=0)
    print("[EXPORT]", fname, [(o.name, len(o.data.polygons)) for o in obs], flush=True)


# ------------------------------------------------------------------ mau
def paint(s, ob, mats, base_fn=None, moss=None, cav=(1.15, .75)):
    """mats: ten -> (mau tuyen tinh, kim loai, do bong). Ghi Col, Glow, Mask(kim loai, bong, 0)"""
    P, N = verts(ob), vnorm(ob); D = s.dist(P, (1,)); C = np.zeros((len(P), 3)); M = np.zeros((len(P), 3)); G = np.zeros((len(P), 3)); i1 = D.argmin(0)
    for i, p in enumerate(s.P):
        m = (i1 == i) if p.op == 1 else None
        if p.op == -1:
            f = np.full(len(P), 9.); q = ((P >= p.lo) & (P <= p.hi)).all(1)
            if not q.any(): continue
            f[q] = p.f(P[q, 0], P[q, 1], P[q, 2]); m = f < s.h * .9
            if p.mat is None: continue
        c, me, sm = mats[p.mat]; C[m] = c; M[m] = (me, sm, 0); G[m] = p.glow
    if base_fn: base_fn(P, N, C, M, G)
    cv = s.convex(P, 3); cv2 = s.convex(P, 6); g = (G.max(1) < .05)
    k = 1 + cav[0] * np.clip(cv * 2.2, -.65, .7) + cav[1] * np.clip(cv2 * 1.6, -.6, .5)
    k *= 1 + .20 * noise(P[:, 0], P[:, 1], P[:, 2], 5, 5) + .12 * noise(P[:, 0], P[:, 1], P[:, 2], 13, 15) + .09 * noise(P[:, 0], P[:, 1], P[:, 2], 34, 6)
    C[g] *= np.clip(k, .16, 2.1)[g, None]
    if moss is not None:
        w = np.clip(moss(P, N, cv2), 0, 1) * g * (M[:, 0] < .1); t = (.75 + .5 * noise(P[:, 0], P[:, 1], P[:, 2], 60, 9))[:, None]
        q = np.clip(.5 + .9 * noise(P[:, 0], P[:, 1], P[:, 2], 21, 10) + cv * 1.2, 0, 1)[:, None]; mc = (lin("#2E532C") * (1 - q) + lin("#73803C") * q) * t; C = C * (1 - w[:, None]) + mc * w[:, None]; M[:, 1] = M[:, 1] * (1 - w) + .08 * w
    attr(ob, "Col", np.clip(C, 0, 1)); attr(ob, "Glow", np.clip(G, 0, 1)); attr(ob, "Mask", M)


def textures(b, path, aomix=.85):
    ao = np.clip(b["AO"][..., :1], 0, 1); d = srgb(b["Col"] * (1 - aomix + aomix * ao)); save(d, path + "_D.png"); save(b["N"], path + "_N.png"); save(srgb(b["Glow"] * 1.0), path + "_E.png")
    m = np.zeros(ao.shape[:2] + (4,), F32); m[..., 0] = m[..., 1] = m[..., 2] = b["Mask"][..., 0]; m[..., 3] = b["Mask"][..., 1]; save(m, path + "_M.png", True)


def finish(name, s, tris, mats, base_fn, moss, size=1024, ext=.03, symmetric=True, aodist=.25, voxel=0, hi=None):
    ob = hi or s.mesh(); paint(s, ob, mats, base_fn, moss); print("[HI]", name, len(ob.data.polygons), flush=True)
    g = s.mesh(coarse=True); lo = low(g, tris, name, symmetric, voxel); bpy.data.objects.remove(g); unwrap(lo); b = bake(ob, lo, name, size, ext, aodist=aodist); tex = f"{ART}/Textures/T_{name}"; textures(b, tex)
    lo.data.materials.clear(); lo.data.materials.append(pbr("M_" + name, tex)); ob.hide_render = True; ob.hide_set(True); print("[LO]", name, len(lo.data.polygons), flush=True); return ob, lo


def engrave(ob, s, lines, depth=.012, nx=.25, glow=(1, 0, 0), xmin=.05, skip=None):
    """ranh nut khac tren hai suon: lines = [[(y,z,w)...]] theo hinh chieu ben. Tra cuong do 0..1 moi dinh."""
    P, N = verts(ob), vnorm(ob); w = np.zeros(len(P)); ok = (np.abs(N[:, 0]) > nx) & (np.abs(P[:, 0]) > xmin)
    if skip is not None: ok &= ~skip(P)
    Q = P[ok][:, 1:]; jit = np.stack([noise(P[ok, 0] * 0, Q[:, 0], Q[:, 1], 24, 51), noise(P[ok, 0] * 0, Q[:, 0], Q[:, 1], 24, 52)], 1) * .006; Q = Q + jit; r = np.zeros(len(Q))
    for L in lines:
        L = np.array(L, float)
        for a, b in zip(L[:-1], L[1:]):
            d = b[:2] - a[:2]; t = np.clip(((Q - a[:2]) @ d) / (d @ d), 0, 1); q = np.linalg.norm(Q - a[:2] - t[:, None] * d, axis=1); wd = a[2] + (b[2] - a[2]) * t; r = np.maximum(r, np.clip(1.45 - q / wd, 0, 1))
    w[ok] = r; V = P - N * (depth * ss(0, 1, w))[:, None]; ob.data.vertices.foreach_set("co", V.astype(F32).ravel()); ob.data.update(); return w


def relief(ob, fname, cell=.006):
    """ban do do sau nhin tu ben (+X) de lam phu dieu cho khoi da: luu h(y,z), goc, co o"""
    P = verts(ob); P = P[P[:, 0] > -.02]; lo = P[:, 1:].min(0) - .03; n = np.ceil((P[:, 1:].max(0) + .03 - lo) / cell).astype(int); A = np.full(n, -1.)
    i = ((P[:, 1:] - lo) / cell).astype(int); np.maximum.at(A, (i[:, 0], i[:, 1]), P[:, 0])
    for _ in range(2):
        B = np.pad(A, 1, constant_values=-1); W = [B[1 + a:B.shape[0] - 1 + a, 1 + b:B.shape[1] - 1 + b] for a in (-1, 0, 1) for b in (-1, 0, 1)]; m = np.max(W, 0); c = sum((w >= 0).astype(int) for w in W); A = np.where((A < 0) & (c >= 5), m, A)
    np.savez(HERE + "/" + fname, h=A, lo=lo, cell=cell)
