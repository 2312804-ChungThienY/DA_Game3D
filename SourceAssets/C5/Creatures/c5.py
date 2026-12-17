# -*- coding: utf-8 -*-
"""Lop mong cho sinh vat chuong 5: dung lai cl/ca (C1C2) nhung xuat sang Art/Chapter05, them vai mong va vong trong."""
import os, sys
_H = os.path.dirname(os.path.abspath(__file__)).replace("\\", "/"); sys.path.insert(0, _H + "/../../C1C2/Creatures")
import cl, enemy_lib as E
for M in (E, cl): M.ART = E.ROOT + "/Assets/_Project/Art/Chapter05/Creatures"; M.QA = E.ROOT + "/docs/qa/c5/blender"; M.HERE = _H
import ca
from ca import *
ART, QA, HERE = E.ART, E.QA, _H
TEX = ART + "/Textures"
for d in (ART + "/Models", TEX, QA): os.makedirs(d, exist_ok=True)


def grid(name, fn, nu, nv, uv, wfn, keep=None):
    """tam vai: fn(u,v)->diem, u,v 0..1; uv=(u0,v0,u1,v1) vung tren texture (v=0 o tren); wfn(u,v,p)->{xuong: trong so}"""
    V = [fn(i / nu, j / nv) for j in range(nv + 1) for i in range(nu + 1)]; F = []; W = [wfn(i / nu, j / nv, V[j * (nu + 1) + i]) for j in range(nv + 1) for i in range(nu + 1)]
    for j in range(nv):
        for i in range(nu):
            if keep and not keep((i + .5) / nu, (j + .5) / nv): continue
            a = j * (nu + 1) + i; F.append((a, a + 1, a + nu + 2, a + nu + 1))
    me = bpy.data.meshes.new(name); me.from_pydata([tuple(map(float, v)) for v in V], [], F); L = me.uv_layers.new(name="UVMap")
    for f in me.polygons:
        for l in f.loop_indices: k = me.loops[l].vertex_index; i, j = k % (nu + 1), k // (nu + 1); L.data[l].uv = (uv[0] + (uv[2] - uv[0]) * i / nu, 1 - (uv[1] + (uv[3] - uv[1]) * j / nv))
    ob = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(ob)
    for i, w in enumerate(W):
        for b, x in w.items():
            if x > .01: (ob.vertex_groups.get(b) or ob.vertex_groups.new(name=b)).add([i], float(x), 'REPLACE')
    me.polygons.foreach_set("use_smooth", np.ones(len(me.polygons), bool)); return ob


def join(obs, name, arm=None):
    bpy.ops.object.select_all(action='DESELECT'); [o.select_set(True) for o in obs]; bpy.context.view_layer.objects.active = obs[0]
    if len(obs) > 1: bpy.ops.object.join()
    o = obs[0]; o.name = o.data.name = name; bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.triangulate(bm, faces=bm.faces); bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context='VERTS'); bm.to_mesh(o.data); bm.free()
    if arm: o.parent = arm; o.modifiers.new("Armature", 'ARMATURE').object = arm
    print("[JOIN]", name, len(o.data.polygons)); return o


def nrm(h, k=6.):
    """anh normal tu do cao (hang 0 = duoi)"""
    gy, gx = np.gradient(h.astype(float)); n = np.stack([-gx * k, -gy * k, np.ones_like(h, float)], 2); n /= np.linalg.norm(n, axis=2, keepdims=True); return (n * .5 + .5).astype(F32)


def clothmat(name, base, alpha=True, rough=.85):
    m = bpy.data.materials.new(name); m.use_nodes = True; t = m.node_tree; p = next(n for n in t.nodes if n.type == 'BSDF_PRINCIPLED'); p.inputs["Roughness"].default_value = rough
    i = t.nodes.new("ShaderNodeTexImage"); i.image = bpy.data.images.load(base + "_D.png"); t.links.new(i.outputs[0], p.inputs["Base Color"])
    if alpha: t.links.new(i.outputs[1], p.inputs["Alpha"])
    if os.path.exists(base + "_N.png"): k = t.nodes.new("ShaderNodeTexImage"); k.image = bpy.data.images.load(base + "_N.png"); k.image.colorspace_settings.name = 'Non-Color'; q = t.nodes.new("ShaderNodeNormalMap"); t.links.new(k.outputs[0], q.inputs["Color"]); t.links.new(q.outputs[0], p.inputs["Normal"])
    return m


def seg2(X, Y, L):
    """cuong do net 0..1 cua cac duong gap khuc L=[[(x,y,w)]] tren luoi X,Y"""
    r = np.zeros_like(X, float)
    for l in L:
        l = np.array(l, float)
        for a, b in zip(l[:-1], l[1:]):
            d = b[:2] - a[:2]; t = np.clip(((X - a[0]) * d[0] + (Y - a[1]) * d[1]) / max(d @ d, 1e-12), 0, 1); r = np.maximum(r, np.clip(1.6 - np.hypot(X - a[0] - d[0] * t, Y - a[1] - d[1] * t) / (a[2] + (b[2] - a[2]) * t), 0, 1))
    return r


def arcsdf(s, c, r0, r1, y0, y1, a0, a1, jag, mat="gold", bone="Root", seed=0, k=.004, rd=.012):
    """doan vanh tron trong mat XZ (goc do tu +Z sang +X), hai dau gay rang cua"""
    cx, cy, cz = c; rm, hr, hy = (r0 + r1) / 2, (r1 - r0) / 2, (y1 - y0) / 2; am, ha = math.radians((a0 + a1) / 2), math.radians((a1 - a0) / 2)
    def f(X, Y, Z):
        x, z = X - cx, Z - cz; r = np.sqrt(x * x + z * z); a = np.arctan2(x, z) - am; a = (a + np.pi) % (2 * np.pi) - np.pi
        j = jag * (np.abs(((r - r0) / (r1 - r0) * 3.3 + seed * .37 + .3 * np.sign(a)) % 1 - .5) * 2 - .5 + .5 * np.sin(r * 71 + seed * 2.1 + np.sign(a)))
        g0 = np.abs(r - rm) - hr + rd; g1 = np.abs(Y - cy - (y0 + y1) / 2) - hy + rd; g2 = (np.abs(a) - ha) * rm + j + rd
        return (np.sqrt(np.maximum(g0, 0) ** 2 + np.maximum(g1, 0) ** 2 + np.maximum(g2, 0) ** 2) + np.minimum(np.maximum(np.maximum(g0, g1), g2), 0) - rd).astype(F32)
    s._add(f, (cx - r1, cy + y0, cz - r1), (cx + r1, cy + y1, cz + r1), k, mat, bone)


def skinq(s, ob, arm, names, smooth=3, soft=.03): skin(ob, arm, s.weights(verts(ob), names, soft), names, smooth=smooth)


def islands(ob):
    bm = bmesh.new(); bm.from_mesh(ob.data); seen = set(); R = []
    for v in bm.verts:
        if v.index in seen: continue
        st, isl = [v], [v.index]; seen.add(v.index)
        while st:
            for e in st.pop().link_edges:
                for z in e.verts:
                    if z.index not in seen: seen.add(z.index); st.append(z); isl.append(z.index)
        R.append(isl)
    bm.free(); return R


def turn(tag, target, width, size=(760, 1000), views=(("front", (0, -1, .03)), ("side", (-1, 0, .03)), ("back", (0, 1, .03)), ("34", (.75, -1, .12))), close=None):
    studio(size); F = []
    for n, d in views: F.append(f"{QA}/tmp_{tag}_{n}.png"); shot(F[-1], target, d, width)
    if close: F.append(f"{QA}/tmp_{tag}_close.png"); shot(F[-1], *close)
    sheet(F, f"{QA}/{tag}_sheet.png", len(F)); [os.remove(f) for f in F]
