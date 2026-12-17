# Bộ công cụ dựng sprite HUD Việt Nam: vật liệu, khối phù điêu, mô-típ, ánh sáng (Blender 5.2, Cycles).
# Đơn vị: 1 px sprite = 0.01 BU, gốc tọa độ ở tâm sprite, +Y lên trên, camera nhìn xuống -Z.
import bpy, math, random
from mathutils import Vector, Matrix
from math import sin, cos, pi, tan, radians

S = 0.01
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene

# ------------------------------------------------------------------ vật liệu
def lin(h, a=1.0):
    h = h.lstrip('#'); c = [int(h[i:i+2], 16) / 255 for i in (0, 2, 4)]
    return tuple((x / 12.92 if x <= .04045 else ((x + .055) / 1.055) ** 2.4) for x in c) + (a,)
A = lambda v: (v, v, v, 1)

class N:
    def __init__(s, name):
        s.m = bpy.data.materials.new(name); s.m.use_nodes = True
        s.t = s.m.node_tree; s.t.nodes.clear(); s.out = s.add('ShaderNodeOutputMaterial')
    def add(s, t, **kw):
        n = s.t.nodes.new(t)
        for k, v in kw.items(): setattr(n, k, v)
        return n
    def link(s, a, b): s.t.links.new(a, b)
    def bsdf(s, color=None, metallic=0., rough=.5, emis=None, es=0., alpha=1.):
        b = s.add('ShaderNodeBsdfPrincipled')
        if color: b.inputs['Base Color'].default_value = color
        b.inputs['Metallic'].default_value = metallic; b.inputs['Roughness'].default_value = rough
        if emis: b.inputs['Emission Color'].default_value = emis
        b.inputs['Emission Strength'].default_value = es; b.inputs['Alpha'].default_value = alpha
        s.link(b.outputs[0], s.out.inputs[0]); return b
    def ramp(s, stops, fac=None, interp='LINEAR'):
        r = s.add('ShaderNodeValToRGB'); e = r.color_ramp; e.interpolation = interp
        while len(e.elements) < len(stops): e.elements.new(.5)
        for el, (p, c) in zip(e.elements, stops): el.position = p; el.color = c
        if fac is not None: s.link(fac, r.inputs[0])
        return r
    def obj(s): return s.add('ShaderNodeTexCoord').outputs['Object']
    def objx(s, axis, lo, hi):
        """Tọa độ vật theo px, đưa khoảng lo..hi về 0..1."""
        sp = s.add('ShaderNodeSeparateXYZ'); s.link(s.obj(), sp.inputs[0])
        m = s.add('ShaderNodeMapRange'); m.inputs[1].default_value = lo * S; m.inputs[2].default_value = hi * S
        s.link(sp.outputs[axis], m.inputs[0]); return m.outputs[0]
    def radius(s, r):
        l = s.add('ShaderNodeVectorMath', operation='LENGTH'); s.link(s.obj(), l.inputs[0])
        d = s.add('ShaderNodeMapRange'); d.inputs[2].default_value = r * S; s.link(l.outputs['Value'], d.inputs[0]); return d.outputs[0]
    def noise(s, scale, detail, vec=None):
        t = s.add('ShaderNodeTexNoise'); t.inputs['Scale'].default_value = scale; t.inputs['Detail'].default_value = detail
        s.link(vec or s.obj(), t.inputs['Vector']); return t.outputs[0]
    def mult(s, a, b):
        m = s.add('ShaderNodeMix', data_type='RGBA', blend_type='MULTIPLY'); m.inputs[0].default_value = 1
        s.link(a, m.inputs[6]); s.link(b, m.inputs[7]); return m.outputs[2]
    def bump(s, b, h, strength, dist):
        bp = s.add('ShaderNodeBump'); bp.inputs['Strength'].default_value = strength; bp.inputs['Distance'].default_value = dist
        s.link(h, bp.inputs['Height']); s.link(bp.outputs[0], b.inputs['Normal'])
    def ao(s, dist):
        a = s.add('ShaderNodeAmbientOcclusion', samples=12); a.inputs['Distance'].default_value = dist; return a.outputs['AO']
    def emit_alpha(s, color, strength, fac):
        """Phát sáng trộn trong suốt: color là màu hoặc socket, fac là số hoặc socket."""
        e = s.add('ShaderNodeEmission'); e.inputs[1].default_value = strength; t = s.add('ShaderNodeBsdfTransparent'); m = s.add('ShaderNodeMixShader')
        if isinstance(color, tuple): e.inputs[0].default_value = color
        else: s.link(color, e.inputs[0])
        if isinstance(fac, (int, float)): m.inputs[0].default_value = fac
        else: s.link(fac, m.inputs[0])
        s.link(t.outputs[0], m.inputs[1]); s.link(e.outputs[0], m.inputs[2]); s.link(m.outputs[0], s.out.inputs[0]); return s.m

def metal(name, light, dark, rough=.35, ao=.10, fade=None, emis=None, es=0., metallic=.85, bump=.10):
    """Đồng cổ: AO trộn màu khe tối, loang gỉ và rỗ mịn."""
    n = N(name); b = n.bsdf(metallic=metallic, rough=rough, emis=emis, es=es)
    r = n.ramp([(.32, dark), (.86, light)], n.ao(ao)); w = n.ramp([(.30, (.60, .58, .55, 1)), (.62, (1.08, 1.06, 1.02, 1))], n.noise(5., 6.))
    n.link(n.mult(r.outputs[0], w.outputs[0]), b.inputs['Base Color']); n.bump(b, n.noise(34., 4.), bump, .02)
    if fade: n.link(n.ramp(fade[3], n.objx(*fade[:3])).outputs[0], b.inputs['Alpha'])
    return n.m

def jade(name, alpha=.82, fade=None, top='#1B4A41', bot='#0D2622', h=200, coat=.25):
    """Ngọc sơn mài bán trong suốt, loang nhẹ."""
    n = N(name); b = n.bsdf(rough=.55, alpha=alpha)
    c = n.mult(n.ramp([(0, lin(bot)), (1, lin(top))], n.objx('Y', -h/2, h/2)).outputs[0], n.ramp([(.3, A(.72)), (.7, A(1.12))], n.noise(1.6, 5)).outputs[0])
    n.link(n.mult(c, n.ramp([(0, A(.25)), (1, A(.25))]).outputs[0]), b.inputs['Base Color']); n.link(c, b.inputs['Emission Color']); b.inputs['Emission Strength'].default_value = .85
    b.inputs['Specular IOR Level'].default_value = .12; b.inputs['Coat Weight'].default_value = coat * .25; b.inputs['Coat Roughness'].default_value = .25
    if fade: n.link(n.ramp(fade[3], n.objx(*fade[:3])).outputs[0], b.inputs['Alpha'])
    return n.m

def glow(name, color, strength=1., alpha=1.): return bpy.data.materials.get(name) or N(name).emit_alpha(color, strength, alpha)
def radial(name, stops, r, alphas, strength=1.):
    n = N(name); d = n.radius(r); return n.emit_alpha(n.ramp(stops, d).outputs[0], strength, n.ramp(alphas, d).outputs[0])

def lacquer(name, xs, ys, w=384, y0=-48, y1=48):
    """Dải sơn mài: màu theo X nhân độ sáng theo Y; phát sáng để giữ đúng mã màu."""
    n = N(name); e = n.add('ShaderNodeEmission'); mp = n.add('ShaderNodeMapping'); mp.inputs['Scale'].default_value = (.5, 2.4, 1); n.link(n.obj(), mp.inputs[0])
    c = n.mult(n.ramp(xs, n.objx('X', -w, w)).outputs[0], n.ramp(ys, n.objx('Y', y0, y1)).outputs[0])
    n.link(n.mult(c, n.ramp([(.3, A(.86)), (.7, A(1.10))], n.noise(2.2, 7, mp.outputs[0])).outputs[0]), e.inputs[0]); n.link(e.outputs[0], n.out.inputs[0]); return n.m

def plain(name, color, rough=.6, metallic=0., emis=0., bump=0., scale=12., ao=.12):
    n = N(name); b = n.bsdf(color, metallic, rough, color, emis); dk = tuple(x * .22 for x in color[:3]) + (1,)
    n.link(n.ramp([(.25, dk), (.9, color)], n.ao(ao)).outputs[0], b.inputs['Base Color'])
    if bump: n.bump(b, n.noise(scale, 8), bump, .05)
    return n.m

# ------------------------------------------------------------------ hình học
class Ctx: col = None; org = Vector((0, 0, 0))
def put(ob, mat, loc=(0, 0, 0)):
    ob.location = Vector(loc) * S + Ctx.org; Ctx.col.objects.link(ob)
    if mat: ob.data.materials.append(mat)
    return ob

def curve2d(loops, fill, smooth=False):
    c = bpy.data.curves.new('Relief', 'CURVE'); c.dimensions = '2D'; c.fill_mode = fill
    for lp in loops:
        sp = c.splines.new('POLY'); sp.points.add(len(lp) - 1); sp.use_cyclic_u = True; sp.use_smooth = smooth
        for p, q in zip(sp.points, lp): p.co = (q[0] * S, q[1] * S, 0, 1)
    return c
def shape(loops, z, h, mat, bevel=2., smooth=False, res=2, loc=(0, 0)):
    """Khối phù điêu vát cạnh từ đường bao 2D (px); vòng thứ hai trở đi là lỗ."""
    if not isinstance(loops[0][0], (tuple, list, Vector)): loops = [loops]
    c = curve2d(loops, 'BOTH', smooth); c.bevel_depth = bevel * S; c.offset = -bevel * S; c.bevel_resolution = res; c.extrude = max(h / 2 - bevel, .01) * S
    return put(bpy.data.objects.new('Relief', c), mat, (loc[0], loc[1], z + h / 2))
def flat_poly(p, z, mat): return put(bpy.data.objects.new('HoaVan', curve2d([p], 'FRONT')), mat, (0, 0, z))
def flat_stroke(p, w, z, mat): return flat_poly(stroke(p, w), z, mat)
def flat(pts, z, mat, loc=(0, 0)):
    m = bpy.data.meshes.new('Flat'); m.from_pydata([(p[0] * S, p[1] * S, 0) for p in pts], [], [list(range(len(pts)))])
    if m.polygons[0].normal.z < 0: m.flip_normals()
    return put(bpy.data.objects.new('Flat', m), mat, (loc[0], loc[1], z))
def wire(pts, r, z, mat, closed=False, squash=.7, loc=(0, 0)):
    c = bpy.data.curves.new('Wire', 'CURVE'); c.dimensions = '3D'; c.bevel_depth = r * S; c.bevel_resolution = 3; c.use_fill_caps = True
    sp = c.splines.new('POLY'); sp.points.add(len(pts) - 1); sp.use_cyclic_u = closed; sp.use_smooth = True
    for p, q in zip(sp.points, pts): p.co = (q[0] * S, q[1] * S, (q[2] if len(q) > 2 else 0) * S, 1)
    o = put(bpy.data.objects.new('Wire', c), mat, (loc[0], loc[1], z)); o.scale.z = squash; return o

def rect(w, h, cx=0, cy=0): return [(cx - w/2, cy - h/2), (cx + w/2, cy - h/2), (cx + w/2, cy + h/2), (cx - w/2, cy + h/2)]
def circ(r, n=96, cx=0, cy=0, a0=0): return [(cx + r * cos(a0 + 2*pi*i/n), cy + r * sin(a0 + 2*pi*i/n)) for i in range(n)]
def arc(cx, cy, r, a, b, n=24): return [(cx + r * cos(radians(a + (b-a)*i/n)), cy + r * sin(radians(a + (b-a)*i/n))) for i in range(n + 1)]
def chamfer(w, h, c, cx=0, cy=0):
    x, y = w/2, h/2; return [(cx+px, cy+py) for px, py in [(-x+c, -y), (x-c, -y), (x, -y+c), (x, y-c), (x-c, y), (-x+c, y), (-x, y-c), (-x, -y+c)]]
def hexa(w, h, t): return [(-w/2, 0), (-w/2+t, -h/2), (w/2-t, -h/2), (w/2, 0), (w/2-t, h/2), (-w/2+t, h/2)]
def rot(pts, a): c, s = cos(radians(a)), sin(radians(a)); return [(x*c - y*s, x*s + y*c) for x, y in pts]
def mv(pts, x, y): return [(a + x, b + y) for a, b in pts]

def inset(pts, d):
    """Thu đường bao kín vào trong d px (âm là nở ra), nối góc nhọn."""
    n = len(pts); ar = sum(pts[i][0]*pts[(i+1)%n][1] - pts[(i+1)%n][0]*pts[i][1] for i in range(n)); sg = 1 if ar > 0 else -1; out = []
    for i in range(n):
        p0, p1, p2 = Vector(pts[i-1]), Vector(pts[i]), Vector(pts[(i+1) % n])
        a, b = (p1-p0).normalized(), (p2-p1).normalized(); na, nb = Vector((-a.y, a.x))*sg, Vector((-b.y, b.x))*sg
        q = p1 + (na + nb) * (d / max(.25, 1 + na.dot(nb))); out.append((q.x, q.y))
    return out
def stroke(pts, w):
    """Nét gấp khúc hở dày w, góc sắc (hồi văn, răng cưa núi)."""
    P = [Vector(p) for p in pts]; L, R = [], []
    for i, p in enumerate(P):
        if i == 0: d = (P[1]-p).normalized(); m = Vector((-d.y, d.x)) * w/2
        elif i == len(P)-1: d = (p-P[i-1]).normalized(); m = Vector((-d.y, d.x)) * w/2
        else:
            a, b = (p-P[i-1]).normalized(), (P[i+1]-p).normalized(); na, nb = Vector((-a.y, a.x)), Vector((-b.y, b.x)); m = (na+nb) * (w/2 / max(.3, 1+na.dot(nb)))
        L.append(tuple(p+m)); R.append(tuple(p-m))
    return L + R[::-1]
def frame(pts, t, z, h, mat, bevel=2.): return shape([pts, inset(pts, t)], z, h, mat, bevel)
def bez(p0, p1, p2, p3, n):
    return [tuple((1-t)**3*p0[k] + 3*(1-t)**2*t*p1[k] + 3*(1-t)*t*t*p2[k] + t**3*p3[k] for k in (0, 1)) for t in [i/n for i in range(n+1)]]

# ------------------------------------------------------------------ mô-típ
def petal_half(L, W, base=.35):
    """Nửa đường bao cánh sen dọc +Y, đầu nhọn."""
    a = bez((base*W, 0), (1.02*W, .14*L), (1.16*W, .42*L), (.74*W, .64*L), 14); b = bez((.74*W, .64*L), (.44*W, .80*L), (.15*W, .88*L), (0, L), 12)
    return a + b[1:]
def petal_line(L, W, base=.2): h = petal_half(L, W, base); return h + [(-x, y) for x, y in h[::-1][1:]]
def petal(L, W, z, dome, mat, pos=(0, 0), ang=0, base=.35, rim=None, mat2=None, vein=True, lift=0):
    """Cánh sen: viền gờ nổi, lòng cánh vồng, gân giữa."""
    half = petal_half(L, W, base); V, F, nv = [], [], 8
    for x, y in half:
        t = y / L
        for j in range(nv + 1):
            v = -1 + 2*j/nv; V.append((x*v*S, y*S, (dome * (1 - abs(v)**2.2) * (sin(pi*min(1, .12+.88*t))**.6 if t < .999 else 0) + lift*t)*S))
    for i in range(len(half)-1):
        for j in range(nv): k = i*(nv+1)+j; F.append((k, k+1, k+nv+2, k+nv+1))
    m = bpy.data.meshes.new('CanhSen'); m.from_pydata(V, [], F); m.shade_smooth()
    obs = [put(bpy.data.objects.new('CanhSen', m), mat2 or mat, (pos[0], pos[1], z))]
    obs.append(wire([(x, y, lift*y/L) for x, y in half] + [(-x, y, lift*y/L) for x, y in half[::-1][1:]], rim or max(1.2, W*.075), z, mat, loc=pos))
    if vein: obs.append(wire([(0, L*.12, dome*.75), (0, L*.45, dome+lift*.45), (0, L*.8, dome*.75+lift*.8)], max(.6, W*.03), z, mat, loc=pos))
    for o in obs: o.rotation_euler.z = radians(ang)
    return obs
LOTUS = [(50, 13, 78, 0), (50, 13, -78, 0), (56, 15, 52, 3), (56, 15, -52, 3), (60, 16, 26, 6), (60, 16, -26, 6), (64, 17, 0, 10)]
def lotus(cx, cy, size, z, mat, rim=None, mat2=None):
    """Hoa sen nhìn nghiêng, 7 cánh xếp lớp. size = bề rộng px."""
    k = size / 100
    for L, W, a, dz in LOTUS: petal(L*k, W*k, z + dz*k, 5*k, mat, (cx, cy - 26*k), a, rim=rim or max(.9, 1.5*k), mat2=mat2, vein=size > 60)
def scroll(cx, cy, r, turns, a0, d, rr, z, mat, tail=None):
    """Cuộn sóng xoắn."""
    n = int(28*turns); P = list(tail or [])
    for i in range(n+1): t = i/n; a = radians(a0 + d*360*turns*t); q = r*(1-.82*t); P.append((cx+q*cos(a), cy+q*sin(a)))
    return wire(P, rr, z, mat)
def waves_border(x0, x1, y, r, z, mat, rr, flip=1):
    """Dải sóng chạy: mỗi bước một móc xoắn."""
    step = r*2.7; n = int((x1-x0)/step)
    for i in range(n):
        cx = x0 + (i+.5)*step + ((x1-x0)-n*step)/2; q = r*.9
        P = bez((cx-step*.62, y-flip*q), (cx-step*.20, y-flip*q), (cx-step*.50, y+flip*q), (cx, y+flip*q), 8)
        P += [(cx + q*(1-.72*t)*cos(radians(90-390*t)), y + flip*q*(1-.72*t)*sin(radians(90-390*t))) for t in [j/14 for j in range(1, 15)]]
        wire(P, rr, z, mat)
def meander_corner(z, mat, ox, oy, u=8., w=5., sx=1, sy=1, h=7):
    """Góc hồi văn vuông: gốc là góc ngoài, hai nhánh kéo vào trong, mỗi nhánh một xoắn vuông."""
    T = lambda P: [(ox - sx*a*u, oy - sy*b*u) for a, b in P]; sw = lambda P: [(b, a) for a, b in P]
    shape(stroke(T([(9.6, 0), (0, 0), (0, 9.6)]), w), z, h, mat, 1.4)
    spiral = [(1.45, 1.45), (4.35, 1.45), (4.35, 4.35), (1.45, 4.35), (1.45, 2.9), (2.9, 2.9)]
    arm = [(9.6, 0), (9.6, 2.9), (6.0, 2.9), (6.0, 1.45), (8.1, 1.45)]
    for P in (spiral, arm, sw(arm)): shape(stroke(T(P), w*.8), z, h-1, mat, 1.2)
    for P in ([(9.6, -.35), (14.5, -.05), (9.6, 1.1)],): shape(T(P), z, h-2, mat, .8); shape(T(sw(P)), z, h-2, mat, .8)
def chevrons(x, y, h, n, gap, w, z, mat, d=1):
    for i in range(n): k = 1 - i*.22; shape(stroke([(x+d*i*gap, y-h/2*k), (x+d*(i*gap+h*.36*k), y), (x+d*i*gap, y+h/2*k)], w), z-i*.6, 7-i, mat, 1.6)

# ------------------------------------------------------------------ máy ảnh, đèn, render
def setup():
    w = bpy.data.worlds.new('W'); scene.world = w; w.use_nodes = True; t = w.node_tree; bg = next(n for n in t.nodes if n.type == 'BACKGROUND')
    c = t.nodes.new('ShaderNodeTexCoord'); d = t.nodes.new('ShaderNodeVectorMath'); d.operation = 'DOT_PRODUCT'; d.inputs[1].default_value = Vector((-.5, .72, .48)).normalized()
    m = t.nodes.new('ShaderNodeMapRange'); m.inputs[1].default_value = -1; r = t.nodes.new('ShaderNodeValToRGB'); e = r.color_ramp.elements
    e[0].position, e[0].color = .15, (.03, .035, .04, 1); e[1].position, e[1].color = 1., (1.22, 1.12, .98, 1); x = e.new(.62); x.color = (.24, .22, .19, 1); x = e.new(.80); x.color = (.58, .53, .46, 1)
    t.links.new(c.outputs['Generated'], d.inputs[0]); t.links.new(d.outputs['Value'], m.inputs[0]); t.links.new(m.outputs[0], r.inputs[0]); t.links.new(r.outputs[0], bg.inputs[0]); bg.inputs[1].default_value = .95
    cam = bpy.data.cameras.new('Cam_Ortho'); cam.type = 'ORTHO'; co = bpy.data.objects.new('Cam_Ortho', cam); scene.collection.objects.link(co); scene.camera = co
    for nm, loc, en, sz, col in (('Key_Area', (-.405, .405, .82), 2600, 7, (1, .97, .92)), ('Fill_Area', (.6, -.6, .55), 420, 10, (.75, .87, 1))):
        l = bpy.data.lights.new(nm, 'AREA'); l.energy = en; l.size = sz; l.color = col; o = bpy.data.objects.new(nm, l); o.location = Vector(loc)*22 - Vector((0, 0, 5))
        o.rotation_euler = Vector(loc).to_track_quat('Z', 'Y').to_euler(); o.parent = co; scene.collection.objects.link(o)
    r = scene.render; r.engine = 'CYCLES'; cy = scene.cycles; cy.samples = 160; cy.use_denoising = True; cy.max_bounces = 6; cy.transparent_max_bounces = 24
    try:
        pf = bpy.context.preferences.addons['cycles'].preferences; pf.compute_device_type = 'OPTIX'; pf.get_devices()
        for dv in pf.devices: dv.use = dv.type == 'OPTIX'
        cy.device = 'GPU'
    except Exception as ex: print('Dùng CPU:', ex)
    r.film_transparent = True; scene.view_settings.view_transform = 'Standard'; scene.view_settings.look = 'None'
    r.image_settings.file_format = 'PNG'; r.image_settings.color_mode = 'RGBA'; r.image_settings.color_depth = '8'; r.resolution_percentage = 100
    return co
