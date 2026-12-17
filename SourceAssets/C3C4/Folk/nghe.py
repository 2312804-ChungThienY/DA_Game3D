import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from enemy_lib import *
DRAFT = "draft" in sys.argv
bpy.ops.wm.read_factory_settings(use_empty=True)
s = Sculpt((-.40, -.80, -.02), (.40, .82, 1.2), .008 if DRAFT else .0048)
B = "both"
# --- than
s.chain([(0, -.24, .50), (0, .04, .50), (0, .31, .525)], [.225, .185, .185], bone=["Spine2", "Spine1", "Pelvis"], k=.03, sq=(0, 1.06))
s.ell((0, -.27, .43), (.185, .17, .19), bone="Spine2", k=.06)
s.ell((0, -.10, .60), (.15, .22, .12), bone="Spine2", k=.06)
s.chain([(0, -.22, .58), (0, -.34, .76)], [.205, .19], bone="Neck", k=.05)
# xuong suon khac nong
s.fine = True
for i in range(4): s.chain([(.15, -.02 + i * .055, .60), (.21, .0 + i * .055, .50), (.16, -.01 + i * .055, .38)], [.006, .011, .006], mir=1, op=-1, mat=None, k=.02)
s.fine = False
# --- dau
s.ell((0, -.39, .88), (.195, .19, .165), bone="Head", k=.05)
s.ell((.125, -.47, .76), (.075, .075, .07), bone="Head", mir=1, k=.04)
s.ell((0, -.56, .805), (.125, .115, .062), bone="Head", k=.04)
s.ell((0, -.645, .842), (.055, .045, .042), bone="Head", k=.02); s.ell((.048, -.645, .828), (.034, .034, .027), bone="Head", mir=1, k=.012)
s.fine = True; s.ell((.03, -.678, .822), (.014, .02, .011), op=-1, mat="dark", mir=1, bone="Head", k=.006)
s.fine = False; s.chain([(0, -.50, .90), (0, -.60, .875)], [.045, .035], bone="Head", k=.03)
s.ell((0, -.49, .985), (.085, .06, .055), bone="Head", k=.03)
# ham duoi
s.ell((0, -.50, .655), (.125, .145, .045), (-10, 0, 0), bone="Jaw", k=.02)
s.ell((0, -.60, .645), (.07, .05, .05), bone="Jaw", k=.03)
s.ell((0, -.585, .725), (.118, .15, .052), (-4, 0, 0), op=-1, mat="mouth", bone="Head", k=.012)
s.ell((0, -.54, .69), (.062, .10, .02), (-8, 0, 0), mat="tongue", bone="Jaw", k=.004)
s.chain([(0, -.672, .782), (.07, -.655, .772), (.125, -.585, .765), (.155, -.50, .735), (.16, -.455, .70)], [.02, .024, .024, .022, .018], bone="Head", mir=1, k=.008)
s.chain([(0, -.655, .672), (.07, -.635, .672), (.115, -.56, .68), (.145, -.475, .695)], [.02, .021, .02, .016], bone="Jaw", mir=1, k=.008)
for x, r, l in ((.082, .02, .075), (.05, .012, .026), (.018, .013, .026)): s.fine = x < .07; s.chain([(x, -.655 + x * .35, .772), (x * 1.03, -.662 + x * .35, .772 - l)], [r, .003], n=3, mat="tooth", bone="Head", mir=1, k=.002)
for x, r, l in ((.10, .019, .068), (.066, .012, .024), (.034, .012, .022), (0.0, .012, .02)): s.fine = x < .07; s.chain([(x, -.64 + x * .5, .68), (x * 1.04, -.645 + x * .5, .68 + l)], [r, .003], n=3, mat="tooth", bone="Jaw", mir=x > 0, k=.002)
s.fine = True
for y in (-.555, -.515): s.ell((.118, y, .752), (.012, .016, .022), mat="tooth", bone="Head", mir=1, k=.002)
s.fine = False
# mat, may
s.ell((.112, -.538, .888), (.062, .04, .04), (0, 14, 0), op=-1, mat="dark", mir=1, bone="Head", k=.008)
s.ell((.112, -.532, .886), (.052, .036, .030), (0, 16, 0), mat="eye", glow=1, mir=1, bone="Head", k=.001)
s.chain([(.030, -.628, .905), (.07, -.608, .925), (.125, -.575, .955), (.175, -.51, .965)], [.022, .031, .030, .02], bone="Head", mir=1, k=.008)
s.chain([(.055, -.60, .850), (.11, -.578, .842), (.165, -.515, .858)], [.010, .016, .010], bone="Head", mir=1, k=.006)
s.curl((.155, -.515, .985), (.6, -.7, .4), .038, 1, 200, mir=1); s.curl((.075, -.565, .975), (.2, -.9, .45), .036, -1, 20, mir=1)
s.curl((.165, -.515, .80), (.75, -.65, 0), .034, -1, 90, mir=1)
# tai sung cong
s.chain([(.165, -.36, .95), (.215, -.345, 1.01), (.252, -.325, 1.06), (.262, -.30, 1.115)], [.066, .060, .038, .004], bone="Head", mir=1, k=.012, sq=(1, .62))
s.chain([(.19, -.40, .965), (.228, -.385, 1.02), (.252, -.362, 1.068)], [.030, .030, .008], op=-1, mat="darkstone", bone="Head", mir=1, k=.008, sq=(1, .8))
# bom xoan oc
s.ell((0, -.27, .81), (.245, .20, .245), bone="Head", k=.03)
mc, mr = np.array([0, -.275, .805]), np.array([.262, .215, .262]); f = np.array([0, -1, .06]); R0 = random.Random(4)
for ph, n, R, lim in ((62, 7, .066, 150), (90, 7, .076, 156), (118, 6, .076, 160), (146, 3, .076, 150)):
    for i in range(n):
        th = math.radians((i + (.55 if ph in (90, 146) else .05)) * lim / (n - .4)); p = math.radians(ph); d = math.cos(p) * f + math.sin(p) * np.array([math.sin(th), 0, math.cos(th)]); c = mc + d * mr
        if ph == 62 and i in (1, 2): continue        # cho cua tai
        if c[2] < .575: continue
        s.curl(c, d, R * R0.uniform(.92, 1.08), 1 if (i + ph) % 2 else -1, R0.uniform(0, 360), bone="Head", mir=d[0] > .06)
s.curl((.0, -.475, 1.035), (0, -.75, .7), .050, 1, 40); s.curl((.085, -.455, 1.03), (.3, -.7, .7), .048, -1, 80, mir=1)
# rau cam
s.curl((0, -.615, .600), (0, -.85, -.5), .040, 1, 30, bone="Jaw"); s.curl((.07, -.575, .598), (.4, -.8, -.4), .038, -1, 0, bone="Jaw", mir=1); s.curl((.13, -.50, .615), (.75, -.55, -.35), .038, 1, 0, bone="Jaw", mir=1)
# vong co + chuong
def ring(a, rx=.242, ry=.215, lift=0): t = math.radians(a); return (rx * math.sin(t), -.315 - ry * math.cos(t), .545 - .075 * math.cos(t) + lift)
for lo, r in ((.0, .030), (.034, .013), (-.034, .013)): s.chain([ring(a, .246 if lo == 0 else .25, .225 if lo == 0 else .229, lo) for a in range(0, 361, 15)], [r] * 25, smooth=False, mat="bronze", bone="Neck", k=.002)
s.chain([(0, -.562, .462), (0, -.578, .44), (0, -.565, .42)], [.012, .013, .012], mat="bronze", bone="Bell", k=.002)
s.ell((0, -.565, .365), (.066, .066, .062), mat="bronze", bone="Bell", k=.004)
s.fine = True; s.chain([(.07 * math.sin(math.radians(a)), -.565 - .07 * math.cos(math.radians(a)), .372) for a in range(0, 361, 30)], [.008] * 13, smooth=False, mat="bronze", bone="Bell", k=.002)
s.chain([(0, -.64, .345), (0, -.63, .318)], [.012, .006], op=-1, n=3, mat="dark", bone="Bell", k=.003)
s.fine = False
# --- vai, dui
s.ell((.165, -.23, .46), (.105, .15, .19), bone="FUpper*", mir=1, k=.04)
s.ell((.232, -.165, .490), (.050, .112, .112), bone="FUpper*", mir=1, k=.010)
s.spiral((.269, -.165, .490), (1, -.06, .04), .098, 1.7, .026, 250, -1, dome=.018, bone="FUpper*", mir=1, k=.01)
s.chain([(.262, -.19, .615), (.268, -.10, .615), (.262, -.035, .66), (.24, .01, .75)], [.035, .052, .042, .003], bone="FUpper*", mir=1, k=.01, sq=(0, .6))
s.chain([(.262, -.13, .50), (.262, -.07, .51), (.25, -.015, .565)], [.028, .03, .003], bone="FUpper*", mir=1, k=.01, sq=(0, .6))
s.chain([(.18, -.20, .42), (.205, -.205, .28), (.21, -.275, .16), (.21, -.315, .075)], [.115, .086, .078, .076], bone=["FUpper*", "FLower*", "FLower*"], mir=1, k=.03)
s.ell((.165, .30, .50), (.115, .165, .19), (-12, 0, 0), bone="HUpper*", mir=1, k=.04)
s.ell((.240, .33, .55), (.045, .098, .098), bone="HUpper*", mir=1, k=.014)
s.spiral((.270, .33, .55), (1, .06, .05), .080, 1.7, .022, 60, 1, dome=.014, bone="HUpper*", mir=1, k=.01)
s.chain([(.18, .27, .44), (.20, .255, .33), (.205, .37, .235)], [.125, .09, .068], bone=["HUpper*", "HLower*"], mir=1, k=.03)
s.chain([(.205, .37, .235), (.21, .405, .14), (.21, .39, .06)], [.068, .062, .064], bone=["HLower*", "HPaw*"], mir=1, k=.03)
# ban chan
for y, b in ((-.385, "FPaw*"), (.325, "HPaw*")):
    s.ell((.21, y + .035, .058), (.098, .12, .058), bone=b, mir=1, k=.03)
    for j, x in enumerate((-.074, -.026, .026, .074)):
        yy = y - .075 + abs(x) * .45
        s.ell((.21 + x, yy, .045), (.031, .05, .045), (12, 0, 0), bone=b, mir=1, k=.007); s.chain([(.21 + x * 1.04, yy - .034, .052), (.21 + x * 1.07, yy - .07, .038), (.21 + x * 1.08, yy - .085, .006)], [.015, .013, .003], mat="claw", bone=b, mir=1, k=.002)
# lua sau chan
for bone, o, g in (("FLower*", (.262, -.185, .0), 1), ("HLower*", (.25, .435, .03), 1)):
    x, y, z = o
    s.chain([(x, y, z + .13), (x + .012, y + .055, z + .20), (x + .006, y + .075, z + .29), (x - .01, y + .115, z + .385)], [.018, .036, .028, .003], bone=bone, mir=1, k=.01, sq=(0, .6))
    s.chain([(x, y + .02, z + .12), (x + .006, y + .09, z + .16), (x, y + .115, z + .235)], [.016, .026, .003], bone=bone, mir=1, k=.008, sq=(0, .6))
    s.ell((x + .006, y + .018, z + .205), (.022, .048, .048), bone=bone, mir=1, k=.01); s.spiral((x + .022, y + .018, z + .205), (1, 0, 0), .036, 1.4, .012, 180, 1, dome=.01, bone=bone, mir=1, k=.005, n=16)
# duoi lua
T = ["Tail1", "Tail2", "Tail3"]
s.chain([(0, .43, .585), (0, .53, .575), (0, .625, .64), (0, .645, .74), (0, .59, .80)], [.06, .052, .055, .062, .06], bone=T, k=.03)
s.chain([(0, .60, .76), (0, .53, .85), (0, .515, .94), (0, .575, 1.03), (0, .60, 1.10)], [.075, .078, .055, .028, .003], bone="Tail3", k=.02, sq=(0, .8))
s.chain([(0, .62, .77), (0, .665, .85), (0, .665, .93), (0, .70, 1.0)], [.05, .045, .028, .003], bone="Tail3", k=.012, sq=(0, .8))
s.chain([(0, .56, .79), (0, .475, .83), (0, .45, .90), (0, .47, .97)], [.045, .042, .028, .003], bone="Tail3", k=.012, sq=(0, .8))
s.spiral((.052, .61, .765), (1, 0, 0), .062, 1.6, .016, 100, 1, dome=.01, bone="Tail3", mir=1, k=.006)
s.spiral((.045, .51, .875), (1, 0, 0), .040, 1.3, .011, 0, -1, dome=.006, bone="Tail3", mir=1, k=.005, n=16)
s.fine = True
for a, b, c in (((.052, .55, .88), (.045, .535, .96), (.02, .58, 1.05)), ((.05, .59, .85), (.045, .575, .93), (.02, .60, 1.02))): s.chain([a, b, c], [.007, .008, .003], op=-1, mat=None, bone="Tail3", mir=1, k=.006)

def disp(x, y, z):
    c1, c2, v = cells(x, y, z, 6.5, 31); crack = np.clip(1 - (c2 - c1) / .045, 0, 1) * (noise(x, y, z, 3.1, 8) > .12)
    return .0035 * crack - .0030 * noise(x, y, z, 11, 3) - .0016 * noise(x, y, z, 30, 4)
s.displace(disp)
mats = {"stone": (lin("#6E7068"), 0, .16), "darkstone": (lin("#4A4C47"), 0, .12), "dark": (lin("#1C1B19"), 0, .1), "mouth": (lin("#2A1F1A"), 0, .25), "tongue": (lin("#5B463C"), 0, .3), "tooth": (lin("#B9B4A0"), 0, .35), "claw": (lin("#5A5B55"), 0, .4),
        "bronze": (lin("#A38346"), .75, .5), "eye": (lin("#F59E0B"), 0, .5)}
def base(P, N, C, M, G):
    e = G.max(1) > .5; q = np.hypot((np.abs(P[:, 0]) - .112) / .045, (P[:, 2] - .887) / .028); v = np.clip(1.25 - q * .85, .12, 1)[:, None]; G[e] = (lin("#F59E0B") * (1 - v) * .9 + lin("#FFD75A") * v)[e]
    b = M[:, 0] > .5; n = noise(P[:, 0], P[:, 1], P[:, 2], 14, 40); w = np.clip(n * 1.6 - .35, 0, .6)[:, None]; C[b] = (C * (1 - w) + lin("#4F7A62") * w)[b]
    # hoi van tren vong co
    t = np.degrees(np.arctan2(P[:, 0] / .246, -(P[:, 1] + .315) / .225)); zc = .545 - .075 * np.cos(np.radians(t)); h = (P[:, 2] - zc) / .022; u = (t / 11.0) % 1 * 2 - 1; ring = b & (np.abs(h) < 1.05) & (P[:, 2] > .42)
    sq = np.maximum(np.abs(u) / .85, np.abs(h)); key = ((sq > .78) & (sq < 1.0)) | ((np.abs(h) < .22) & (u > -.15) & (u < .8)) | ((np.abs(u + .1) < .16) & (h < .22) & (h > -.45)); C[ring & key] *= .28
def moss(P, N, cv):
    n = noise(P[:, 0], P[:, 1], P[:, 2], 4.6, 77) + .5 * noise(P[:, 0], P[:, 1], P[:, 2], 15, 78); up = N[:, 2]
    back = ss(.35, .8, up) * ss(.06, .16, P[:, 1] + .12) * ss(.45, .62, P[:, 2]); leg = ss(.1, -.2, P[:, 2] - .42) * .62
    return ss(.14, .30, n - .52 + .50 * back + .26 * np.clip(up, 0, 1) + .24 * leg) * (np.abs(P[:, 1] + .56) > .16)
hi, lo = finish("NgheDa", s, 4100, mats, base, moss, 512 if DRAFT else 1024, .034)
import pickle
BONES = mirror_bones([("Root", None, (0, 0, 0), (0, .15, 0)), ("Pelvis", "Root", (0, .32, .53), (0, .18, .53)), ("Spine1", "Pelvis", (0, .16, .53), (0, -.02, .53)), ("Spine2", "Spine1", (0, -.03, .54), (0, -.22, .58)), ("Neck", "Spine2", (0, -.20, .60), (0, -.31, .74)), ("Head", "Neck", (0, -.31, .76), (0, -.55, .88)), ("Jaw", "Head", (0, -.41, .70), (0, -.62, .645)), ("Bell", "Neck", (0, -.55, .465), (0, -.565, .33)),
    ("FUpper*", "Spine2", (.175, -.20, .50), (.205, -.17, .29)), ("FLower*", "FUpper*", (.205, -.17, .29), (.21, -.30, .095)), ("FPaw*", "FLower*", (.21, -.30, .095), (.21, -.45, .04)),
    ("HUpper*", "Pelvis", (.17, .30, .52), (.20, .235, .33)), ("HLower*", "HUpper*", (.20, .235, .33), (.21, .40, .17)), ("HPaw*", "HLower*", (.21, .40, .17), (.21, .27, .04)),
    ("Tail1", "Pelvis", (0, .42, .585), (0, .54, .58)), ("Tail2", "Tail1", (0, .54, .58), (0, .645, .68)), ("Tail3", "Tail2", (0, .645, .68), (0, .56, .90))])
arm = rig("Rig_NgheDa", BONES); names = [b[0] for b in BONES]; W = skin(lo, arm, s.weights(verts(lo), names), names)
relief(hi, "relief_nghe.npz"); bpy.data.objects.remove(hi); bpy.ops.wm.save_as_mainfile(filepath=HERE + "/Nghe_model.blend")
studio((900, 800)); c = (0, 0, .56)
shot(QA + "/wip_nghe_front.png", c, (0, -1, .02), 1.5); shot(QA + "/wip_nghe_side.png", c, (1, 0, .02), 1.75); shot(QA + "/wip_nghe_34.png", c, (.75, -1, .35), 1.7)
