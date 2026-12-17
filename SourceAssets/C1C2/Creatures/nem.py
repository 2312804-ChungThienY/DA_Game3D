import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from cl import *
SZ = 512 if DRAFT else 1024
bpy.ops.wm.read_factory_settings(use_empty=True)
s = Sculpt((-.50, -.36, -.02), (.50, .34, 1.92), .0082 if DRAFT else .0052); K = dict(mat="skin")
# --- dau nhon cam, co dai
s.ell((0, -.030, 1.655), (.100, .118, .130), bone="Head", k=.02, **K); s.chain([(0, -.070, 1.60), (0, -.105, 1.50), (0, -.112, 1.475)], [.082, .044, .026], bone="Head", k=.03, **K)
s.ell((.052, -.085, 1.575), (.034, .040, .045), bone="Head", mir=1, k=.02, **K); s.chain([(0, -.135, 1.66), (0, -.158, 1.585)], [.014, .016], bone="Head", k=.015, **K); s.ell((.045, -.135, 1.632), (.030, .030, .015), (0, -14, 0), op=-1, bone="Head", mir=1, k=.006, mat="dark")
s.chain([(0, -.10, 1.50), (0, -.155, 1.52)], [.02, .012], n=2, bone="Head", k=.01, **K); s.chain([(0, -.150, 1.532), (.026, -.140, 1.522)], [.006, .004], n=3, op=-1, bone="Head", mir=1, k=.004, mat="dark")
s.chain([(0, .025, 1.36), (0, .0, 1.46), (0, -.02, 1.56)], [.058, .045, .055], bone=["Spine_02", "Head"], k=.03, **K)
# --- than gay chu V
s.chain([(0, .015, 1.26), (0, .020, 1.14), (0, .025, 1.02), (0, .02, .90)], [.135, .125, .092, .108], bone=["Spine_02", "Spine_02", "Spine_01", "Pelvis"], k=.03, sq=(1, .72), **K)
s.ell((.072, -.050, 1.245), (.088, .045, .062), (8, 6, -10), bone="Spine_02", mir=1, k=.03, **K); s.ell((.10, .04, 1.24), (.085, .07, .11), bone="Spine_02", mir=1, k=.03, **K)
for i, z in enumerate((1.165, 1.122, 1.080)): s.chain([(.030, -.082 + .004 * i, z - .012), (.075, -.066, z - .002), (.112 - .008 * i, -.015, z + .026)], [.008, .013, .008], bone="Spine_02", mir=1, k=.014, **K)
for z in (1.03, .985): s.ell((.032, -.052, z), (.030, .020, .024), bone="Spine_01", mir=1, k=.015, **K)
s.chain([(0, .085, 1.335), (.10, .065, 1.372), (.165, .0, 1.345), (.110, -.075, 1.295), (.030, -.098, 1.245)], [.026, .034, .036, .030, .016], bone="Spine_02", mir=1, k=.008, mat="cloth", sq=(1, .75))
s.ell((0, .02, .875), (.118, .088, .075), bone="Pelvis", k=.03, **K)
s.chain([(.05, .02, 1.345), (.16, .02, 1.335), (.215, .02, 1.315)], [.045, .050, .055], bone=["Spine_02"], mir=1, k=.03, **K)
# --- tay dai gay
s.ell((.222, .018, 1.295), (.060, .062, .068), bone="UpperArm*", mir=1, k=.02, **K); s.chain([(.225, .018, 1.29), (.262, .025, 1.16), (.290, .030, 1.035)], [.052, .044, .032], bone="UpperArm*", mir=1, k=.015, **K); s.ell((.250, -.008, 1.17), (.028, .027, .062), (0, -12, 0), bone="UpperArm*", mir=1, k=.015, **K)
s.chain([(.290, .030, 1.035), (.312, .005, .94), (.325, -.030, .83), (.330, -.045, .755)], [.034, .041, .027, .021], bone="ForeArm*", mir=1, k=.015, **K)
s.ell((.333, -.055, .715), (.032, .021, .042), (14, 0, 0), bone="Hand*", mir=1, k=.012, **K)
for a, b, c, d, r in (((.320, -.068, .700), (.312, -.094, .650), (.308, -.096, .595), (.303, -.074, .545), .0125), ((.333, -.068, .692), (.331, -.098, .636), (.330, -.100, .578), (.326, -.076, .522), .0130), ((.346, -.062, .694), (.351, -.088, .642), (.352, -.088, .588), (.348, -.066, .536), .0122), ((.356, -.052, .700), (.368, -.072, .656), (.370, -.070, .610), (.366, -.050, .568), .0110)):
    s.chain([a, b, c, d], [r, r * .95, r * .85, .0022], bone="Hand*", mir=1, k=.005, **K); s.ell(b, (r * 1.15,) * 3, bone="Hand*", mir=1, k=.004, **K)
s.chain([(.312, -.058, .722), (.284, -.080, .690), (.272, -.094, .648), (.278, -.096, .606)], [.015, .013, .011, .0022], bone="Hand*", mir=1, k=.006, **K)
# --- chan gay duoi vay
s.chain([(.080, .02, .88), (.100, .0, .68), (.105, -.015, .485)], [.078, .064, .042], bone="Thigh*", mir=1, k=.02, **K); s.chain([(.105, -.015, .485), (.108, .022, .34), (.108, .035, .20), (.108, .035, .085)], [.043, .046, .030, .026], bone="Shin*", mir=1, k=.015, **K)
s.chain([(.108, .045, .050), (.112, -.04, .040), (.118, -.115, .026)], [.036, .036, .024], bone="Foot*", mir=1, k=.015, **K)
for x in (-.022, 0, .020): s.chain([(.118 + x, -.105, .024), (.120 + x * 1.2, -.155, .014)], [.014, .004], n=3, bone="Foot*", mir=1, k=.005, **K)
s.displace(lambda x, y, z: -.0034 * np.clip(np.abs(noise(x * 2.4, y * 2.4, z * .8, 8, 3)) * 2.4 - .25, -.25, .6) - .0012 * noise(x, y, z, 22, 4))
mats = {"skin": (lin("#1E1A28"), 0, .34), "dark": (lin("#08070B"), 0, .15), "gold": (lin("#9A7034"), .8, .52), "gem": (lin("#E0A63C"), .3, .75), "cloth": (lin("#2E2B36"), 0, .2)}
VN = [[(.306, .99, .004), (.322, .93, .006), (.312, .88, .004), (.326, .82, .002)], [(.322, .93, .004), (.334, .90, .003), (.332, .86, .001)], [(.262, 1.21, .003), (.246, 1.15, .005), (.262, 1.10, .003), (.276, 1.06, .001)]]
def base(P, N, C, M, G):
    cv = s.convex(P, 4); fl = noise(P[:, 0] * 2, P[:, 1] * 2, P[:, 2] * .7, 10, 14); f = np.clip(cv * 2.0 - .22, 0, .8)[:, None] * .75; d = M[:, 1] < .18; cl = np.abs(M[:, 1] - .2) < .01; C0 = C.copy(); C[:] = lin("#1D1A26") * (1 - f) + lin("#4A4460") * f
    v = np.clip(fl * 1.1, 0, .5)[:, None]; C[:] = C * (1 - v) + (C * .7 + lin("#4B3468") * .22) * v; r = (lines_xz(P, mirx(VN)) * (P[:, 1] < .02))[:, None]; C[:] = C * (1 - r * .7) + lin("#7A5AA8") * .7 * r; G[:] = lin("#5B3E7A") * (.22 * r + .03 * f)
    C[cl] = (lin("#4A4754") * (1 + .5 * fl[:, None]) * (1 + f * .5))[cl]; C[d] = C0[d]; q = np.hypot((np.abs(P[:, 0]) - .045) / .030, (P[:, 2] - 1.632 - (np.abs(P[:, 0]) - .045) * .22) / .013); e = (q < 1.15) & (P[:, 1] < -.09); G[e] = (lin("#FFDF9A") * np.clip(1.6 - q * .6, 0, 1)[:, None])[e]; C[e] = lin("#FFE9B0")
hi, lo = finish("HacAnhNem", s, 2000, mats, base, None, SZ, .020, symmetric=False); bpy.data.objects.remove(hi)

# ---------------------------------------------------------------- vang: nua mat na, ngoc nguc, vien co, dai lung
g = Sculpt((-.24, -.24, .82), (.24, .20, 1.86), .0046 if DRAFT else .0032); GD = dict(mat="gold"); HB = dict(bone="Head", mir=1, mat="gold")
yh = lambda x, z: -.030 - .122 * math.sqrt(max(.02, 1 - (x / .108) ** 2 - ((z - 1.655) / .145) ** 2))
def strip3(P, R, bone="Head", mir=1, mat="gold", k=.005, off=.004): g.chain([(x, yh(x, z) - off, z) for x, z in P], R, bone=bone, mir=mir, k=k, mat=mat, n=max(3, len(P) * 4))
strip3([(.006, 1.668), (.030, 1.672), (.062, 1.688), (.090, 1.700)], [.012, .017, .018, .012]); strip3([(.008, 1.655), (.016, 1.625), (.012, 1.596), (.003, 1.582)], [.012, .010, .009, .004])
strip3([(.018, 1.612), (.045, 1.606), (.076, 1.622), (.094, 1.650)], [.006, .011, .012, .010]); strip3([(.090, 1.650), (.097, 1.680)], [.014, .014])
for P, R in (([(.080, -.085, 1.700), (.112, -.070, 1.735), (.122, -.055, 1.785), (.112, -.045, 1.835)], [.020, .018, .012, .002]), ([(.090, -.075, 1.680), (.128, -.050, 1.695), (.150, -.030, 1.735)], [.016, .012, .002]), ([(.050, -.125, 1.705), (.066, -.120, 1.742), (.064, -.108, 1.785)], [.016, .013, .002])): g.chain(P, R, k=.008, sq=(1, .7), **HB)
g.chain([(0, -.160, 1.775), (.024, -.160, 1.735), (0, -.160, 1.692)], [.007, .009, .007], k=.004, smooth=False, **HB); g.ell((0, -.156, 1.735), (.015, .014, .028), bone="Head", k=.002, mat="gem"); g.chain([(0, -.15, 1.765), (0, -.135, 1.815)], [.012, .002], n=3, bone="Head", k=.006, **GD)
strip3([(.088, 1.632), (.082, 1.585), (.058, 1.540), (.030, 1.512)], [.010, .010, .007, .002], off=.001)
g.chain([(0, -.163, 1.552), (.018, -.157, 1.547), (.036, -.143, 1.527), (.040, -.134, 1.508)], [.005, .0065, .006, .002], k=.003, **HB); g.chain([(0, -.152, 1.498), (.016, -.146, 1.502)], [.006, .002], n=4, k=.003, **HB); g.chain([(.094, -.06, 1.60), (.080, -.095, 1.555), (.052, -.125, 1.515), (.022, -.138, 1.482)], [.010, .009, .008, .003], k=.004, **HB)
# nguc: ngoc thoi + hai moc xoan + khan vai
g.chain([(0, -.118, 1.305), (.034, -.113, 1.250), (0, -.115, 1.185)], [.008, .011, .008], bone="Spine_02", mir=1, k=.004, smooth=False, **GD); g.ell((0, -.108, 1.248), (.023, .020, .046), bone="Spine_02", k=.002, mat="gem")
g.chain([(.034, -.108, 1.262), (.066, -.104, 1.282), (.096, -.088, 1.306), (.108, -.072, 1.318)], [.006, .007, .007, .004], bone="Spine_02", mir=1, k=.004, **GD); g.spiral((.088, -.098, 1.280), (.35, -1, .25), .018, 1.2, .0042, 160, 1, bone="Spine_02", mir=1, k=.003, mat="gold", n=14)
for i, z in enumerate((1.165, 1.122, 1.080)): g.chain([(.026, -.101 + .004 * i, z - .016), (.070, -.092, z - .006), (.110 - .008 * i, -.046, z + .022)], [.003, .0085, .003], bone="Spine_02", mir=1, k=.002, **GD)
# dai lung hai vong cheo + thoi
for s0 in (1, -1): g.chain([(.142 * math.sin(a), .020 - .108 * math.cos(a), .925 + s0 * .022 * (1 - .4 * math.cos(a)) + .012 * abs(math.sin(a))) for a in np.linspace(0, 2 * np.pi, 33)], [.0155] * 33, smooth=False, bone="Pelvis", k=.004, **GD)
g.chain([(.045, -.098, .915), (.095, -.078, .95), (.15, -.02, .985), (.165, .02, 1.00)], [.012, .012, .010, .002], bone="Pelvis", mir=1, k=.005, **GD)
g.chain([(0, -.118, .975), (.032, -.114, .925), (0, -.116, .865)], [.009, .012, .009], bone="Pelvis", mir=1, k=.004, smooth=False, **GD); g.ell((0, -.110, .922), (.021, .018, .040), bone="Pelvis", k=.002, mat="gem")
g.displace(lambda x, y, z: -.0008 * noise(x, y, z, 40, 3))
def gbase(P, N, C, M, G):
    cv = g.convex(P, 4); n = noise(P[:, 0], P[:, 1], P[:, 2], 26, 40); w = np.clip(.5 * n - .1 - cv, 0, .6)[:, None]; gm = M[:, 0] < .5; C[~gm] = (C * (1 - w) + lin("#4A3A20") * w)[~gm]; h = np.clip(cv * 1.5, 0, .5)[:, None]; C[~gm] = (C * (1 - h) + lin("#E0B565") * h)[~gm]; G[gm] = lin("#E8A030") * .55
ghi, glo = finish("HacAnhNemVang", g, 1100, mats, gbase, None, SZ, .010, aodist=.05, symmetric=False); bpy.data.objects.remove(ghi)

# ---------------------------------------------------------------- vay rach + khan + khoi
def cloth_tex(path):
    n = 256; v, u = np.meshgrid(np.linspace(0, 1, n), np.linspace(0, 1, n), indexing='ij'); f = noise(u * 3, v * .35, u * 0, 9, 4) + .6 * noise(u * 5, v * .5, u * 0, 13, 5); C = lin("#2B2833") * (1 + .75 * f[..., None]); t = ss(.5, 1, v)[..., None]; C = C * (1 - .45 * t) + lin("#17151D") * .45 * t; save(srgb(np.clip(C, 0, 1)).astype(F32), path)
cloth_tex(ART + "/Textures/T_VayRach_D.png"); smoke_tex(ART + "/Textures/T_HacSuongTim_D.png", "#221F2C", "#443D55", "#6F6688", 7)
def skirt(R0, R1, z0, rows, cols, hem, rnd, gap=None):
    rd = random.Random(rnd); V, F, U, W = [], [], [], []
    for j in range(rows + 1):
        for i in range(cols):
            a = 2 * math.pi * i / cols; t = j / rows; L = hem(a, i, rd) if j == rows else None
            V.append([a, t, 0]); U.append((i / cols * 2, t)); W.append(None)
    H = [hem(2 * math.pi * i / cols, i, rd) for i in range(cols)]
    for k_, (a, t, _) in enumerate(V):
        i = k_ % cols; z = z0 + (H[i] - z0) * t; fold = .012 * math.sin(a * 7 + rnd) * t * 2; r = R0 + (R1 - R0) * t ** .8 + fold; back = max(0, math.cos(a)) * .055 * t
        V[k_] = (math.sin(a) * r * 1.12, .02 + math.cos(a) * r * .88 + back, z); x = V[k_][0]; w = min(.75, t * 1.1); q = min(1, max(0, .5 + x / .20)); W[k_] = [("Pelvis", 1 - w), ("Thigh.L", w * q), ("Thigh.R", w * (1 - q))]
    for j in range(rows):
        for i in range(cols): F.append((j * cols + i, j * cols + (i + 1) % cols, (j + 1) * cols + (i + 1) % cols, (j + 1) * cols + i))
    return V, F, U, W
K_ = Smoke(); sk = []
rg = lambda a, b, p: (lambda th, i, r: (r.uniform(*b) if i % p else r.uniform(*a)) - .09 * max(0, math.cos(th)))
sk.append(skirt(.126, .200, .925, 5, 20, rg((.24, .36), (.44, .66), 3), 3)); sk.append(skirt(.116, .165, .91, 4, 16, rg((.20, .30), (.34, .52), 2), 8)); sk.append(skirt(.136, .190, .945, 3, 14, rg((.56, .64), (.70, .80), 2), 5))
for p, d, L, r, b, ph, hk in (((.14, .02, .82), (.45, .15, -1), .40, .046, "Thigh.L", .5, 120), ((-.14, .0, .84), (-.5, .1, -1), .42, .046, "Thigh.R", 3.4, -110), ((.09, .12, .74), (.2, .6, -1), .44, .048, "Pelvis", 1.4, 110), ((-.08, .12, .78), (-.15, .7, -1), .46, .050, "Pelvis", 3.0, 120), ((.10, -.08, .70), (.3, -.1, -1), .34, .038, "Thigh.L", 2.0, 100)): K_.add(p, d, L, r, b, ph=ph, hook=hk, up=(1, 0, 0), flat=.22, seg=7, amp=34)
# khan vai (dai vai om co, hai dai bay)
for p, d, L, r, ph, hk in (((.10, .06, 1.345), (.55, 1, .25), .52, .046, 1.0, 100), ((.06, .09, 1.315), (.22, 1, -.15), .50, .040, 3.0, -120)): K_.add(p, d, L, r, "ClothRibbon*", ph=ph, hook=hk, mir=1, flat=.20, seg=9, amp=40)
K_.add((.17, .035, 1.35), (.5, .10, .9), .26, .028, "ClothRibbon*", ph=.5, hook=170, mir=1, flat=.25, up=(-1, 0, 0), seg=7)
# toc lua
for p, d, L, r, ph, hk, mi in (((0, -.03, 1.765), (0, .22, 1), .25, .050, .6, -130, 0), ((.04, -.02, 1.75), (.22, .45, 1), .21, .040, 2.4, 140, 1), ((0, .05, 1.74), (.05, 1, .50), .34, .052, 3.2, 140, 0), ((.05, .06, 1.70), (.20, 1, .25), .30, .044, .8, -120, 1), ((.04, .07, 1.64), (.12, 1, .0), .26, .038, 2.2, 130, 1)): K_.add(p, d, L, r, "Head", ph=ph, hook=hk, mir=mi, lag="Spine_02", lagw=.45, seg=7)
for p, d, L, r, b, ph, hk in (((.315, .02, .93), (.45, .35, .95), .24, .026, "ForeArm*", .6, 120), ((.325, .0, .86), (.6, .30, .75), .17, .018, "ForeArm*", 2.4, -110)): K_.add(p, d, L, r, b, ph=ph, hook=hk, mir=1, up=(1, .2, 0), seg=6)
for p, d, L, r, b, ph, hk in (((.04, .06, .50), (.18, .45, -1), .34, .042, "Shin.L", .4, 130), ((-.05, .06, .42), (-.15, .55, -1), .32, .040, "Shin.R", 3.2, 140), ((0, .03, .36), (.0, .25, -1), .30, .038, "Pelvis", 1.6, 120)): K_.add(p, d, L, r, b, ph=ph, hook=hk, up=(1, 0, 0), seg=7)

BONES = mirror_bones([("Root", None, (0, 0, 0), (0, .15, 0)), ("Pelvis", "Root", (0, .02, .90), (0, .02, 1.00)), ("Spine_01", "Pelvis", (0, .02, 1.00), (0, .02, 1.12)), ("Spine_02", "Spine_01", (0, .02, 1.12), (0, .02, 1.36)), ("Head", "Spine_02", (0, .0, 1.44), (0, -.03, 1.76)),
    ("UpperArm*", "Spine_02", (.222, .018, 1.295), (.290, .030, 1.035)), ("ForeArm*", "UpperArm*", (.290, .030, 1.035), (.330, -.045, .755)), ("Hand*", "ForeArm*", (.330, -.045, .755), (.332, -.095, .60)), ("ClothRibbon*", "Spine_02", (.10, .05, 1.34), (.22, .30, 1.40)),
    ("Thigh*", "Pelvis", (.085, .02, .88), (.105, -.015, .485)), ("Shin*", "Thigh*", (.105, -.015, .485), (.108, .035, .075)), ("Foot*", "Shin*", (.108, .035, .075), (.116, -.10, .03))]) + [("StoneAttach_R", "Hand.R", (-.10, -.10, .60), (-.10, -.25, .60))]
arm = rig("Rig_HacAnhNem", BONES); names = [b[0] for b in BONES]; nb = [n for n in names if n != "StoneAttach_R"]; skin(lo, arm, s.weights(verts(lo), nb, .02), nb, smooth=2); lo.name = "Nem_Body"
wg = g.weights(verts(glo), nb, .004); skin(glo, arm, wg, nb, smooth=0, limit=1); glo.name = "Nem_Gold"
sm = K_.build("Nem_Smoke", ART + "/Textures/T_HacSuongTim_D.png", nb, arm)
V, F, U, W = [], [], [], []
for v, f, u, w in sk: b0 = len(V); V += v; U += u; W += w; F += [tuple(i + b0 for i in q) for q in f]
me = bpy.data.meshes.new("Nem_Skirt"); me.from_pydata(V, [], F); uv = me.uv_layers.new(name="UVMap")
for p in me.polygons:
    us = [U[me.loops[l].vertex_index] for l in p.loop_indices]; mx = max(a[0] for a in us)
    for l, a in zip(p.loop_indices, us): uv.data[l].uv = (a[0] + (2 if mx - a[0] > 1 else 0), a[1])
bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.triangulate(bm, faces=bm.faces); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(me); bm.free(); me.polygons.foreach_set("use_smooth", np.ones(len(me.polygons), bool)); skt = bpy.data.objects.new("Nem_Skirt", me); bpy.context.scene.collection.objects.link(skt)
for b in nb: skt.vertex_groups.new(name=b)
for i, w in enumerate(W):
    for b, x in w:
        if x > 0: skt.vertex_groups[b].add([i], x, 'REPLACE')
skt.parent = arm; skt.modifiers.new("Armature", 'ARMATURE').object = arm; m = bpy.data.materials.new("M_VayRach"); m.use_nodes = True; p = next(n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED'); i = m.node_tree.nodes.new("ShaderNodeTexImage"); i.image = bpy.data.images.load(ART + "/Textures/T_VayRach_D.png"); m.node_tree.links.new(i.outputs[0], p.inputs["Base Color"]); p.inputs["Roughness"].default_value = .85; me.materials.append(m)
rename_bones(arm); print("[BONES]", len(arm.data.bones), "tris", sum(len(o.data.polygons) for o in (lo, glo, sm, skt)))

# ---------------------------------------------------------------- khoi da Dong Son .45 m
c = Sculpt((-.27, -.27, -.27), (.27, .27, .27), .0070 if DRAFT else .0045); c.box((0, 0, 0), (.222, .222, .222), rd=.022, k=.001, mat="gold", bone="Root")
def face(u, v):      # do sau ranh 0..1 tren mat vuong [-1,1]
    a, b = np.abs(u), np.abs(v); m = np.maximum(a, b); r = np.hypot(u, v); d = a + b; fr = ((m > .80) & (m < .86)); ci = (np.abs(r - .30) < .035) | (np.abs(r - .13) < .03); lo_ = (np.abs(d - .62) < .04) & (m < .74)
    x, y = a - .56, b - .56; q = np.maximum(np.abs(x), np.abs(y)); sp = ((q > .13) & (q < .17) & ~((x < -.05) & (np.abs(y) < .08))) | ((q < .05)); th = np.arctan2(v, u); ray = (r > .36) & (r < .46) & (np.abs(((th / (2 * np.pi) * 12) % 1) - .5) < .16); return (fr | ci | lo_ | (sp & (m < .78)) | ray) * 1.
def cube_g(x, y, z):
    ax = np.stack([np.abs(x), np.abs(y), np.abs(z)]); i = ax.argmax(0); u = np.where(i == 0, y, x) / .222; v = np.where(i == 2, y, z) / .222; return face(u, v)
c.displace(lambda x, y, z: .010 * cube_g(x, y, z) - .0018 * noise(x, y, z, 12, 3))
def cubeb(P, N, C, M, G):
    w = cube_g(P[:, 0], P[:, 1], P[:, 2])[:, None]; n = noise(P[:, 0], P[:, 1], P[:, 2], 9, 5)[:, None]; C[:] = lin("#B98A3E") * (1 + .35 * n); C[:] = C * (1 - .75 * w) + lin("#5E421A") * .75 * w; G[:] = lin("#FFB62E") * (.10 + .55 * w); M[:, 0] = .5
chi, clo = finish("KhoiDongSon", c, 420, mats, cubeb, None, 512, .016, aodist=.08, symmetric=False); bpy.data.objects.remove(chi); clo.name = "KhoiDongSon"; clo.location = (1.2, 0, .24)
bpy.ops.wm.save_as_mainfile(filepath=HERE + "/HacAnhNem_model.blend")
studio((700, 900)); T = (0, .12, 1.0); F = []; clo.hide_render = True
for n, d in (("front", (0, -1, .02)), ("side", (1, 0, .02)), ("34", (.75, -1, .12)), ("back", (-.6, 1, .2))): F.append(f"{QA}/ne_{n}.png"); shot(F[-1], T, d, 2.2)
sheet(F, QA + "/hacanhnem_sheet.png", 4); clo.hide_render = False; shot(QA + "/khoidongson.png", (1.2, 0, .24), (.6, -1, .6), .9)
bpy.ops.object.select_all(action='DESELECT'); clo.location = (0, 0, 0); clo.select_set(True); bpy.ops.export_scene.fbx(filepath=ART + "/Models/KhoiDongSon.fbx", use_selection=True, axis_forward='-Z', axis_up='Y', apply_scale_options='FBX_SCALE_ALL', object_types={'MESH'}, mesh_smooth_type='OFF')
