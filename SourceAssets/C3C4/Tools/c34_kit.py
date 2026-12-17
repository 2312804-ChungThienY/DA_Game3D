# -*- coding: utf-8 -*-
"""Sơn Đoòng C3/C4 — Blender production kit.

Builds every chapter 3/4 model procedurally (mid-poly, bevelled) and exports FBX
(-Z forward, Y up, apply unit/transform) into Assets/_Project/Art/Chapter03_04/Models.

Geometry is authored directly in UNITY space (x right, y up, z forward) and converted
to Blender space at the end of every object: blender = (-ux, -uz, uy).
Run inside Blender:  exec(open(PATH).read(), {"ONLY": None})  (ONLY = list of model names)
"""
import bpy, bmesh, math, random, os
from mathutils import Vector, Matrix

ROOT = r"D:/Phat_trien_game_nang_cao/DA_Game3D_New/DA_Game3D"
OUT = ROOT + "/Assets/_Project/Art/Chapter03_04/Models"
BLEND = ROOT + "/SourceAssets/C3C4/Blender/C34_Kit.blend"
os.makedirs(OUT, exist_ok=True)
os.makedirs(os.path.dirname(BLEND), exist_ok=True)

PI = math.pi
U2B = Matrix(((-1, 0, 0, 0), (0, 0, -1, 0), (0, 1, 0, 0), (0, 0, 0, 1)))

# ---------------------------------------------------------------- materials
MATS = {
    "M34_Limestone": "#4B4E4B", "M34_EarthOld": "#665544", "M34_MossOld": "#54683B",
    "M34_RuneGlow": "#F28C28", "M34_Warning": "#D94A26", "M34_Bronze": "#C99D52",
    "M34_BronzePatina": "#4E6B58", "M34_Wood": "#6B4A2E", "M34_Iron": "#2A2C2E",
    "M34_EmberGlow": "#E8641E", "M34_WetStone": "#1F2D33", "M34_DarkLime": "#333A3A",
    "M34_MossGlow": "#27A89E", "M34_Crystal": "#B82E7A", "M34_JadeGlow": "#3CE3E6",
    "M34_PatinaCyan": "#225A5E", "M34_WoodWet": "#4A3A2A", "M34_Rope": "#8A7550",
    "M34_RetDa_Stone": "#55574F", "M34_RetDa_Glow": "#FF7A1A", "M34_TL_Scale": "#2F6B5E",
    "M34_TL_Belly": "#B89A62", "M34_TL_Fin": "#7A5BD9", "M34_TL_Eye": "#C77DFF",
    "M34_StatueBronze": "#7E7442", "M34_StatueStone": "#4B4E4B", "M34_GemAmber": "#FFA21F",
    "M34_GemCyan": "#3CE3E6", "M34_StatueBronzeTeal": "#4F7F7A", "M34_DrumStone": "#6E6A5C", "M34_WeatheredLime": "#7A7D73",
}


def hexcol(h):
    h = h.lstrip('#')
    c = [int(h[i:i + 2], 16) / 255.0 for i in (0, 2, 4)]
    return [((x / 12.92) if x <= 0.04045 else ((x + 0.055) / 1.055) ** 2.4) for x in c] + [1.0]


def material(name):
    m = bpy.data.materials.get(name)
    if m is None:
        m = bpy.data.materials.new(name)
        m.use_nodes = True
        bsdf = next(n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
        bsdf.inputs["Base Color"].default_value = hexcol(MATS[name])
        if "Glow" in name or name in ("M34_Crystal", "M34_GemAmber", "M34_GemCyan", "M34_TL_Eye", "M34_Warning"):
            for key in ("Emission Color", "Emission"):
                if key in bsdf.inputs:
                    bsdf.inputs[key].default_value = hexcol(MATS[name])
                    break
            if "Emission Strength" in bsdf.inputs:
                bsdf.inputs["Emission Strength"].default_value = 2.0
        m.diffuse_color = hexcol(MATS[name])
    return m


# ---------------------------------------------------------------- mesh builder (Unity space)
def euler(rot):
    rx, ry, rz = [math.radians(a) for a in rot]
    return Matrix.Rotation(ry, 4, 'Y') @ Matrix.Rotation(rx, 4, 'X') @ Matrix.Rotation(rz, 4, 'Z')


class Mesh:
    def __init__(self):
        self.bm = bmesh.new()
        self.mats = []
        self.tmpme = bpy.data.meshes.new("_tmp_c34")

    def mi(self, mat):
        if mat not in self.mats:
            self.mats.append(mat)
        return self.mats.index(mat)

    def _merge(self, tmp, mat, bevel=0.0, smooth=False):
        if bevel > 0:
            bmesh.ops.bevel(tmp, geom=list(tmp.edges), offset=bevel, offset_type='OFFSET', segments=1,
                            profile=0.5, affect='EDGES', clamp_overlap=True)
        idx = self.mi(mat)
        for f in tmp.faces:
            f.material_index = idx
            f.smooth = smooth
        tmp.to_mesh(self.tmpme)
        tmp.free()
        self.bm.from_mesh(self.tmpme)

    # all prims: c = centre (Unity), rot = Unity euler degrees
    def box(self, c, s, mat, bevel=0.05, rot=(0, 0, 0)):
        tmp = bmesh.new()
        M = Matrix.Translation(Vector(c)) @ euler(rot) @ Matrix.Diagonal((s[0], s[1], s[2], 1))
        bmesh.ops.create_cube(tmp, size=1.0, matrix=M)
        b = min(bevel, min(s) * 0.3)
        self._merge(tmp, mat, b)

    def bmin(self, mn, mx, mat, bevel=0.05):
        c = [(mn[i] + mx[i]) / 2 for i in range(3)]
        s = [abs(mx[i] - mn[i]) for i in range(3)]
        self.box(c, s, mat, bevel)

    def cyl(self, c, r, h, mat, seg=8, r2=None, rot=(0, 0, 0), bevel=0.0, caps=True):
        tmp = bmesh.new()
        M = Matrix.Translation(Vector(c)) @ euler(rot) @ Matrix.Rotation(-PI / 2, 4, 'X')
        bmesh.ops.create_cone(tmp, cap_ends=caps, cap_tris=False, segments=seg, radius1=r,
                              radius2=(r if r2 is None else r2), depth=h, matrix=M)
        self._merge(tmp, mat, bevel)

    def sphere(self, c, r, mat, sub=2, scale=(1, 1, 1), rot=(0, 0, 0), jitter=0.0, seed=1, smooth=False):
        tmp = bmesh.new()
        bmesh.ops.create_icosphere(tmp, subdivisions=sub, radius=1.0)
        rnd = random.Random(seed)
        for v in tmp.verts:
            k = 1.0 + (rnd.uniform(-jitter, jitter) if jitter else 0.0)
            v.co = v.co * k
        M = Matrix.Translation(Vector(c)) @ euler(rot) @ Matrix.Diagonal((r * scale[0], r * scale[1], r * scale[2], 1))
        bmesh.ops.transform(tmp, matrix=M, verts=tmp.verts)
        self._merge(tmp, mat, 0, smooth)

    def rock(self, c, r, mat, seed=1, scale=(1, 1, 1), rot=(0, 0, 0), sub=1, jitter=0.22):
        self.sphere(c, r, mat, sub=sub, scale=scale, rot=rot, jitter=jitter, seed=seed)

    def prism(self, pts, depth, mat, origin=(0, 0, 0), rot=(0, 0, 0), bevel=0.0):
        """Polygon pts (x,y) in local XY plane, extruded along local +Z by depth (centred)."""
        tmp = bmesh.new()
        vs = [tmp.verts.new((p[0], p[1], -depth / 2)) for p in pts]
        f = tmp.faces.new(vs)
        ext = bmesh.ops.extrude_face_region(tmp, geom=[f])
        top = [e for e in ext["geom"] if isinstance(e, bmesh.types.BMVert)]
        for v in top:
            v.co.z += depth
        bmesh.ops.recalc_face_normals(tmp, faces=tmp.faces)
        M = Matrix.Translation(Vector(origin)) @ euler(rot)
        bmesh.ops.transform(tmp, matrix=M, verts=tmp.verts)
        self._merge(tmp, mat, bevel)

    def torus(self, c, R, r, mat, seg=16, seg2=6, rot=(0, 0, 0), arc=2 * PI, sx=1.0):
        tmp = bmesh.new()
        rings = []
        closed = abs(arc - 2 * PI) < 1e-4
        n = seg if closed else seg + 1
        for i in range(n):
            a = arc * i / seg
            ring = []
            for j in range(seg2):
                b = 2 * PI * j / seg2
                rr = R + r * math.cos(b)
                ring.append(tmp.verts.new((rr * math.cos(a) * sx, r * math.sin(b), rr * math.sin(a))))
            rings.append(ring)
        for i in range(n if closed else n - 1):
            a, b = rings[i], rings[(i + 1) % n]
            for j in range(seg2):
                tmp.faces.new((a[j], a[(j + 1) % seg2], b[(j + 1) % seg2], b[j]))
        if not closed:
            tmp.faces.new(list(reversed(rings[0])))
            tmp.faces.new(rings[-1])
        bmesh.ops.recalc_face_normals(tmp, faces=tmp.faces)
        M = Matrix.Translation(Vector(c)) @ euler(rot)
        bmesh.ops.transform(tmp, matrix=M, verts=tmp.verts)
        self._merge(tmp, mat)

    def loft(self, sections, mat, cap=True, closed=True):
        """sections: list of point lists (same count). Quads between consecutive sections."""
        tmp = bmesh.new()
        rings = [[tmp.verts.new(p) for p in s] for s in sections]
        n = len(sections[0])
        for i in range(len(rings) - 1):
            a, b = rings[i], rings[i + 1]
            for j in range(n if closed else n - 1):
                k = (j + 1) % n
                tmp.faces.new((a[j], a[k], b[k], b[j]))
        if cap and closed:
            tmp.faces.new(rings[0])
            tmp.faces.new(list(reversed(rings[-1])))
        bmesh.ops.recalc_face_normals(tmp, faces=tmp.faces)
        self._merge(tmp, mat)

    def finish(self, name, pivot=(0, 0, 0), tile=2.0, collection=None):
        bm = self.bm
        # box-projected UVs in Unity space (world metres / tile)
        uv = bm.loops.layers.uv.verify()
        bm.normal_update()
        for f in bm.faces:
            n = f.normal
            ax = max(range(3), key=lambda i: abs(n[i]))
            for l in f.loops:
                p = l.vert.co
                if ax == 0:
                    l[uv].uv = (p.z / tile, p.y / tile)
                elif ax == 1:
                    l[uv].uv = (p.x / tile, p.z / tile)
                else:
                    l[uv].uv = (p.x / tile, p.y / tile)
        bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.0005)
        # pivot: geometry was authored in model space; shift so pivot is origin
        bmesh.ops.translate(bm, vec=-Vector(pivot), verts=bm.verts)
        bmesh.ops.transform(bm, matrix=U2B, verts=bm.verts)
        bmesh.ops.reverse_faces(bm, faces=bm.faces)   # U2B mirrors
        me = bpy.data.meshes.new(name)
        bm.to_mesh(me)
        bm.free()
        bpy.data.meshes.remove(self.tmpme)
        for m in self.mats:
            me.materials.append(material(m))
        ob = bpy.data.objects.new(name, me)
        (collection or bpy.context.scene.collection).objects.link(ob)
        ob.location = U2B.to_3x3() @ Vector(pivot)
        return ob


def tri_count(obs):
    t = 0
    for o in obs:
        for p in o.data.polygons:
            t += len(p.vertices) - 2
    return t


def make_lod1(ob, ratio=0.45):
    mod = ob.modifiers.new("dec", 'DECIMATE')
    mod.ratio = ratio
    dg = bpy.context.evaluated_depsgraph_get()
    me = bpy.data.meshes.new_from_object(ob.evaluated_get(dg))
    ob.modifiers.remove(mod)
    base = ob.name[:-5] if ob.name.endswith("_LOD0") else ob.name
    lod = bpy.data.objects.new(base + "_LOD1", me)
    ob.users_collection[0].objects.link(lod)
    lod.location = ob.location
    return lod


def limit(ob, tris):
    n = tri_count([ob])
    if n > tris:
        mod = ob.modifiers.new("dec", 'DECIMATE'); mod.ratio = tris / n
        me = bpy.data.meshes.new_from_object(ob.evaluated_get(bpy.context.evaluated_depsgraph_get()))
        ob.modifiers.remove(mod); ob.data = me
    return ob


def export(model, obs):
    win = bpy.context.window_manager.windows[0]
    path = OUT + "/" + model + ".fbx"
    with bpy.context.temp_override(window=win, selected_objects=obs, active_object=obs[0]):
        bpy.ops.export_scene.fbx(filepath=path, use_selection=True, axis_forward='-Z', axis_up='Y',
                                 apply_unit_scale=True, apply_scale_options='FBX_SCALE_ALL',
                                 bake_space_transform=True, object_types={'MESH'},
                                 mesh_smooth_type='FACE', use_mesh_modifiers=True, add_leaf_bones=False)
    return path


# ---------------------------------------------------------------- shared helpers
def zigzag_pts(w, h, teeth, y0=0.0):
    pts = [(-w / 2, y0)]
    for i in range(teeth):
        x0 = -w / 2 + w * i / teeth
        pts.append((x0 + w / teeth / 2, y0 + h))
        pts.append((x0 + w / teeth, y0))
    return pts


def mountain_pts(peaks, w, base=0.0):
    """peaks: list of heights; returns closed outline polygon (x,y)."""
    n = len(peaks)
    pts = [(-w / 2, base)]
    for i, hgt in enumerate(peaks):
        x0 = -w / 2 + w * i / n
        pts.append((x0 + w / n / 2, base + hgt))
        if i < n - 1:
            pts.append((x0 + w / n, base + min(hgt, peaks[i + 1]) * 0.35))
    pts.append((w / 2, base))
    return pts


def block_wall(m, w, h, d, mat, seed, z0=0.0, row=0.5, front_jitter=0.03):
    rnd = random.Random(seed)
    y = 0.0
    r = 0
    while y < h - 1e-3:
        rh = min(row, h - y)
        x = -w / 2 + (0.0 if r % 2 == 0 else -0.35)
        while x < w / 2 - 1e-3:
            bw = rnd.choice((0.7, 0.9, 1.0, 1.2))
            x1 = min(x + bw, w / 2)
            x0 = max(x, -w / 2)
            if x1 - x0 > 0.12:
                dz = rnd.uniform(-front_jitter, front_jitter)
                m.bmin((x0 + 0.01, y + 0.01, z0 - d / 2 + dz), (x1 - 0.01, y + rh - 0.01, z0 + d / 2 + dz), mat, 0.045)
            x = x1
        y += rh
        r += 1


def zig_band(m, w, y, h, z, mat, teeth, depth=0.06):
    m.prism(zigzag_pts(w, h * 0.7, teeth, -h * 0.35), depth, mat, origin=(0, y, z))
    m.box((0, y - h * 0.5, z), (w, 0.06, depth), mat, 0.01)
    m.box((0, y + h * 0.5, z), (w, 0.06, depth), mat, 0.01)


def wave_band(m, w, y, z, mat, count, r=0.13):
    for i in range(count):
        x = -w / 2 + w * (i + 0.5) / count
        m.torus((x, y, z), r, 0.025, mat, seg=12, seg2=4, rot=(90, 0, 0), arc=1.6 * PI)
        m.torus((x + 0.05, y - 0.02, z), r * 0.45, 0.02, mat, seg=8, seg2=4, rot=(90, 0, 0), arc=1.5 * PI)
    m.box((0, y - r - 0.06, z), (w, 0.05, 0.05), mat, 0.01)
    m.box((0, y + r + 0.06, z), (w, 0.05, 0.05), mat, 0.01)


# ---------------------------------------------------------------- C3 modular kit
def C3_Wall_2x4():
    m = Mesh()
    block_wall(m, 2.0, 4.0, 0.6, "M34_Limestone", 11)
    zig_band(m, 2.0, 3.25, 0.34, 0.33, "M34_WeatheredLime", 4)
    zig_band(m, 2.0, 0.75, 0.34, 0.33, "M34_WeatheredLime", 4)
    for (cx, w, hh) in ((-0.45, 0.85, 0.95), (0.05, 1.05, 1.45), (0.5, 0.75, 0.8)):      # nui long nhau dang net cham (Hinh 13)
        for k in range(3):
            ww, h2, t = w * (1 - k * 0.32), hh * (1 - k * 0.32), 0.055
            m.prism([(-ww / 2, 0), (-ww / 2 + t * 1.3, 0), (0, h2 - t * 2.4), (ww / 2 - t * 1.3, 0), (ww / 2, 0), (0, h2)], 0.05 + 0.012 * (cx == 0.05), "M34_WeatheredLime", origin=(cx, 1.3, 0.33))
    m.rock((-0.7, 0.05, 0.36), 0.18, "M34_MossOld", seed=3, scale=(1.4, 0.4, 0.6))
    return [m.finish("C3_Wall_2x4")]


def C3_Wall_Plain_2x4():
    m = Mesh()
    block_wall(m, 2.0, 4.0, 0.6, "M34_Limestone", 17)
    zig_band(m, 2.0, 3.25, 0.34, 0.33, "M34_WeatheredLime", 4)
    zig_band(m, 2.0, 0.75, 0.34, 0.33, "M34_WeatheredLime", 4)
    m.rock((0.55, 2.0, 0.33), 0.12, "M34_MossOld", seed=8, scale=(1.5, 0.4, 0.5))
    return [m.finish("C3_Wall_Plain_2x4")]


def C3_Wall_Upper_2x4():
    m = Mesh()
    block_wall(m, 2.0, 4.0, 0.6, "M34_Limestone", 23)
    m.bmin((-1.0, 3.72, 0.2), (1.0, 4.0, 0.42), "M34_Limestone", 0.05)
    m.rock((-0.3, 3.72, 0.36), 0.16, "M34_MossOld", seed=9, scale=(1.8, 0.4, 0.5))
    return [m.finish("C3_Wall_Upper_2x4")]


def C3_Wall_Corner():
    m = Mesh()
    block_wall(m, 1.2, 4.0, 1.2, "M34_Limestone", 12)
    for s in (-1, 1):
        m.box((0, 3.25, s * 0.62), (1.2, 0.34, 0.05), "M34_WeatheredLime", 0.01)
    return [m.finish("C3_Wall_Corner")]


def arch(m, w_open, h_spring, thick, mat, pillar=0.9, seg=7, ring=0.55):
    R = w_open / 2
    for s in (-1, 1):
        x = s * (R + pillar / 2)
        for i in range(int(h_spring / 0.6) + 1):
            y0 = i * 0.6
            y1 = min(y0 + 0.6, h_spring)
            if y1 - y0 > 0.05:
                m.bmin((x - pillar / 2 + 0.01, y0, -thick / 2 - (0.03 if i % 2 else 0)),
                       (x + pillar / 2 - 0.01, y1 - 0.02, thick / 2 + (0.03 if i % 2 else 0)), mat, 0.05)
    for i in range(seg):
        a0 = PI * i / seg
        a1 = PI * (i + 1) / seg
        am = (a0 + a1) / 2
        rm = R + ring / 2
        cx, cy = -math.cos(am) * rm, h_spring + math.sin(am) * rm
        L = 2 * rm * math.sin((a1 - a0) / 2) - 0.03
        m.box((cx, cy, 0), (L, ring, thick + 0.06), mat, 0.04, rot=(0, 0, 90 - math.degrees(am)))
    top = h_spring + R + ring
    m.bmin((-R - pillar, top - 0.05, -thick / 2), (R + pillar, top + 0.45, thick / 2), mat, 0.05)
    return top


def C3_Arch_Gateway_4m():
    m = Mesh()
    top = arch(m, 3.0, 2.6, 1.0, "M34_Limestone")
    m.box((0, top - 0.25, 0.0), (0.8, 0.9, 1.15), "M34_WeatheredLime", 0.05)
    m.prism(mountain_pts([0.35, 0.5, 0.35], 0.62), 0.05, "M34_RuneGlow", origin=(0, top - 0.55, 0.6))
    for s in (-1, 1):
        for y in (0.35, 2.2):
            m.box((s * 1.95, y, 0), (0.98, 0.16, 1.08), "M34_Bronze", 0.02)
    ob = m.finish("C3_Arch_Gateway_LOD0")
    return [ob, make_lod1(ob)]


def C3_SunEmblem():
    m = Mesh()
    m.cyl((0, 0, 0), 0.55, 0.1, "M34_Bronze", seg=24, rot=(90, 0, 0))
    m.cyl((0, 0, 0.06), 0.18, 0.06, "M34_RuneGlow", seg=12, rot=(90, 0, 0))
    m.torus((0, 0, 0.07), 0.38, 0.025, "M34_RuneGlow", seg=24, seg2=4, rot=(90, 0, 0))
    for i in range(14):
        a = 2 * PI * i / 14
        m.prism([(0.2, -0.05), (0.33, 0.0), (0.2, 0.05)], 0.04, "M34_RuneGlow", origin=(0, 0, 0.07), rot=(0, 0, math.degrees(a)))
    return [m.finish("C3_SunEmblem")]


def C3_Column():
    m = Mesh()
    m.box((0, 0.2, 0), (1.0, 0.4, 1.0), "M34_Limestone", 0.06)
    for i in range(5):
        m.box((0, 0.4 + i * 0.66 + 0.33, 0), (0.74 - (i % 2) * 0.03, 0.64, 0.74 - (i % 2) * 0.03), "M34_Limestone", 0.05)
    m.box((0, 3.8, 0), (1.0, 0.4, 1.0), "M34_Limestone", 0.06)
    for y in (0.62, 3.45):
        m.box((0, y, 0), (0.8, 0.16, 0.8), "M34_Bronze", 0.02)
    return [m.finish("C3_Column")]


def stairs(m, width, rise, run, steps, mat, rail_mat=None):
    for i in range(steps):
        y1 = (i + 1) * rise
        z0 = i * run
        m.bmin((-width / 2, 0, z0), (width / 2, y1, z0 + run + 0.02), mat, 0.03)
    if rail_mat:
        L = steps * run
        for s in (-1, 1):
            x = s * (width / 2 + 0.17)
            for i in range(steps):
                m.bmin((x - 0.17, 0, i * run), (x + 0.17, (i + 1) * rise + 0.6, (i + 1) * run), rail_mat, 0.03)
            m.box((x, 0.8, 0.1), (0.4, 1.6, 0.4), rail_mat, 0.04)
            m.box((x, steps * rise + 0.8, L - 0.2), (0.4, 1.6, 0.4), rail_mat, 0.04)


def C3_Stairs_2m():
    m = Mesh()
    stairs(m, 3.0, 0.25, 0.4, 8, "M34_Limestone", "M34_WeatheredLime")
    return [m.finish("C3_Stairs_2m")]


def C3_FloorTile_2x2():
    m = Mesh()
    rnd = random.Random(7)
    for i in range(2):
        for j in range(2):
            m.bmin((-1 + i + 0.02, -0.3 + rnd.uniform(-0.01, 0.01), -1 + j + 0.02),
                   (-1 + i + 0.98, rnd.uniform(-0.015, 0.0), -1 + j + 0.98), "M34_Limestone", 0.04)
    return [m.finish("C3_FloorTile_2x2")]


def C3_FloorTile_Rune():
    m = Mesh()
    m.bmin((-1, -0.3, -1), (1, 0, 1), "M34_Limestone", 0.05)
    m.bmin((-0.75, -0.1, -0.75), (0.75, 0.01, 0.75), "M34_WeatheredLime", 0.02)
    m.prism(mountain_pts([0.45, 0.7, 0.45], 1.0, -0.35), 0.02, "M34_RuneGlow", origin=(0, 0.02, 0), rot=(-90, 0, 0))
    return [m.finish("C3_FloorTile_Rune")]


def rune_tile(name, sx, sz):
    m = Mesh()
    m.bmin((-sx / 2, -2.5, -sz / 2), (sx / 2, 0, sz / 2), "M34_Limestone", 0.08)
    # carved frame + flush mountain glyph (4 mm proud, visually flat)
    for s in (-1, 1):
        m.box((0, -0.004, s * (sz / 2 - 0.2)), (sx - 0.4, 0.012, 0.06), "M34_WeatheredLime", 0.0)
        m.box((s * (sx / 2 - 0.2), -0.004, 0), (0.06, 0.012, sz - 0.4), "M34_WeatheredLime", 0.0)
    m.prism(mountain_pts([0.5, 0.8, 0.5], min(sx, sz) * 0.55, -0.35), 0.008, "M34_RuneGlow",
            origin=(0, 0.0, 0), rot=(-90, 0, 0))
    # glowing cracks on the visible upper sides (revealed when raised)
    rnd = random.Random(int(sx * 10 + sz))
    for k in range(4):
        side = k % 4
        y = -rnd.uniform(0.4, 1.8)
        if side < 2:
            z = (1 if side == 0 else -1) * (sz / 2 + 0.006)
            m.box((rnd.uniform(-sx / 3, sx / 3), y, z), (0.05, rnd.uniform(0.5, 0.9), 0.012), "M34_RuneGlow", 0.0, rot=(0, 0, rnd.uniform(-35, 35)))
        else:
            x = (1 if side == 2 else -1) * (sx / 2 + 0.006)
            m.box((x, y, rnd.uniform(-sz / 3, sz / 3)), (0.012, rnd.uniform(0.5, 0.9), 0.05), "M34_RuneGlow", 0.0, rot=(rnd.uniform(-35, 35), 0, 0))
    m.rock((-sx / 2 + 0.25, -0.2, sz / 2 - 0.1), 0.14, "M34_MossOld", seed=5, scale=(1.2, 0.35, 0.8))
    return [m.finish(name)]


def C3_RuneTile_2x2():
    return rune_tile("C3_RuneTile_2x2", 2.0, 2.0)


def C3_RuneTile_3x2():
    return rune_tile("C3_RuneTile_3x2", 3.0, 2.0)


def C3_RuneTile_2p5x2():
    return rune_tile("C3_RuneTile_2p5x2", 2.5, 2.0)


def C3_BoulderChute():
    m = Mesh()
    # chute mouth faces -Z (towards the corridor); 3.2 x 3.2 x 1.5
    for s in (-1, 1):
        m.bmin((s * 1.6 - (0.45 if s > 0 else 0), 0, -0.75), (s * 1.6 + (0.45 if s < 0 else 0), 2.0, 0.75), "M34_Limestone", 0.06)
        m.prism(mountain_pts([0.5, 0.8, 0.5], 1.2), 0.04, "M34_WeatheredLime", origin=(s * 1.38, 0.6, 0), rot=(0, 90, 0))
    for i in range(7):
        a0 = PI * i / 7
        a1 = PI * (i + 1) / 7
        am = (a0 + a1) / 2
        rm = 1.4
        m.box((-math.cos(am) * rm, 1.6 + math.sin(am) * rm * 0.95, 0), (2 * rm * math.sin(PI / 14) + 0.02, 0.45, 1.5), "M34_Limestone", 0.05,
              rot=(0, 0, 90 - math.degrees(am)))
    m.bmin((-1.6, 3.0, -0.75), (1.6, 3.25, 0.75), "M34_Limestone", 0.05)
    m.box((0, 0.1, 0.1), (2.4, 0.2, 1.3), "M34_EarthOld", 0.03, rot=(-8, 0, 0))
    # warning glow inner lining (flashes red-orange 1 s before launch)
    for i in range(5):
        a = PI * (i + 0.5) / 5
        m.box((-math.cos(a) * 1.18, 1.6 + math.sin(a) * 1.12, 0.35), (0.5, 0.05, 0.6), "M34_Warning", 0.0, rot=(0, 0, 90 - math.degrees(a)))
    m.box((0, 0.22, 0.2), (1.8, 0.02, 0.9), "M34_Warning", 0.0, rot=(-8, 0, 0))
    ob = m.finish("C3_BoulderChute_LOD0")
    return [ob, make_lod1(ob)]


def boulder_mesh(m, R=1.2):
    m.sphere((0, 0, 0), R, "M34_Limestone", sub=2, jitter=0.035, seed=21)
    # carved mountain zig-zag grooves around two great circles (darker inset)
    for ring, rot in ((0, (0, 0, 0)), (1, (90, 0, 0))):
        n = 18
        for i in range(n):
            a = 2 * PI * (i + 0.5) / n
            up = 0.22 if i % 2 == 0 else -0.22
            p = Vector((math.cos(a) * R * 0.985, up, math.sin(a) * R * 0.985))
            p = euler(rot).to_3x3() @ p
            m.box(tuple(p), (0.42, 0.06, 0.06), "M34_EarthOld", 0.0,
                  rot=(rot[0], -math.degrees(a) + 90, 28 if up > 0 else -28))


def C3_Boulder():
    m = Mesh()
    boulder_mesh(m)
    return [m.finish("C3_Boulder")]


def C3_Boulder_Fracture():
    obs = []
    rnd = random.Random(33)
    centres = [Vector((math.cos(2 * PI * i / 6) * 0.62, (0.45 if i % 2 else -0.45), math.sin(2 * PI * i / 6) * 0.62)) for i in range(6)]
    centres.append(Vector((0, 0, 0)))
    for i, c in enumerate(centres):
        m = Mesh()
        r = 0.62 if i < 6 else 0.5
        m.rock((0, 0, 0), r, "M34_Limestone", seed=40 + i, scale=(1.0, 0.85, 1.0), sub=1, jitter=0.3)
        m.rock((0.1, 0.05, 0.1), r * 0.5, "M34_EarthOld", seed=60 + i, scale=(1, 0.5, 1), sub=1, jitter=0.25)
        obs.append(m.finish("C3_Boulder_Frag_%d" % (i + 1), pivot=(0, 0, 0)))
        obs[-1].location = U2B.to_3x3() @ c
    return obs


def C3_AnNui():
    m = Mesh()
    m.rock((0, 0, 0), 0.32, "M34_Limestone", seed=8, scale=(1.0, 1.25, 0.45), sub=1, jitter=0.1)
    m.prism(mountain_pts([0.18, 0.3, 0.18], 0.36, -0.15), 0.04, "M34_RuneGlow", origin=(0, -0.02, 0.135))
    return [m.finish("C3_AnNui")]


def C3_AnNuiLon():
    m = Mesh()
    oct8 = [(math.cos(2 * PI * i / 8 + PI / 8) * 0.42 * 0.85, math.sin(2 * PI * i / 8 + PI / 8) * 0.5) for i in range(8)]
    m.prism(oct8, 0.12, "M34_Bronze", bevel=0.02)
    inner = [(p[0] * 0.8, p[1] * 0.8) for p in oct8]
    m.prism(inner, 0.06, "M34_Limestone", origin=(0, 0, 0.05))
    m.prism(mountain_pts([0.2, 0.33, 0.2], 0.42, -0.17), 0.04, "M34_RuneGlow", origin=(0, 0, 0.09))
    m.cyl((0, 0.47, 0), 0.06, 0.13, "M34_Bronze", seg=8, rot=(90, 0, 0))
    return [m.finish("C3_AnNuiLon")]


def ring_fragment(m, a0, a1, R, h, mat, relief_mat, glyph="mountain"):
    seg = 10
    r_in, r_out = R - 0.06, R
    secs = []
    for i in range(seg + 1):
        a = a0 + (a1 - a0) * i / seg
        ca, sa = math.cos(a), math.sin(a)
        secs.append([(ca * r_in, -h / 2, sa * r_in), (ca * r_out, -h / 2, sa * r_out),
                     (ca * r_out, h / 2, sa * r_out), (ca * r_in, h / 2, sa * r_in)])
    m.loft(secs, mat)
    am = (a0 + a1) / 2
    if glyph == "mountain":
        m.prism(mountain_pts([0.06, 0.1, 0.06], 0.2, -0.05), 0.02, relief_mat,
                origin=(math.cos(am) * (R + 0.008), 0, math.sin(am) * (R + 0.008)), rot=(0, 90 - math.degrees(am), 0))
    else:
        m.torus((math.cos(am) * (R + 0.01), 0, math.sin(am) * (R + 0.01)), 0.05, 0.012, relief_mat, seg=10, seg2=4,
                rot=(90, 90 - math.degrees(am), 0), arc=1.6 * PI)


def C3_VanhNui_Frags():
    obs = []
    for i in range(3):
        m = Mesh()
        a0 = 2 * PI * i / 3 + 0.04
        a1 = 2 * PI * (i + 1) / 3 - 0.04
        ring_fragment(m, a0, a1, 0.42, 0.22, "M34_Bronze", "M34_RuneGlow")
        am = (a0 + a1) / 2
        piv = (math.cos(am) * 0.42, 0, math.sin(am) * 0.42)
        obs.append(m.finish("C3_VanhNui_Frag_%d" % (i + 1), pivot=piv))
    return obs


def drum_base(m, mat, h=0.9, r=0.55, band_mat=None):
    secs = []
    prof = [(0.0, r * 0.95), (0.08, r * 1.0), (0.25, r * 0.78), (0.55, r * 0.72), (0.72, r * 0.9), (h, r * 1.02)]
    n = 16
    for y, rr in prof:
        secs.append([(math.cos(2 * PI * k / n) * rr, y, math.sin(2 * PI * k / n) * rr) for k in range(n)])
    m.loft(secs, mat)
    if band_mat:
        for y in (0.78, 0.86):
            m.torus((0, y, 0), r * 0.97, 0.015, band_mat, seg=24, seg2=4)
    for s in (-1, 1):
        m.torus((s * r * 0.82, 0.6, 0), 0.07, 0.02, mat, seg=8, seg2=4, rot=(0, 0, 90))


def C3_VanhNui_Restored():
    m = Mesh()
    drum_base(m, "M34_Bronze", band_mat="M34_BronzePatina")
    for i in range(3):
        a0 = 2 * PI * i / 3 + 0.01
        a1 = 2 * PI * (i + 1) / 3 - 0.01
        secs = []
        for k in range(11):
            a = a0 + (a1 - a0) * k / 10
            secs.append([(math.cos(a) * 0.5, 0.95, math.sin(a) * 0.5), (math.cos(a) * 0.58, 0.95, math.sin(a) * 0.58),
                         (math.cos(a) * 0.58, 1.3, math.sin(a) * 0.58), (math.cos(a) * 0.5, 1.3, math.sin(a) * 0.5)])
        m.loft(secs, "M34_Bronze")
        am = (a0 + a1) / 2
        m.prism(mountain_pts([0.08, 0.13, 0.08], 0.26, -0.06), 0.02, "M34_RuneGlow",
                origin=(math.cos(am) * 0.59, 1.12, math.sin(am) * 0.59), rot=(0, 90 - math.degrees(am), 0))
    ob = m.finish("C3_VanhNui_Restored")
    return [ob]


def C3_Gate_P3():
    frame = Mesh()
    # stone frame: opening 3.0 x 3.2, total 5.4 x 4.8 x 1.0 ; pivot bottom centre
    for s in (-1, 1):
        frame.bmin((s * 1.5, 0, -0.5), (s * 2.7, 4.0, 0.5), "M34_Limestone", 0.06)
        for k in range(4):
            frame.box((s * 2.1, 0.55 + k * 0.9, 0.52), (0.8, 0.5, 0.05), "M34_WeatheredLime", 0.01)
            frame.box((s * 2.1, 0.55 + k * 0.9, 0.555), (0.4, 0.22, 0.03), "M34_Limestone", 0.0)
    frame.bmin((-2.9, 3.2, -0.6), (2.9, 4.8, 0.6), "M34_Limestone", 0.06)
    frame.prism([(-0.45, 0.6), (0.45, 0.6), (0.3, -0.6), (-0.3, -0.6)], 0.25, "M34_WeatheredLime", origin=(0, 4.0, 0.55))
    frame.prism(mountain_pts([0.2, 0.35, 0.2], 0.5, -0.15), 0.03, "M34_RuneGlow", origin=(0, 4.0, 0.69))
    fob = frame.finish("C3_Gate_P3_Frame")
    obs = [fob]
    for s, nm in ((-1, "C3_Gate_P3_DoorL"), (1, "C3_Gate_P3_DoorR")):
        d = Mesh()
        # door leaf 1.5 x 3.2 x 0.18, hinge at outer edge (pivot)
        hx = s * 1.5
        cx = s * 0.75
        for k in range(5):
            d.bmin((cx - 0.75 + k * 0.3 + 0.01, 0.02, -0.09), (cx - 0.75 + (k + 1) * 0.3 - 0.01, 3.18, 0.09), "M34_Wood", 0.02)
        for y in (0.5, 1.6, 2.7):
            d.box((cx, y, 0.11), (1.45, 0.12, 0.04), "M34_Iron", 0.01)
        for y in (0.5, 1.6, 2.7):
            for k in range(4):
                d.cyl((cx - 0.55 + k * 0.36, y, 0.14), 0.03, 0.03, "M34_Iron", seg=6, rot=(90, 0, 0))
        d.torus((s * 0.15, 1.5, 0.16), 0.13, 0.022, "M34_Bronze", seg=12, seg2=4, rot=(90, 0, 0))
        obs.append(d.finish(nm, pivot=(hx, 0, 0)))
    return obs


def C3_Relief_Mountain():
    """Phu dieu chi dung dap an 2-0-1-2: moi o la khoi da chong dung so tang, cung ti le voi khoi that (2 m rong, 1 m mot muc).
    Phu dieu dat xoay 180 do tren vach nen nguoi xem thay +x o ben TRAI: cot thu i (trai sang phai) nam o x = -px."""
    levels, pitch, w, h = (2, 0, 1, 2), 1.36, 0.92, 0.46      # ti le 0,46
    y0, zf = -0.62, 0.32                                      # mat dat trong tranh, mat nen phu dieu
    base, glow = Mesh(), Mesh()
    base.bmin((-3, -1.75, 0), (3, 1.75, 0.3), "M34_Limestone", 0.06)
    base.bmin((-2.75, -1.5, 0.28), (2.75, 1.5, zf), "M34_WeatheredLime", 0.02)
    for s in (-1, 1):
        base.prism(zigzag_pts(5.4, 0.16, 12), 0.04, "M34_WeatheredLime", origin=(0, s * 1.6 - 0.05, 0.31))
    # mat troi Dong Son phia tren (chi trang tri, khong phat sang)
    base.prism([(math.cos(PI * k / 12) * (0.34 if k % 2 == 0 else 0.17), math.sin(PI * k / 12) * (0.34 if k % 2 == 0 else 0.17)) for k in range(24)], 0.05, "M34_Limestone", origin=(0, 1.0, zf + 0.01))
    base.box((0, y0 - 0.035, zf + 0.02), (5.3, 0.07, 0.06), "M34_Limestone", 0.01)

    def line(m, x0, y0_, x1, y1, z, t, mat):
        L, ang = math.hypot(x1 - x0, y1 - y0_), math.degrees(math.atan2(y1 - y0_, x1 - x0))
        m.box(((x0 + x1) / 2, (y0_ + y1) / 2, z), (L + t, t, 0.02), mat, 0.0, rot=(0, 0, ang))

    for k in (1, 2):                                          # vach muc 1, muc 2 ke dut suot buc tranh
        n = 26
        for i in range(n):
            x = -2.6 + 5.2 * (i + 0.5) / n
            base.box((x, y0 + h * k, zf + 0.008), (0.11, 0.022, 0.02), "M34_Limestone", 0.0)
    for i, lv in enumerate(levels):
        cx = -(-1.5 * pitch + pitch * i)
        base.box((cx, y0 - 0.02, zf + 0.04), (w, 0.10, 0.10), "M34_Limestone", 0.015)          # mat o sat dat
        line(glow, cx - w / 2, y0 + 0.02, cx + w / 2, y0 + 0.02, zf + 0.10, 0.045, "M34_RuneGlow")
        for k in range(lv):
            yc = y0 + 0.03 + h * (k + 0.5)
            base.box((cx, yc, zf + 0.04), (w, h - 0.02, 0.10), "M34_Limestone", 0.02)
            x0, x1, yb, yt = cx - w / 2, cx + w / 2, yc - h / 2, yc + h / 2
            for q in ((x0, yb, x0, yt), (x1, yb, x1, yt), (x0, yt, x1, yt)): line(glow, *q, zf + 0.10, 0.045, "M34_RuneGlow")
            tri = [(cx - 0.20, yc - 0.12), (cx, yc + 0.13), (cx + 0.20, yc - 0.12)]             # moi tang mot dau nui
            for q in range(3): line(glow, *tri[q], *tri[(q + 1) % 3], zf + 0.10, 0.032, "M34_RuneGlow")
        for k in range(lv):                                   # so cham duoi chan = muc nang; muc 0 la vach ngang
            glow.cyl((cx + (k - (lv - 1) / 2) * 0.24, y0 - 0.34, zf + 0.015), 0.075, 0.03, "M34_RuneGlow", seg=12, rot=(90, 0, 0))
        if lv == 0: glow.box((cx, y0 - 0.34, zf + 0.015), (0.26, 0.045, 0.03), "M34_RuneGlow", 0.0)
    return [base.finish("C3_Relief_Mountain_Base"), glow.finish("C3_Relief_Mountain_Glow")]


def C3_FireBasin():
    m = Mesh()
    for k in range(3):
        a = 2 * PI * k / 3
        m.box((math.cos(a) * 0.32, 0.3, math.sin(a) * 0.32), (0.12, 0.62, 0.12), "M34_Iron", 0.02, rot=(0, -math.degrees(a), 12))
    secs = []
    for y, r in ((0.55, 0.18), (0.62, 0.38), (0.8, 0.5), (0.9, 0.52)):
        secs.append([(math.cos(2 * PI * k / 12) * r, y, math.sin(2 * PI * k / 12) * r) for k in range(12)])
    m.loft(secs, "M34_Limestone")
    m.cyl((0, 0.86, 0), 0.44, 0.06, "M34_EmberGlow", seg=12)
    for k in range(5):
        m.box((math.cos(k) * 0.2, 0.92, math.sin(k * 1.7) * 0.2), (0.4, 0.07, 0.07), "M34_Wood", 0.01, rot=(0, k * 37, 0))
    return [m.finish("C3_FireBasin")]


def C3_DrumCircle_R6():
    m = Mesh()
    # flat engraved Dong Son drum circle, 2 cm proud of arena floor
    for r0, r1, mat in ((5.7, 6.0, "M34_DrumStone"), (4.6, 4.75, "M34_DrumStone"), (3.2, 3.35, "M34_DrumStone"),
                        (1.9, 2.0, "M34_DrumStone")):
        secs = []
        n = 48
        for k in range(n):
            a = 2 * PI * k / n
            secs.append([(math.cos(a) * r0, 0, math.sin(a) * r0), (math.cos(a) * r1, 0, math.sin(a) * r1),
                         (math.cos(a) * r1, 0.025, math.sin(a) * r1), (math.cos(a) * r0, 0.025, math.sin(a) * r0)])
        secs.append(secs[0])
        m.loft(secs, mat, cap=False)
    star = []
    for k in range(28):
        a = 2 * PI * k / 28
        r = 1.6 if k % 2 == 0 else 0.6
        star.append((math.cos(a) * r, math.sin(a) * r))
    m.prism(star, 0.03, "M34_Bronze", origin=(0, 0.015, 0), rot=(-90, 0, 0))
    m.cyl((0, 0.03, 0), 0.45, 0.02, "M34_RuneGlow", seg=16)
    # birds / tooth band between 4.75 and 5.7, and zigzag between 3.35 and 4.6
    for k in range(18):
        a = 2 * PI * k / 18
        m.prism([(-0.35, 0), (0.35, 0.06), (0.1, 0.18), (-0.2, 0.12)], 0.02, "M34_DrumStone",
                origin=(math.cos(a) * 5.2, 0.012, math.sin(a) * 5.2), rot=(-90, -math.degrees(a) + 90, 0))
    for k in range(36):
        a = 2 * PI * k / 36
        m.prism([(-0.25, -0.3), (0.0, 0.3), (0.25, -0.3)], 0.02, "M34_DrumStone",
                origin=(math.cos(a) * 3.97, 0.012, math.sin(a) * 3.97), rot=(-90, -math.degrees(a) - 90, 0))
    return [m.finish("C3_DrumCircle_R6", tile=4.0)]


def C3_Dais_SonTinh():
    m = Mesh()
    # north altar dais 8 x 1.2 x 5 with 4 steps (0.3) on its south (-Z) face; pivot bottom centre of front edge
    m.bmin((-4, 0, 1.6), (4, 1.2, 6.6), "M34_Limestone", 0.06)
    for i in range(4):
        m.bmin((-1.6, 0, i * 0.4), (1.6, (i + 1) * 0.3, 1.6 + 0.02), "M34_Limestone", 0.03)
    for s in (-1, 1):
        for i in range(4):
            m.box((s * 3.7, 1.45, 1.8 + i * 1.5), (0.35, 0.5, 0.35), "M34_WeatheredLime", 0.04)
        m.box((s * 3.7, 1.35, 4.0), (0.18, 0.12, 4.6), "M34_WeatheredLime", 0.02)
    zig_band(m, 7.8, 0.6, 0.3, 1.6, "M34_WeatheredLime", 14)
    ob = m.finish("C3_Dais_SonTinh_LOD0")
    return [ob, make_lod1(ob)]


# ---------------------------------------------------------------- cave dressing (shared)
def CaveRock_A():
    m = Mesh()
    m.rock((0, 0, 0), 1.0, "M34_Limestone", seed=101, scale=(1.0, 0.8, 0.9), sub=2, jitter=0.18)
    m.rock((0.55, -0.35, 0.3), 0.55, "M34_Limestone", seed=102, sub=1)
    m.rock((-0.3, 0.72, 0.2), 0.22, "M34_MossOld", seed=103, scale=(1.6, 0.3, 1.2), sub=1)
    return [m.finish("CaveRock_A")]


def CaveRock_B():
    m = Mesh()
    m.rock((0, 0, 0), 1.0, "M34_Limestone", seed=111, scale=(1.4, 0.6, 0.8), sub=2, jitter=0.22)
    m.rock((-0.8, 0.2, -0.2), 0.6, "M34_Limestone", seed=112, sub=1)
    return [m.finish("CaveRock_B")]


def CaveRock_Wet():
    m = Mesh()
    m.rock((0, 0, 0), 1.0, "M34_WetStone", seed=121, scale=(1.0, 0.85, 1.0), sub=2, jitter=0.2)
    m.rock((0.5, 0.5, 0.2), 0.5, "M34_DarkLime", seed=122, sub=1)
    m.rock((-0.2, 0.75, 0.3), 0.2, "M34_MossGlow", seed=123, scale=(1.8, 0.25, 1.2), sub=1)
    return [m.finish("CaveRock_Wet")]


def Stalactite(name, mat, seed):
    m = Mesh()
    rnd = random.Random(seed)
    m.cyl((0, -1.0, 0), 0.35, 2.0, mat, seg=7, r2=0.02, rot=(180, 0, 0))
    for k in range(3):
        a = rnd.uniform(0, 2 * PI)
        m.cyl((math.cos(a) * 0.3, -0.5, math.sin(a) * 0.3), 0.15, 1.0, mat, seg=6, r2=0.01, rot=(180, 0, 0))
    return [m.finish(name)]


def C3_Stalactite():
    return Stalactite("C3_Stalactite", "M34_Limestone", 5)


def C4_Stalactite():
    m = Mesh()
    m.rock((0, 0.05, 0), 0.55, "M34_WetStone", seed=61, scale=(1.2, 0.55, 1.1), sub=2, jitter=0.2)
    for x, z, r, h, t in ((0, 0, 0.24, 2.0, 0), (0.28, 0.1, 0.13, 1.15, 9), (-0.24, 0.16, 0.12, 0.9, -8), (0.02, -0.28, 0.1, 0.7, 5)):
        m.cyl((x, -h * 0.3, z), r, h * 0.6, "M34_Crystal", seg=6, r2=r * 0.72, rot=(180, 0, t))
        m.cyl((x, -h * 0.8, z), r * 0.72, h * 0.4, "M34_Crystal", seg=6, r2=0.01, rot=(180, 0, t))
    return [m.finish("C4_Stalactite")]


def C4_CrystalCluster():
    m = Mesh()
    rnd = random.Random(77)
    for k in range(7):
        h = rnd.uniform(0.5, 1.4)
        a, t = rnd.uniform(0, 360), rnd.uniform(-28, 28)
        r = rnd.uniform(0.09, 0.17)
        c = (rnd.uniform(-0.3, 0.3), h / 2, rnd.uniform(-0.3, 0.3))
        m.cyl(c, r, h, "M34_Crystal", seg=6, r2=r * 0.85, rot=(t, a, rnd.uniform(-20, 20)))
        tip = Vector((0, h / 2 + 0.12, 0))
        tip = euler((t, a, 0)).to_3x3() @ tip
        m.cyl((c[0] + tip.x, c[1] + tip.y, c[2] + tip.z), r * 0.85, 0.24, "M34_Crystal", seg=6, r2=0.0, rot=(t, a, 0))
    m.rock((0, 0, 0), 0.45, "M34_WetStone", seed=78, scale=(1.3, 0.4, 1.2), sub=1)
    return [m.finish("C4_CrystalCluster")]


def MossTuft(name, mat):
    m = Mesh()
    rnd = random.Random(len(name))
    for k in range(5):
        m.rock((rnd.uniform(-0.4, 0.4), 0.02, rnd.uniform(-0.4, 0.4)), rnd.uniform(0.15, 0.3), mat, seed=k + 3,
               scale=(1.3, 0.25, 1.1), sub=1)
    return [m.finish(name)]


def C3_MossTuft():
    return MossTuft("C3_MossTuft", "M34_MossOld")


def C4_GlowMoss():
    return MossTuft("C4_GlowMoss", "M34_MossGlow")


def Rubble():
    m = Mesh()
    rnd = random.Random(9)
    for k in range(9):
        m.rock((rnd.uniform(-0.8, 0.8), 0.08, rnd.uniform(-0.8, 0.8)), rnd.uniform(0.1, 0.28), "M34_Limestone",
               seed=200 + k, scale=(1, 0.7, 1), sub=1)
    return [m.finish("C34_Rubble")]


# ---------------------------------------------------------------- C4 modular kit
def C4_Wall_Flooded_2x4():
    m = Mesh()
    block_wall(m, 2.0, 4.0, 0.6, "M34_DarkLime", 31)
    m.bmin((-1.0, 0.0, 0.28), (1.0, 1.25, 0.34), "M34_PatinaCyan", 0.02)
    wave_band(m, 2.0, 0.65, 0.36, "M34_WetStone", 5)
    m.rock((0.6, 3.8, 0.3), 0.3, "M34_WetStone", seed=4, scale=(1.4, 0.5, 0.6))
    m.rock((-0.4, 1.3, 0.35), 0.12, "M34_MossGlow", seed=6, scale=(1.5, 0.35, 0.6))
    return [m.finish("C4_Wall_Flooded_2x4")]


def C4_Arch_Sluice():
    m = Mesh()
    top = arch(m, 3.0, 2.6, 1.0, "M34_DarkLime")
    m.box((0, top - 0.25, 0.0), (0.8, 0.9, 1.15), "M34_PatinaCyan", 0.05)
    m.torus((0, top - 0.3, 0.6), 0.2, 0.03, "M34_JadeGlow", seg=12, seg2=4, rot=(90, 0, 0), arc=1.6 * PI)
    for k in range(7):
        x = -1.2 + k * 0.4
        m.cyl((x, 3.2, 0.0), 0.04, 2.2, "M34_Iron", seg=6)
        m.cyl((x, 2.0, 0.0), 0.04, 0.22, "M34_Iron", seg=6, r2=0.0, rot=(180, 0, 0))
    m.box((0, 3.6, 0), (3.0, 0.1, 0.1), "M34_Iron", 0.01)
    for s in (-1, 1):                      # vet muc nuoc chi tren hai tru, khong chan loi di
        m.box((s * 1.96, 0.5, 0.55), (0.86, 1.0, 0.04), "M34_PatinaCyan", 0.0)
    ob = m.finish("C4_Arch_Sluice_LOD0")
    return [ob, make_lod1(ob)]


def C4_Column_Water():
    m = Mesh()
    m.box((0, 0.2, 0), (1.0, 0.4, 1.0), "M34_DarkLime", 0.06)
    m.box((0, 2.0, 0), (0.78, 3.2, 0.78), "M34_DarkLime", 0.05)
    for y in (1.0, 1.9, 2.8):
        for s in (0, 90, 180, 270):
            d = euler((0, s, 0)).to_3x3() @ Vector((0, 0, 0.4))
            m.torus((d.x, y, d.z), 0.16, 0.025, "M34_PatinaCyan", seg=12, seg2=4, rot=(90, s, 0), arc=1.7 * PI)
    m.box((0, 3.8, 0), (1.0, 0.4, 1.0), "M34_DarkLime", 0.06)
    m.box((0, 0.7, 0), (0.86, 1.0, 0.86), "M34_PatinaCyan", 0.03)
    return [m.finish("C4_Column_Water")]


def C4_Canal_Stairs():
    m = Mesh()
    stairs(m, 3.0, 0.25, 0.4, 8, "M34_DarkLime", None)
    m.bmin((-1.85, 0, 0), (-1.5, 2.1, 3.2), "M34_DarkLime", 0.04)
    m.bmin((1.5, 0, 0), (1.85, 2.1, 3.2), "M34_DarkLime", 0.04)
    m.torus((1.86, 0.9, 1.2), 0.14, 0.03, "M34_Iron", seg=10, seg2=4, rot=(0, 0, 90))
    return [m.finish("C4_Canal_Stairs")]


def balustrade(m, L, mat, panel_mat, wave=True, h=0.95):
    n = max(1, int(round(L / 1.0)))
    for k in range(n + 1):
        x = -L / 2 + L * k / n
        m.box((x, h / 2, 0), (0.2, h, 0.2), mat, 0.03)
        m.box((x, h + 0.06, 0), (0.26, 0.12, 0.26), mat, 0.03)
    m.box((0, h - 0.05, 0), (L, 0.12, 0.18), mat, 0.03)
    m.box((0, 0.08, 0), (L, 0.16, 0.2), mat, 0.03)
    if wave:
        for k in range(n):
            x = -L / 2 + L * (k + 0.5) / n
            m.box((x, 0.5, 0), (0.78, 0.6, 0.08), panel_mat, 0.01)
            m.torus((x, 0.5, 0.05), 0.17, 0.025, mat, seg=12, seg2=4, rot=(90, 0, 0), arc=1.6 * PI)


def C4_Balustrade_2m():
    m = Mesh()
    balustrade(m, 2.0, "M34_DarkLime", "M34_PatinaCyan")
    return [m.finish("C4_Balustrade_2m")]


def C4_Bridge_Walkway_4m():
    m = Mesh()
    # deck 3.5 wide, 4 long along Z, top at y=0 (pivot top centre)
    m.bmin((-1.75, -0.5, -2), (1.75, 0, 2), "M34_DarkLime", 0.05)
    for k in range(4):
        m.bmin((-1.7, -0.02, -2 + k + 0.03), (1.7, 0.02, -2 + k + 0.97), "M34_WeatheredLime", 0.02)
    for s in (-1, 1):
        for k in range(5):
            z = -2 + k
            m.box((s * 1.62, 0.45, z), (0.2, 0.9, 0.2), "M34_DarkLime", 0.03)
        m.box((s * 1.62, 0.9, 0), (0.18, 0.12, 4.0), "M34_DarkLime", 0.03)
        for k in range(4):
            m.box((s * 1.62, 0.48, -1.5 + k), (0.08, 0.55, 0.78), "M34_PatinaCyan", 0.01)
            m.torus((s * 1.67, 0.48, -1.5 + k), 0.16, 0.025, "M34_DarkLime", seg=12, seg2=4, rot=(90, 90, 0), arc=1.6 * PI)
    secs = []
    for k in range(9):
        a = PI * k / 8
        y = -0.5 - math.sin(a) * 0.0 - 1.2 * (1 - abs(math.cos(a)))
        z = -math.cos(a) * 2.0
        secs.append([(-1.6, y, z), (1.6, y, z), (1.6, -0.5, z), (-1.6, -0.5, z)])
    m.loft(secs, "M34_WetStone", cap=False)
    return [m.finish("C4_Bridge_Walkway_4m")]


def C4_Roof_Curved():
    """Slender Vietnamese dinh-style roof 8 x 4 (two slopes, gentle sag, slightly lifted gable ends, NO dragon finials)."""
    m = Mesh()
    W, D, H = 8.4, 4.6, 1.5
    nx = 12
    for s in (-1, 1):
        secs = []
        for i in range(nx + 1):
            t = i / nx
            x = -W / 2 + W * t
            lift = 0.28 * (abs(2 * t - 1) ** 3)
            ridge_y = H + lift * 0.5
            eave_y = 0.0 + lift
            sec = []
            for j in range(5):
                u = j / 4
                z = s * (D / 2) * u
                y = ridge_y + (eave_y - ridge_y) * u - 0.18 * math.sin(PI * u)
                sec.append((x, y, z))
            sec2 = [(p[0], p[1] - 0.14, p[2]) for p in reversed(sec)]
            secs.append(sec + sec2)
        m.loft(secs, "M34_PatinaCyan", cap=True, closed=True)
        for k in range(16):
            x = -W / 2 + 0.25 + k * (W - 0.5) / 15
            lift = 0.28 * (abs(2 * (x / W + 0.5) - 1) ** 3)
            pts = [(H + lift * 0.5 - (H - lift * 0.5) * u - 0.18 * math.sin(PI * u) + 0.025, s * (D / 2) * u) for u in (0, 0.25, 0.5, 0.75, 1)]
            for (y0, z0), (y1, z1) in zip(pts, pts[1:]):      # song ngoi om theo do vong cua mai
                a = math.degrees(math.atan2(y0 - y1, abs(z1 - z0)))
                m.box((x, (y0 + y1) / 2, (z0 + z1) / 2), (0.07, 0.07, math.hypot(y1 - y0, z1 - z0) * 1.03), "M34_PatinaCyan", 0.0, rot=(s * a, 0, 0))
    m.box((0, H + 0.1, 0), (W * 0.98, 0.22, 0.3), "M34_DarkLime", 0.05)
    for s in (-1, 1):
        m.box((s * W * 0.49, H + 0.2, 0), (0.3, 0.3, 0.32), "M34_DarkLime", 0.05)
    m.torus((0, H + 0.42, 0), 0.22, 0.04, "M34_Bronze", seg=12, seg2=4, rot=(90, 0, 0))
    ob = m.finish("C4_Roof_Curved_LOD0")
    return [ob, make_lod1(ob)]


def C4_NgocNuoc():
    m = Mesh()
    m.sphere((0, 0.05, 0), 0.16, "M34_JadeGlow", sub=2, smooth=True)
    m.torus((0, 0.0, 0), 0.22, 0.025, "M34_Bronze", seg=14, seg2=5, rot=(90, 0, -30), arc=1.45 * PI)
    m.torus((0.1, -0.18, 0), 0.06, 0.018, "M34_Bronze", seg=8, seg2=4, rot=(90, 0, 0), arc=1.6 * PI)
    m.cyl((0, -0.26, 0), 0.03, 0.08, "M34_JadeGlow", seg=6, r2=0.0, rot=(180, 0, 0))
    return [m.finish("C4_NgocNuoc")]


def C4_NgocTrieu():
    m = Mesh()
    m.sphere((0, 0, 0), 0.2, "M34_JadeGlow", sub=2, smooth=True)
    m.torus((0, 0, 0), 0.3, 0.03, "M34_Bronze", seg=18, seg2=5, rot=(90, 0, 0), arc=1.5 * PI)
    m.torus((0, 0, 0), 0.38, 0.025, "M34_Bronze", seg=18, seg2=5, rot=(90, 0, 180), arc=1.3 * PI)
    for s in (-1, 1):
        m.cyl((s * 0.42, 0, 0), 0.05, 0.25, "M34_Bronze", seg=6, r2=0.0, rot=(0, 0, -s * 90))
    return [m.finish("C4_NgocTrieu")]


def C4_VanhSong_Frags():
    obs = []
    for i in range(3):
        m = Mesh()
        a0 = 2 * PI * i / 3 + 0.04
        a1 = 2 * PI * (i + 1) / 3 - 0.04
        ring_fragment(m, a0, a1, 0.42, 0.22, "M34_Bronze", "M34_JadeGlow", glyph="wave")
        am = (a0 + a1) / 2
        obs.append(m.finish("C4_VanhSong_Frag_%d" % (i + 1), pivot=(math.cos(am) * 0.42, 0, math.sin(am) * 0.42)))
    return obs


def C4_VanhSong_Restored():
    m = Mesh()
    drum_base(m, "M34_Bronze", band_mat="M34_PatinaCyan")
    m.torus((0, 1.55, 0), 0.5, 0.11, "M34_Bronze", seg=28, seg2=6, rot=(90, 0, 0))
    for k in range(6):
        a = 2 * PI * k / 6
        m.torus((math.cos(a) * 0.5, 1.55 + math.sin(a) * 0.5, 0.1), 0.06, 0.015, "M34_JadeGlow", seg=8, seg2=4, rot=(90, 0, 0), arc=1.6 * PI)
    m.box((0, 0.98, 0), (0.3, 0.2, 0.2), "M34_Bronze", 0.03)
    return [m.finish("C4_VanhSong_Restored")]


def C4_WaterShrine():
    """1.4 x 2.2 x 1.4. Base + 4 columns + slender curved Vietnamese roof + water orb; 6 separate lotus petals."""
    m = Mesh()
    m.bmin((-0.7, 0, -0.7), (0.7, 0.22, 0.7), "M34_DarkLime", 0.04)
    m.bmin((-0.6, 0.22, -0.6), (0.6, 0.32, 0.6), "M34_DarkLime", 0.03)
    m.bmin((-0.3, 0.0, 0.7), (0.3, 0.11, 0.86), "M34_DarkLime", 0.02)
    for sx in (-1, 1):
        for sz in (-1, 1):
            m.box((sx * 0.48, 0.95, sz * 0.48), (0.14, 1.26, 0.14), "M34_DarkLime", 0.03)
    m.cyl((0, 0.5, 0), 0.16, 0.36, "M34_DarkLime", seg=8, r2=0.12)
    m.cyl((0, 0.71, 0), 0.2, 0.06, "M34_Bronze", seg=10)
    m.sphere((0, 0.92, 0), 0.17, "M34_JadeGlow", sub=2, smooth=True)
    m.box((0, 1.6, 0), (1.15, 0.08, 1.15), "M34_DarkLime", 0.02)
    # roof: two gentle slopes (sag) + ridge, ends barely lifted
    for s in (-1, 1):
        secs = []
        for i in range(7):
            t = i / 6
            x = -0.8 + 1.6 * t
            lift = 0.08 * (abs(2 * t - 1) ** 3)
            sec = []
            for j in range(4):
                u = j / 3
                z = s * 0.8 * u
                y = 2.1 + (1.66 + lift - 2.1) * u - 0.05 * math.sin(PI * u)
                sec.append((x, y, z))
            secs.append(sec + [(p[0], p[1] - 0.06, p[2]) for p in reversed(sec)])
        m.loft(secs, "M34_PatinaCyan")
    m.box((0, 2.13, 0), (1.5, 0.08, 0.1), "M34_DarkLime", 0.02)
    m.cyl((0, 2.2, 0), 0.05, 0.1, "M34_Bronze", seg=6, r2=0.0)
    ob = m.finish("C4_WaterShrine_LOD0")
    obs = [ob, make_lod1(ob)]
    for k in range(6):
        p = Mesh()
        a = 2 * PI * k / 6
        pts = [(0, 0), (0.12, 0.08), (0.14, 0.24), (0.0, 0.38), (-0.14, 0.24), (-0.12, 0.08)]
        p.prism(pts, 0.03, "M34_JadeGlow", origin=(0, 0, 0), rot=(-70, 0, 0))
        po = p.finish("C4_WaterShrine_Petal_%d" % (k + 1))
        c = Vector((math.cos(a) * 1.0, 0.02, math.sin(a) * 1.0))
        po.location = U2B.to_3x3() @ c
        po.rotation_mode = 'XYZ'
        po.rotation_euler = (0, 0, -(a - PI / 2))   # face outwards (rotation about Unity Y == Blender Z)
        obs.append(po)
    return obs


def C4_Raft_3x3():
    m = Mesh()
    # pivot = water surface; deck top at +0.2
    for k in range(8):
        x = -1.31 + k * 0.375
        m.cyl((x, 0.02, 0), 0.18, 3.0, "M34_WoodWet", seg=8, rot=(90, 0, 0), bevel=0.0)
        m.cyl((x, 0.02, 1.52), 0.16, 0.04, "M34_Wood", seg=8, rot=(90, 0, 0))
    for z in (-1.15, 1.15):
        m.cyl((0, 0.2, z), 0.11, 3.1, "M34_WoodWet", seg=7, rot=(0, 0, 90))
        for k in range(8):
            m.torus((-1.31 + k * 0.375, 0.13, z), 0.17, 0.02, "M34_Rope", seg=8, seg2=3, rot=(90, 0, 0))
    m.bmin((-0.6, 0.19, -0.6), (0.6, 0.25, 0.6), "M34_DarkLime", 0.03)
    m.rock((0.3, 0.24, -0.3), 0.12, "M34_MossOld", seed=3, scale=(1.4, 0.3, 1.0))
    return [m.finish("C4_Raft_3x3")]


def C4_SluiceGate():
    frame = Mesh()
    # 6.0 x 5.0 x 0.8 frame, pivot bottom centre
    for s in (-1, 1):
        frame.bmin((s * 2.3, 0, -0.4), (s * 3.0, 5.0, 0.4), "M34_DarkLime", 0.05)
        for k in range(5):
            frame.box((s * 2.65, 0.5 + k * 0.95, 0.42), (0.5, 0.6, 0.04), "M34_PatinaCyan", 0.01)
            frame.box((s * 2.65, 0.5 + k * 0.95, 0.45), (0.25, 0.25, 0.03), "M34_DarkLime", 0.0)
    frame.bmin((-3.2, 4.3, -0.5), (3.2, 5.0, 0.5), "M34_DarkLime", 0.05)
    frame.cyl((0, 4.65, 0.52), 0.25, 0.06, "M34_PatinaCyan", seg=16, rot=(90, 0, 0))
    frame.torus((0, 4.65, 0.56), 0.16, 0.025, "M34_JadeGlow", seg=16, seg2=4, rot=(90, 0, 0))
    for s in (-1, 1):
        frame.box((s * 1.4, 4.2, 0.0), (0.12, 0.25, 0.12), "M34_Iron", 0.01)
    fob = frame.finish("C4_SluiceGate_Frame_LOD0")
    obs = [fob, make_lod1(fob)]
    p = Mesh()
    # sliding panel 4.5 x 4.2 x 0.4 ; pivot bottom centre
    p.bmin((-2.25, 0, -0.2), (2.25, 4.2, 0.2), "M34_DarkLime", 0.05)
    p.bmin((-2.0, 0.25, 0.18), (2.0, 3.95, 0.24), "M34_PatinaCyan", 0.02)
    for row in range(3):
        y = 0.9 + row * 0.35
        for k in range(6):
            p.torus((-1.6 + k * 0.64, y, 0.26), 0.15, 0.025, "M34_DarkLime", seg=12, seg2=4, rot=(90, 0, 0), arc=1.6 * PI)
    # Dong Son boat silhouette
    hull = [(-1.5, 2.3), (-1.2, 2.05), (1.2, 2.05), (1.55, 2.4), (1.25, 2.2), (-1.25, 2.2)]
    p.prism(hull, 0.05, "M34_DarkLime", origin=(0, 0, 0.27))
    p.box((0, 2.75, 0.27), (0.06, 1.0, 0.05), "M34_DarkLime", 0.0)
    p.prism([(0, 3.2), (0.6, 2.5), (0, 2.5)], 0.04, "M34_DarkLime", origin=(0.05, 0, 0.27))
    for k in range(5):
        p.box((-0.9 + k * 0.45, 2.35, 0.28), (0.08, 0.3, 0.04), "M34_DarkLime", 0.0)
    for k in range(3):
        x = -1.2 + k * 1.2
        p.cyl((x, 0.45, 0.0), 0.2, 0.45, "M34_Iron", seg=10, rot=(90, 0, 0))
    obs.append(p.finish("C4_SluiceGate_Panel"))
    return obs


def C4_Lever():
    base = Mesh()
    base.bmin((-0.5, 0, -0.4), (0.5, 0.35, 0.4), "M34_DarkLime", 0.05)
    base.bmin((-0.35, 0.35, -0.25), (0.35, 0.7, 0.25), "M34_DarkLime", 0.04)
    base.cyl((0.42, 0.7, 0), 0.32, 0.08, "M34_Bronze", seg=16, rot=(0, 0, 90))
    for k in range(12):
        a = 2 * PI * k / 12
        base.box((0.42, 0.7 + math.sin(a) * 0.35, math.cos(a) * 0.35), (0.08, 0.08, 0.08), "M34_Bronze", 0.0, rot=(math.degrees(a), 0, 0))
    base.cyl((0, 0.7, 0), 0.07, 0.95, "M34_Iron", seg=8, rot=(0, 0, 90))
    bob = base.finish("C4_Lever_Base")
    h = Mesh()
    # handle pivots on axle at (0,0.7,0), rotates about X; default tilted forward 35 deg
    h.cyl((0, 0.45, 0), 0.05, 0.9, "M34_Iron", seg=8)
    h.cyl((0, 0.95, 0), 0.075, 0.22, "M34_Wood", seg=8)
    h.box((0, 0.0, 0), (0.16, 0.18, 0.16), "M34_Bronze", 0.02)
    hob = h.finish("C4_Lever_Handle", pivot=(0, 0, 0))
    hob.location = U2B.to_3x3() @ Vector((0, 0.7, 0))
    hob.rotation_mode = 'XYZ'
    hob.rotation_euler = (math.radians(-35), 0, 0)
    return [bob, hob]


def C4_Key():
    m = Mesh()
    m.torus((0, 0.2, 0), 0.08, 0.018, "M34_Bronze", seg=14, seg2=5, rot=(90, 0, 0))
    for s in (-1, 1):
        m.torus((s * 0.08, 0.27, 0), 0.04, 0.014, "M34_Bronze", seg=10, seg2=4, rot=(90, 0, 0))
    m.cyl((0, -0.07, 0), 0.018, 0.42, "M34_Bronze", seg=8)
    m.box((0.04, -0.24, 0), (0.08, 0.05, 0.03), "M34_Bronze", 0.005)
    m.box((0.035, -0.17, 0), (0.06, 0.04, 0.03), "M34_Bronze", 0.005)
    return [m.finish("C4_Key")]


def C4_KeySocket():
    m = Mesh()
    pts = [(0, 0.55), (0.3, 0.45), (0.38, 0.1), (0.3, -0.3), (0, -0.5), (-0.3, -0.3), (-0.38, 0.1), (-0.3, 0.45)]
    m.prism(pts, 0.14, "M34_DarkLime", origin=(0, 0, 0.07), bevel=0.02)
    m.bmin((-0.17, -0.28, 0.13), (0.17, 0.25, 0.17), "M34_Bronze", 0.02)
    m.cyl((0, 0.05, 0.17), 0.05, 0.02, "M34_Iron", seg=10, rot=(90, 0, 0))
    m.prism([(-0.03, 0.02), (0.03, 0.02), (0.05, -0.15), (-0.05, -0.15)], 0.02, "M34_Iron", origin=(0, 0, 0.17))
    for s in (-1, 1):
        m.torus((s * 0.22, 0.3, 0.15), 0.05, 0.012, "M34_PatinaCyan", seg=8, seg2=4, rot=(90, 0, 0), arc=1.6 * PI)
    return [m.finish("C4_KeySocket")]


def C4_DugoutBoat():
    m = Mesh()
    L, W, H = 4.6, 0.95, 0.55
    secs = []
    n = 13
    for i in range(n):
        t = i / (n - 1)
        z = -L / 2 + L * t
        k = math.sin(PI * t) ** 0.55
        w = max(W / 2 * k, 0.05)
        rise = 0.18 * (abs(2 * t - 1) ** 2.5)
        prof = []
        for j in range(7):
            a = PI * j / 6
            prof.append((math.cos(a) * w, rise + H - math.sin(a) * H * max(k, 0.25), z))
        inner = []
        for j in reversed(range(7)):
            a = PI * j / 6
            inner.append((math.cos(a) * max(w - 0.08, 0.01), rise + H - math.sin(a) * (H - 0.09) * max(k, 0.25) + 0.0, z))
        secs.append(prof + inner)
    m.loft(secs, "M34_WoodWet")
    for z in (-0.7, 0.8):
        m.box((0, H - 0.12, z), (W * 0.85, 0.06, 0.22), "M34_Wood", 0.01)
    for z in (-1.4, 0.0, 1.3):
        m.box((0, H - 0.02, z), (W * 0.98, 0.03, 0.06), "M34_Wood", 0.005)
    m.rock((0.5, 0.05, 1.9), 0.3, "M34_WetStone", seed=9, scale=(1.4, 0.5, 1.0))
    m.rock((-0.4, 0.05, -1.7), 0.25, "M34_WetStone", seed=10, scale=(1.2, 0.5, 1.0))
    return [m.finish("C4_DugoutBoat", pivot=(0, 0, 0))]


def C4_ChainLinks():
    m = Mesh()
    # 16 links, 0.6 m each, hanging along -Y from pivot (top)
    for k in range(16):
        y = -0.3 - k * 0.45
        m.torus((0, y, 0), 0.15, 0.055, "M34_BronzePatina", seg=12, seg2=5, rot=(0, 0 if k % 2 == 0 else 90, 90), sx=1.45)
    m.bmin((-0.35, -0.1, -0.35), (0.35, 0.25, 0.35), "M34_DarkLime", 0.04)
    return [m.finish("C4_ChainLinks")]


def C4_DrainGrate():
    m = Mesh()
    # 2.0 wide arch drain with iron grid, pivot bottom centre (on wall)
    m.bmin((-1.2, 0, -0.1), (-0.8, 1.6, 0.3), "M34_DarkLime", 0.04)
    m.bmin((0.8, 0, -0.1), (1.2, 1.6, 0.3), "M34_DarkLime", 0.04)
    m.bmin((-1.2, 1.6, -0.1), (1.2, 2.0, 0.3), "M34_DarkLime", 0.04)
    m.bmin((-0.8, 0, 0.0), (0.8, 1.6, 0.02), "M34_WetStone", 0.0)
    for k in range(5):
        m.cyl((-0.6 + k * 0.3, 0.8, 0.15), 0.03, 1.6, "M34_Iron", seg=6)
    for k in range(4):
        m.cyl((0, 0.3 + k * 0.38, 0.15), 0.025, 1.6, "M34_Iron", seg=6, rot=(0, 0, 90))
    return [m.finish("C4_DrainGrate")]


def C4_Relief_Temple():
    base = Mesh()
    base.bmin((-3, -1.75, 0), (3, 1.75, 0.3), "M34_DarkLime", 0.06)
    base.bmin((-2.75, -1.5, 0.28), (2.75, 1.5, 0.32), "M34_PatinaCyan", 0.02)
    for s in (-1, 1):
        wave_band(base, 5.2, s * 1.25, 0.35, "M34_DarkLime", 9, r=0.09)
    bob = base.finish("C4_Relief_Temple_Base")
    g = Mesh()
    # hint glyph: key + raft + three water lines (Low/Mid/High)
    hull = [(-1.6, -0.2), (-1.3, -0.45), (1.3, -0.45), (1.6, -0.2), (1.3, -0.3), (-1.3, -0.3)]
    g.prism(hull, 0.02, "M34_JadeGlow", origin=(0, 0, 0.345))
    for k, y in enumerate((-0.75, -0.95, -1.15)):
        g.box((0, y, 0.345), (4.2 - k * 0.6, 0.05, 0.02), "M34_JadeGlow", 0.0)
    g.torus((-1.7, 0.6, 0.345), 0.22, 0.035, "M34_JadeGlow", seg=14, seg2=4, rot=(90, 0, 0))
    g.box((-0.9, 0.6, 0.345), (1.4, 0.07, 0.02), "M34_JadeGlow", 0.0)
    g.box((-0.35, 0.45, 0.345), (0.07, 0.25, 0.02), "M34_JadeGlow", 0.0)
    g.box((1.3, 0.55, 0.345), (0.07, 0.9, 0.02), "M34_JadeGlow", 0.0)
    gob = g.finish("C4_Relief_Temple_Glow")
    return [bob, gob]


def C4_TideMarks():
    m = Mesh()
    # three tide lines (Low/Mid/High) for P1 cave wall: thin mineral bands, 6 m wide
    for y, mat in ((-2.3, "M34_PatinaCyan"), (-1.2, "M34_WeatheredLime"), (0.3, "M34_PatinaCyan")):
        m.box((0, y, 0), (6.0, 0.08, 0.04), mat, 0.0)
        for k in range(10):
            m.box((-2.8 + k * 0.62, y - 0.12, 0.0), (0.04, 0.2, 0.03), mat, 0.0)
    return [m.finish("C4_TideMarks")]


# ---------------------------------------------------------------- bosses
# ---------------------------------------------------------------- organic helpers
def oval(y, rx, rz, cx=0.0, cz=0.0, n=14, flat=0.0):
    """Horizontal ring (y up) for torso/limb lofts; flat>0 squares the profile."""
    out = []
    for i in range(n):
        a = 2 * PI * i / n
        c, s = math.cos(a), math.sin(a)
        k = 1.0 / max(abs(c), abs(s)) ** flat if flat else 1.0
        out.append((cx + c * rx * k, y, cz + s * rz * k))
    return out


def tube(m, pts, radii, mat, seg=8, squash=1.0, up=(0, 1, 0)):
    """Sweep a round section along a polyline (horns, legs, hair, arms)."""
    P = [Vector(p) for p in pts]
    secs = []
    ref = Vector(up)
    for i, p in enumerate(P):
        t = (P[min(i + 1, len(P) - 1)] - P[max(i - 1, 0)]).normalized()
        a = ref - t * ref.dot(t)
        if a.length < 1e-3:
            a = Vector((1, 0, 0)) - t * t.x
        a.normalize()
        b = t.cross(a)
        ref = a
        r = max(radii[i], 0.004)
        secs.append([tuple(p + a * (math.cos(2 * PI * k / seg) * r * squash) + b * (math.sin(2 * PI * k / seg) * r)) for k in range(seg)])
    m.loft(secs, mat)


def curve(p0, p1, p2, n):
    A, B, C = Vector(p0), Vector(p1), Vector(p2)
    return [tuple(A * (1 - t) ** 2 + B * 2 * t * (1 - t) + C * t * t) for t in [i / n for i in range(n + 1)]]


def taper(r0, r1, n, power=1.0):
    return [r0 + (r1 - r0) * (i / n) ** power for i in range(n + 1)]


def web_fin(m, root, spines, mat, spine_mat, thick=0.02, notch=0.72, normal_axis=(1, 0, 0)):
    """Jagged webbed fin: membrane between spines (tips) with a dip between neighbours. root: matching base points."""
    N = Vector(normal_axis).normalized() * thick / 2
    R = [Vector(p) for p in root]
    S = [Vector(p) for p in spines]
    for i in range(len(S) - 1):
        dip = (R[i] + R[i + 1]) / 2 + ((S[i] + S[i + 1]) / 2 - (R[i] + R[i + 1]) / 2) * notch
        poly = [R[i], R[i + 1], S[i + 1], dip, S[i]]
        m.loft([[tuple(p - N) for p in poly], [tuple(p + N) for p in poly]], mat)
    for r, s in zip(R, S):
        tube(m, [r, r + (s - r) * 0.6, s], [thick * 1.1, thick * 0.8, 0.004], spine_mat, seg=5)


def cyl_uv(ob, around=1, tile=2.0):
    """Cylindrical UV about the body axis (Unity Z == Blender -Y) so scales run along the body."""
    me = ob.data
    uv = me.uv_layers.active.data
    for p in me.polygons:
        us = []
        for li in p.loop_indices:
            v = me.vertices[me.loops[li].vertex_index].co
            us.append((li, math.atan2(v.z, v.x) / (2 * PI), -v.y / tile))
        base = us[0][1]
        for li, u, w in us:
            if u - base > 0.5: u -= 1
            if u - base < -0.5: u += 1
            uv[li].uv = (u * around, w)


# ---------------------------------------------------------------- Ret Da (Hinh 16)
def ret_da_leg(m, side, y0=0.0, z=0.0, sweep=0.0, k=1.0):
    """Coxa -> femur -> tibia -> claw, tips reach y = -0.78 (floor under a 0.8 m high body)."""
    s = side
    hip = (s * 0.40, y0, z)
    knee = (s * 0.86 * k, y0 + 0.16, z + sweep * 0.5)
    ank = (s * 1.04 * k, y0 - 0.26, z + sweep * 0.9)
    tip = (s * 1.00 * k, -0.78, z + sweep * 1.3)
    tube(m, [hip, (s * 0.60, y0 + 0.1, z + sweep * 0.2), knee], [0.13, 0.12, 0.085], "M34_RetDa_Stone", seg=6)
    m.rock(knee, 0.115, "M34_RetDa_Stone", seed=int(z * 10) + 5 + s, scale=(1, 1, 1), jitter=0.12)
    tube(m, [knee, ank], [0.095, 0.07], "M34_RetDa_Stone", seg=6)
    m.sphere(ank, 0.062, "M34_RetDa_Glow", sub=1)
    tube(m, [ank, ((ank[0] + tip[0]) / 2 + s * 0.05, (ank[1] + tip[1]) / 2, (ank[2] + tip[2]) / 2), tip], [0.075, 0.06, 0.004], "M34_RetDa_Stone", seg=6)


def rock_ring(z, rx, ry, seed, n=9, jitter=0.05, cy=0.0, flat_bottom=0.8):
    r = random.Random(seed)
    out = []
    for i in range(n):
        a = 2 * PI * i / n + PI / 2
        k = 1 + r.uniform(-jitter, jitter)
        y = math.sin(a) * ry * k
        out.append((math.cos(a) * rx * k, cy + (y if y > 0 else y * flat_bottom), z))
    return out


def lava_crack(m, pts, w=0.022):
    tube(m, pts, [w * 0.5] + [w] * (len(pts) - 2) + [w * 0.4], "M34_RetDa_Glow", seg=4)


def RetDa():
    obs = []
    S, G = "M34_RetDa_Stone", "M34_RetDa_Glow"
    # Head 1.2 x 1.0 x 1.4 (+horns), pivot at rear neck joint (z=0), extends to +Z
    h = Mesh()
    h.loft([rock_ring(0.06, 0.36, 0.30, 1), rock_ring(0.2, 0.50, 0.40, 2), rock_ring(0.5, 0.56, 0.44, 3), rock_ring(0.8, 0.46, 0.38, 4, cy=0.02),
            rock_ring(1.02, 0.30, 0.25, 5, cy=0.0), rock_ring(1.12, 0.2, 0.16, 6, cy=-0.02)], S)
    h.cyl((0, 0, 0.03), 0.34, 0.1, G, seg=9, rot=(90, 0, 0))
    # layered skull plates
    for k, (z, w, y, pitch) in enumerate(((0.28, 0.62, 0.42, 14), (0.52, 0.54, 0.44, 4), (0.76, 0.42, 0.36, -16))):
        h.box((0, y, z), (w, 0.12, 0.3), S, 0.04, rot=(pitch - 8, 0, 0))
        h.prism([(-0.09, 0), (0.09, 0), (0, 0.2 - k * 0.03)], 0.12, S, origin=(0, y + 0.04, z - 0.04), rot=(-25, 0, 0), bevel=0.01)
    for s in (-1, 1):
        h.box((s * 0.23, 0.22, 0.92), (0.3, 0.1, 0.26), S, 0.03, rot=(-18, s * 24, s * 22))             # angry brow
        h.prism([(-0.12, 0.0), (0.0, 0.055), (0.12, 0.02), (0.02, -0.05)], 0.05, G, origin=(s * 0.235, 0.115, 1.0), rot=(0, s * 30, s * 18))
        h.box((s * 0.43, -0.02, 0.62), (0.16, 0.34, 0.46), S, 0.05, rot=(0, s * 12, s * 8))              # cheek plate
        # horns curve up, out and forward
        hp = curve((s * 0.34, 0.34, 0.42), (s * 0.72, 0.72, 0.18), (s * 0.5, 1.12, 0.5), 7)
        tube(h, hp, taper(0.12, 0.012, 7), S, seg=7)
        tip = curve((s * 0.34, 0.34, 0.42), (s * 0.72, 0.72, 0.18), (s * 0.5, 1.12, 0.5), 28)
        tube(h, tip[21:], taper(0.047, 0.004, 7), G, seg=6)
        for t in (2, 3, 4):
            c = Vector(hp[t]); h.torus(tuple(c), 0.105 - t * 0.012, 0.016, S, seg=7, seg2=4, rot=(20, 0, -s * 35))
        # mandibles: big hooked tusks with lava edge
        mp = curve((s * 0.32, -0.2, 0.86), (s * 0.62, -0.24, 1.3), (s * 0.1, -0.2, 1.5), 7)
        tube(h, mp, taper(0.115, 0.01, 7), S, seg=7)
        lava_crack(h, [(p[0] - s * 0.05, p[1] + 0.065 - i * 0.006, p[2]) for i, p in enumerate(mp[1:6])], 0.02)
        for k in range(3):                                                                             # fangs
            h.cyl((s * (0.05 + k * 0.07), -0.13 - k * 0.005, 1.1 - k * 0.05), 0.026, 0.13, S, seg=5, r2=0.0, rot=(180, 0, 0))
        lava_crack(h, [(s * 0.1, 0.42, 0.98), (s * 0.2, 0.46, 0.72), (s * 0.15, 0.5, 0.5), (s * 0.3, 0.46, 0.32)], 0.018)
        ret_da_leg(h, s, -0.16, 0.2, sweep=0.22, k=0.8)
    h.box((0, -0.11, 1.04), (0.36, 0.07, 0.16), G, 0.01)                                                # molten mouth
    h.loft([rock_ring(0.55, 0.34, 0.12, 8, cy=-0.3), rock_ring(0.95, 0.24, 0.09, 9, cy=-0.27), rock_ring(1.14, 0.13, 0.05, 10, cy=-0.24)], S)
    h.rock((0.16, 0.5, 0.36), 0.13, "M34_MossOld", seed=1, scale=(1.5, 0.3, 1.1))
    obs.append(h.finish("RetDa_Head"))

    # Body segment 1.0 x 0.9 x 1.0, pivot centre
    b = Mesh()
    b.loft([rock_ring(-0.40, 0.36, 0.32, 11), rock_ring(-0.30, 0.46, 0.41, 12), rock_ring(0.02, 0.50, 0.45, 13), rock_ring(0.30, 0.47, 0.42, 14), rock_ring(0.40, 0.38, 0.34, 15)], S)
    b.cyl((0, 0, 0.0), 0.31, 1.0, G, seg=9, rot=(90, 0, 0))                                             # molten joint core
    b.torus((0, 0, 0.47), 0.30, 0.055, S, seg=9, seg2=5, rot=(90, 0, 0))
    b.torus((0, 0, -0.47), 0.30, 0.055, S, seg=9, seg2=5, rot=(90, 0, 0))
    for k, (x, r) in enumerate(((0, 0), (0.28, -34), (-0.28, 34))):                                      # overlapping back plates
        b.box((x, 0.43 - abs(x) * 0.42, -0.03), (0.36, 0.12, 0.74), S, 0.045, rot=(-7, 0, r))
    for k, (z, hh) in enumerate(((0.2, 0.2), (-0.06, 0.28), (-0.3, 0.2))):                                # dorsal rock spikes
        b.prism([(-0.14, 0), (0.12, 0), (-0.1, hh)], 0.16, S, origin=(0, 0.46, z), rot=(0, -90, 0), bevel=0.015)
    b.prism(mountain_pts([0.10, 0.17, 0.10], 0.30, 0.0), 0.02, "M34_WeatheredLime", origin=(0.33, 0.36, -0.12), rot=(-90, 0, -48))
    for s in (-1, 1):
        lava_crack(b, [(s * 0.47, 0.18, 0.34), (s * 0.51, 0.06, 0.16), (s * 0.5, 0.12, 0.0), (s * 0.51, -0.02, -0.2), (s * 0.45, 0.04, -0.34)], 0.022)
        ret_da_leg(b, s, -0.12, 0.0, sweep=-0.08)
    b.rock((-0.22, 0.44, 0.2), 0.13, "M34_MossOld", seed=2, scale=(1.5, 0.3, 1.1), rot=(0, 0, 30))
    obs.append(b.finish("RetDa_BodySegment"))

    # Tail: three shrinking plates + forked blades
    t = Mesh()
    t.cyl((0, 0, -0.02), 0.28, 0.12, G, seg=9, rot=(90, 0, 0))
    for k, (z0, z1, r0, r1) in enumerate(((-0.04, -0.42, 0.42, 0.34), (-0.46, -0.80, 0.33, 0.25), (-0.84, -1.12, 0.24, 0.15))):
        t.loft([rock_ring(z0, r0 * 0.84, r0 * 0.74, 30 + k), rock_ring(z0 - 0.08, r0, r0 * 0.88, 33 + k), rock_ring(z1, r1, r1 * 0.85, 36 + k)], S)
        t.prism([(-0.1, 0), (0.1, 0), (-0.1, 0.2 - k * 0.04)], 0.1, S, origin=(0, r0 * 0.78, (z0 + z1) / 2), rot=(0, -90, 0), bevel=0.01)
        if k: t.cyl((0, 0, z0 + 0.02), r0 * 0.7, 0.1, G, seg=9, rot=(90, 0, 0))
    for s in (-1, 1):
        fp = curve((s * 0.09, 0, -1.06), (s * 0.36, 0.06, -1.5), (s * 0.1, 0.2, -1.95), 7)
        tube(t, fp, taper(0.1, 0.008, 7), S, seg=6)
        lava_crack(t, [(p[0], p[1] + 0.07 - i * 0.008, p[2]) for i, p in enumerate(fp[1:6])], 0.016)
        ret_da_leg(t, s, -0.1, -0.2, sweep=-0.2, k=0.85)
    obs.append(t.finish("RetDa_Tail"))
    return obs


# ---------------------------------------------------------------- Thuong Luong (Hinh 17, theo chu: khong sung huou, khong chan)
def body_ring(z, rx, ry, cy=0.0, n=18, belly=0.86):
    out = []
    for i in range(n):
        a = 2 * PI * i / n + PI / 2
        y = math.sin(a) * ry
        out.append((math.cos(a) * rx, cy + (y if y > 0 else y * belly), z))
    return out


def belly_plates(m, z0, z1, n, rx, ry, cy=0.0):
    for k in range(n):
        z = z0 + (z1 - z0) * (k + 0.5) / n
        d = abs(z1 - z0) / n
        prof = []
        for i in range(7):
            a = PI + (PI * (i / 6)) * 0.5 + PI * 0.25
            prof.append((math.cos(a) * rx * 1.03, cy + math.sin(a) * ry * 0.9, 0))
        m.loft([[(x * 0.96, y, z + d * 0.5) for x, y, _ in prof] + [(x * 0.8, y + 0.07, z + d * 0.5) for x, y, _ in reversed(prof)],
                [(x * 1.05, y - 0.02, z - d * 0.42) for x, y, _ in prof] + [(x * 0.8, y + 0.07, z - d * 0.42) for x, y, _ in reversed(prof)]], "M34_TL_Belly")


def ThuongLuong():
    obs = []
    SC, F, BZ = "M34_TL_Scale", "M34_TL_Fin", "M34_TL_Belly"
    # Head 1.4 x 1.1 x 1.8, pivot rear neck joint, +Z ; serpent skull: broad back, long blunt snout
    h = Mesh()
    h.loft([body_ring(0.0, 0.49, 0.46), body_ring(0.25, 0.50, 0.46, 0.02), body_ring(0.55, 0.53, 0.43, 0.06), body_ring(0.85, 0.47, 0.34, 0.11, belly=0.5),
            body_ring(1.15, 0.33, 0.24, 0.10, belly=0.35), body_ring(1.45, 0.27, 0.18, 0.06, belly=0.35), body_ring(1.68, 0.22, 0.14, 0.04, belly=0.4), body_ring(1.78, 0.11, 0.07, 0.03)], SC)
    h.loft([body_ring(0.55, 0.40, 0.10, -0.27), body_ring(0.95, 0.31, 0.09, -0.25), body_ring(1.35, 0.23, 0.07, -0.23), body_ring(1.62, 0.15, 0.05, -0.19)], BZ)   # lower jaw, slightly open
    h.box((0, -0.10, 1.1), (0.34, 0.06, 0.85), "M34_TL_Fin", 0.01, rot=(3, 0, 0))                        # dark-violet mouth
    belly_plates(h, 0.5, 0.0, 2, 0.5, 0.46)
    for s in (-1, 1):
        tube(h, [(s * 0.10, 0.27, 1.5), (s * 0.20, 0.36, 1.2), (s * 0.335, 0.335, 0.98), (s * 0.40, 0.42, 0.66), (s * 0.34, 0.46, 0.35)], [0.03, 0.06, 0.09, 0.07, 0.02], SC, seg=7)   # brow ridge swept back
        h.sphere((s * 0.335, 0.245, 1.0), 0.085, "M34_TL_Eye", sub=2, scale=(0.7, 0.8, 1.2))
        h.torus((s * 0.345, 0.245, 1.0), 0.095, 0.022, BZ, seg=12, seg2=4, rot=(0, 0, 90))
        h.sphere((s * 0.09, 0.14, 1.68), 0.05, SC, sub=1)                                               # nostril bump
        for k in range(5):                                                                              # teeth up/down
            h.cyl((s * (0.17 - k * 0.0), -0.045 - 0.02 * (k == 0), 1.58 - k * 0.13), 0.022, 0.15 if k == 0 else 0.09, BZ, seg=5, r2=0.0, rot=(180, 0, 0))
        for k in range(3):
            h.cyl((s * 0.15, -0.13, 1.48 - k * 0.15), 0.018, 0.08, BZ, seg=5, r2=0.0)
        # ear/gill fan fin (3 spines only, webbed) - not antlers
        web_fin(h, [(s * 0.46, 0.24, 0.62), (s * 0.50, 0.10, 0.56), (s * 0.50, -0.06, 0.50), (s * 0.46, -0.2, 0.46)],
                [(s * 0.80, 0.78, 0.10), (s * 1.02, 0.42, -0.02), (s * 0.98, 0.02, -0.04), (s * 0.74, -0.34, 0.08)], F, F, 0.022, 0.62, (0.35 * s, 0, 1))
    # dorsal crest fin along skull/neck
    web_fin(h, [(0, 0.40, 1.0), (0, 0.50, 0.75), (0, 0.50, 0.48), (0, 0.48, 0.22), (0, 0.46, 0.0)],
            [(0, 0.58, 0.86), (0, 0.92, 0.46), (0, 1.0, 0.14), (0, 0.88, -0.12), (0, 0.62, -0.22)], F, F, 0.03, 0.62)
    hob = h.finish("ThuongLuong_Head"); cyl_uv(hob, 2)
    obs.append(hob)
    # Segment diameter 1.1->1.0 x length 1.25, pivot at FRONT joint (z=0), extends to -Z ; scaled 1.0 -> 0.36
    b = Mesh()
    b.loft([body_ring(0.06, 0.40, 0.38), body_ring(0.0, 0.47, 0.44), body_ring(-0.12, 0.515, 0.48), body_ring(-0.45, 0.53, 0.5), body_ring(-0.85, 0.515, 0.485), body_ring(-1.12, 0.48, 0.45), body_ring(-1.25, 0.40, 0.38)], SC)
    b.torus((0, 0, -0.06), 0.475, 0.03, BZ, seg=18, seg2=4, rot=(90, 0, 0), sx=1.0)
    belly_plates(b, -0.08, -1.18, 4, 0.53, 0.5)
    web_fin(b, [(0, 0.44, -0.08), (0, 0.48, -0.36), (0, 0.48, -0.66), (0, 0.46, -0.94), (0, 0.42, -1.18)],
            [(0, 0.66, -0.26), (0, 0.98, -0.66), (0, 0.94, -0.98), (0, 0.78, -1.24), (0, 0.56, -1.36)], F, F, 0.03, 0.66)
    bob = b.finish("ThuongLuong_BodySegment"); cyl_uv(bob, 2)
    obs.append(bob)
    # Tail fin
    t = Mesh()
    t.loft([body_ring(0.04, 0.16, 0.15), body_ring(0, 0.185, 0.175), body_ring(-0.35, 0.15, 0.14), body_ring(-0.8, 0.085, 0.085), body_ring(-1.2, 0.03, 0.03)], SC)
    web_fin(t, [(0, 0.12, -0.35), (0, 0.10, -0.6), (0, 0.06, -0.85), (0, 0.0, -1.1), (0, -0.06, -0.85), (0, -0.10, -0.6), (0, -0.12, -0.35)],
            [(0, 0.46, -0.62), (0, 0.80, -1.25), (0, 0.60, -1.72), (0, 0.05, -1.62), (0, -0.52, -1.72), (0, -0.70, -1.25), (0, -0.40, -0.62)], F, F, 0.028, 0.74)
    tob = t.finish("ThuongLuong_TailFin"); cyl_uv(tob, 1)
    obs.append(tob)
    return obs


# ---------------------------------------------------------------- statues (1.6 x 3.8 x 1.6, base 0.9 m, 2 tiers) - Hinh 18
def statue_base(m, stone, motif):
    m.bmin((-0.8, 0, -0.8), (0.8, 0.28, 0.8), stone, 0.05)
    m.bmin((-0.62, 0.26, -0.62), (0.62, 0.74, 0.62), stone, 0.03)
    m.bmin((-0.74, 0.72, -0.74), (0.74, 0.9, 0.74), stone, 0.05)
    for rot in (0, 90, 180, 270):
        R = euler((0, rot, 0)).to_3x3()
        m.box(tuple(R @ Vector((0, 0.5, 0.625))), (1.08, 0.36, 0.03) if rot % 180 == 0 else (0.03, 0.36, 1.08), "M34_WeatheredLime", 0.01)
        if motif == "mountain":
            for k in range(4):
                o = R @ Vector((-0.39 + k * 0.26, 0.37, 0.65))
                for w, hh in ((0.24, 0.26), (0.13, 0.14)):
                    m.prism([(-w / 2, 0), (-w / 2 + 0.035, 0), (0, hh - 0.045), (w / 2 - 0.035, 0), (w / 2, 0), (0, hh)], 0.03, stone, origin=tuple(o), rot=(0, rot, 0))
        else:
            for k in range(3):
                o = R @ Vector((-0.34 + k * 0.34, 0.5, 0.65))
                m.torus(tuple(o), 0.12, 0.018, stone, seg=14, seg2=4, rot=(90, rot, 0), arc=1.7 * PI)
                m.torus(tuple(o), 0.06, 0.015, stone, seg=10, seg2=4, rot=(90, rot, 0), arc=1.5 * PI)
    m.rock((0.55, 0.28, 0.6), 0.13, "M34_MossOld", seed=4, scale=(1.5, 0.3, 1.0))
    m.rock((-0.5, 0.9, 0.5), 0.1, "M34_MossOld", seed=5, scale=(1.7, 0.25, 1.0))


def half_shell(m, c, r, mat, rot, n=3, spread=0.1):
    """Layered pauldron: n overlapping flattened domes."""
    for k in range(n):
        o = euler(rot).to_3x3() @ Vector((0, -k * spread, 0))
        m.sphere(tuple(Vector(c) + o), r * (1 - 0.08 * k), mat, sub=2, scale=(1.0, 0.5, 1.05), rot=rot)


def statue_body(m, mat, gem, water=False):
    Y = 0.9
    def L(rows, n=14, flat=0.0):
        m.loft([oval(Y + y, rx, rz, cx, cz, n, flat) for y, rx, rz, cx, cz in rows], mat)
    side = 1       # vu khi ben trai nguoi xem (Hinh 18)
    # legs: slight contrapposto
    for s in (-1, 1):
        x, z = s * 0.17, (0.05 if s == side else -0.02)
        L([(0.0, 0.085, 0.10, x * 1.15, z), (0.14, 0.075, 0.085, x * 1.13, z), (0.36, 0.105, 0.115, x * 1.08, z - 0.01), (0.56, 0.085, 0.095, x * 1.04, z + 0.015),
           (0.68, 0.10, 0.11, x * 1.02, z + 0.015), (0.9, 0.135, 0.15, x, z), (1.12, 0.15, 0.17, x * 0.9, 0)], 12)
        # foot
        m.loft([oval(Y + 0.0, 0.085, 0.19, x * 1.17, z + 0.085, 12, 0.3), oval(Y + 0.055, 0.08, 0.175, x * 1.17, z + 0.08, 12, 0.3), oval(Y + 0.13, 0.06, 0.09, x * 1.15, z + 0.01, 12)], mat)
        # greave + knee guard
        m.loft([oval(Y + y, r, r * 1.08, x * 1.1, z + 0.005, 12) for y, r in ((0.13, 0.098), (0.17, 0.104), (0.36, 0.126), (0.5, 0.116), (0.54, 0.10))], mat)
        m.prism([(-0.035, 0.0), (0.035, 0.0), (0.05, 0.28), (0, 0.36), (-0.05, 0.28)], 0.03, mat, origin=(x * 1.1, Y + 0.16, z + 0.135), rot=(-4, 0, 0), bevel=0.006)
        m.sphere((x * 1.03, Y + 0.63, z + 0.085), 0.085, mat, sub=2, scale=(1, 1.15, 0.65))
    # torso: hips, waist, chest, trapezius
    L([(1.02, 0.25, 0.19, 0, 0), (1.14, 0.265, 0.20, 0, 0), (1.28, 0.225, 0.165, 0, 0), (1.42, 0.25, 0.18, 0, 0.005), (1.60, 0.315, 0.215, 0, 0.01), (1.74, 0.335, 0.215, 0, 0),
       (1.84, 0.28, 0.17, 0, -0.01), (1.91, 0.14, 0.12, 0, -0.01), (1.98, 0.085, 0.09, 0, 0.0)], 18)
    # cuirass: pecs, abs plates, collar
    for s in (-1, 1):
        m.sphere((s * 0.145, Y + 1.645, 0.145), 0.155, mat, sub=2, scale=(1.0, 0.72, 0.6), rot=(0, 0, s * 10))
        for k in range(2):
            m.box((s * 0.07, Y + 1.46 - k * 0.1, 0.18 - k * 0.012), (0.12, 0.085, 0.04), mat, 0.015, rot=(8, s * 10, 0))
    m.torus((0, Y + 1.87, 0.0), 0.17, 0.035, mat, seg=18, seg2=6, sx=1.15)
    m.prism([(0, 0.085), (0.055, 0), (0, -0.085), (-0.055, 0)], 0.05, gem, origin=(0, Y + 1.655, 0.255), bevel=0.01)
    m.torus((0, Y + 1.655, 0.245), 0.088, 0.014, mat, seg=4, seg2=4, rot=(90, 0, 0))
    # belt with braided rope and buckle
    m.torus((0, Y + 1.25, 0), 0.215, 0.04, mat, seg=20, seg2=6, sx=1.15)
    for k in range(16):
        a = 2 * PI * k / 16
        m.sphere((math.cos(a) * 0.27, Y + 1.25, math.sin(a) * 0.235), 0.034, mat, sub=1, scale=(1, 0.8, 1))
    m.cyl((0, Y + 1.25, 0.25), 0.075, 0.05, mat, seg=12, rot=(90, 0, 0))
    # skirt: flared core + two rows of lamellar tassets
    hem = 0.72 if not water else 0.30
    m.loft([oval(Y + 1.22, 0.255, 0.20, 0, 0, 18), oval(Y + 1.0, 0.30, 0.24, 0, 0, 18), oval(Y + hem + 0.1, 0.36 if not water else 0.42, 0.28 if not water else 0.34, 0, -0.02 if not water else -0.06, 18),
            oval(Y + hem, 0.375 if not water else 0.46, 0.29 if not water else 0.36, 0, -0.02 if not water else -0.08, 18)], mat)
    for row, (y, rr, n, ph) in enumerate(((1.10, 1.06, 10, 0.5), (0.90, 1.13, 11, 0.0))):
        for k in range(n):
            a = 2 * PI * (k + ph) / n
            rx, rz = (0.285 + row * 0.04) * rr, (0.225 + row * 0.035) * rr
            m.box((math.cos(a) * rx, Y + y, math.sin(a) * rz), (0.155, 0.235, 0.03), mat, 0.012, rot=(-13, 90 - math.degrees(a), 0))
            m.box((math.cos(a) * (rx + 0.025), Y + y - 0.115, math.sin(a) * (rz + 0.025)), (0.13, 0.03, 0.035), mat, 0.006, rot=(-13, 90 - math.degrees(a), 0))
    # front tabard
    tl = 0.5 if not water else 0.82
    m.prism([(-0.105, 0), (0.105, 0), (0.12, -tl), (0.0, -tl - 0.14), (-0.12, -tl)], 0.03, mat, origin=(0, Y + 1.2, 0.295), rot=(-6, 0, 0), bevel=0.008)
    m.prism([(-0.07, -0.05), (0.07, -0.05), (0.08, -tl), (0.0, -tl - 0.08), (-0.08, -tl)], 0.02, mat, origin=(0, Y + 1.2, 0.318), rot=(-6, 0, 0))
    if water:
        for k in range(3):
            m.torus((0, Y + 0.95 - k * 0.2, 0.325 + k * 0.02), 0.05, 0.012, gem, seg=10, seg2=4, rot=(90, 0, 0), arc=1.5 * PI)
    # arms
    for s in (-1, 1):
        sh = Vector((s * 0.37, Y + 1.76, 0.0))
        if s == side:
            el, ha = Vector((s * 0.55, Y + 1.46, 0.05)), Vector((s * 0.62, Y + 1.50, 0.36))
        else:
            el, ha = Vector((s * 0.50, Y + 1.40, -0.03)), Vector((s * 0.47, Y + 1.10, 0.13))
        tube(m, [sh, sh.lerp(el, 0.45), el], [0.105, 0.108, 0.082], mat, seg=10)
        tube(m, [el, el.lerp(ha, 0.35), ha], [0.085, 0.092, 0.058], mat, seg=10)
        tube(m, [el.lerp(ha, 0.22), el.lerp(ha, 0.3), el.lerp(ha, 0.8), el.lerp(ha, 0.88)], [0.098, 0.112, 0.085, 0.075], mat, seg=10)   # bracer
        m.sphere(tuple(ha), 0.075, mat, sub=2, scale=(0.95, 1.0, 1.0))
        for k in range(4):
            m.box(tuple(ha + Vector((s * -0.01, 0.045 - k * 0.03, 0.062))), (0.10, 0.026, 0.04), mat, 0.008)
        half_shell(m, tuple(sh + Vector((s * 0.06, 0.04, 0))), 0.185, mat, (0, 0, -s * 24), 3, 0.075)
        if water:
            for k in range(3):                                                                    # wave-fin shoulder blades
                tube(m, curve(tuple(sh + Vector((s * 0.08, 0.08, 0.07 - k * 0.08))), tuple(sh + Vector((s * 0.28, 0.16, 0.05 - k * 0.1))), tuple(sh + Vector((s * 0.33, 0.33 - k * 0.04, -0.02 - k * 0.12))), 5), taper(0.045, 0.006, 5), mat, seg=6, squash=0.5)
            m.sphere(tuple(el.lerp(ha, 0.5) + Vector((0, 0.06, 0.05))), 0.035, gem, sub=1)
    # head
    hy = Y + 2.12
    m.loft([oval(hy - 0.155, 0.05, 0.055, 0, 0.045, 14), oval(hy - 0.12, 0.078, 0.09, 0, 0.025, 14), oval(hy - 0.05, 0.102, 0.118, 0, 0.01, 14), oval(hy + 0.03, 0.112, 0.128, 0, 0, 14),
            oval(hy + 0.10, 0.108, 0.125, 0, -0.005, 14), oval(hy + 0.16, 0.08, 0.095, 0, -0.01, 14)], mat)
    m.prism([(-0.022, -0.045), (0.022, -0.045), (0.012, 0.05), (-0.012, 0.05)], 0.05, mat, origin=(0, hy - 0.01, 0.135), rot=(10, 0, 0), bevel=0.006)        # nose
    for s in (-1, 1):
        m.box((s * 0.045, hy + 0.043, 0.122), (0.075, 0.022, 0.035), mat, 0.006, rot=(12, s * 16, s * 12))     # brow
        m.sphere((s * 0.043, hy + 0.012, 0.108), 0.02, mat if not water else gem, sub=1, scale=(1.3, 0.7, 0.7))
        m.sphere((s * 0.066, hy - 0.035, 0.085), 0.034, mat, sub=1)                                             # cheekbone
        m.sphere((s * 0.112, hy, -0.005), 0.032, mat, sub=1, scale=(0.5, 1.2, 0.8))                              # ear
    m.box((0, hy - 0.075, 0.117), (0.065, 0.016, 0.03), mat, 0.005)                                             # lips
    m.sphere((0, hy - 0.128, 0.085), 0.034, mat, sub=1)
    # diadem
    m.loft([oval(hy + 0.065, 0.122, 0.137, 0, 0, 16), oval(hy + 0.075, 0.13, 0.145, 0, 0, 16), oval(hy + 0.135, 0.13, 0.145, 0, -0.005, 16), oval(hy + 0.145, 0.12, 0.135, 0, -0.005, 16)], mat)
    m.prism([(0, 0.06), (0.036, 0), (0, -0.05), (-0.036, 0)], 0.035, gem, origin=(0, hy + 0.12, 0.15), bevel=0.006)
    if not water:
        # Lac-feather crown: 11 blades fanned around the back, tallest at centre -> total 3.8 m
        for k in range(11):
            a = -100 + k * 20
            L_ = 0.50 - 0.0021 * abs(a) - 0.04 * (k % 2)
            R = euler((-16, 0, -a * 0.62))
            o = (math.sin(math.radians(a)) * 0.10, hy + 0.11, 0.075 * math.cos(math.radians(a)) - 0.06)
            m.prism([(-0.022, 0), (0.022, 0), (0.05, L_ * 0.55), (0.0, L_), (-0.05, L_ * 0.55)], 0.022, mat, origin=o, rot=(-14, 0, -a * 0.62), bevel=0.005)
        # beard of the mountain king kept short
        m.prism([(-0.05, 0.0), (0.05, 0.0), (0.0, -0.1)], 0.04, mat, origin=(0, hy - 0.135, 0.075), rot=(-10, 0, 0), bevel=0.006)
        # spear: shaft, lashings, broad faceted stone point
        sx, sz = side * 0.62, 0.40
        tube(m, [(sx, Y + 0.0, sz), (sx, Y + 1.2, sz), (sx, Y + 2.42, sz)], [0.03, 0.033, 0.03], mat, seg=8)
        for k in range(4): m.torus((sx, Y + 2.2 + k * 0.05, sz), 0.04, 0.014, mat, seg=8, seg2=4)
        for k in range(3): m.torus((sx, Y + 0.5 + k * 0.05, sz), 0.038, 0.012, mat, seg=8, seg2=4)
        m.loft([[(sx - w, Y + y, sz), (sx, Y + y, sz + d), (sx + w, Y + y, sz), (sx, Y + y, sz - d)] for y, w, d in ((2.38, 0.035, 0.03), (2.5, 0.10, 0.045), (2.6, 0.085, 0.04), (2.86, 0.006, 0.006))], "M34_StatueStone")
    else:
        # wave crown + long flowing hair + cape
        for k in range(7):
            a = math.radians(-78 + k * 26)
            b0 = (math.sin(a) * 0.12, hy + 0.12, math.cos(a) * 0.10 - 0.02)
            H = 0.50 - 0.11 * abs(k - 3)
            tube(m, curve(b0, (b0[0] * 1.9, hy + 0.12 + H * 0.55, b0[2] + 0.07), (b0[0] * 1.6 + math.copysign(0.05, b0[0] + 1e-6), hy + 0.12 + H, b0[2] - 0.12), 6), taper(0.045, 0.006, 6), mat, seg=6, squash=0.55)
        for k in range(9):
            a = math.radians(105 + k * 18.75)
            b0 = (math.sin(a) * 0.11, hy + 0.06, math.cos(a) * 0.11)
            ln = 0.62 + 0.12 * (k % 2)
            tube(m, curve(b0, (math.sin(a) * 0.30, hy - 0.1, math.cos(a) * 0.34 - 0.04), (math.sin(a) * 0.34, hy - ln, math.cos(a) * 0.30 - 0.18), 7), [0.045, 0.055, 0.055, 0.05, 0.045, 0.035, 0.02, 0.006], mat, seg=6, squash=0.7)
        secs = []
        for y, w, z, bow in ((1.86, 0.30, -0.14, 0.03), (1.55, 0.38, -0.27, 0.05), (1.0, 0.44, -0.36, 0.06), (0.5, 0.50, -0.45, 0.07), (0.12, 0.55, -0.54, 0.06)):
            front = [(w * (i / 6 * 2 - 1), Y + y, z - bow * math.cos((i / 6 * 2 - 1) * PI / 2) + 0.028 * math.sin(i * 2.2)) for i in range(7)]
            secs.append(front + [(x, yy, zz - 0.035) for x, yy, zz in reversed(front)])
        m.loft(secs, mat)
        # trident
        sx, sz = side * 0.62, 0.40
        tube(m, [(sx, Y + 0.0, sz), (sx, Y + 1.2, sz), (sx, Y + 2.40, sz)], [0.03, 0.033, 0.03], mat, seg=8)
        for k in range(3): m.torus((sx, Y + 2.2 + k * 0.05, sz), 0.04, 0.014, mat, seg=8, seg2=4)
        tube(m, [(sx, Y + 2.36, sz), (sx, Y + 2.6, sz), (sx, Y + 2.88, sz)], [0.03, 0.036, 0.004], mat, seg=6)
        for s in (-1, 1):
            tube(m, curve((sx, Y + 2.38, sz), (sx + s * 0.22, Y + 2.40, sz), (sx + s * 0.15, Y + 2.78, sz), 7), taper(0.036, 0.005, 7), mat, seg=6)
        m.sphere((sx, Y + 2.42, sz + 0.035), 0.04, gem, sub=1)


def Statue(name, motif, water):
    m = Mesh()
    statue_base(m, "M34_StatueStone", motif)
    statue_body(m, "M34_StatueBronze" if not water else "M34_StatueBronzeTeal", "M34_GemAmber" if not water else "M34_GemCyan", water)
    ob = limit(m.finish(name + "_LOD0"), 6000)
    return [ob, make_lod1(ob, 2500 / 6000)]


def Statue_SonTinh():
    return Statue("Statue_SonTinh", "mountain", False)


def Statue_ThuyTinh():
    return Statue("Statue_ThuyTinh", "wave", True)


# ---------------------------------------------------------------- Hac Anh Vo Da armour (4 separate plates)
def C4_ShellArmor():
    """4 manh giap da roi (Hinh 19): nguc, 2 vai, mat na. Dat phu ngoai Ghost A08."""
    obs = []
    L, W, G = "M34_DarkLime", "M34_WeatheredLime", "M34_JadeGlow"
    c = Mesh()
    for s in (-1, 1):                                   # hai tam nguc vat canh, loe ra vai
        c.prism([(0.015, 0.25), (0.27, 0.30), (0.34, 0.12), (0.25, -0.05), (0.015, -0.1)], 0.1, W, origin=(0, 0, 0.06), rot=(0, 0, 0), bevel=0.025) if s > 0 else \
            c.prism([(-0.015, 0.25), (-0.015, -0.1), (-0.25, -0.05), (-0.34, 0.12), (-0.27, 0.30)], 0.1, W, origin=(0, 0, 0.06), bevel=0.025)
        for k in range(2):                              # tam bung xep lop
            c.box((s * 0.095, -0.17 - k * 0.11, 0.045 - k * 0.01), (0.17 - k * 0.02, 0.1, 0.08), L, 0.02, rot=(8, s * 10, s * 6))
    c.prism([(0, 0.09), (0.05, 0), (0, -0.09), (-0.05, 0)], 0.05, G, origin=(0, 0.1, 0.12), bevel=0.008)
    c.rock((0.16, 0.26, 0.08), 0.05, "M34_MossOld", seed=1, scale=(1.6, 0.4, 0.8))
    obs.append(c.finish("ShellArmor_Chest"))
    for s, nm in ((-1, "ShellArmor_ShoulderL"), (1, "ShellArmor_ShoulderR")):
        p = Mesh()
        for k in range(3):
            p.sphere((s * k * 0.035, -k * 0.065, 0), 0.19 - k * 0.018, W if k == 0 else L, sub=2, scale=(1.0, 0.5, 1.0), rot=(0, 0, -s * 22), jitter=0.04, seed=3 + s + k)
        p.prism([(-0.05, 0), (0.05, 0), (0, 0.14)], 0.07, W, origin=(s * 0.06, 0.07, 0), rot=(0, 0, -s * 30), bevel=0.01)
        obs.append(p.finish(nm))
    hm = Mesh()
    hm.loft([oval(-0.17, 0.05, 0.06, 0, 0.05, 10), oval(-0.08, 0.12, 0.13, 0, 0.02, 10), oval(0.03, 0.155, 0.16, 0, 0, 10), oval(0.13, 0.13, 0.14, 0, -0.01, 10), oval(0.19, 0.06, 0.07, 0, -0.02, 10)], W)
    hm.prism([(-0.02, -0.12), (0.02, -0.12), (0.035, 0.16), (-0.035, 0.16)], 0.04, L, origin=(0, 0, 0.16), bevel=0.008)
    for s in (-1, 1):
        hm.prism([(-0.035, 0), (0, 0.018), (0.04, 0.008), (0, -0.016)], 0.03, G, origin=(s * 0.07, 0.02, 0.15), rot=(0, s * 22, s * 12))
    obs.append(hm.finish("ShellArmor_Mask"))
    return obs


MODELS = [
    C3_Wall_2x4, C3_Wall_Plain_2x4, C3_Wall_Upper_2x4, C3_Wall_Corner, C3_Arch_Gateway_4m, C3_SunEmblem, C3_Column, C3_Stairs_2m, C3_FloorTile_2x2,
    C3_FloorTile_Rune, C3_RuneTile_2x2, C3_RuneTile_3x2, C3_RuneTile_2p5x2, C3_BoulderChute, C3_Boulder,
    C3_Boulder_Fracture, C3_AnNui, C3_AnNuiLon, C3_VanhNui_Frags, C3_VanhNui_Restored, C3_Gate_P3,
    C3_Relief_Mountain, C3_FireBasin, C3_DrumCircle_R6, C3_Dais_SonTinh, CaveRock_A, CaveRock_B, CaveRock_Wet,
    C3_Stalactite, C4_Stalactite, C4_CrystalCluster, C3_MossTuft, C4_GlowMoss, Rubble,
    C4_Wall_Flooded_2x4, C4_Arch_Sluice, C4_Column_Water, C4_Canal_Stairs, C4_Balustrade_2m, C4_Bridge_Walkway_4m,
    C4_Roof_Curved, C4_NgocNuoc, C4_NgocTrieu, C4_VanhSong_Frags, C4_VanhSong_Restored, C4_WaterShrine,
    C4_Raft_3x3, C4_SluiceGate, C4_Lever, C4_Key, C4_KeySocket, C4_DugoutBoat, C4_ChainLinks, C4_DrainGrate,
    C4_Relief_Temple, C4_TideMarks, RetDa, ThuongLuong, Statue_SonTinh, Statue_ThuyTinh, C4_ShellArmor,
]


def run(only=None, do_export=True, spacing=8.0):
    report = []
    col = bpy.data.collections.get("C34_Kit")
    if col is None:
        col = bpy.data.collections.new("C34_Kit")
        bpy.context.scene.collection.children.link(col)
    for i, fn in enumerate(MODELS):
        name = fn.__name__
        if only and name not in only:
            continue
        sub = bpy.data.collections.get("K_" + name)
        if sub:
            for o in list(sub.objects):
                bpy.data.objects.remove(o, do_unlink=True)
        else:
            sub = bpy.data.collections.new("K_" + name)
            col.children.link(sub)
        before = set(bpy.data.objects)
        obs = fn()
        for o in obs:
            for c in list(o.users_collection):
                c.objects.unlink(o)
            sub.objects.link(o)
        if do_export:
            export(name, obs)
        # lay out kit in Blender for review (after export so FBX keeps true pivots)
        off = Vector(((i % 8) * spacing, (i // 8) * spacing, 0))
        for o in obs:
            o["c34_kit_offset"] = list(off)
        report.append("%s: %d obj, %d tris" % (name, len(obs), tri_count([o for o in obs if not o.name.endswith("_LOD1")])))
    return report


_res = run(ONLY if "ONLY" in globals() else None, EXPORT if "EXPORT" in globals() else True)
print("\n".join(_res))
