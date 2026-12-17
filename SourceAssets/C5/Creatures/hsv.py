# -*- coding: utf-8 -*-
"""Hac Suong Vuong: cao 4,2 m (dinh vong trong), 38 xuong, LOD0 ~11.500 tam giac. Hinh 6 PDF."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from c5 import *
SZ = 512 if DRAFT else 2048
bpy.ops.wm.read_factory_settings(use_empty=True)
K = "skin"; G_ = "gold"
MATS = {"skin": (lin("#211D2B"), 0, .42), "smoke": (lin("#17131F"), 0, .15), "gold": (lin("#B98A43"), .85, .55), "gold2": (lin("#8A6228"), .8, .45), "dark": (lin("#08060B"), 0, .15), "eye": (lin("#B58CFF"), 0, .5), "cloth": (lin("#43355C"), 0, .16)}
# ================================================================ than
s = Sculpt((-1.12, -.62, .0), (1.12, .66, 3.42), .016 if DRAFT else .0098)
s.chain([(0, .0, 1.74), (0, .0, 1.98), (0, .0, 2.20), (0, .01, 2.44), (0, .03, 2.66), (0, .04, 2.82)], [.275, .245, .255, .330, .330, .20], k=.05, mat=K, bone=["Pelvis", "Pelvis", "Spine_01", "Spine_02", "Spine_03"], sq=(1, .74))
s.ell((.165, -.175, 2.555), (.185, .095, .130), (8, 10, -8), bone="Spine_03", mir=1, k=.035, mat=K)                  # co nguc
s.ell((.30, .06, 2.44), (.11, .17, .25), (0, -8, 0), bone="Spine_02", mir=1, k=.05, mat=K)                           # xo
s.chain([(0, .01, 2.80), (0, -.03, 3.0), (0, -.05, 3.2)], [.13, .12, .12], bone=["Neck", "Head"], k=.04, mat=K)
for i, (z, x, r) in enumerate(((2.375, .080, .066), (2.265, .076, .060), (2.160, .070, .056))): s.ell((x, -.205 + .012 * i, z), (r * 1.05, .042, r * .82), bone="Spine_02" if i < 2 else "Spine_01", mir=1, k=.016, mat=K)
for i in range(4): s.ell((.205 + .012 * i, -.150 + .02 * i, 2.40 - .085 * i), (.075, .055, .032), (0, 32, 24), bone="Spine_02" if i < 2 else "Spine_01", mir=1, k=.018, mat=K)        # suon/xien
s.chain([(.06, .02, 2.80), (.24, .03, 2.76), (.48, .03, 2.69)], [.10, .12, .12], bone=["Spine_03", "Shoulder*"], mir=1, k=.06, mat=K)
# tay
s.ell((.575, .015, 2.655), (.165, .165, .185), (0, -14, 0), bone="UpperArm*", mir=1, k=.05, mat=K)
s.chain([(.585, .015, 2.64), (.680, .035, 2.43), (.745, .045, 2.22)], [.135, .118, .090], bone="UpperArm*", mir=1, k=.03, mat=K); s.ell((.650, -.040, 2.43), (.080, .078, .145), (0, -18, 0), bone="UpperArm*", mir=1, k=.025, mat=K); s.ell((.690, .105, 2.44), (.072, .070, .150), (0, -18, 0), bone="UpperArm*", mir=1, k=.025, mat=K)
s.chain([(.745, .045, 2.22), (.790, -.030, 2.02), (.800, -.110, 1.80), (.800, -.135, 1.70)], [.088, .098, .066, .056], bone="ForeArm*", mir=1, k=.03, mat=K)
s.ell((.800, -.160, 1.620), (.072, .046, .088), (14, 0, 6), bone="Hand*", mir=1, k=.025, mat=K)
for (a, b, c, d), r in ((((.755, -.190, 1.600), (.735, -.238, 1.500), (.728, -.238, 1.405), (.724, -.200, 1.320)), .0275), (((.785, -.185, 1.585), (.778, -.244, 1.480), (.776, -.244, 1.375), (.770, -.198, 1.280)), .0285), (((.818, -.175, 1.585), (.824, -.228, 1.485), (.828, -.226, 1.385), (.820, -.182, 1.295)), .0270), (((.845, -.158, 1.600), (.864, -.198, 1.515), (.872, -.196, 1.430), (.862, -.158, 1.350)), .0240)):
    s.chain([a, b, c, d], [r, r * .95, r * .85, .005], bone=["Hand*", "Finger*", "Finger*"], mir=1, k=.010, mat=K); s.ell(b, (r * 1.18,) * 3, bone="Finger*", mir=1, k=.008, mat=K)
s.chain([(.742, -.165, 1.650), (.685, -.205, 1.575), (.660, -.235, 1.485), (.676, -.240, 1.405)], [.034, .030, .025, .005], bone="Hand*", mir=1, k=.014, mat=K)
# giap tay: ong loe co mui nhon o khuyu
s.chain([(.752, .030, 2.205), (.788, -.035, 2.02), (.800, -.115, 1.800)], [.140, .128, .092], n=7, bone="ForeArm*", mir=1, k=.008, mat=G_)
s.chain([(.745, .120, 2.18), (.775, .175, 2.30), (.800, .185, 2.40)], [.085, .060, .010], bone="ForeArm*", mir=1, k=.02, mat=G_)
for P, r in ((.04, .150), (.97, .104)):
    A, B = np.array((.752, .030, 2.205)), np.array((.800, -.115, 1.800)); c = A + (B - A) * P + np.array((0, -.012, 0)) * math.sin(P * 3.1); d = (B - A) / np.linalg.norm(B - A); s.chain([c - d * .018, c + d * .018], [r, r], n=2, bone="ForeArm*", mir=1, k=.006, mat=G_, smooth=False)
s.chain([(.752, -.09, 2.20), (.792, -.158, 2.02), (.80, -.205, 1.82)], [.016, .022, .012], bone="ForeArm*", mir=1, k=.01, mat=G_)
# dai lung
def belt(r0, zc, hz, rx, ry, mat, k=.006):
    P = [(rx * math.sin(a), ry * math.cos(a), zc + .015 * math.cos(a)) for a in np.linspace(0, 2 * math.pi, 33)]; s.chain(P, [r0] * 33, n=33, smooth=False, bone="Pelvis", k=k, mat=mat, sq=(2, hz / r0))
belt(.036, 1.955, .085, .262, .196, "gold2"); belt(.020, 2.030, .022, .276, .210, G_); belt(.020, 1.880, .022, .284, .216, G_)
s.chain([(0, -.205, 1.955), (0, -.262, 1.955)], [.122, .112], n=2, bone="Pelvis", k=.008, mat=G_, smooth=False); s.ell((0, -.262, 1.955), (.085, .030, .085), bone="Pelvis", k=.006, mat=G_)
P = [(.100 * math.sin(a), -.268, 1.955 + .100 * math.cos(a)) for a in np.linspace(0, 2 * math.pi, 25)]; s.chain(P, [.013] * 25, n=25, smooth=False, bone="Pelvis", k=.004, mat=G_)
s.box((.225, -.175, 1.955), (.042, .022, .062), (0, 0, 42), bone="Pelvis", mir=1, mat=G_, k=.005)
# duoi khoi: hai khoi dui loe ra roi vuot thanh luoi khoi
s.chain([(.10, .01, 1.80), (.145, .03, 1.45), (.16, .04, 1.12), (.12, .02, .80), (.05, -.01, .52)], [.225, .250, .200, .125, .030], bone=["Pelvis", "Leg_01*", "Leg_01*", "Leg_02*", "Leg_02*"], mir=1, k=.06, mat="smoke", sq=(1, .9))
s.chain([(0, .06, 1.5), (.02, .10, 1.1), (-.03, .06, .72), (-.10, .0, .42), (-.06, -.03, .20), (-.13, -.03, .03)], [.22, .18, .120, .070, .038, .004], bone=["Leg_01.L", "Leg_02.L"], k=.05, mat="smoke")
for P, R_ in (([(.26, .02, 1.30), (.40, .05, .98), (.40, .04, .72), (.50, .02, .50), (.47, .0, .36)], [.10, .085, .055, .028, .004]), ([(.20, -.10, 1.25), (.24, -.16, .90), (.18, -.15, .62), (.24, -.16, .40), (.20, -.15, .22)], [.10, .080, .050, .026, .004]), ([(.16, .20, 1.25), (.24, .30, .92), (.18, .34, .64), (.26, .40, .42), (.22, .44, .28)], [.10, .080, .052, .028, .004]), ([(.34, .12, 1.42), (.50, .18, 1.14), (.56, .20, .90), (.68, .20, .74), (.70, .18, .60)], [.08, .065, .042, .022, .004])):
    for sg in (1, -1):
        J = [(x * sg * (1 if sg > 0 else .92), y, z + (.06 if sg < 0 else 0)) for x, y, z in P]; s.chain(J, R_, bone=["Leg_01.L", "Leg_02.L"] if sg > 0 else ["Leg_01.R", "Leg_02.R"], k=.035, mat="smoke")
def disp(x, y, z):
    low_ = ss(1.85, 1.5, z); f = noise(x * 1.3, y * 1.3, z * .35 + .15 * noise(x, y, z, 1.5, 8), 6, 3); return -(.004 + .022 * low_) * np.clip(np.abs(f) * 2.4 - .25, -.3, .6) - .0012 * noise(x, y, z, 14, 4)
s.displace(disp)
CX, CZ = .02, 2.475
CRK = [[(CX, CZ, .020), (.10, 2.56, .013), (.13, 2.62, .010), (.22, 2.66, .004)], [(.10, 2.56, .010), (.19, 2.545, .007), (.26, 2.58, .002)], [(CX, CZ, .020), (-.08, 2.55, .013), (-.12, 2.63, .008), (-.20, 2.64, .003)], [(-.08, 2.55, .009), (-.17, 2.50, .007), (-.25, 2.53, .002)], [(CX, CZ, .018), (.10, 2.42, .012), (.13, 2.33, .008), (.20, 2.29, .003)], [(CX, CZ, .018), (-.05, 2.39, .012), (-.04, 2.30, .009), (-.10, 2.22, .006), (-.08, 2.14, .002)], [(-.05, 2.39, .009), (-.14, 2.36, .006), (-.20, 2.40, .002)], [(.10, 2.42, .008), (.19, 2.43, .005), (.24, 2.40, .002)], [(CX, CZ, .014), (.03, 2.33, .009), (.06, 2.25, .003)]]
CORE = [[(CX + .078 * math.sin(a) * (1 + .18 * math.sin(a * 3 + 1)), CZ + .088 * math.cos(a) * (1 + .15 * math.cos(a * 5)), .017) for a in np.linspace(.35, 2 * math.pi - .25, 14)]]
s.fine = True
for c in CRK: s.chain([(x, -.265 + .9 * max(0, abs(x) - .12) ** 1.3 + .10 * max(0, 2.42 - z), z) for x, z, w in c], [w * .8 for x, z, w in c], smooth=False, k=.004, op=-1, mat=None, bone="Spine_03", sq=(1, 3.5))
s.ell((CX, -.30, CZ), (.070, .075, .078), op=-1, mat=None, k=.01, bone="Spine_03"); s.fine = False
def base(P, N, C, M, G):
    g = M[:, 0] > .5; z = P[:, 2]; cv = s.convex(P, 4); f = np.clip(cv * 2.2 - .15, 0, .7) * ~g; C[:] = C * (1 - f[:, None]) + lin("#4B4560") * f[:, None]
    lw = (ss(1.75, 1.2, z) * ~g)[:, None]; fl = np.clip(noise(P[:, 0] * 1.4, P[:, 1] * 1.4, z * .45, 6, 14) * 1.3, 0, .75)[:, None]; C[:] = C * (1 - lw * fl) + lin("#4B2E72") * .55 * lw * fl
    a = np.arctan2(P[:, 0], -P[:, 1]); e = lines_xz(P, CRK) * (P[:, 1] < -.08) * ~g; k = lines_xz(P, CORE) * (P[:, 1] < -.1) * ~g; d = np.hypot(P[:, 0] - CX, P[:, 2] - CZ)
    hot = np.clip(1.25 - d / .22, 0, 1)[:, None]; mx = np.maximum(e, k)[:, None]; G[:] = (lin("#A96BFF") * (1 - hot) + lin("#F7C35C") * hot) * mx * .75; hl = (np.exp(-(d / .16) ** 2) * (P[:, 1] < -.1) * ~g)[:, None]; G[:] += lin("#8A4FFF") * .28 * hl * (1 - mx); C[:] = C * (1 - e[:, None]) + lin("#C9A0FF") * e[:, None]
    # hoa van giap tay, dai lung, khoa tron
    n = noise(P[:, 0], P[:, 1], P[:, 2], 9, 40); w = np.clip(.8 * n - .20 - 1.3 * cv, 0, .5)[:, None] * g[:, None]; C[:] = C * (1 - w) + lin("#4A3A22") * w
    b = g & (np.abs(P[:, 0]) > .55); A0, B0 = np.array((.752, .030, 2.205)), np.array((.800, -.115, 1.800)); q = P.copy(); q[:, 0] = np.abs(q[:, 0]); t = (q - A0) @ (B0 - A0) / ((B0 - A0) @ (B0 - A0)); c = A0 + (B0 - A0) * t[:, None]; th = np.arctan2(q[:, 0] - c[:, 0], -(q[:, 1] - c[:, 1]))
    r = np.maximum.reduce([np.clip(1.5 - np.abs(t - o) / .018, 0, 1) for o in (.17, .84)]); sw = np.clip(1.5 - np.abs(np.hypot((th * .115) % .13 - .065, ((t - .5) * .43) % .13 - .065) - .036) / .0075, 0, 1) * (np.abs(t - .5) < .29); r = np.maximum(r, sw) * b * (t > .08) * (t < .93)
    bb = g & (np.abs(P[:, 0]) < .35); u = np.abs(((a * .24) % .09) - .045); zg = np.clip(1.5 - np.abs(np.abs(z - 1.955) - .012 - u * .7) / .008, 0, 1) * (np.abs(z - 1.955) < .055) * (np.abs(P[:, 0]) > .14); rr = np.hypot(P[:, 0], z - 1.955); fr = P[:, 1] < -.22
    su = np.maximum.reduce([np.clip(1.5 - np.abs(rr - o) / .0055, 0, 1) for o in (.030, .078)] + [np.clip(1.5 - np.abs(((np.arctan2(P[:, 0], z - 1.955) / (2 * np.pi) * 12) % 1) - .5) * .035 / .0045, 0, 1) * (rr > .036) * (rr < .070)]) * fr * (rr < .09); r = np.maximum(r, np.maximum(zg, su) * bb)[:, None]
    C[:] = C * (1 - .8 * r) + lin("#33230E") * .8 * r
hi, body = finish("HSV_Body", s, 4050, MATS, base, None, SZ, .06, symmetric=False, aodist=.5); bpy.data.objects.remove(hi)

# ================================================================ mat na + mu mien
m = Sculpt((-.46, -.56, 2.92), (.46, .40, 3.94), .0085 if DRAFT else .0052); B = dict(bone="Head", mat=G_); D_ = dict(bone="Head", mat="dark", op=-1)
m.ell((0, -.145, 3.275), (.215, .200, .235), k=.012, **B); m.chain([(0, -.185, 3.18), (0, -.235, 3.06), (0, -.265, 3.00)], [.180, .105, .050], k=.05, sq=(0, 1.05), **B); m.ell((.130, -.260, 3.205), (.062, .060, .075), mir=1, k=.04, **B)
m.ell((0, -.085, 3.27), (.190, .190, .225), k=.006, **D_); m.chain([(0, -.10, 3.18), (0, -.14, 3.04)], [.150, .075], k=.006, **D_); m.box((0, .20, 3.24), (.5, .235, .5), k=.006, rd=.003, **D_)
m.chain([(0, -.345, 3.36), (0, -.375, 3.27), (0, -.425, 3.165), (0, -.395, 3.135)], [.018, .024, .036, .014], k=.02, **B); m.ell((.032, -.385, 3.155), (.025, .027, .019), mir=1, k=.012, **B)
m.chain([(.018, -.372, 3.300), (.085, -.366, 3.335), (.150, -.320, 3.375), (.205, -.235, 3.40)], [.016, .026, .023, .008], mir=1, k=.010, **B)                  # may xech len
m.ell((.093, -.350, 3.262), (.066, .075, .0265), (0, -16, 0), k=.006, mir=1, **D_); m.ell((.093, -.300, 3.262), (.062, .040, .024), (0, -16, 0), k=.001, mir=1, bone="Head", mat="eye")
m.chain([(.036, -.368, 3.236), (.090, -.362, 3.222), (.158, -.302, 3.268)], [.006, .012, .006], mir=1, k=.008, **B)
m.chain([(0, -.368, 3.080), (.045, -.358, 3.072), (.082, -.325, 3.030)], [.013, .0125, .007], mir=1, k=.005, **D_); m.chain([(0, -.380, 3.112), (.050, -.366, 3.102), (.100, -.322, 3.055), (.100, -.305, 3.015)], [.007, .008, .008, .004], mir=1, k=.006, **B); m.chain([(0, -.368, 3.046), (.040, -.352, 3.036)], [.014, .010], n=3, mir=1, k=.006, **B); m.ell((0, -.335, 2.995), (.042, .034, .032), k=.018, **B)
for x0, z0, x1, z1 in ((.135, 3.19, .185, 3.10), (.155, 3.215, .20, 3.15)): m.chain([(x0, -.318 + (x0 - .135) * .6, z0), (x1, -.240, z1)], [.008, .004], n=3, mir=1, k=.006, **B)
# vanh mu
def hoop(r0, zc, hz, rx, ry, cy, dip=0., k=.006, mat=G_):
    P = [(rx * math.sin(a), cy + ry * math.cos(a), zc + dip * max(0, -math.cos(a)) ** 3) for a in np.linspace(0, 2 * math.pi, 41)]; m.chain(P, [r0] * 41, n=41, smooth=False, bone="Crown", k=k, mat=mat, sq=(2, hz / r0))
hoop(.022, 3.470, .050, .262, .288, -.055, -.02); hoop(.014, 3.520, .014, .276, .302, -.055, -.02); hoop(.014, 3.424, .014, .272, .298, -.055, -.035)
N_ = dict(bone="Crown", mat=G_, k=.014)
m.chain([(0, -.352, 3.40), (0, -.362, 3.50), (0, -.360, 3.60), (0, -.335, 3.74), (0, -.310, 3.885)], [.045, .066, .092, .052, .004], n=14, sq=(1, .42), **N_); m.chain([(0, -.385, 3.52), (0, -.392, 3.60), (0, -.365, 3.74)], [.018, .036, .004], sq=(1, .6), **N_)
m.chain([(0, -.372, 3.335), (0, -.372, 3.395), (0, -.378, 3.455)], [.005, .030, .012], **N_)                           # mui mu chuc xuong tran
for P, R_ in (([(.105, -.330, 3.47), (.150, -.348, 3.56), (.155, -.335, 3.64), (.120, -.315, 3.715)], [.045, .042, .030, .003]), ([(.195, -.235, 3.47), (.285, -.265, 3.545), (.320, -.255, 3.645), (.285, -.235, 3.765)], [.050, .048, .034, .003]), ([(.245, -.080, 3.47), (.345, -.090, 3.525), (.395, -.080, 3.620), (.385, -.065, 3.735)], [.048, .044, .030, .003]), ([(.225, .100, 3.47), (.310, .130, 3.520), (.350, .150, 3.600), (.335, .160, 3.700)], [.044, .040, .027, .003]), ([(.100, .215, 3.47), (.140, .265, 3.525), (.150, .285, 3.600), (.130, .285, 3.690)], [.040, .036, .025, .003])):
    m.chain(P, R_, mir=1, **N_)
for a in (34, 62, 92, 124, 156): x, y = .288 * math.sin(math.radians(a)), -.055 - .314 * math.cos(math.radians(a)); m.ell((x, y, 3.470), (.022, .022, .022), bone="Crown", mir=1, mat=G_, k=.004)
m.displace(lambda x, y, z: -.0018 * noise(x, y, z, 14, 3) - .0008 * noise(x, y, z, 40, 4))
PT = mirx([sp2(.135, 3.180, .036, 1.6, 100, 1, .0042), sp2(.066, 3.385, .022, 1.4, 0, -1, .0034), sp2(.130, 3.405, .018, 1.3, 40, 1, .003), [(.03, 3.20, .003), (.07, 3.150, .0045), (.088, 3.11, .003)], [(.172, 3.24, .003), (.172, 3.16, .004), (.135, 3.075, .003)], [(.05, 3.345, .003), (.10, 3.385, .004), (.15, 3.42, .003)], [(.112, 3.50, .003), (.140, 3.565, .004), (.138, 3.65, .002)], [(.030, 3.50, .004), (.056, 3.60, .005), (.020, 3.76, .003)], [(.024, 3.55, .003), (.034, 3.61, .004), (.012, 3.70, .003)]]) + [[(0, 3.36, .003), (.017, 3.395, .004), (0, 3.43, .004), (-.017, 3.395, .004), (0, 3.36, .003)]]
FL = mirx([[(.060, 3.222, .004), (.078, 3.165, .006), (.070, 3.11, .002)], [(.115, 3.222, .004), (.140, 3.155, .005), (.126, 3.11, .002)]])
def mbase(P, N, C, M, G):
    g = M[:, 0] > .5; pt = (lines_xz(P, PT) * (P[:, 1] < -.14) * g)[:, None]; C[:] = C * (1 - .85 * pt) + lin("#2E1F0C") * .85 * pt; cv = m.convex(P, 5)
    n = noise(P[:, 0], P[:, 1], P[:, 2], 12, 40) + .5 * noise(P[:, 0], P[:, 1], P[:, 2], 34, 41); w = np.clip(.5 * n - .16 - 1.2 * cv, 0, .5)[:, None] * g[:, None]; C[:] = C * (1 - w) + lin("#54401F") * w
    q = np.hypot((np.abs(P[:, 0]) - .093) / .060, (P[:, 2] - 3.262 - (np.abs(P[:, 0]) - .093) * .28) / .024); e = (q < 1.3) & (P[:, 1] < -.2) & (P[:, 1] > -.352) & ~g; C[e] = lin("#E0C8FF"); G[e] = (lin("#A873FF") * np.clip(1.6 - q * .6, 0, 1)[:, None])[e]
    f = (lines_xz(P, FL) * (P[:, 1] < -.24) * g)[:, None]; C[:] = C * (1 - .7 * f) + lin("#5B2E91") * .7 * f; G[:] += lin("#8A4FFF") * .22 * f
mhi, mask = finish("HSV_Mask", m, 2100, MATS, mbase, None, SZ, .022, aodist=.12, symmetric=False); bpy.data.objects.remove(mhi)

# ================================================================ khan trum + khan vai
h = Sculpt((-.92, -.56, 2.28), (.92, .66, 3.66), .0125 if DRAFT else .0082); C_ = dict(mat="cloth")
h.ell((0, .015, 3.265), (.290, .300, .330), bone="Head", k=.02, **C_)
h.chain([(0, .16, 3.38), (0, .25, 3.14), (0, .30, 2.94)], [.22, .24, .25], bone=["Head", "Neck", "Spine_03"], k=.08, **C_); h.chain([(.215, -.06, 3.28), (.262, -.07, 3.08), (.30, -.08, 2.90)], [.085, .085, .11], bone=["Head", "Neck", "Spine_03"], mir=1, k=.05, **C_)
h.ell((0, -.16, 3.24), (.225, .42, .300), op=-1, k=.02, mat="dark", bone="Head"); h.ell((0, -.02, 3.28), (.235, .235, .270), op=-1, k=.01, mat="dark", bone="Head")
h.ell((.36, .04, 2.745), (.42, .31, .165), (0, 20, 0), bone="Spine_03", mir=1, k=.07, **C_); h.ell((0, .19, 2.74), (.56, .25, .27), bone="Spine_03", k=.06, **C_)
h.ell((.62, .03, 2.60), (.175, .215, .235), (0, -20, 0), bone="UpperArm*", mir=1, k=.06, **C_)
for (rx, ry, z, dip, cy, r) in ((.290, .275, 2.985, -.120, .030, .060), (.375, .312, 2.920, -.185, .035, .066), (.470, .352, 2.855, -.200, .040, .066), (.575, .375, 2.775, -.150, .050, .060)):
    P = [(rx * math.sin(a), cy + ry * math.cos(a), z + dip * max(0, -math.cos(a)) ** 2 - .10 * abs(math.sin(a)) ** 3 * (rx / .5) + .016 * math.sin(3 * a + rx * 20)) for a in np.linspace(0, 2 * math.pi, 41)]; h.chain(P, [r * (1 + .22 * math.sin(2 * a + rx * 9)) for a in np.linspace(0, 2 * math.pi, 41)], n=41, smooth=False, bone="Spine_03", k=.012, **C_)
h.chain([(.50, -.16, 2.74), (.62, -.15, 2.58), (.72, -.10, 2.40)], [.045, .050, .018], bone=["Spine_03", "UpperArm*"], mir=1, k=.03, **C_); h.chain([(.56, .16, 2.72), (.70, .16, 2.54), (.78, .13, 2.36)], [.05, .055, .018], bone=["Spine_03", "UpperArm*"], mir=1, k=.03, **C_)
h.ell((0, -.12, 2.30), (.52, .46, .34), op=-1, k=.02, mat=None, bone="Spine_03"); h.ell((.66, .02, 2.32), (.16, .16, .25), (0, -18, 0), op=-1, mir=1, k=.02, mat=None, bone="Spine_03")
def hd(x, y, z):
    a = np.arctan2(x, -(y - .03)); d = np.sqrt(x * x + (y - .03) ** 2); up = ss(2.98, 3.15, z); f = np.sin(d * 46 + 2.2 * noise(x, y, z, 3, 5) + 1.4 * np.sin(a * 2)) * (1 - up) + np.sin(a * 13 + 2 * noise(x, y, z, 3, 6)) * up * .6; return -.0125 * f - .002 * noise(x, y, z, 18, 7)
h.displace(hd)
def hbase(P, N, C, M, G):
    cv = h.convex(P, 5); f = np.clip(cv * 1.8, 0, .6)[:, None]; c = M[:, 1] > .155; C[c] = (C * (1 - f) + lin("#6E5A92") * f)[c]; n = noise(P[:, 0], P[:, 1], P[:, 2], 40, 3)[:, None]; C[:] *= 1 + .12 * n
hh, cowl = finish("HSV_Cowl", h, 1300, MATS, hbase, None, SZ // 2, .05, symmetric=False, aodist=.3); bpy.data.objects.remove(hh)

# ================================================================ vong trong dong 4 manh
RC = (0, .52, 3.36); r = Sculpt((-.92, .40, 2.44), (.92, .64, 4.28), .0095 if DRAFT else .0058); RN = ("Ring_1", "Ring_2", "Ring_3", "Ring_4")
for i in range(4): arcsdf(r, RC, .575, .840, -.050, .050, 11 + 90 * i, 79 + 90 * i, .030, bone=RN[i], seed=i)
for i, (a, d, q) in enumerate(((2, .70, .030), (-4, .76, .022), (88, .66, .028), (93, .75, .020), (178, .70, .030), (184, .64, .020), (268, .74, .028), (273, .66, .020))):
    a_ = math.radians(a); r.box((RC[0] + d * math.sin(a_), RC[1] + .01 * (i % 3 - 1), RC[2] + d * math.cos(a_)), (q, q * .55, q * .7), (i * 37, i * 61, i * 23), rd=.004, mat=G_, bone=RN[(i // 2) % 4])
def rpat(x, z):
    """0..1: net cham Dong Son theo toa do cuc"""
    R_ = np.hypot(x - RC[0], z - RC[2]); a = np.arctan2(x - RC[0], z - RC[2]); L = lambda v, w: np.clip(1.5 - np.abs(v) / w, 0, 1); o = np.zeros_like(R_)
    for q in (.600, .648, .770, .816): o = np.maximum(o, L(R_ - q, .0052))
    t = (a / (2 * np.pi) * 72) % 1; o = np.maximum(o, L((R_ - .624) - (np.abs(t - .5) * 2 - .5) * .030, .0050) * (np.abs(R_ - .624) < .020)); t = (a / (2 * np.pi) * 96) % 1; o = np.maximum(o, L((t - .5) * .052, .0048) * (np.abs(R_ - .793) < .016))
    u = (a / (2 * np.pi) * 36) % 1 - .5; d = np.hypot(u * .1236, R_ - .709); o = np.maximum(o, L(d - .036, .0050)); o = np.maximum(o, L(d - .017, .0052)); k = np.hypot((np.abs(u) - .5) * .1236, np.abs(R_ - .709) - .040); return np.maximum(o, L(k - .006, .005))
r.displace(lambda x, y, z: .0048 * rpat(x, z) * (np.abs(np.abs(y - RC[1]) - .050) < .02) + .0018 * noise(x, y, z, 9, 3) + .0010 * noise(x, y, z, 30, 4))
def rbase(P, N, C, M, G):
    k = (rpat(P[:, 0], P[:, 2]) * (np.abs(N[:, 1]) > .5))[:, None]; C[:] = C * (1 - .82 * k) + lin("#2E1F0C") * .82 * k; cv = r.convex(P, 5); n = noise(P[:, 0], P[:, 1], P[:, 2], 8, 40) + .5 * noise(P[:, 0], P[:, 1], P[:, 2], 24, 41); w = np.clip(.6 * n - .10 - 1.0 * cv, 0, .55)[:, None]; C[:] = C * (1 - w) + lin("#4F4A2E") * w
    a = np.degrees(np.arctan2(P[:, 0] - RC[0], P[:, 2] - RC[2])) % 90; e = (np.clip(1.4 - np.minimum(a, 90 - a) / 13.5, 0, 1) * np.clip(1 - np.abs(N[:, 1]) * 1.6, 0, 1))[:, None]; G[:] = lin("#8A4FFF") * .35 * e
rh, ring = finish("HSV_Ring", r, 1280, MATS, rbase, None, SZ, .02, symmetric=False, aodist=.1); bpy.data.objects.remove(rh)

# ================================================================ vai: ao choang rach + kho mac, ve thang texture
N2 = 1024 if DRAFT else 2048; CU = .70   # ao choang chiem 0..0.70 be ngang, kho o phan con lai
YY, XX = np.meshgrid((np.arange(N2) + .5) / N2, (np.arange(N2) + .5) / N2, indexing='ij'); VV = 1 - YY; X = (XX / CU - .5) * 2; cp = XX < CU; ZZ = 0 * XX
nA = noise(XX * 1.2, VV * .35, ZZ, 9, 3); nB = noise(XX, VV, ZZ, 30, 4); nC = noise(XX * 2.5, VV * .5, ZZ, 40, 9)
fold = np.cos(X * 17 + 2.2 * nA + X * VV * 5) * (.25 + .75 * VV); hgt = .3 * N2 / 2048 * (fold + .22 * nC)
w = np.clip(.5 + .5 * fold, 0, 1)[..., None]; col = lin("#221933") * (1 - w) + lin("#5A4782") * w; br = np.clip(ss(.45, 1, VV) * (.55 + .8 * nA), 0, .75)[..., None]; col = col * (1 - br) + lin("#3B2730") * br; col *= (1 + .22 * nB + .10 * nC)[..., None]
Yc = VV * 2.05; Xc = X * (.55 + .85 * VV)       # hoa van lung: thoi long nhau, xoan oc doi xung
L = [[(0, a + .18, .010), (b * .45, a + .40, .011), (b * .22, a + .66, .011), (0, c + .05, .004)] for a, b, c in ((.16, .34, 1.05), (.10, .46, .92))]
L += [[(0, .40, .009), (.10, .55, .010), (0, .72, .009)], [(.13, .28, .009), (.20, .46, .011), (.34, .52, .010), (.40, .40, .008), (.33, .30, .004)], [(.22, .66, .009), (.36, .74, .011), (.44, .62, .009), (.38, .56, .004)], [(.10, 1.0, .009), (.20, .88, .010), (.30, .94, .009), (.26, 1.03, .004)], [(.05, 1.02, .008), (.10, 1.20, .008), (0, 1.42, .003)], [(0, .12, .009), (.10, .24, .010), (.24, .20, .009), (.30, .10, .004)]]
L = [[(*q[:2], max(q[2], .004)) for q in spline([(a, b, c * 1.25) for a, b, c in l], 14)] for l in L] + [sp2(.40, .66, .085, 1.4, 30, 1, .009), sp2(.20, .34, .060, 1.3, 200, -1, .008), sp2(.24, 1.0, .055, 1.2, 90, 1, .007)]; mo = seg2(Xc, Yc, mirx(L)) * cp * np.clip(.72 + .5 * nB, .2, 1) * ss(1.5, 1.1, Yc); col = col * (1 - .85 * mo[..., None]) + lin("#A87B3E") * .85 * mo[..., None]; hgt += mo * .5
tri = lambda x: np.abs((x % 1) - .5) * 2
E_ = .80 + .17 * tri(X * 2.3 + .2) * (.5 + .5 * np.sin(X * 5 + 1)) - .13 * tri(X * 5.1 + .37) + .05 * tri(X * 13.7) + .06 * nA + .10 * ss(.5, .75, np.abs(X)) - .16 * ss(.84, 1, np.abs(X)); al = np.where(cp & (VV > np.minimum(E_, .995)), 0., 1.)
for hx, hy, a, b in ((-.62, .66, .035, .060), (-.30, .74, .028, .07), (.18, .70, .03, .05), (.48, .62, .035, .07), (.70, .74, .03, .06), (-.80, .80, .03, .05), (.02, .80, .025, .05), (.33, .83, .02, .04)): al = np.where(cp & (np.hypot((X - hx) / a, (VV - hy) / b * (1 + .4 * np.sin(X * 60))) < 1 + .35 * nB), 0, al)
d_ = np.clip(1 - (np.minimum(E_, 1) - VV) / .035, 0, 1) * cp; col *= (1 - .55 * d_)[..., None]
# kho mac: 4 o; (0) truoc nhon, (1) hong, (2) hong ngoai, (3) sau
pu = (XX - CU) / (1 - CU); cell = np.floor(pu * 2) + 2 * np.floor(VV * 2); qx = ((pu * 2) % 1 - .5) * 2; qv = (VV * 2) % 1; P_ = ~cp
tip = np.where(cell == 0, 1 - .20 * np.abs(qx), np.where(cell == 3, .96 - .10 * tri(qx * 2.2), .97 - .10 * (1 - qx) * .5)); wid = np.where(cell == 0, .94 - .20 * qv, .95); ed = np.minimum((wid - np.abs(qx)) * .5, (tip - qv) * 1.2)
al = np.where(P_ & (ed < 0), 0, al); trim = np.clip(1.5 - np.abs(ed - .055) / .030, 0, 1) * P_; fl = np.cos(qx * 7 + 2 * nA)[..., None] * .5 + .5; pc = lin("#34264E") * (1 - fl) + lin("#584480") * fl; pc = pc * (1 + .2 * nB)[..., None] * (1 - .4 * ss(.6, 1, qv))[..., None]
dm = seg2(qx, qv * 2.2, mirx([[(0, .45, .035), (.34, .95, .035), (0, 1.5, .030)], [(0, .70, .030), (.16, .95, .030), (0, 1.2, .030)], [(0, 1.5, .03), (.2, 1.75, .02)]])) * (cell == 0) * P_; pc = pc * (1 - .75 * dm[..., None]) + lin("#8F6838") * .75 * dm[..., None]
pc = pc * (1 - trim[..., None]) + lin("#C08F42") * (1 + .25 * nB)[..., None] * trim[..., None]; col = np.where(P_[..., None], pc, col); hgt = np.where(P_, trim * 2.2 + .35 * fl[..., 0] + dm * .8, hgt)
save(np.concatenate([srgb(col), al[..., None]], 2).astype(F32), TEX + "/T_HSV_Cloth_D.png", True); save(nrm(hgt, 1.6 * N2 / 2048), TEX + "/T_HSV_Cloth_N.png")
def cape(u, v):
    x = (u - .5) * 2; ax = abs(x); w = .50 + 1.02 * v ** .95; f = math.cos(x * 17 + 1.1 * math.sin(x * 4 + 1)) * (.014 + .092 * v)
    return (math.sin(x * 1.25) / math.sin(1.25) * w + .04 * math.sin(v * 5 + x * 3) * v, .30 - .30 * ax ** 2.6 * (1 - .55 * v) + .62 * v ** 1.15 * (1 - .22 * ax * ax) + f, 2.86 - .10 * ax ** 2 - v * (2.16 + .05 * math.cos(x * 6)))
def cw(u, v, p):
    x = (u - .5) * 2; c = max(0, 1 - abs(x) / .62); sd = "L" if x > 0 else "R"; t = v * 3 - .35; a = max(0, min(1, .5 - t * 1.4)); W = {"Spine_03": a}
    for nm, k in (("C", c), (sd, 1 - c)):
        for i in (1, 2, 3):
            e = t - (i - 1); q = 1. if (i == 3 and e > 0) or (i == 1 and e < 0) else max(0, 1 - abs(e)); W[f"Cape_{nm}{i}"] = k * q * (1 - a)
    z = sum(W.values()); return {b: q / z for b, q in W.items()}
cap = grid("cape", cape, 30, 22, (0, 0, CU, 1), cw); uvc = lambda i, j: (CU + (1 - CU) * i / 2, j / 2, CU + (1 - CU) * (i + 1) / 2, (j + 1) / 2)
def panel(a0, a1, ztop, zbot, flare, lean=0.):
    def f(u, v): a = math.radians(a0 + (a1 - a0) * u); R_ = flare * v ** 1.2; return ((.285 + R_) * math.sin(a) + lean * v * math.copysign(1, a0 + a1), -(.222 + R_ * 1.1) * math.cos(a) - .012 * math.cos(u * 14) * v, ztop + (zbot - ztop) * v)
    return f
front = grid("f", lambda u, v: ((u - .5) * (.40 - .02 * v), -.262 - .11 * v ** .8 + .25 * (u - .5) ** 2 - .006 * math.cos(u * 12), 1.93 - .95 * v), 6, 10, uvc(0, 0), lambda u, v, p: {"Pelvis": max(0, 1 - v * 2.2), "Loin": min(1, v * 2.2)})
lg = lambda q: (lambda u, v, p: {"Pelvis": max(0, 1 - v * 1.3), "Leg_01." + q: min(1, v * 1.3)}); bits = [front]; fl_ = lambda U, q: U if q > 0 else (U[2], U[1], U[0], U[3])
for q, sg in (("L", 1), ("R", -1)): bits += [grid("p", panel(sg * 20, sg * 74, 1.92, 1.36, .13, .02), 5, 7, fl_(uvc(1, 0), sg), lg(q)), grid("p", panel(sg * 62, sg * 122, 1.92, 1.30, .17, .02), 5, 7, fl_(uvc(0, 1), sg), lg(q))]
bits.append(grid("p", panel(-236, -124, 1.92, 1.22, .10), 7, 7, uvc(1, 1), lambda u, v, p: {"Pelvis": 1 - .5 * v, "Leg_01.L": .25 * v, "Leg_01.R": .25 * v}))

# ================================================================ rig
B0 = [("Root", None, (0, 0, 0), (0, .3, 0)), ("Pelvis", "Root", (0, .02, 1.88), (0, .02, 2.08)), ("Spine_01", "Pelvis", (0, .02, 2.08), (0, .02, 2.28)), ("Spine_02", "Spine_01", (0, .02, 2.28), (0, .02, 2.50)), ("Spine_03", "Spine_02", (0, .02, 2.50), (0, .02, 2.82)), ("Neck", "Spine_03", (0, .02, 2.84), (0, -.04, 3.04)), ("Head", "Neck", (0, -.04, 3.04), (0, -.08, 3.44)), ("Crown", "Head", (0, -.08, 3.44), (0, -.08, 3.70)), ("Core", "Spine_03", (CX, -.22, CZ), (CX, -.36, CZ)),
    ("Shoulder*", "Spine_03", (.12, .03, 2.80), (.54, .015, 2.70)), ("UpperArm*", "Shoulder*", (.565, .015, 2.67), (.745, .045, 2.22)), ("ForeArm*", "UpperArm*", (.745, .045, 2.22), (.800, -.135, 1.70)), ("Hand*", "ForeArm*", (.800, -.135, 1.70), (.80, -.18, 1.55)), ("Finger*", "Hand*", (.80, -.215, 1.51), (.80, -.22, 1.32)),
    ("Leg_01*", "Pelvis", (.14, .02, 1.78), (.17, .04, 1.12)), ("Leg_02*", "Leg_01*", (.17, .04, 1.12), (.12, .02, .40)), ("Loin", "Pelvis", (0, -.25, 1.84), (0, -.34, 1.0)), ("RingRoot", "Root", RC, (0, RC[1], RC[2] + .3))]
for nm, X0 in (("C", ((0, .32, 2.62), (0, .48, 1.95), (0, .70, 1.30), (0, .88, .72))), ("L", ((.62, .18, 2.58), (.88, .36, 1.93), (1.12, .56, 1.28), (1.34, .72, .70))), ("R", ((-.62, .18, 2.58), (-.88, .36, 1.93), (-1.12, .56, 1.28), (-1.34, .72, .70)))):
    for i in range(3): B0.append((f"Cape_{nm}{i + 1}", f"Cape_{nm}{i}" if i else "Spine_03", X0[i], X0[i + 1]))
for i in range(4): a = math.radians(45 + 90 * i); B0.append((RN[i], "RingRoot", (RC[0] + .7 * math.sin(a), RC[1], RC[2] + .7 * math.cos(a)), (RC[0] + .95 * math.sin(a), RC[1], RC[2] + .95 * math.cos(a))))
BONES = mirror_bones(B0); arm = rig("Rig_HacSuongVuong", BONES); names = [b[0] for b in BONES]; print("[BONES]", len(names))
skinq(s, body, arm, names); skinq(m, mask, arm, names, 0, .01); skinq(h, cowl, arm, names, 3, .05)
V = verts(ring); a = (np.degrees(np.arctan2(V[:, 0] - RC[0], V[:, 2] - RC[2])) % 360) // 90; W = np.zeros((len(V), len(names)))
for isl in islands(ring): W[isl, names.index(RN[int(np.bincount(a[isl].astype(int)).argmax())])] = 1
skin(ring, arm, W, names, smooth=0)
cm = clothmat("M_HSV_Cloth", TEX + "/T_HSV_Cloth"); [o.data.materials.append(cm) for o in [cap] + bits]; cloth = join([cap] + bits, "HSV_Cloth", arm)
# loi nguc: tinh the vo, xuong Core keo to nho
bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2, radius=.050, location=(CX, -.238, CZ)); core = bpy.context.object; rnd = random.Random(4)
for v in core.data.vertices: v.co *= rnd.uniform(.72, 1.18); v.co.z *= 1.18; v.co.y *= .55
cmn = bpy.data.materials.new("M_HSV_Core"); cmn.use_nodes = True; p = next(n for n in cmn.node_tree.nodes if n.type == 'BSDF_PRINCIPLED'); p.inputs["Base Color"].default_value = (.62, .35, 1, 1); p.inputs["Emission Color"].default_value = (.75, .42, 1, 1); p.inputs["Emission Strength"].default_value = 1.1; core.data.materials.append(cmn)
bpy.ops.object.select_all(action='DESELECT'); core.select_set(True); bpy.context.view_layer.objects.active = core; bpy.ops.object.transform_apply(location=True, rotation=True, scale=True); core.vertex_groups.new(name="Core").add(list(range(len(core.data.vertices))), 1, 'REPLACE'); core = join([core], "HSV_Core", arm)
smoke_tex(TEX + "/T_C5_HacSuong_D.png", "#1C1526", "#3A2752", "#6B4A99"); K_ = Smoke()
for p, d, L_, r_, b, ph, hk, u in (((.30, .05, 1.15), (.6, .1, -1), .62, .085, "Leg_01*", .6, 130, (1, 0, 0)), ((.18, -.12, .95), (.25, -.2, -1), .60, .080, "Leg_02*", 2.6, -120, (1, 0, 0)), ((.10, .16, .95), (.2, .5, -1), .66, .085, "Leg_02*", .8, 130, (0, 1, 0)), ((.42, .10, 1.10), (.9, .2, -.6), .48, .060, "Leg_01*", 2.4, 140, (0, 0, 1))):
    K_.add(p, d, L_, r_, b, ph=ph, hook=hk, mir=1, up=u, lag="Leg_02*", lagw=.6, seg=8)
K_.add((-.03, .0, .62), (-.15, -.05, -1), .62, .080, "Leg_02.L", up=(1, 0, 0), ph=1.2, hook=-110, seg=9); K_.add((.05, .1, .7), (.4, .5, -.9), .60, .075, "Leg_02.R", up=(1, 0, 0), ph=2.8, hook=140, seg=8)
for p, d, L_, r_, b, ph, hk in (((.84, .04, 1.98), (.5, .5, .5), .30, .036, "ForeArm*", .6, 120), ((.62, .18, 2.72), (.35, .8, .6), .42, .055, "Shoulder*", 2.4, -110)): K_.add(p, d, L_, r_, b, ph=ph, hook=hk, mir=1, up=(.2, .2, 1), seg=7)
K_.build("HSV_Smoke", TEX + "/T_C5_HacSuong_D.png", names, arm); rename_bones(arm)
OBS = [o for o in bpy.context.scene.objects if o.type == 'MESH' and o.parent == arm]; print("[TRIS]", sum(len(o.data.polygons) for o in OBS), [(o.name, len(o.data.polygons)) for o in OBS])
bpy.ops.wm.save_as_mainfile(filepath=HERE + "/HacSuongVuong_model.blend")
turn("hsv", (0, .1, 2.1), 4.5, (700, 920), close=((0, -.1, 3.0), (.35, -1, .08), 2.0))
