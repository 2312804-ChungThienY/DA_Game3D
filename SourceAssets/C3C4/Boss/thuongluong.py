# Thuong Luong: dau 1,4 m + 10 dot lien da, vay lung co mang, vay ma, chan vay giua than, vay duoi lon.
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from boss_lib import *
import pickle
DRAFT = "draft" in sys.argv
bpy.ops.wm.read_factory_settings(use_empty=True)
SZ = 1024 if DRAFT else 2048; HB = .026 if DRAFT else .0155; HH = .016 if DRAFT else .0095
TEAL, TEAL2, SIDE, CREAM = lin("#2B5F55"), lin("#468F7C"), lin("#6E472E"), lin("#B39A70"); WEB, WEB2 = lin("#B9805A"), lin("#7C4A34")
mats = {"skin": (TEAL, 0, .52), "belly": (CREAM, 0, .42), "web": (WEB, 0, .38), "ray": (lin("#4A3227"), 0, .45), "horn": (lin("#8B7350"), 0, .42), "dark": (lin("#120F18"), 0, .4), "eye": (lin("#B45CFF"), 0, .6), "tooth": (lin("#E6DCC0"), 0, .5), "mouth": (lin("#5A2340"), 0, .55), "gill": (lin("#6A3B7E"), 0, .5), "tongue": (lin("#8A3A52"), 0, .55)}
VIO, VIO2 = lin("#A546FF"), lin("#E3B6FF")
# 10 dot: chieu dai giam dan
LEN = [1.16, 1.20, 1.22, 1.22, 1.20, 1.14, 1.06, .98, .90, .82]; Y0 = .12; ys = [Y0]
for l in LEN: ys.append(ys[-1] + l)
YE = ys[-1]; RAD = lambda y: np.interp(y, [-.3, .12, 1.4, 3.6, 6.0, 8.0, 9.6, YE, YE + .4], [.34, .37, .45, .53, .50, .39, .26, .15, .10])

# ------------------------------------------------------------------ THAN
s = Sculpt((-1.35, -.35, -.95), (1.35, YE + 2.5, 1.45), HB)
yy = np.linspace(-.25, YE + .35, 40); SEG = [f"Seg{i + 1}" for i in range(10)]
s.chain([(0, y, 0) for y in yy], [RAD(y) for y in yy], mat="skin", bone="Seg1", k=.02, smooth=False, sq=(2, 1.12))
def vane(pts, tip, th, mat="web", k=.03, mir=0, bone="Seg1"):      # mang mong giua hai gan
    s.chain(pts, th, mat=mat, bone=bone, k=k, mir=mir)
# vay lung: gan xuong cong ra sau + mang lien mep rang cua
R = []
for i, y in enumerate(np.arange(.10, YE - .35, .44)):
    u = y / YE; h = np.interp(u, [0, .12, .45, .8, 1], [.50, .66, .62, .42, .22]); R.append((y, RAD(y) * 1.06, h))
WB = Web(); WB.add([((0, y, r * .70), (0, y + h * .22, r + h * .70), (0, y + h * .80, r + h * 1.12)) for y, r, h in R], 'Body', .30)
# bung: tam vay bung ke ngang (lam bang dich be mat)
def fan(c, dirs, lens, th, mat_web, bone, mir, k=.02, rayr=.030, droop=0):
    c = np.array(c, float); D = [np.array(d, float) / np.linalg.norm(d) for d in dirs]
    WB.add([(c, c + d * l * .52 + np.array([0, -.10, 0]) * l, c + d * l) for d, l in zip(D, lens)], bone, .22, mir=mir)
# chan vay giua than
for y, sc, b in ((ys[3] - .3, 1.0, "Fin1*"), (ys[6] + .1, .72, "Fin2*")):
    r = RAD(y); c = (r * .80, y, -r * .42); s.ell((r * .86, y + .03, -r * .42), (.20 * sc, .24 * sc, .15 * sc), mat="skin", bone=b, mir=1, k=.06)
    fan(c, [(.95, -.12, -.35), (.95, .28, -.36), (.80, .66, -.34), (.55, .95, -.26), (.28, 1.1, -.15)], [1.02 * sc, 1.10 * sc, 1.08 * sc, .92 * sc, .62 * sc], .040 * sc, "web", b, 1)
# vay duoi lon (dung doc, mat phang YZ) hai thuy
c = (0, YE + .05, 0); s.chain([(0, YE - .3, 0), (0, YE + .5, 0)], [.19, .07], mat="skin", bone="Tail", k=.04)
fan(c, [(0, .38, 1), (0, .62, .95), (0, .85, .72), (0, 1, .40), (0, 1, .02), (0, 1, -.36), (0, .85, -.68), (0, .62, -.92), (0, .38, -.98)], [1.05, 1.62, 2.05, 1.95, 1.30, 1.80, 1.85, 1.45, .95], .042, "web", "Tail", 0, rayr=.040)
def scales(u, v, su, sv):      # vay ca chong: tra do cao 0..1 va vien
    a, b = u / su, v / sv; r = np.floor(a); best = None
    for dr in (0, 1):
        q = r + dr; f = a - q + 1; g = (b + .5 * (q % 2)) % 1 - .5; d = np.sqrt((f * .62) ** 2 + (g * 1.02) ** 2); best = np.where(d < .60, np.maximum(1 - d / .60, 0) + f * .25, 0) if best is None else np.maximum(best, np.where(d < .60, np.maximum(1 - d / .60, 0) + f * .25, 0))
    return best
def bodyparm(x, y, z): return np.arctan2(x, z), np.hypot(x, z / 1.0)
def disp(x, y, z):
    th, r = bodyparm(x, y, z); on = np.abs(r - RAD(y)) < .13; bel = np.abs(th) > 2.15; h = scales(y, th * RAD(y), .15, .155); bp = (y / .20) % 1
    return np.where(on & ~bel, -.022 * h, 0) + np.where(on & bel, -.020 * np.clip(bp * 1.4, 0, 1) + .02 * (bp > .93), 0) - .004 * noise(x, y, z, 9, 4)
s.displace(disp)
def paint_body(P, N, C, M, G):
    x, y, z = P.T; th, r = bodyparm(x, y, z); a = np.abs(th); sk = (np.abs(C - TEAL).sum(1) < .02); h = scales(y, th * RAD(y), .15, .155)
    w = ss(1.05, 1.75, a + .25 * noise(x, y, z, 4, 5))[:, None]; b = TEAL * (1 - .55 * ss(.5, 0, a)[:, None]) * (1 - w) + SIDE * w; b = b * (.50 + .85 * np.clip(h, 0, 1))[:, None]; hl = (np.clip(h - .55, 0, 1) * ss(1.6, .5, a) * .9)[:, None]; b += TEAL2 * hl
    sp = np.clip(noise(x, y, z, 3.4, 21) * 2 - .5, 0, .6)[:, None] * (1 - w); b = b * (1 - sp) + lin("#1E4A4B") * sp
    q = ss(2.08, 2.25, a)[:, None]; bp = (y / .20) % 1; b = b * (1 - q) + CREAM * (.62 + .5 * bp)[:, None] * (1 - .55 * (bp < .10))[:, None] * q; C[sk] = b[sk]; M[sk, 1] = (.52 - .12 * q[:, 0])[sk]
    web = np.abs(C - WEB).sum(1) < .02; d = np.where(y > YE - .1, np.hypot(y - YE, z) / 2.0, np.clip((np.hypot(x, z) - RAD(y)) / .65, 0, 1)); e = np.clip(d, 0, 1)[:, None]
    C[web] = (WEB2 * (1 - e) + WEB * 1.15 * e)[web] * (1 + .25 * noise(x, y, z, 14, 3))[web][:, None]
hb, lb = finish("ThuongLuong_Than", s, 9500, mats, paint_body, None, SZ, .06, aodist=.5); lb.name = lb.data.name = "ThuongLuong_Body"
BN = SEG + ["Tail", "Fin1.L", "Fin1.R", "Fin2.L", "Fin2.R"]; V = verts(lb); cen = [(ys[i] + ys[i + 1]) / 2 for i in range(10)] + [YE + .05]
W = np.zeros((len(V), len(BN))); g = np.interp(V[:, 1], cen, np.arange(11)); i0 = np.clip(np.floor(g), 0, 9).astype(int); f = g - i0; f = f * f * (3 - 2 * f); r_ = np.arange(len(V)); W[r_, i0] = 1 - f; W[r_, i0 + 1] += f
D = s.dist(V)
for j, b in enumerate(("Fin1.L", "Fin1.R", "Fin2.L", "Fin2.R")): df = D[[i for i, p in enumerate(s.P) if p.bone == b]].min(0); t = np.clip((np.hypot(V[:, 0], V[:, 2]) - RAD(V[:, 1]) * 1.04) / .10, 0, 1) * (df < .08); W *= (1 - t)[:, None]; W[:, 11 + j] += t
groups(lb, W, BN); bpy.data.objects.remove(hb)

# ------------------------------------------------------------------ DAU
s = Sculpt((-1.05, -1.62, -.95), (1.05, .95, 1.10), HH)
s.chain([(0, .42, 0), (0, .05, .0), (0, -.30, .06)], [.37, .37, .33], mat="skin", bone="Head", k=.03, sq=(2, 1.12))
s.ell((0, -.40, .13), (.36, .44, .30), (6, 0, 0), mat="skin", bone="Head", k=.06)
s.ell((0, -.86, .07), (.235, .50, .165), (7, 0, 0), mat="skin", bone="Head", k=.07)
s.ell((0, -1.26, .035), (.175, .17, .115), mat="skin", bone="Head", k=.04); s.ell((.08, -1.32, .115), (.07, .09, .05), mat="skin", bone="Head", mir=1, k=.03)
s.fine = True; s.ell((.085, -1.40, .125), (.028, .04, .020), op=-1, mat="dark", bone="Head", mir=1, k=.01); s.fine = False
s.chain([(0, -1.18, .16), (0, -.80, .25), (0, -.45, .43)], [.05, .06, .05], mat="skin", bone="Head", k=.04)
s.chain([(.13, -.96, .20), (.27, -.70, .30), (.36, -.42, .38), (.42, -.18, .50)], [.045, .075, .07, .012], mat="horn", bone="Head", mir=1, k=.02)      # go may thanh gai
s.ell((.255, -.665, .165), (.10, .125, .068), (0, 18, 18), op=-1, mat="dark", bone="Head", mir=1, k=.02); s.ell((.238, -.655, .160), (.082, .105, .056), (0, 18, 18), mat="eye", glow=1, bone="Head", mir=1, k=.002)
# sung
s.chain([(.17, -.40, .36), (.26, -.12, .58), (.36, .25, .70), (.42, .62, .90)], [.10, .088, .060, .006], mat="horn", bone="Head", mir=1, k=.02, n=22)
s.chain([(.29, -.30, .27), (.42, -.02, .36), (.52, .26, .40)], [.065, .05, .006], mat="horn", bone="Head", mir=1, k=.02)
s.chain([(.07, -1.22, .15), (.09, -1.20, .24), (.08, -1.12, .31)], [.035, .026, .004], n=6, mat="horn", bone="Head", mir=1, k=.015)
# mang ma va vay ma
fan((.28, -.16, -.02), [(.62, .30, .95), (.80, .50, .62), (.92, .62, .25), (.92, .66, -.14), (.78, .62, -.52), (.50, .50, -.84)], [.62, .76, .80, .78, .66, .50], .030, "web", "Head", 1, rayr=.026)
for q in range(3): s.fine = True; s.chain([(.30 - .012 * q, .02 + .11 * q, .20), (.375, .07 + .11 * q, .0), (.31, .02 + .11 * q, -.20)], [.012, .026, .012], op=-1, mat="gill", glow=.5, bone="Head", mir=1, k=.02)
s.fine = False
# ham tren: moi + rang; khoang mieng
s.ell((0, -.92, -.10), (.19, .46, .075), op=-1, mat="mouth", bone="Head", k=.02)
s.chain([(.0, -1.42, -.03), (.12, -1.36, -.04), (.20, -1.10, -.05), (.25, -.78, -.02), (.28, -.48, .0)], [.040, .045, .045, .045, .04], mat="skin", bone="Head", mir=1, k=.02)
for x, y, l, r in ((.09, -1.36, .27, .046), (.16, -1.25, .15, .036), (.19, -1.12, .14, .034), (.205, -1.02, .10, .021), (.222, -.90, .09, .02), (.235, -.78, .08, .018), (.03, -1.42, .08, .018)): s.chain([(x, y, -.04), (x * .98, y - .015, -.05 - l * .55), (x * .92, y + .015, -.05 - l)], [r, r * .75, .003], n=5, mat="tooth", bone="Head", mir=1, k=.004)
s.fine = False
# ham duoi
s.chain([(0, -.36, -.22), (0, -.85, -.265), (0, -1.24, -.255)], [.19, .135, .085], mat="skin", bone="Jaw", k=.04, sq=(0, 1.35))
s.ell((0, -.88, -.165), (.15, .42, .060), op=-1, mat="mouth", bone="Jaw", k=.015)
s.chain([(.0, -1.31, -.215), (.10, -1.26, -.205), (.175, -1.02, -.185), (.225, -.72, -.17), (.25, -.46, -.13)], [.036, .04, .04, .04, .035], mat="skin", bone="Jaw", mir=1, k=.02)
s.chain([(0, -.60, -.175), (0, -.90, -.180), (0, -1.16, -.165)], [.075, .065, .03], mat="tongue", bone="Jaw", k=.01, sq=(0, 1.4))
for x, y, l, r in ((.075, -1.27, .20, .040), (.14, -1.15, .13, .033), (.165, -1.04, .09, .02), (.185, -.92, .08, .019), (.205, -.80, .07, .017)): s.chain([(x, y, -.20), (x, y - .012, -.20 + l * .6), (x * .96, y + .012, -.20 + l)], [r, r * .7, .003], n=5, mat="tooth", bone="Jaw", mir=1, k=.004)
s.fine = False
for y, l in ((-1.18, .22), (-.95, .20)): s.chain([(.07, y, -.32), (.09, y + .10, -.32 - l * .6), (.08, y + .24, -.32 - l)], [.032, .02, .004], n=6, mat="ray", bone="Jaw", mir=1, k=.015)
WB.add([((0, y, .22), (0, y + h * .25, .30 + h * .70), (0, y + h * .85, .32 + h * 1.1)) for y, h in ((-.42, .34), (-.16, .48), (.10, .58), (.36, .62))], 'Head', .30)
def hdisp(x, y, z):
    th = np.arctan2(x, z); h = scales(y, th * .34, .105, .105); on = (np.abs(x) < .45) & (z > -.30); return np.where(on & (y > -1.0), -.011 * h, -.004 * h) * on - .004 * noise(x, y, z, 11, 4)
s.displace(hdisp)
def paint_head(P, N, C, M, G):
    x, y, z = P.T; th = np.arctan2(x, z); a = np.abs(th); sk = np.abs(C - TEAL).sum(1) < .02; h = scales(y, th * .34, .105, .105)
    w = ss(1.2, 1.9, a + .3 * noise(x, y, z, 6, 5))[:, None]; b = (TEAL * (1 - w) + SIDE * 1.15 * w) * (.62 + .6 * np.clip(h, 0, 1))[:, None] + TEAL2 * (np.clip(h - .5, 0, 1) * .7 * ss(1.6, .5, a))[:, None]; t = ss(2.45, 2.75, a)[:, None]; b = b * (1 - t) + CREAM * .9 * t
    sn = ss(-1.0, -1.4, y)[:, None] * .35; b = b * (1 - sn) + SIDE * 1.1 * sn; C[sk] = b[sk]
    web = np.abs(C - WEB).sum(1) < .02; e = np.clip((np.hypot(x, z) - .3) / .6, 0, 1)[:, None]; C[web] = (WEB2 * (1 - e) + WEB * 1.15 * e)[web]
    ey = G.max(1) > .8; G[ey] = VIO * .85 + VIO2 * .25; gl = (G.max(1) > .3) & ~ey; G[gl] = VIO * .55
hh, lh = finish("ThuongLuong_Dau", s, 7600, mats, paint_head, None, SZ, .040, aodist=.35); lh.name = lh.data.name = "ThuongLuong_Head"
V = verts(lh); W = s.weights(V, ["Head", "Jaw"], .02); n = np.clip((V[:, 1] - .10) / .5, 0, 1) * (np.hypot(V[:, 0], V[:, 2]) < .47); n = n * n * (3 - 2 * n) * .5; W = np.concatenate([W * (1 - n)[:, None], n[:, None]], 1); groups(lh, W, ["Head", "Jaw", "Seg1"]); bpy.data.objects.remove(hh)
B = [("Root", None, (0, 0, 0), (0, .2, 0)), ("Head", "Root", (0, 0, 0), (0, -.6, 0)), ("Jaw", "Head", (0, -.36, -.12), (0, -1.0, -.22))]
for i in range(10): B.append((SEG[i], "Root", (0, cen[i], 0), (0, cen[i] + .5, 0)))
for b, j in (("Fin1*", 3), ("Fin2*", 6)): y = ys[3] - .3 if b == "Fin1*" else ys[6] + .1; r = RAD(y); B.append((b, SEG[2 if b == "Fin1*" else 6], (r * .8, y, -r * .42), (r * .8 + .5, y + .2, -r * .42 - .2)))
B.append(("Tail", "Root", (0, cen[10], 0), (0, cen[10] + .6, 0)))
def wfin(b, v):
    if b == "Body": g = float(np.interp(v[1], cen, np.arange(11))); i = min(int(g), 9); f = g - i; f = f * f * (3 - 2 * f); n = SEG + ["Tail"]; return {n[i]: 1 - f, n[i + 1]: f}
    if b == "Head" and abs(v[0]) < .05: f = np.clip((v[1] + .1) / .9, 0, 1) * .5; return {"Head": 1 - f, "Seg1": f}
    return {b: 1}
fins = WB.mesh("ThuongLuong_Fins", wfin); web_texture(ART + "/Textures/T_ThuongLuong_Vay"); fins.data.materials.append(pbr("M_ThuongLuong_Vay", ART + "/Textures/T_ThuongLuong_Vay"))
arm = rig("Rig_ThuongLuong", mirror_bones(B)); attach(lb, arm); attach(lh, arm); attach(fins, arm)
pickle.dump(dict(cen=cen, YE=YE), open(HERE + "/thuongluong.pkl", "wb")); print("[TRIS]", len(lb.data.polygons), len(lh.data.polygons), "fins", len(fins.data.polygons), "YE", YE)
bpy.ops.wm.save_as_mainfile(filepath=HERE + "/ThuongLuong_model.blend")
studio((1100, 700), 24, .6, 3.6)
shot(QA + "/wip_tl_34.png", (0, -.3, .05), (.8, -1, .35), 3.0); shot(QA + "/wip_tl_side.png", (0, 5.6, .1), (1, 0, .12), 16); shot(QA + "/wip_tl_body.png", (0, 3, 0), (.8, -.5, .5), 6); shot(QA + "/wip_tl_tail.png", (0, 10, 0), (.9, .4, .3), 7)
