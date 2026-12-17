import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from enemy_lib import *
DRAFT = "draft" in sys.argv; SZ = 512 if DRAFT else 1024
bpy.ops.wm.read_factory_settings(use_empty=True)
H = .0085 if DRAFT else .0056
s = Sculpt((-.64, -.60, -.02), (.64, .74, 1.66), H); TB = ["Spine3", "Spine2", "Spine1", "TailWater1", "TailWater2", "TailWater3", "TailWater4"]
TP = [(0, .03, 1.10), (0, .085, .95), (0, .10, .79), (.035, .05, .58), (-.05, -.06, .34), (.0, .03, .11), (.13, .27, .085), (.22, .46, .18), (.19, .55, .34)]
s.chain(TP, [.185, .180, .150, .160, .130, .092, .062, .036, .004], n=44, bone=TB, k=.03, mat="water")
s.ell((.095, -.09, 1.06), (.125, .085, .085), (0, 0, -12), bone="Spine3", mir=1, k=.02, mat="water"); s.ell((0, .10, 1.12), (.23, .13, .13), bone="Spine3", k=.05, mat="water")
for i in range(3): s.chain([(.02, -.095 + i * .03, .945 - i * .055), (.10, -.075 + i * .03, .93 - i * .055), (.15, .0 + i * .02, .95 - i * .05)], [.012, .016, .006], bone="Spine2", mir=1, k=.02, mat="water")
s.chain([(0, .0, 1.18), (0, -.12, 1.27), (0, -.22, 1.34)], [.13, .105, .11], bone=["Spine3", "Neck", "Head"], k=.04, mat="water"); s.ell((0, -.265, 1.365), (.135, .160, .150), bone="Head", k=.03, mat="water")
s.chain([(.08, .04, 1.19), (.20, .01, 1.185), (.285, -.01, 1.125)], [.075, .078, .088], bone=["Spine3", "ArmUpper*"], mir=1, k=.03, mat="water")
s.chain([(.285, -.01, 1.12), (.365, .03, .99), (.425, .045, .87)], [.088, .062, .052], bone="ArmUpper*", mir=1, k=.02, mat="water")
s.chain([(.425, .045, .87), (.468, -.06, .76), (.492, -.19, .61), (.495, -.235, .555)], [.055, .060, .036, .038], bone=["ArmLower*", "ArmLower*", "Hand*"], mir=1, k=.02, mat="water")
s.ell((.495, -.262, .525), (.038, .055, .048), (40, 0, 0), bone="Hand*", mir=1, k=.02, mat="water")
for j, (x, a, b, c) in enumerate((((.462, .475, .455), (-.330, .500), (-.425, .455), (-.470, .345)), ((.485, .500, .485), (-.315, .475), (-.385, .410), (-.400, .295)), ((.508, .525, .515), (-.290, .465), (-.335, .395), (-.330, .285)), ((.528, .548, .540), (-.262, .470), (-.275, .405), (-.262, .310)))):
    s.chain([(x[0], -.275, .52), (x[1], *a), (x[1], *b), (x[2], *c)], [.024, .020, .019, .002], bone=["Hand*", "Claw*", "Claw*"], mir=1, k=.008, mat="foam")
s.chain([(.465, -.245, .53), (.425, -.285, .49), (.418, -.335, .42)], [.022, .018, .002], bone=["Hand*", "Claw*"], mir=1, k=.008, mat="foam")
# tia nuoc bay ra sau dau, lung, vai, khuyu
def tongue(P, r, b, m=True, k=.016): s.chain(P, [r, r * .85, r * .55, r * .5, .003][:len(P) - 1] + [.003], bone=b, mir=m, k=k, mat="foam")
for P, r, b, m in (([(0, -.20, 1.48), (0, -.08, 1.545), (0, .03, 1.53), (0, .10, 1.60)], .050, "Head", 0), ([(.07, -.17, 1.44), (.10, -.02, 1.47), (.13, .12, 1.42), (.14, .22, 1.47)], .046, "Head", 1), ([(.0, -.05, 1.36), (.0, .12, 1.38), (.0, .28, 1.33), (.0, .40, 1.39)], .052, "Neck", 0),
    ([(.10, -.06, 1.30), (.15, .10, 1.30), (.17, .25, 1.22), (.19, .37, 1.25)], .046, "Neck", 1), ([(.05, .16, 1.16), (.07, .32, 1.16), (.08, .46, 1.05), (.09, .58, 1.06)], .050, "Spine3", 1), ([(0, .22, 1.02), (0, .36, .93), (0, .42, .80), (0, .50, .75)], .048, "Spine2", 0),
    ([(.30, .04, 1.17), (.335, .07, 1.25), (.325, .09, 1.33)], .034, "ArmUpper*", 1), ([(.42, .07, .88), (.455, .14, .93), (.45, .17, 1.02)], .030, "ArmLower*", 1), ([(.46, .02, .79), (.50, .08, .78), (.51, .12, .84)], .024, "ArmLower*", 1),
    ([(.13, .06, .74), (.20, .08, .64), (.185, .10, .53), (.21, .12, .47)], .034, "Spine1", 0), ([(-.10, .05, .78), (-.19, .06, .68), (-.20, .07, .58), (-.175, .08, .52)], .032, "Spine1", 0), ([(-.10, -.02, .42), (-.20, -.02, .30), (-.19, .0, .20), (-.22, .02, .15)], .030, "TailWater1", 0), ([(.02, .12, .40), (.05, .22, .34), (.05, .27, .26)], .030, "TailWater1", 0), ([(.10, .22, .12), (.18, .30, .20), (.17, .33, .27)], .028, "TailWater3", 0), ([(.18, .40, .13), (.28, .50, .12), (.33, .58, .19)], .026, "TailWater4", 0)): tongue(P, r, b, m)
s.chain([(.49, -.30, .46), (.492, -.31, .36), (.492, -.31, .27), (.492, -.31, .22)], [.014, .008, .014, .003], bone="Hand*", mir=1, k=.01, mat="foam")
for c, r, b in (((.41, .02, 1.06), .016, "ArmUpper.L"), ((-.42, .0, 1.02), .015, "ArmUpper.R"), ((.0, .52, 1.20), .018, "Spine3"), ((.04, .15, 1.66 - .04), .015, "Head"), ((.1, .56, .90), .016, "Spine2"), ((.24, .10, .36), .017, "TailWater1"), ((.30, .56, .33), .018, "TailWater4"), ((-.50, .05, .78), .014, "ArmLower.R")): s.ell(c, (r * .85, r * .85, r * 1.35), bone=b, k=.001, mat="foam")
def disp(x, y, z):
    f = noise(x * 2.2, y * 2.2, z * .75 + .25 * noise(x, y, z, 3, 8), 7, 3); return -.006 * np.clip(np.abs(f) * 2.4 - .25, -.25, .6) * ss(.0, .25, z) - .0018 * noise(x, y, z, 18, 4)
s.displace(disp)
mats = {"water": (lin("#123A4C"), 0, .85), "foam": (lin("#2C9BA0"), 0, .85), "bronze": (lin("#A38346"), .75, .5), "dark": (lin("#14110B"), 0, .2), "eye": (lin("#0E2A30"), 0, .6), "shell": (lin("#5A5C57"), 0, .35), "pearl": (lin("#7FA39A"), 0, .6)}
def base(P, N, C, M, G):
    D = s.dist(P); w = np.zeros(len(P)); fo = [i for i, p in enumerate(s.P) if p.mat == "foam"]; wa = [i for i, p in enumerate(s.P) if p.mat == "water"]
    w = ss(.035, -.035, D[fo].min(0) - D[wa].min(0)); arm = ss(.36, .50, np.abs(P[:, 0])); tail = ss(.45, .05, P[:, 2]); hand = ss(.62, .48, P[:, 2]) * ss(.36, .42, np.abs(P[:, 0]))
    flow = noise(P[:, 0] * 2, P[:, 1] * 2, P[:, 2] * .7, 8, 14); teal = np.clip(.55 * arm + .55 * tail + .5 * hand + .8 * w + .35 * np.clip(flow, 0, 1), 0, 1)[:, None]
    c = lin("#0E2F40") * (1 - teal) + lin("#1C757C") * teal; f = np.clip(s.convex(P, 4) * 2.2 - .30, 0, 1)[:, None] * .9 + .30 * w[:, None] * ss(.1, .6, flow)[:, None] + .35 * hand[:, None]; f = np.clip(f, 0, .85); C[:] = c * (1 - f) + lin("#9ADADB") * f
    G[:] = lin("#1FA9AE") * (.05 + .55 * f + .22 * teal * hand[:, None])
hi, lo = finish("MaTrao", s, 2150, mats, base, None, SZ, .030, symmetric=False)
bpy.data.objects.remove(hi)

# ---------------------------------------------------------------- mat na dong Dong Son
m = Sculpt((-.28, -.56, .98), (.28, -.12, 1.64), .0042 if DRAFT else .0030); m_ = m
m.ell((0, -.315, 1.315), (.162, .150, .190), bone="Head", k=.01, mat="bronze"); m.chain([(0, -.345, 1.25), (0, -.385, 1.14), (0, -.405, 1.085)], [.135, .085, .045], bone="Head", k=.04, mat="bronze", sq=(0, 1.05))
m.ell((.10, -.385, 1.255), (.055, .055, .055), bone="Head", mir=1, k=.03, mat="bronze")
m.ell((0, -.262, 1.30), (.142, .118, .190), op=-1, bone="Head", k=.004, mat="dark"); m.box((0, -.10, 1.3), (.4, .185, .5), op=-1, bone="Head", k=.004, mat="dark", rd=.002); m.chain([(0, -.27, 1.25), (0, -.30, 1.14), (0, -.32, 1.10)], [.105, .062, .022], op=-1, bone="Head", k=.004, mat="dark")
m.chain([(0, -.462, 1.405), (0, -.485, 1.33), (0, -.515, 1.245), (0, -.497, 1.222)], [.018, .021, .027, .012], bone="Head", k=.016, mat="bronze"); m.ell((.027, -.485, 1.236), (.019, .020, .015), bone="Head", mir=1, k=.01, mat="bronze")
m.chain([(.022, -.478, 1.352), (.068, -.470, 1.372), (.12, -.425, 1.402), (.158, -.35, 1.42)], [.013, .018, .018, .010], bone="Head", mir=1, k=.008, mat="bronze")
m.ell((.075, -.448, 1.320), (.046, .050, .021), (0, 20, 0), op=-1, bone="Head", mir=1, k=.006, mat="dark"); m.chain([(.030, -.468, 1.298), (.075, -.462, 1.288), (.122, -.420, 1.312)], [.006, .009, .006], bone="Head", mir=1, k=.006, mat="bronze")
m.chain([(0, -.47, 1.170), (.030, -.46, 1.163), (.052, -.44, 1.138)], [.021, .019, .012], op=-1, bone="Head", mir=1, k=.005, mat="dark"); m.chain([(0, -.482, 1.197), (.036, -.470, 1.189), (.068, -.440, 1.150), (.066, -.425, 1.125)], [.010, .012, .010, .006], bone="Head", mir=1, k=.005, mat="bronze"); m.chain([(0, -.462, 1.138), (.034, -.452, 1.132)], [.011, .008], n=3, bone="Head", mir=1, k=.005, mat="bronze")
m.ell((0, -.440, 1.085), (.030, .026, .022), bone="Head", k=.012, mat="bronze")
# sung, vay thai duong
m.chain([(.080, -.385, 1.445), (.122, -.380, 1.500), (.122, -.372, 1.555), (.088, -.360, 1.605)], [.042, .031, .022, .003], bone="Head", mir=1, k=.012, mat="bronze", sq=(1, .75))
for P in ([(.135, -.35, 1.415), (.178, -.335, 1.435), (.212, -.315, 1.485)], [(.150, -.345, 1.360), (.200, -.325, 1.372), (.238, -.30, 1.412)], [(.150, -.345, 1.295), (.195, -.325, 1.296), (.228, -.305, 1.325)], [(.135, -.355, 1.235), (.175, -.34, 1.225), (.196, -.325, 1.245)]): m.chain(P, [.036, .026, .003], bone="Head", mir=1, k=.008, mat="bronze", sq=(1, .6))
m.chain([(.034 * math.sin(math.radians(a)), -.462, 1.438 + .034 * math.cos(math.radians(a))) for a in range(0, 361, 24)], [.0065] * 16, smooth=False, bone="Head", k=.003, mat="bronze"); m.ell((0, -.458, 1.438), (.021, .018, .021), bone="Head", k=.003, mat="bronze")
m.spiral((.098, -.437, 1.238), (.45, -1, -.1), .030, 1.5, .0055, 120, 1, bone="Head", mir=1, k=.002, mat="bronze", n=18); m.spiral((.108, -.395, 1.180), (.8, -1, -.3), .020, 1.3, .0045, 0, -1, bone="Head", mir=1, k=.002, mat="bronze", n=14); m.spiral((.084, -.432, 1.432), (.4, -1, .4), .023, 1.4, .0048, 30, 1, bone="Head", mir=1, k=.002, mat="bronze", n=16)
m.fine = True
for i in range(5): m.chain([(.030 + .012 * i, -.452 - .0 * i + .010 * i, 1.466 - .004 * i), (.034 + .013 * i, -.440 + .012 * i, 1.492 - .006 * i)], [.004, .003], n=2, bone="Head", mir=1, k=.002, op=-1, mat="bronze")
for i in range(4): m.chain([(.118 + .003 * i, -.405, 1.485 + i * .022), (.092, -.408, 1.492 + i * .022)], [.004, .004], n=2, bone="Head", mir=1, k=.002, op=-1, mat="bronze")
m.displace(lambda x, y, z: -.0012 * noise(x, y, z, 26, 3) - .0006 * noise(x, y, z, 60, 4))
def mbase(P, N, C, M, G):
    n = noise(P[:, 0], P[:, 1], P[:, 2], 22, 40) + .5 * noise(P[:, 0], P[:, 1], P[:, 2], 60, 41); cv = m.convex(P, 5); w = np.clip(.55 * n - .05 - 1.2 * cv, 0, .75)[:, None] * (M[:, :1] > .5); C[:] = C * (1 - w) + lin("#4E7F6C") * w
    q = np.hypot((np.abs(P[:, 0]) - .075) / .034, (P[:, 2] - 1.320) / .015); e = (q < 1.2) & (P[:, 1] < -.36) & (M[:, 0] < .5); G[e] = (lin("#2FC4D8") * np.clip(1.1 - q, 0, 1)[:, None])[e]
mhi, mlo = finish("MaTraoMask", m, 820, mats, mbase, None, SZ, .016, aodist=.08); bpy.data.objects.remove(mhi); mlo.name = "Mask"
# ---------------------------------------------------------------- 4 manh giap vo so
g = Sculpt((-.56, -.38, .80), (.56, .24, 1.48), .0050 if DRAFT else .0038)
def shell(c, a0, n, R):      # vo so quat: gan toa tu ban le, mep luon
    n = np.array(n, float); n /= np.linalg.norm(n); a0 = np.array(a0, float); a0 -= n * (a0 @ n); a0 /= np.linalg.norm(a0); a1 = np.cross(n, a0); c = np.array(c, float)
    for q in (1, -1):
        S = np.array([q, 1, 1]); C, U, V, N = c * S, a0 * S, a1 * S, n * S
        def f(X, Y, Z, C=C, U=U, V=V, N=N):
            x, y, z = X - C[0], Y - C[1], Z - C[2]; u, v, w = [(x * A[0] + y * A[1] + z * A[2]) for A in (U, V, N)]; uu = u + R * .92; th = np.arctan2(v, uu); rr = np.hypot(uu, v) / (1.9 * R); rib = np.cos(th * 15)
            edge = 1.0 + .045 * rib; a = np.sqrt((u / (R * edge)) ** 2 + (v / (R * 1.02 * edge)) ** 2 + (w / (R * .58)) ** 2); b = np.sqrt((u / R ** 2) ** 2 + (v / R ** 2) ** 2 + (w / (R * .58) ** 2) ** 2)
            ring = np.abs(((rr * 5.0) % 1) - .5); return (a * (a - 1) / np.maximum(b, 1e-4) - .0085 * rib * np.clip(rr * 1.5, 0, 1) + .0035 * ss(.12, 0, ring)).astype(F32)
        g._add(f, C - R * 1.2, C + R * 1.2, .004, "shell", "Root")
        H = C - U * R * .86 + N * R * .16; g.chain([H - V * R * .36, H + V * R * .36], [R * .15, R * .15], n=2, bone="Root", k=.006, mat="shell")
shell((.350, -.004, 1.185), (.55, -.05, -.83), (.80, -.12, .62), .132); shell((.122, -.168, 1.045), (.10, -.05, -1), (.34, -1, .12), .106)
g.displace(lambda x, y, z: -.003 * noise(x, y, z, 14, 3) + .003 * np.clip(1 - (cells(x, y, z, 9, 12)[1] - cells(x, y, z, 9, 12)[0]) / .08, 0, 1))
def gbase(P, N, C, M, G):
    n = noise(P[:, 0], P[:, 1], P[:, 2], 12, 22); w = np.clip(n * .8 + .1, 0, .6)[:, None]; C[:] = C * (1 - w) + lin("#3E6E66") * w
ghi, glo = finish("MaTraoGiap", g, 620, mats, gbase, None, 512, .022, aodist=.1, symmetric=False, voxel=.007); bpy.data.objects.remove(ghi)
bpy.ops.object.select_all(action='DESELECT'); glo.select_set(True); bpy.context.view_layer.objects.active = glo; bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.mesh.separate(type='LOOSE'); bpy.ops.object.mode_set(mode='OBJECT')
parts = sorted([o for o in bpy.context.selected_objects], key=lambda o: -len(o.data.polygons)); print("[GIAP]", [(len(o.data.polygons), [round(v, 2) for v in verts(o).mean(0)]) for o in parts])
for o in parts[4:]: bpy.data.objects.remove(o)
plates = []
for o in parts[:4]: c = verts(o).mean(0); o.name = "Giap_" + ("Vai" if abs(c[0]) > .2 else "Nguc") + ("_L" if c[0] > 0 else "_R"); plates.append(o)

BONES = mirror_bones([("Root", None, (0, 0, 0), (0, .15, 0)), ("Spine1", "Root", (0, .10, .70), (0, .10, .86)), ("Spine2", "Spine1", (0, .10, .86), (0, .06, 1.02)), ("Spine3", "Spine2", (0, .06, 1.02), (0, .0, 1.17)), ("Neck", "Spine3", (0, .0, 1.18), (0, -.16, 1.29)), ("Head", "Neck", (0, -.16, 1.29), (0, -.34, 1.42)),
    ("Shoulder*", "Spine3", (.07, .03, 1.17), (.25, .0, 1.15)), ("ArmUpper*", "Shoulder*", (.27, -.005, 1.14), (.425, .045, .87)), ("ArmLower*", "ArmUpper*", (.425, .045, .87), (.492, -.20, .60)), ("Hand*", "ArmLower*", (.492, -.20, .60), (.495, -.29, .50)), ("Claw*", "Hand*", (.495, -.29, .50), (.495, -.40, .34)),
    ("TailWater1", "Spine1", (0, .09, .68), (-.02, -.02, .42)), ("TailWater2", "TailWater1", (-.02, -.02, .42), (0, .02, .14)), ("TailWater3", "TailWater2", (0, .02, .14), (.13, .27, .09)), ("TailWater4", "TailWater3", (.13, .27, .09), (.20, .52, .28))])
arm = rig("Rig_MaTrao", BONES); names = [b[0] for b in BONES]; skin(lo, arm, s.weights(verts(lo), names, .03), names, smooth=3)
def tobone(o, b):
    o.parent = arm; o.parent_type = 'BONE'; o.parent_bone = b; bpy.context.view_layer.update(); o.matrix_world = Matrix()
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.object.origin_set(type='ORIGIN_GEOMETRY', center='BOUNDS')
tobone(mlo, "Head")
for o in plates: tobone(o, "Spine3" if "Nguc" in o.name else "ArmUpper" + ("." + o.name[-1]))
lo.name = "MaTrao"
m = lo.data.materials[0]; p = next(n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED'); p.inputs["Alpha"].default_value = .86
bpy.ops.wm.save_as_mainfile(filepath=HERE + "/MaTrao_model.blend")
studio((800, 900)); c = (0, .05, .8)
for o in plates: o.hide_render = True
shot(QA + "/wip_ma_front.png", c, (0, -1, .02), 1.95); shot(QA + "/wip_ma_side.png", c, (1, 0, .02), 1.95); shot(QA + "/wip_ma_34.png", c, (.75, -1, .2), 1.95)
for o in plates: o.hide_render = False
shot(QA + "/wip_ma_giap.png", c, (.6, -1, .2), 1.95)
