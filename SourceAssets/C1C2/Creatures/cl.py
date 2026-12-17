# -*- coding: utf-8 -*-
"""Lop mong tren C3C4/Folk/enemy_lib: doi thu muc xuat, them soi khoi uon luon va doi ten xuong .L -> _L."""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__)).replace("\\", "/"); sys.path.insert(0, HERE + "/../../C3C4/Folk")
import enemy_lib as E
E.ART = E.ROOT + "/Assets/_Project/Art/Chapter01_02/Creatures"; E.QA = E.ROOT + "/docs/qa/c1c2_pdf/blender"; E.HERE = HERE
for d in (E.ART + "/Models", E.ART + "/Textures", E.QA): os.makedirs(d, exist_ok=True)
from enemy_lib import *
ART, QA = E.ART, E.QA
DRAFT = "draft" in sys.argv


def wisp(s, p, d, L, r, bone, up=(0, 0, 1), amp=.22, ph=0., waves=1.1, mir=False, mat="smoke", k=.02, hook=.5, n=13, flat=None):
    """luoi khoi: di theo d, uon song trong mat (d, up), nhon dau, cuoi co moc cong"""
    d = np.array(d, float); d /= np.linalg.norm(d); u = np.array(up, float); u -= d * (u @ d); u /= np.linalg.norm(u); P, R = [], []
    for i in range(n):
        t = i / (n - 1); w = amp * L * math.sin(2 * math.pi * waves * t + ph) * t ** .7 - amp * L * 0
        P.append(np.array(p, float) + d * L * t * (1 - .12 * hook * t * t) + u * (w + hook * .25 * L * t ** 3)); R.append(max(.0028, r * (1 - t) ** .72 * (1 + .25 * math.sin(t * 9 + ph))))
    s.chain(P, R, n=n, bone=bone, mir=mir, k=k, mat=mat, smooth=False, sq=flat)


def rename_bones(arm):
    for b in arm.data.bones:
        if b.name.endswith((".L", ".R")): b.name = b.name[:-2] + "_" + b.name[-1]


def rigid(o, arm, bone):
    """luoi rieng gan cung 100% vao mot xuong bang trong so (Unity nhan SkinnedMeshRenderer hoac MeshRenderer con deu duoc)"""
    o.parent = arm; o.parent_type = 'BONE'; o.parent_bone = bone; bpy.context.view_layer.update(); o.matrix_world = Matrix()
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.object.origin_set(type='ORIGIN_GEOMETRY', center='BOUNDS')


def sheet(paths, out, cols=3):
    ims = []
    for p in paths:
        i = bpy.data.images.load(p); w, h = i.size; a = np.empty(w * h * 4, F32); i.pixels.foreach_get(a); ims.append(a.reshape(h, w, 4)[..., :3]); bpy.data.images.remove(i)
    while len(ims) % cols: ims.append(np.ones_like(ims[0]))
    rows = [np.concatenate(ims[i:i + cols], 1) for i in range(0, len(ims), cols)]; save(np.concatenate(rows[::-1], 0), out)


class Smoke:
    """Cac dai khoi luoi thap (thiet dien thoi det) uon cuon, UV doc theo dai, vat lieu trong suot rieng."""
    def __init__(s): s.V, s.F, s.U, s.W = [], [], [], []

    def add(s, p, d, L, r, bone, up=(0, 0, 1), amp=46, waves=1.1, ph=0., hook=110, seg=8, flat=.42, mir=False, lag=None, lagw=.5, k0=.35):
        """amp: bien do doi huong (do); hook: goc cuon them o ngon; lag = xuong nhan mot phan trong so o ngon"""
        d = np.array(d, float); d /= np.linalg.norm(d); u = np.array(up, float); u -= d * (u @ d); u /= np.linalg.norm(u); n = np.cross(d, u)
        for q in ((1, -1) if mir else (1,)):
            S = np.array([q, 1, 1]); c = np.array(p, float); M = 40; P, T = [c.copy()], []
            for i in range(M):
                t = i / (M - 1); a = math.radians(amp * (math.sin(2 * math.pi * waves * t + ph) - math.sin(ph)) * min(1, t * 2.5) + hook * t ** 2.6); h = d * math.cos(a) + u * math.sin(a); T.append(h); c = c + h * L * 1.25 / M; P.append(c.copy())
            b0 = len(s.V); nm = lambda b: b if not b.endswith("*") else b[:-1] + (".L" if q > 0 else ".R")
            for j in range(seg + 1):
                t = j / seg; i = min(int(t * M), M - 1); h = T[i]; sd = np.cross(n, h); sd /= np.linalg.norm(sd); w = r * (k0 + (1 - k0) * math.sin(math.pi * min(1, t * 1.9 + .18))) * (1 - t) ** .55 * 1.2 if t > .15 else r * (.95 + .9 * t)
                w = max(w, .002)
                for e, (a, b) in enumerate(((1, 0), (0, flat), (-1, 0), (0, -flat))):
                    s.V.append((P[i] + sd * w * a + n * w * b) * S); s.U.append((e * .25, t)); lw = lagw * t ** 1.3 if lag else 0; s.W.append([(nm(bone), 1 - lw)] + ([(nm(lag), lw)] if lag else []))
            for j in range(seg):
                for e in range(4):
                    a, b, c_, d_ = b0 + j * 4 + e, b0 + j * 4 + (e + 1) % 4, b0 + (j + 1) * 4 + (e + 1) % 4, b0 + (j + 1) * 4 + e
                    s.F.append((a, b, c_, d_) if q > 0 else (d_, c_, b, a))

    def build(s, name, tex, names, arm, emit=.3):
        me = bpy.data.meshes.new(name); me.from_pydata([tuple(v) for v in s.V], [], s.F); uv = me.uv_layers.new(name="UVMap")
        for f in me.polygons:
            m = max(s.U[me.loops[l].vertex_index][0] for l in f.loop_indices)
            for l in f.loop_indices:
                a = s.U[me.loops[l].vertex_index]; uv.data[l].uv = (1. if (m > .7 and a[0] < .1) else a[0], a[1])
        bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bmesh.ops.triangulate(bm, faces=bm.faces); bm.to_mesh(me); bm.free()
        me.polygons.foreach_set("use_smooth", np.ones(len(me.polygons), bool)); ob = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(ob)
        for b in names: ob.vertex_groups.new(name=b)
        for i, w in enumerate(s.W):
            for b, x in w: ob.vertex_groups[b].add([i], x, 'ADD')
        ob.parent = arm; ob.modifiers.new("Armature", 'ARMATURE').object = arm
        m = bpy.data.materials.new("M_" + name); m.use_nodes = True; t = m.node_tree; p = next(n for n in t.nodes if n.type == 'BSDF_PRINCIPLED'); i = t.nodes.new("ShaderNodeTexImage"); i.image = bpy.data.images.load(tex, check_existing=True); t.links.new(i.outputs[0], p.inputs["Base Color"]); t.links.new(i.outputs[1], p.inputs["Alpha"]); p.inputs["Roughness"].default_value = .8
        me.materials.append(m); print("[SMOKE]", name, len(me.polygons)); return ob


def smoke_tex(path, c0, c1, c2, seed=3, tipfade=.55):
    """RGBA 256: V=0 goc dam mau than -> V=1 ngon tan; van doc"""
    n = 256; v, u = np.meshgrid(np.linspace(0, 1, n), np.linspace(0, 1, n), indexing='ij'); a = 2 * np.pi * u
    f = noise(np.cos(a) * .6, np.sin(a) * .6, v * .9, 5, seed) + .5 * noise(np.cos(a), np.sin(a), v * 1.6, 9, seed + 1); w = np.clip(v * 1.15 + .25 * f, 0, 1)[..., None]; e = np.clip(f * 1.4 + .1, 0, 1)[..., None]
    C = lin(c0) * (1 - w) + lin(c1) * w; C = C * (1 - .55 * e) + lin(c2) * .55 * e; A = np.clip(1.02 - ss(tipfade, 1.02, v + .12 * f) * .92, 0, 1); save(np.concatenate([srgb(C), A[..., None]], 2).astype(F32), path, True)


def lines_xz(P, L):
    """khoang cach (theo hinh chieu XZ) toi cac duong gap khuc L=[[(x,z,w)..]] -> 0..1 cuong do net"""
    r = np.zeros(len(P)); Q = P[:, [0, 2]]
    for l in L:
        l = np.array(l, float)
        for a, b in zip(l[:-1], l[1:]):
            d = b[:2] - a[:2]; m = (np.abs(Q - (a[:2] + b[:2]) / 2).max(1) < np.linalg.norm(d) + .03)
            if not m.any(): continue
            q = Q[m]; t = np.clip(((q - a[:2]) @ d) / max(d @ d, 1e-12), 0, 1); r[m] = np.maximum(r[m], np.clip(1.6 - np.linalg.norm(q - a[:2] - t[:, None] * d, axis=1) / (a[2] + (b[2] - a[2]) * t), 0, 1))
    return r


def sp2(cx, cz, R, turns, start, hand=1, w=.0028, n=40, r1=.12):
    o = []
    for i in range(n):
        t = i / (n - 1); a = math.radians(start) + hand * turns * 2 * math.pi * t; r = R * (1 - t * (1 - r1)); o.append((cx + r * math.sin(a), cz + r * math.cos(a), w))
    return o


def mirx(L): return L + [[(-x, z, w) for x, z, w in l] for l in L]
