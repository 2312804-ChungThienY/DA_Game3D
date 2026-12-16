# Ret Da: dau 1,2 m + 8 dot + duoi kep. Tam than o z = 0; xuong nam tren truc +Y sau dau.
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from boss_lib import *
import pickle
DRAFT = "draft" in sys.argv
bpy.ops.wm.read_factory_settings(use_empty=True)
SZ = 1024 if DRAFT else 2048; H_ = .016 if DRAFT else .0095
mats = {"plate": (lin("#4B5437"), 0, .30), "plate2": (lin("#3F4731"), 0, .26), "belly": (lin("#8A5636"), 0, .32), "horn": (lin("#9C4E26"), 0, .45), "leg": (lin("#4C4A30"), 0, .35), "dark": (lin("#1B1511"), 0, .2), "eye": (lin("#FFB21E"), 0, .5), "tooth": (lin("#D9C49A"), 0, .4), "mouth": (lin("#3A160C"), 0, .3), "ant": (lin("#5B5A3C"), 0, .35)}
HOT, HOT2 = lin("#FF8A1C"), lin("#FFD56A")

# ------------------------------------------------------------------ DOT THAN (dai 1 m, y 0..1) va DUOI (dat xa o y 3..)
s = Sculpt((-1.22, -.18, -.95), (1.22, 4.62, .72), H_)
def segment(o, w=1.0):
    Y = lambda x, y, z: (x, y + o, z)
    s.chain([Y(0, -.14, -.02), Y(0, .5, -.04), Y(0, 1.12, -.02)], [.30, .35, .30], mat="belly", bone="Seg", k=.02, sq=(0, 1.12))
    for y in (.16, .50, .84): s.ell(Y(0, y, -.10), (.345, .155, .285), mat="belly", bone="Seg", k=.03)         # ba dot bung
    # giap lung: ba tam lop chong, mep sau nhon
    s.ell(Y(0, .46, .10), (.50, .62, .30), (9, 0, 0), mat="plate", bone="Seg", k=.03)
    s.box(Y(0, .62, .30), (.30, .42, .075), (13, 0, 0), rd=.05, mat="plate", bone="Seg", k=.06)
    s.chain([Y(0, .25, .36), Y(0, .78, .47), Y(0, 1.16, .56)], [.17, .13, .012], mat="plate", bone="Seg", k=.05, sq=(2, .62))
    s.chain([Y(.20, .42, .30), Y(.30, .82, .38), Y(.36, 1.12, .40)], [.13, .11, .012], mat="plate", bone="Seg", mir=1, k=.035, sq=(2, .62))
    s.chain([Y(.36, .22, .12), Y(.50, .62, .14), Y(.66, 1.00, .13)], [.15, .13, .012], mat="plate2", bone="Seg", mir=1, k=.03, sq=(2, .7))
    s.chain([Y(.42, .10, -.03), Y(.54, .34, -.06), Y(.70, .56, -.10)], [.11, .09, .010], mat="plate2", bone="Seg", mir=1, k=.025)
    # chan
    s.ell(Y(.36, .48, -.17), (.13, .13, .115), mat="horn", bone="LegU*", mir=1, k=.012)
    s.chain([Y(.40, .48, -.16), Y(.60, .47, -.03), Y(.80, .48, .00)], [.085, .098, .075], mat="leg", bone="LegU*", mir=1, k=.012)
    s.ell(Y(.82, .48, -.01), (.085, .085, .085), mat="horn", bone="LegL*", mir=1, k=.008)
    s.chain([Y(.83, .48, -.02), Y(.97, .49, -.22), Y(1.01, .50, -.46), Y(.97, .50, -.80)], [.075, .080, .055, .008], mat="leg", bone="LegL*", mir=1, k=.01)
    s.chain([Y(.94, .46, -.12), Y(1.07, .46, -.18)], [.035, .006], n=3, mat="horn", bone="LegL*", mir=1, k=.004)
segment(0)
T0 = 2.4
def Yt(x, y, z): return (x, y + T0, z)
s.chain([Yt(0, -.14, -.02), Yt(0, .40, -.03), Yt(0, .95, .0)], [.31, .28, .17], mat="belly", bone="Tail", k=.02, sq=(0, 1.1))
s.ell(Yt(0, .42, .10), (.42, .62, .24), (6, 0, 0), mat="plate", bone="Tail", k=.03)
s.chain([Yt(0, .1, .30), Yt(0, .62, .36), Yt(0, 1.02, .40)], [.16, .12, .012], mat="plate", bone="Tail", k=.05, sq=(2, .62))
for y0, x0, l in ((.12, .34, .42), (.50, .27, .40), (.82, .18, .34)): s.chain([Yt(x0, y0, .06), Yt(x0 + .14, y0 + l * .55, .07), Yt(x0 + .24, y0 + l, .09)], [.11, .08, .010], mat="plate2", bone="Tail", mir=1, k=.02, sq=(2, .7))
s.ell(Yt(.11, 1.00, .03), (.12, .13, .11), mat="horn", bone="Pin*", mir=1, k=.02)
s.chain([Yt(.12, 1.0, .03), Yt(.34, 1.26, .06), Yt(.40, 1.62, .10), Yt(.20, 2.02, .16)], [.10, .115, .085, .006], mat="horn", bone="Pin*", mir=1, k=.012)
s.chain([Yt(.36, 1.36, .07), Yt(.24, 1.46, .09)], [.045, .006], n=3, mat="horn", bone="Pin*", mir=1, k=.01)
def disp(x, y, z):
    c1, c2, v = cells(x, y, z, 3.1, 31); up = z > .0
    crack = np.clip(1 - (c2 - c1) / .05, 0, 1) * (noise(x, y, z, 2.1, 8) > .05) * up
    f1, f2, _ = cells(x * 1.6, y * .8, z * 1.6, 5.5, 12); chip = np.clip(f1 * 1.2 - .35, 0, 1) * up      # mat da deo
    groove = np.abs(noise(x * 2.6, y * .55, z * 2.6, 9, 61)) ; return .013 * crack + .012 * chip - .005 * noise(x, y, z, 7, 3) - .0035 * noise(x, y, z, 19, 4) + .006 * np.clip(.18 - groove, 0, 1) / .18 * up
s.displace(disp)
def glow_paint(P, N, C, M, G):
    """nham vach V nong chay duoi bung; khe giua tam giap; van ri xanh tren giap"""
    y = P[:, 1]; loc = np.where(y < 1.5, y, y - T0); ax = np.abs(P[:, 0])
    bel = (P[:, 2] < .04) & (ax < .40) & (N[:, 2] < .45) & (C[:, 0] > C[:, 1] * 1.35) & (M[:, 1] < .4)
    d = np.full(len(P), 9.)
    for c0 in (.0, .333, .666, 1.0): d = np.minimum(d, np.abs(loc - c0 - .02 + ax * .50 - .10))
    d = d + .010 * noise(P[:, 0], P[:, 1], P[:, 2], 17, 6); v = np.clip(1.35 - d / .030, 0, 1) * bel; w = np.clip(1.5 - d / .012, 0, 1) * bel
    G += v[:, None] * HOT * .95 + w[:, None] * HOT2 * .5; C[v > .2] = C[v > .2] * .6 + HOT * .4
    c1, c2, _ = cells(P[:, 0], P[:, 1], P[:, 2], 3.1, 31); k = np.clip(1 - (c2 - c1) / .035, 0, 1) * (noise(P[:, 0], P[:, 1], P[:, 2], 2.1, 8) > .22) * (P[:, 2] > .05) * (C[:, 1] > C[:, 0] * .95)
    C += (k * .5)[:, None] * lin("#9DA83A")                       # van xanh vang tren giap
    e = (C[:, 1] > C[:, 0] * .98); r = np.clip(noise(P[:, 0], P[:, 1], P[:, 2], 3.2, 40) * 1.5, 0, .5)[:, None]; C[e] = (C * (1 - r) + lin("#6F7268") * r)[e]
    h = (C[:, 0] > C[:, 1] * 2.2) & (G.max(1) < .05); C[h] *= (.75 + .5 * ss(-.2, .5, noise(P[:, 0], P[:, 1], P[:, 2], 5, 9)))[h][:, None]
hb, lb = finish("RetDa_Than", s, 1650 + 1650, mats, glow_paint, None, SZ, .055, aodist=.4)
names = ["Seg", "Tail", "LegU.L", "LegU.R", "LegL.L", "LegL.R", "Pin.L", "Pin.R"]; W = s.weights(verts(lb), names, .02); groups(lb, W, names); V = verts(lb)
def part(keep, name):
    ob = lb.copy(); ob.data = lb.data.copy(); ob.name = name; bpy.context.scene.collection.objects.link(ob); bm = bmesh.new(); bm.from_mesh(ob.data); bmesh.ops.delete(bm, geom=[v for v in bm.verts if not keep(v.co.y)], context='VERTS'); bm.to_mesh(ob.data); bm.free(); return ob
seg, tail = part(lambda y: y < 1.6, "seg"), part(lambda y: y >= 1.6, "tail")
SC = [.82, .90, .97, 1.0, 1.0, .96, .90, .82]; y = .10; POS = []
obs = []
for i, k in enumerate(SC):
    obs.append(instance(seg, f"b{i}", k, (0, y, 0), lambda n, i=i: f"Seg{i + 1}" if n == "Seg" else n.replace("Leg", f"Leg{i + 1}") if n.startswith("Leg") else n)); POS.append((y, k)); y += k * .98
YT, KT = y, .78; obs.append(instance(tail, "bt", KT, (0, YT - T0 * KT, 0), lambda n: n))
for o in obs:                                    # bo nhom rong
    for g in [g for g in o.vertex_groups if g.name in ("Seg",) or (o.name == "bt" and g.name.startswith("Leg")) or (o.name != "bt" and g.name in ("Tail", "Pin.L", "Pin.R"))]: o.vertex_groups.remove(g)
body = join(obs, "RetDa_Body")
for o in (seg, tail, lb, hb): bpy.data.objects.remove(o)

# ------------------------------------------------------------------ DAU (y tu .25 toi -1.35)
s = Sculpt((-.86, -1.52, -.66), (.86, 1.02, 1.08), H_ * .85)
s.chain([(0, .30, -.02), (0, -.10, .0), (0, -.45, .02)], [.28, .34, .34], mat="belly", bone="Head", k=.03, sq=(0, 1.1))
s.ell((0, -.42, .12), (.46, .58, .30), (8, 0, 0), mat="plate", bone="Head", k=.04)
s.ell((0, -.82, .04), (.30, .36, .21), (14, 0, 0), mat="plate", bone="Head", k=.06)
s.box((0, -.62, .33), (.20, .40, .05), (17, 0, 0), rd=.04, mat="plate", bone="Head", k=.06)
s.chain([(0, -1.02, .16), (0, -.60, .42), (0, -.18, .50), (0, .22, .60)], [.05, .10, .12, .012], mat="plate", bone="Head", k=.05, sq=(0, .8))           # song giua
s.chain([(.22, -.50, .34), (.32, -.12, .42), (.38, .24, .46)], [.12, .12, .012], mat="plate", bone="Head", mir=1, k=.03, sq=(2, .65))                       # vay sau gay
s.chain([(.36, -.55, .10), (.52, -.18, .12), (.62, .20, .12)], [.15, .14, .012], mat="plate2", bone="Head", mir=1, k=.03, sq=(2, .7))
s.chain([(.34, -.66, -.04), (.50, -.40, -.08), (.60, -.10, -.12)], [.12, .10, .012], mat="plate2", bone="Head", mir=1, k=.025)
s.chain([(.07, -1.06, .13), (.20, -.95, .25), (.34, -.74, .31), (.44, -.50, .30)], [.045, .075, .085, .03], mat="plate2", bone="Head", mir=1, k=.02)        # go may
s.ell((.275, -.885, .135), (.105, .115, .075), (0, 20, 25), op=-1, mat="dark", bone="Head", mir=1, k=.015)
s.ell((.262, -.875, .135), (.085, .10, .060), (0, 20, 25), mat="eye", glow=1, bone="Head", mir=1, k=.002)
# mom: khoang mieng + rang nanh
s.ell((0, -1.00, -.17), (.20, .26, .115), op=-1, mat="mouth", bone="Head", k=.02)
s.ell((0, -.82, -.16), (.15, .12, .08), mat="eye", glow=.8, bone="Head", k=.002)
for x, yy, l, r in ((.05, -1.13, .19, .040), (.135, -1.08, .27, .050), (.205, -.98, .17, .038)): s.chain([(x, yy, -.06), (x * .98, yy - .035, -.06 - l * .6), (x * .9, yy - .005, -.06 - l)], [r, r * .8, .003], mat="tooth", bone="Head", mir=1, k=.004)
s.fine = False
s.ell((0, -.74, -.30), (.235, .34, .075), (-6, 0, 0), mat="belly", bone="Jaw", k=.02)
s.chain([(.20, -.56, -.28), (.21, -.84, -.30), (.12, -1.06, -.29), (0, -1.12, -.285)], [.06, .06, .05, .045], mat="plate2", bone="Jaw", mir=1, k=.012)
for x, yy, l in ((.07, -1.07, .13), (.15, -.98, .16)): s.chain([(x, yy, -.27), (x, yy - .02, -.27 + l)], [.038, .003], n=3, mat="tooth", bone="Jaw", mir=1, k=.003)
s.fine = False
# ham kep cam lon
s.ell((.33, -.82, -.14), (.13, .14, .125), mat="horn", bone="Mand*", mir=1, k=.02)
s.chain([(.34, -.84, -.15), (.56, -1.04, -.17), (.58, -1.30, -.24), (.40, -1.46, -.33), (.20, -1.44, -.40)], [.115, .125, .098, .062, .006], mat="horn", bone="Mand*", mir=1, k=.012)
s.chain([(.52, -1.22, -.21), (.40, -1.27, -.24)], [.05, .006], n=3, mat="horn", bone="Mand*", mir=1, k=.01)
# sung / rau cong vut ra sau
s.chain([(.15, -.80, .28), (.22, -.82, .50), (.31, -.62, .74), (.38, -.22, .88), (.40, .24, .82), (.40, .62, .64)], [.060, .052, .042, .032, .022, .004], mat="ant", bone="Ant*", mir=1, k=.015, n=26)
s.displace(disp)
def head_paint(P, N, C, M, G):
    e = G.max(1) > .7; G[e] = HOT * .9 + HOT2 * .5; m = (G.max(1) > .4) & ~e; G[m] = HOT * 1.0
    ax = np.abs(P[:, 0]); bel = (P[:, 2] < .05) & (P[:, 1] > -.45) & (ax < .42) & (C[:, 0] > C[:, 1] * 1.35); d = np.full(len(P), 9.)
    for c0 in (-.30, .0, .30): d = np.minimum(d, np.abs(P[:, 1] - c0 - .02 + ax * .5 - .10))
    v = np.clip(1.35 - d / .030, 0, 1) * bel; G += v[:, None] * HOT * .95 + (np.clip(1.5 - d / .012, 0, 1) * bel)[:, None] * HOT2 * .5
    c1, c2, _ = cells(P[:, 0], P[:, 1], P[:, 2], 3.1, 31); gr = (C[:, 1] > C[:, 0] * .95) & ~e; k = np.clip(1 - (c2 - c1) / .035, 0, 1) * (noise(P[:, 0], P[:, 1], P[:, 2], 2.1, 8) > .15) * gr * (P[:, 2] > .05); C += (k * .5)[:, None] * lin("#9DA83A")
    t = C[:, 0] > C[:, 1] * 2.2; q = ss(-1.2, -1.46, P[:, 1])[:, None] * .5; C[t] = (C * (1 - q) + lin("#4A1D10") * q)[t]
hh, lh = finish("RetDa_Dau", s, 6000, mats, head_paint, None, SZ, .042, aodist=.35); lh.name = lh.data.name = "RetDa_Head"
hn = ["Head", "Jaw", "Mand.L", "Mand.R", "Ant.L", "Ant.R"]; groups(lh, s.weights(verts(lh), hn, .018), hn); bpy.data.objects.remove(hh)

B = [("Root", None, (0, 0, 0), (0, .2, 0)), ("Head", "Root", (0, 0, 0), (0, -.5, 0)), ("Jaw", "Head", (0, -.45, -.22), (0, -.9, -.28)), ("Mand*", "Head", (.31, -.78, -.14), (.5, -1.1, -.2)), ("Ant*", "Head", (.15, -.78, .26), (.30, -.6, .7))]
for i, (y0, k) in enumerate(POS):
    n = i + 1; B.append((f"Seg{n}", "Root", (0, y0, 0), (0, y0 + .5 * k, 0))); f = lambda a: (a[0] * k, y0 + a[1] * k, a[2] * k)
    B += [(f"Leg{n}U*", f"Seg{n}", f((.36, .48, -.17)), f((.82, .48, -.01))), (f"Leg{n}L*", f"Leg{n}U*", f((.82, .48, -.01)), f((.97, .5, -.78)))]
B += [("Tail", "Root", (0, YT, 0), (0, YT + .6, 0)), ("Pin*", "Tail", (.11 * KT, YT + 1.0 * KT, .03 * KT), (.34 * KT, YT + 1.5 * KT, .08 * KT))]
BN = mirror_bones(B); arm = rig("Rig_RetDa", BN); attach(body, arm); attach(lh, arm)
pickle.dump(dict(pos=POS, tail=YT, kt=KT), open(HERE + "/retda.pkl", "wb"))
print("[TRIS]", len(body.data.polygons), len(lh.data.polygons), "L", YT + 2 * KT, [g.name for g in body.vertex_groups][:8])
for im in bpy.data.images: im.filepath = im.filepath
bpy.ops.wm.save_as_mainfile(filepath=HERE + "/RetDa_model.blend")
studio((1100, 700), 24, .6, 3.6)
shot(QA + "/wip_retda_34.png", (0, -.2, .1), (.8, -1, .45), 2.8); shot(QA + "/wip_retda_side.png", (0, 3.6, 0), (1, 0, .12), 12); shot(QA + "/wip_retda_under.png", (0, 1.2, 0), (.5, -.4, -1), 5); shot(QA + "/wip_retda_top.png", (0, 2.0, 0), (.5, -.5, 1), 6)
