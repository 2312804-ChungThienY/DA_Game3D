# -*- coding: utf-8 -*-
"""Khung chung cho hai trum: dung lai enemy_lib, doi thu muc xuat, them tien ich than ran (xuong phang, duong tam)."""
import sys, os; HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE + "/../Folk")
import enemy_lib as L
from enemy_lib import *
ART = L.ART = L.ROOT + "/Assets/_Project/Art/Chapter03_04/Boss"; QA = L.QA = L.ROOT + "/docs/qa/c34_boss"; HERE = os.path.dirname(os.path.abspath(__file__))
for d in (ART + "/Models", ART + "/Textures", QA): os.makedirs(d, exist_ok=True)


def instance(src, name, scale, off, rename, flip=False):
    """nhan ban luoi (kem nhom dinh, UV) -> doi ti le, dich, doi ten xuong"""
    ob = src.copy(); ob.data = src.data.copy(); ob.name = name; bpy.context.scene.collection.objects.link(ob); ob.hide_set(False)
    V = verts(ob) * scale + np.array(off); ob.data.vertices.foreach_set("co", V.astype(F32).ravel()); ob.data.update()
    for g in ob.vertex_groups: g.name = rename(g.name)
    return ob


def join(obs, name):
    bpy.ops.object.select_all(action='DESELECT')
    for o in obs: o.select_set(True)
    bpy.context.view_layer.objects.active = obs[0]; bpy.ops.object.join(); obs[0].name = obs[0].data.name = name; return obs[0]


def groups(ob, W, bones):
    W = W.copy(); o = np.argsort(-W, 1)[:, 4:]; np.put_along_axis(W, o, 0, 1); W[W < .02] = 0; W /= W.sum(1, keepdims=True)
    for i, b in enumerate(bones):
        nz = np.nonzero(W[:, i])[0]
        if not len(nz): continue
        g = ob.vertex_groups.new(name=b)
        for v in nz: g.add([int(v)], float(W[v, i]), 'REPLACE')


def attach(ob, arm): ob.parent = arm; m = ob.modifiers.new("Armature", 'ARMATURE'); m.object = arm


class Curve:
    """duong tam than: noi suy Catmull-Rom qua diem dieu khien, lay mau deu theo do dai"""
    def __init__(s, pts, n=240, fromhead=False):
        P = spline(pts, n); d = np.linalg.norm(np.diff(P, axis=0), axis=1); s.L = np.concatenate([[0], np.cumsum(d)]); s.P = P
        T = np.gradient(P, axis=0); T /= np.maximum(np.linalg.norm(T, axis=1, keepdims=True), 1e-9); s.T = T
        # phap tuyen lung van chuyen song song tu duoi len dau, bat dau = +Z
        U = np.zeros_like(P); u = np.array([0, 0, 1.]); u = u - T[-1] * (u @ T[-1]); u /= np.linalg.norm(u); U[-1] = u
        for i in range(len(P) - 2, -1, -1): u = u - T[i] * (u @ T[i]); u /= np.linalg.norm(u); U[i] = u
        if fromhead:
            u = np.array([0, 0, 1.]); u = u - T[0] * (u @ T[0]); u /= np.linalg.norm(u); U[0] = u
            for i in range(1, len(P)): u = u - T[i] * (u @ T[i]); u /= np.linalg.norm(u); U[i] = u
        s.U = U
    def at(s, q):
        if q > s.L[-1]: return s.P[-1] + s.T[-1] * (q - s.L[-1]), s.T[-1], s.U[-1]
        if q < 0: return s.P[0] + s.T[0] * q, s.T[0], s.U[0]
        f = lambda A: np.array([np.interp(q, s.L, A[:, i]) for i in range(3)]); t = f(s.T); t /= np.linalg.norm(t); u = f(s.U); u -= t * (u @ t); return f(s.P), t, u / np.linalg.norm(u)


def basis(back, up):
    """khung xuong: +Y = huong ve duoi, +Z = lung; tu the nghi = don vi"""
    y = back / np.linalg.norm(back); z = up - y * (up @ y); z /= np.linalg.norm(z); x = np.cross(y, z); return np.stack([x, y, z], 1)


_bake = L.bake
def bake(*a, **k):
    """lap cac diem tia bake bi truot (den tuyet doi) bang trung binh lan can"""
    o = _bake(*a, **k); ao = o["AO"][..., 0]; bad = ao < .03
    for _ in range(16):
        if not bad.any(): break
        w = (~bad).astype(F32); c = sum(np.roll(w, s, x) for x in (0, 1) for s in (1, -1)); t = sum(np.roll(ao * w, s, x) for x in (0, 1) for s in (1, -1)); m = bad & (c > 0); ao[m] = t[m] / c[m]; bad &= ~m
    o["AO"] = np.repeat(ao[..., None], 3, 2); ok = o["Col"].max(2) > 1e-5; n0 = int((~ok).sum()); A = {q: v.copy() for q, v in o.items()}
    for _ in range(24):
        if ok.all(): break
        c = sum(np.roll(ok, s, x).astype(F32) for x in (0, 1) for s in (1, -1)); new = ~ok & (c > 0)
        for q, v in A.items(): m = v * ok[..., None]; t = sum(np.roll(m, s, x) for x in (0, 1) for s in (1, -1)); v[new] = t[new] / c[new][:, None]
        ok |= new
    return A
L.bake = bake


class Web:
    """mang vay dang luoi: cac gan (goc, giua, ngon) noi bang mang mep luon; hai mat + gan noi gan"""
    def __init__(s): s.V, s.F, s.UV, s.G = [], [], [], []
    def add(s, rays, bone, sag=.34, na=6, nv=6, th=.022, mir=False, nrm=None):
        for q in ((1, -1) if mir else (1,)):
            R = [np.array(r, float) * [q, 1, 1] for r in rays]; ray = lambda i, v: (1 - v) ** 2 * R[i][0] + 2 * v * (1 - v) * R[i][1] + v * v * R[i][2]
            b = bone.replace("*", ".L" if q > 0 else ".R") if isinstance(bone, str) else bone
            for i in range(len(R) - 1):
                g = np.zeros((na + 1, nv + 1, 3))
                for a in range(na + 1):
                    u = a / na; k = 1 - sag * 4 * u * (1 - u)
                    for j in range(nv + 1): v = j / nv * k; g[a, j] = ray(i, v) * (1 - u) + ray(i + 1, v) * u
                N = np.cross(np.gradient(g, axis=0), np.gradient(g, axis=1)); N /= np.maximum(np.linalg.norm(N, axis=2, keepdims=True), 1e-9)
                for side in (1, -1):
                    o = len(s.V)
                    for a in range(na + 1):
                        for j in range(nv + 1):
                            u = a / na; e = min(u, 1 - u) * na; t = th * (2.1 if e < .01 else .55) * (1 - .9 * j / nv) * (0 if j == nv else 1)
                            s.V.append(g[a, j] + N[a, j] * t * side); s.UV.append((u, j / nv)); s.G.append(b)
                    for a in range(na):
                        for j in range(nv): f = [o + a * (nv + 1) + j, o + (a + 1) * (nv + 1) + j, o + (a + 1) * (nv + 1) + j + 1, o + a * (nv + 1) + j + 1]; s.F.append(f if side > 0 else f[::-1])
    def mesh(s, name, weight):
        """weight(bone, diem) -> {xuong: w}"""
        me = bpy.data.meshes.new(name); me.from_pydata([tuple(v) for v in s.V], [], s.F); ob = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(ob); uv = me.uv_layers.new(name="UVMap")
        for l in me.loops: uv.data[l.index].uv = s.UV[l.vertex_index]
        for i, (b, v) in enumerate(zip(s.G, s.V)):
            for n, w in weight(b, v).items():
                if w > .02: (ob.vertex_groups.get(n) or ob.vertex_groups.new(name=n)).add([i], float(w), 'REPLACE')
        me.polygons.foreach_set("use_smooth", np.ones(len(me.polygons), bool)); bpy.ops.object.select_all(action='DESELECT'); ob.select_set(True); bpy.context.view_layer.objects.active = ob; bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.mesh.quads_convert_to_tris(); bpy.ops.object.mode_set(mode='OBJECT'); return ob


def web_texture(path, size=1024):
    y, x = np.mgrid[0:size, 0:size] / size; e = np.minimum(x, 1 - x); z = x * 0
    fib = np.abs(noise(x * 1.0, y * .16, z, 34, 4)); n = noise(x, y, z, 6, 9)
    c = lin("#6E3F2C")[None, None] * (1 - y[..., None]) + lin("#A96E46")[None, None] * y[..., None]; c = c * (1.02 + .30 * n - .42 * np.clip(.22 - fib, 0, 1) / .22 * .6)[..., None]
    ray = np.clip(1.3 - e / (.075 * (1 - .75 * y) + .012), 0, 1)[..., None]; c = c * (1 - ray) + lin("#3B261C") * ray * (1 + .2 * n)[..., None]
    rim = ss(.90, 1., y)[..., None] * (1 - ray); c = c * (1 - .5 * rim) + lin("#D9A070") * .5 * rim; root = ss(.16, .0, y)[..., None]; c = c * (1 - root) + lin("#2E5A50") * root
    save(srgb(c), path + "_D.png"); h = ray[..., 0] * 1.0 + np.clip(fib, 0, .22) * .8; gx, gy = np.gradient(h, axis=1) * size * .010, np.gradient(h, axis=0) * size * .010; N = np.stack([-gx, -gy, np.ones_like(gx)], 2); N /= np.linalg.norm(N, axis=2, keepdims=True); save(N * .5 + .5, path + "_N.png")
    m = np.zeros((size, size, 4), F32); m[..., 3] = .42; save(m, path + "_M.png", True); g = lin("#1E7F78")[None, None] * (ss(.5, 1, y) * .10)[..., None]; save(srgb(g * np.ones((size, size, 1))), path + "_E.png")


_unwrap = L.unwrap
def unwrap(ob, angle=66, margin=.006):
    """UV, kiem tra mat chong nhau trong cung dao; giam goc chieu toi khi gan het chong"""
    for a in (60, 45, 35, 25):
        _unwrap(ob, a, .004); bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.context.scene.tool_settings.use_uv_select_sync = False
        try: bpy.ops.uv.select_overlap()
        except Exception as e: print("[UV]", e)
        bm = bmesh.from_edit_mesh(ob.data); uv = bm.loops.layers.uv.active; n = sum(all(getattr(l, "uv_select_vert", False) for l in f.loops) for f in bm.faces); bpy.ops.object.mode_set(mode='OBJECT'); print("[UV]", ob.name, a, "overlap", n, flush=True)
        if n < 8: break
L.unwrap = unwrap
