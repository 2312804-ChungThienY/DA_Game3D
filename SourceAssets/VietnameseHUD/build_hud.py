# Dựng và render toàn bộ sprite HUD Việt Nam.
# blender -b --factory-startup -P build_hud.py -- <thư mục PNG> <file .blend hoặc -> [tên sprite ...]
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); sys.dont_write_bytecode = True
from hud_kit import *
argv = sys.argv[sys.argv.index("--") + 1:]
OUT, BLEND, ONLY = argv[0], argv[1], set(argv[2:])

BRONZE = metal('M_DongCo', lin('#C39C5E'), lin('#5F472A'), rough=.40); BRONZE_HI = metal('M_DongCo_Sang', lin('#E6C892'), lin('#85663A'), rough=.36)
BRONZE_DK = metal('M_DongCo_Toi', lin('#80643F'), lin('#2A1F13'), rough=.55); PETAL = metal('M_CanhDong', lin('#B79463'), lin('#4E3A22'), rough=.52, ao=.16); PETAL_HI = metal('M_CanhDong_Sang', lin('#D6B682'), lin('#6E5431'), rough=.46); RECESS = metal('M_KheToi', lin('#4A3720'), lin('#1C140B'), rough=.62, metallic=.6)
BRONZE_FL = metal('M_DongCo_MoTrai', lin('#C99D52'), lin('#6E5128'), fade=('X', -384, 384, [(0.02, A(0)), (.45, A(.75)), (.7, A(1))]))
BRONZE_F2 = metal('M_DongCo_MoHaiDau', lin('#C99D52'), lin('#6E5128'), fade=('X', -384, 384, [(0.01, A(0)), (.22, A(1)), (.78, A(1)), (.99, A(0))]))
BRONZE_WV = metal('M_DongCo_Song', lin('#D9AE66'), lin('#8A6632')); STEEL_WAVE = metal('M_SongDa', lin('#7D8A7E'), lin('#26322E'), rough=.45, metallic=.45)
JADE_SOLID = jade('M_NgocSonMai_Dac', .97, h=80); JADE_SLOT = jade('M_NgocSonMai_O', .94, h=180, top='#245A50'); JADE_FULL = jade('M_NgocSonMai_Bang', .86, h=256)
JADE_QUEST = jade('M_NgocSonMai_MoTrai', fade=('X', -384, 384, [(0.0, A(0)), (.10, A(.58)), (.35, A(.72)), (.75, A(.85)), (1, A(.90))]), h=256)
JADE_TIDE = jade('M_NgocSonMai_MoHaiDau', fade=('X', -384, 384, [(0.0, A(0)), (.16, A(.93)), (.84, A(.93)), (1, A(0))]), h=96, top='#0E3840', bot='#081E23')
JADE_PILL = jade('M_NgocSonMai_Goi', .70, h=64, coat=.1); JADE_LINE = plain('M_VienNgoc', lin('#4F8074'), emis=.35)
WHITE = glow('M_Mask', (1, 1, 1, 1)); IVORY = metal('M_Icon_NgaVang', lin('#FBE3B0'), lin('#B98B48'), rough=.4, metallic=.25, bump=.03)
GOLD_LIT = metal('M_VangSang', lin('#FFE09A'), lin('#C07F24'), emis=lin('#FFB84A'), es=.35, rough=.3)
SUN_BASE = radial('M_MatTroi_Nen', [(0, lin('#FFE9A0')), (.30, lin('#E9A63C')), (.85, lin('#A8641F')), (1, lin('#7A4516'))], 88, [(0, A(1)), (1, A(1))])
SUN_RAY = glow('M_MatTroi_Tia', lin('#FFE79C')); SUN_RAY2 = glow('M_MatTroi_Tia2', lin('#FFCB62')); SUN_CORE = glow('M_MatTroi_Loi', lin('#FFFBE2'), 1.15)

# ---- 1. Cụm trạng thái
T35 = tan(radians(35)); BW, BH, CAP = 758, 88, 40
def bar_outer(): return [(-BW/2, -BH/2), (BW/2 - BH*T35, -BH/2), (BW/2, BH/2), (-BW/2, BH/2)]
def bar_inner(g=0):
    y0, y1 = -BH/2 + 10 - g, BH/2 - 10 + g; x = lambda y: BW/2 - CAP - (BH/2 - y)*T35 + g
    return [(-BW/2 + 8 - g, y0), (x(y0), y0), (x(y1), y1), (-BW/2 + 8 - g, y1)]

def sun(z, R):
    wire(circ(R-2), 1.3, z+1, SUN_RAY, True); wire(circ(R-9), 1.0, z+1, SUN_RAY2, True)
    star = lambda a, b: [((a if i % 2 == 0 else b)*cos(pi*i/12+pi/2), (a if i % 2 == 0 else b)*sin(pi*i/12+pi/2)) for i in range(24)]
    P = star(R*.80, R*.40); flat_poly(P, z+2, SUN_RAY2); wire(P, 1.5, z+3, SUN_RAY, True); wire(star(R*.62, R*.33), 1.0, z+3, SUN_RAY, True)
    for i in range(12): flat_poly(rot([(-5, R*.83), (5, R*.83), (0, R*.62)], 360*(i+.5)/12), z+2, SUN_RAY)
    flat_poly(star(R*.36, R*.21), z+6, SUN_CORE)

def medallion():
    shape([circ(252), circ(206)], 0, 26, BRONZE, 7, True, 4); shape([circ(244), circ(236)], 24, 5, BRONZE_HI, 2, True)
    shape([circ(224), circ(212)], 22, 7, BRONZE_HI, 2.5, True); shape(circ(212), 0, 5, RECESS, 1, True)
    for i in range(72): a = 2*pi*i/72; shape(circ(2.6, 10, 230*cos(a), 230*sin(a)), 22, 6, BRONZE_HI, 1.2, True)
    for i in range(8): a = radians(112.5+45*i); petal(108, 44, 6, 9, BRONZE, (cos(a)*94, sin(a)*94), 22.5+45*i, rim=3.6, mat2=BRONZE_DK); petal(80, 30, 12, 7, BRONZE, (cos(a)*98, sin(a)*98), 22.5+45*i, rim=2.2, mat2=BRONZE_DK)
    for i in range(8):
        a = radians(45*i+90)
        petal(122, 47, 15, 13, PETAL_HI, (cos(a)*82, sin(a)*82), 45*i, rim=4.4, mat2=PETAL, lift=-6)
        petal(92, 34, 23, 9, PETAL_HI, (cos(a)*88, sin(a)*88), 45*i, rim=2.6, mat2=PETAL, lift=-5, vein=False); petal(62, 19, 31, 9, PETAL_HI, (cos(a)*92, sin(a)*92), 45*i, rim=2.2, mat2=PETAL_HI, lift=-4)
    shape([circ(100), circ(80)], 6, 34, BRONZE, 6, True, 4); shape([circ(95), circ(89)], 38, 5, BRONZE_HI, 2, True)
    flat(circ(84), 22, SUN_BASE); sun(24, 76)
def med_glow():
    flat(circ(250), 1, radial('M_HaoQuang', [(0, lin('#FFF7D0')), (.3, lin('#FFD466')), (1, lin('#FF9A2A'))], 250, [(0, A(.95)), (.30, A(.75)), (.44, A(.34)), (.75, A(.10)), (1, A(0))]))
    for i in range(12): flat(rot([(-9, 60), (9, 60), (0, 190)], 30*i), 2, glow('M_TiaHaoQuang', lin('#FFE08A'), 1, .16))
    sun(3, 76)
def med_low():
    n = N('M_VienDo'); flat(circ(256), 0, n.emit_alpha(lin('#E2382B'), 1, n.ramp([(.70, A(0)), (.84, A(.55)), (.93, A(.95)), (.965, A(.55)), (1, A(0))], n.radius(256)).outputs[0]))
def bracket():
    o = [(-120, -118), (60, -118), (92, -98), (118, -98), (118, 98), (92, 98), (60, 118), (-120, 118)]
    shape(o, 0, 10, BRONZE_DK, 3); shape([inset(o, 5), inset(o, 10)], 8, 5, BRONZE, 1.6); flat(inset(o, 12), 10.5, RECESS)

def bar_frame():
    o, i = bar_outer(), bar_inner(); shape([o, i], 0, 16, BRONZE, 4, False, 3); shape([inset(o, 3.2), inset(o, 5.4)], 14, 4, BRONZE_HI, .9)
    for off, w, mt in ((CAP*.36, 4, BRONZE_HI), (CAP*.62, 2.2, RECESS)): shape(stroke([(BW/2-(BH/2-y)*T35-off, y) for y in (-BH/2+7, BH/2-7)], w), 14, 5, mt, .9)
    shape([inset(i, -2.5), i], 13, 3, BRONZE_HI, .8)
def harden(name):
    """Ảnh Mask chỉ có trong/đục: alpha rác của bước khử nhiễu làm Stencil lộ chấm màu ngoài khung."""
    if 'Mask' not in name: return
    import numpy as np
    path = os.path.join(OUT, name + '.png'); img = bpy.data.images.load(path, check_existing=False)
    px = np.array(img.pixels[:], dtype=np.float32).reshape(-1, 4); px[:, 3] = (px[:, 3] >= .5); px[:, :3] = 1
    img.pixels = px.ravel().tolist(); img.filepath_raw = path; img.file_format = 'PNG'; img.save(); bpy.data.images.remove(img)

def bar_mask(): flat(bar_inner(3), 0, WHITE)
def zig(x0, x1, y, amp, step): return [(x0+k*step, y + (amp if k % 2 else 0)) for k in range(int((x1-x0)/step)+1)]
YS = [(0, A(.48)), (.14, A(.62)), (.34, A(.80)), (.60, A(1.0)), (.80, A(1.18)), (.865, A(1.55)), (.90, A(1.0)), (1, A(.8))]
NUI = [(60, -34, 34), (120, -22, 34), (-20, -46, 30), (170, -8, 32)]      # răng cưa núi, đã nén X để khi kéo giãn trong Unity vẫn cân
def fill_hp():
    flat(rect(768, 96), 0, lacquer('M_Fill_Mau', [(0, lin('#7A1C18')), (.45, lin('#9E2620')), (.80, lin('#B8322A')), (.93, lin('#E0493A')), (1, lin('#F0705A'))], YS))
    for k, (x0, y, a) in enumerate(NUI): flat_stroke(zig(x0, 384, y, a, 21), 2.4, 1+k*.2, glow('M_Van_Nui', lin('#FF9C86'), 1, .30))
def fill_st():
    flat(rect(768, 96), 0, lacquer('M_Fill_TheLuc', [(0, lin('#1F5933')), (.5, lin('#2E7344')), (.82, lin('#3B8C52')), (.95, lin('#62B878')), (1, lin('#7CCB8E'))], YS)); c = .78
    for q, (cx, cy) in enumerate([(120, -44), (205, -44), (290, -44), (162, -16), (247, -16), (332, -16)]):
        for r in (40, 29, 18): flat_stroke([(cx+(x-cx)*c, y) for x, y in arc(cx, cy, r, 12, 168, 20)], 2.4, 1+q*.2+r*.01, glow('M_Van_Song', lin('#B9F2C4'), 1, .30))
def fill_la():
    flat(rect(768, 96), 0, lacquer('M_Fill_DenSen', [(0, lin('#B56F1A')), (.45, lin('#CC8526')), (.8, lin('#E8A638')), (.95, lin('#FFD06A')), (1, lin('#FFE29A'))], YS)); c, cx, cy = .89, 225, -42
    for a, L, W in [(0, 76, 19), (27, 72, 18), (-27, 72, 18), (54, 70, 16), (-54, 70, 16), (78, 72, 13), (-78, 72, 13)]:
        flat_stroke([(cx+x*c, cy+y) for x, y in rot(petal_line(L, W), a)], 2.2, 1+abs(a+1)*.01, glow('M_Van_Sen', lin('#FFF0BE'), 1, .55))
    sp = glow('M_DomSang', lin('#FFF8DA'), 1, .8); random.seed(4)
    for k in range(16):
        x, y, r = random.uniform(0, 330), random.uniform(-30, 30), random.uniform(1.2, 3.2)
        flat([(x-r*2.2*c, y), (x, y-r*.5), (x+r*2.2*c, y), (x, y+r*.5)], 2, sp); flat([(x, y-r*2.2), (x+r*.5*c, y), (x, y+r*2.2), (x-r*.5*c, y)], 2.1, sp)
def fill_trail(): flat(rect(768, 96), 0, lacquer('M_Fill_Duoi', [(0, lin('#E9D9AE')), (1, lin('#FFF3CF'))], YS))
def track():
    flat(rect(768, 96), 0, lacquer('M_Ranh', [(0, lin('#33251A')), (1, lin('#57412A'))], [(0, A(1.1)), (.2, A(.95)), (.7, A(.8)), (.88, A(.45)), (1, A(.3))]))
    for k, (x0, y, a) in enumerate(NUI): flat_stroke(zig(x0, 384, y, a, 21), 2.4, 1+k*.2, glow('M_Van_Ranh', lin('#B28E5C'), 1, .22))

# ---- 2. Bảng mục tiêu, dải tên chương
def quest():
    flat(rect(752, 240), 0, JADE_QUEST)
    for s in (1, -1): flat(rect(752, 4.5, 0, s*120), 4, BRONZE_FL); flat(rect(752, 1.6, 0, s*111), 4, BRONZE_FL); meander_corner(2, BRONZE, 374, s*118, 7.4, 5.6, 1, s)
    shape(rect(4.5, 60, 374, 0), 2, 5, BRONZE, 1.2); shape(rect(1.8, 64, 364, 0), 2, 3, BRONZE, .5)
def quest4():
    flat(rect(744, 236), 0, JADE_FULL); frame(rect(752, 240), 4.5, 2, 6, BRONZE, 1.4); frame(rect(730, 218), 1.8, 1, 3, BRONZE, .5)
    for sx in (1, -1):
        for sy in (1, -1): meander_corner(3, BRONZE, sx*374, sy*118, 7.4, 5.6, sx, sy)
def banner(w, h, t): o = hexa(w, h, t); frame(o, 7, 2, 13, BRONZE, 3); frame(inset(o, 9.8), 2.2, 2, 7, BRONZE_HI, .8); flat(inset(o, 3), 1, JADE_SOLID)
def ribbon():
    banner(404, 70, 30)
    for d in (1, -1):
        chevrons(d*196, 0, 62, 2, 13, 5.5, 2, BRONZE, d); shape(mv(rot(rect(17, 17), 45), d*238, 0), 2, 10, BRONZE, 3); shape(mv(rot(rect(7, 7), 45), d*238, 0), 10, 4, RECESS, 1)
        for x, w, h in ((128, 34, 22), (154, 30, 30)): shape(stroke([(d*(x-w/2), -24), (d*x, -24+h), (d*(x+w/2), -24)], 2.2), 2, 3, JADE_LINE, .6)
        shape(stroke([(d*146, -24), (d*154, -9), (d*162, -24)], 2.), 2, 3, JADE_LINE, .5)
def diamond(): shape(rot(rect(40, 40), 45), 0, 12, GOLD_LIT, 6)

# ---- 3. Ô vật phẩm, gợi ý phím
def octagon():
    oc = lambda r: circ(r, 8, a0=pi/8)
    d = rot(rect(176, 176), 45); frame(d, 7, 0, 12, BRONZE, 2.6); frame(inset(d, 10), 3, 0, 9, BRONZE_DK, 1)
    q = chamfer(190, 190, 8); shape([inset(q, 3), oc(88)], 0, 5, BRONZE_DK, .5); frame(q, 7, 1, 13, BRONZE, 2.6); frame(inset(q, 10), 3, 1, 10, BRONZE_HI, 1)
    flat(oc(94), 6.5, JADE_SLOT); shape([oc(101), oc(88)], 3, 18, BRONZE, 4, False, 3); shape([oc(98), oc(95)], 19, 4, BRONZE_HI, 1); shape([oc(82), oc(79.5)], 5, 4, JADE_LINE, .7)
def badge(): shape([circ(46), circ(36)], 0, 14, BRONZE, 4, True, 3); shape(circ(38), 0, 6, plain('M_HuyHieuDo', lin('#7A1C18'), .5, emis=.25), 1, True); shape([circ(34), circ(32)], 4, 3, BRONZE_HI, .7, True)
def pouch(empty=False):
    red = plain('M_VaiXam' if empty else 'M_VaiDo', lin('#77787A' if empty else '#A62F26'), .66, emis=.08, bump=.22, scale=40); nt, nv = 120, 60; V, F = [], []
    prof = [(0, 10), (.02, 40), (.08, 62), (.20, 76), (.34, 78), (.50, 68), (.64, 46), (.735, 27), (.77, 25), (.81, 30), (.90, 46), (.97, 52), (1, 49)]
    def R(v):
        for (a, ra), (b, rb) in zip(prof, prof[1:]):
            if v <= b: u = (v-a)/(b-a); u = u*u*(3-2*u); return ra+(rb-ra)*u
        return prof[-1][1]
    for i in range(nv+1):
        v = i/nv; fold = min(1, max(0, (v-.35)/.4))
        for j in range(nt):
            a = 2*pi*j/nt; r = R(v)*(1+.10*fold*cos(11*a+1.2*sin(3*a))+.018*sin(5*a+v*9)); top = 7*sin(6*a)*max(0, v-.9)*10
            V.append((r*cos(a)*S, (-92+v*182+top)*S, r*sin(a)*.62*S))
    for i in range(nv):
        for j in range(nt): F.append((i*nt+j, i*nt+(j+1)%nt, (i+1)*nt+(j+1)%nt, (i+1)*nt+j))
    m = bpy.data.meshes.new('TuiVai'); m.from_pydata(V, [], F); m.shade_smooth(); put(bpy.data.objects.new('TuiVai', m), red, (-4, 2, 20))
    cord = metal('M_DayThungXam' if empty else 'M_DayThung', lin('#A8A7A2' if empty else '#E3BE82'), lin('#4D4D4F' if empty else '#6B4A22'), metallic=.1, rough=.7)
    for y in (44, 50, 56): wire([(-4+29*cos(a), y+3*sin(a), 20+20*sin(a)) for a in [2*pi*i/40 for i in range(40)]], 4., 0, cord, True, 1)
    for P in (bez((20, 50), (48, 66), (60, 44), (74, 36), 16), bez((20, 48), (40, 40), (46, 24), (64, 14), 16)): wire([(x, y, 42) for x, y in P], 3, 0, cord, squash=1)
    for x, y, a in ((78, 33, -35), (68, 11, -45)): shape(mv(rot([(-4, 5), (4, 5), (7, -11), (-7, -11)], a+80), x, y), 40, 8, BRONZE_HI, 2)
    g = metal('M_SenXam', lin('#A9A9A6'), lin('#55565A'), metallic=.2) if empty else None; lotus(-4, -28, 84, 70, g or BRONZE_HI, rim=1.5, mat2=g or GOLD_LIT)
def pill():
    rr = lambda w, h, r: [p for cx, cy, a in ((w/2-r, h/2-r, 0), (-w/2+r, h/2-r, 90), (-w/2+r, -h/2+r, 180), (w/2-r, -h/2+r, 270)) for p in arc(cx, cy, r, a, a+90, 8)]
    flat(rr(250, 58, 12), 0, JADE_PILL); shape([rr(252, 60, 13), rr(247, 55, 10.5)], 1, 3, JADE_LINE, .8, True)
def prompt():
    banner(434, 86, 40)
    for d in (1, -1):
        chevrons(d*212, 0, 74, 2, 14, 6, 2, BRONZE, d); shape(stroke([(d*188, -30), (d*203, 0), (d*188, 30)], 2.), 2, 3, JADE_LINE, .5); shape(mv(rot(rect(9, 9), 45), d*186, 0), 2, 4, JADE_LINE, 1)
        for s in (1, -1): shape(stroke([(d*120, s*31), (d*166, s*31), (d*172, s*24), (d*160, s*24)], 2.), 2, 3, JADE_LINE, .5)
def hexbadge(): o = circ(60, 6, a0=pi/2); frame(o, 7, 2, 14, BRONZE, 3); frame(inset(o, 10), 2.2, 2, 8, BRONZE_HI, .8); flat(inset(o, 4), 1, JADE_SOLID)

# ---- 4. Thanh máu trùm
BX, BY = 372, -8
def boss_in(g=0): return mv(hexa(2*BX+2*g, 50+2*g, 24+g*.4), 0, BY)
def boss():
    o = mv(rect(840, 70), 0, BY); shape([o, boss_in()], 2, 16, BRONZE, 4.5, False, 3); shape([inset(o, 3.5), inset(o, 6)], 16, 4, BRONZE_HI, 1); shape([boss_in(4), boss_in()], 15, 4, BRONZE_HI, 1)
    for d in (1, -1):
        c = [(d*x, y+BY) for x, y in [(368, 46), (430, 50), (446, 40), (470, 40), (482, 24), (505, 0), (482, -24), (470, -40), (446, -40), (430, -50), (368, -46), (398, 0)]]
        shape(c, 0, 11, BRONZE_DK, 2); frame(c, 7, 8, 14, BRONZE, 3.2); frame(inset(c, 10), 2., 8, 8, BRONZE_HI, .7)
        for row in range(5):       # vảy sóng nước
            for k in range(4):
                cx, cy = (412 if row % 2 == 0 else 421)+k*18, BY-32+row*13
                if abs(cy+4-BY) > 34-max(0, cx-452)*.75 or cx < 402+(1-abs(cy-BY)/46)*18: continue
                for r in (9, 5.5, 2.4): wire([(d*x, y) for x, y in arc(cx, cy, r, 0, 180, 12)], 1.15, 11+row*.1, STEEL_WAVE)
        for s in (1, -1): scroll(d*470, s*32+BY, 11, 1.2, (90+d*s*110) if d > 0 else (90+s*d*110), -d*s, 2.6, 18, BRONZE_HI)
        shape([(d*a, b+BY) for a, b in ((482, 0), (494, 8), (508, 0), (494, -8))], 16, 8, BRONZE_HI, 2.5)
        lotus(d*96, 45, 54, 16, BRONZE_HI, rim=1.3, mat2=BRONZE)
        for x, r in ((138, 15), (170, 12), (200, 10)):
            for q in (r, r*.62, r*.28): wire([(d*a, b) for a, b in arc(x, 27, q, 0, 180, 18)], 2.0 if q == r else 1.4, 12, BRONZE_HI if q == r else BRONZE)
        scroll(d*222, 36, 9, 1.3, -90, d, 2.3, 12, BRONZE_HI, [(d*196, 27), (d*210, 27)])
    for i in range(1, 12):     # nửa mặt trời Đông Sơn
        a = 180*i/12-90; L, k, mt = (51, 5.2, BRONZE_HI) if i % 2 == 0 else (41, 4, BRONZE); shape(mv(rot([(-k, 22), (k, 22), (0, L)], a), 0, 27), 8, 9, mt, 1.6)
    half = lambda r: arc(0, 27, r, 0, 180, 40); shape(half(27), 8, 15, BRONZE, 4, False, 3); shape(half(20)+half(16)[::-1], 22, 4, BRONZE_HI, 1); flat(half(14), 23.5, GOLD_LIT)
    p = [(-190, BY-32), (190, BY-32), (164, BY-66), (-164, BY-66)]; shape(p, 0, 8, BRONZE_DK, 2); frame(p, 4.5, 3, 9, BRONZE, 2); flat(inset(p, 3), 8.6, JADE_SOLID)
    for d in (1, -1): shape([(d*196, BY-33), (d*226, BY-33), (d*206, BY-52), (d*184, BY-52)], 1, 9, BRONZE, 2)
def boss_lines(mat):
    for d in (1, -1):
        for k in range(3): flat_stroke([(d*x, y) for x, y in zig(120+k*26, 380, BY-30+k*13, 20, 17)], 2.2, 1+k*.2, mat)
def boss_fill():
    xs = [(0, lin('#F0604A')), (.06, lin('#B8322A')), (.5, lin('#A02721')), (.94, lin('#B8322A')), (1, lin('#F0604A'))]; ys = [(0, A(.4)), (.18, A(.6)), (.5, A(.95)), (.72, A(1.15)), (.80, A(1.6)), (.85, A(1.0)), (1, A(.8))]
    flat(rect(1024, 160), 0, lacquer('M_Fill_Trum', xs, ys, 396, BY-29, BY+29)); boss_lines(glow('M_Van_Trum', lin('#FF9C86'), 1, .26))
def boss_mask(): flat(boss_in(2.5), 0, WHITE)
def boss_track(): flat(rect(1024, 160), 0, lacquer('M_Ranh_Trum', [(0, lin('#241712')), (1, lin('#2E1D16'))], [(0, A(1.1)), (1, A(.6))], 512)); boss_lines(glow('M_Van_RanhTrum', lin('#A8805A'), 1, .16))

# ---- 5. Ấn Núi (C3)
def rune(level):
    rock = plain('M_Da_%d' % level, lin(['#6C6E6E', '#8C7050', '#B48A58'][level]), .8, emis=.03 if level < 2 else .10, bump=.75, scale=5.)
    H, a, W, D, tp = [30, 46, 62][level], radians(38), 47, 40, .84
    V = [(-W, -D, 0), (W, -D, 0), (W, D, 0), (-W, D, 0), (-W*tp, -D*tp, H), (W*tp, -D*tp, H), (W*tp, D*tp, H), (-W*tp, D*tp, H)]
    m = bpy.data.meshes.new('KhoiDa'); m.from_pydata([tuple(x*S for x in v) for v in V], [], [(0, 3, 2, 1), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)])
    M = Matrix(((1, 0, 0), (0, sin(a), cos(a)), (0, -cos(a), sin(a)))).to_4x4()      # khối thật, trục đứng nghiêng về camera
    o = put(bpy.data.objects.new('KhoiDa', m), rock, (0, -56 + D*sin(a), 60)); o.rotation_euler = M.to_euler()
    b = o.modifiers.new('B', 'BEVEL'); b.width = 5.5*S; b.segments = 3; s = o.modifiers.new('S', 'SUBSURF'); s.subdivision_type = 'SIMPLE'; s.levels = s.render_levels = 5
    t = bpy.data.textures.new('NhieuDa', 'CLOUDS'); t.noise_scale = .22; t.noise_depth = 4; d = o.modifiers.new('D', 'DISPLACE'); d.texture = t; d.strength = .055; d.mid_level = .5
    gm = [plain('M_Khac_0', lin('#3C4040'), .9), metal('M_Khac_1', lin('#D9AE68'), lin('#7A5529'), rough=.4), glow('M_Khac_2', lin('#FFC25E'), 1.25)][level]
    def onblock(lines, w, front=False):
        for P in lines:
            c = curve2d([stroke(P, w)], 'BOTH'); c.extrude = 1.2*S; c.bevel_depth = .4*S; ob = put(bpy.data.objects.new('KhacNui', c), gm)
            L = Matrix.Translation((0, 0, (H+.6)*S)) if not front else Matrix.Translation((0, -D*(1-(1-tp)*.5)*S-.025, H*.5*S)) @ Matrix.Rotation(pi/2, 4, 'X')
            ob.matrix_world = Matrix.Translation(o.location) @ M @ L
    onblock([[(-26, -14), (-13, 9), (-8, 1), (2, 22), (14, 0), (18, 6), (28, -14)], [(-10, -14), (1, 8), (12, -14)]], 2.9)
    if level: onblock([[(-32, -24), (32, -24), (32, 25), (-32, 25), (-32, -24)]], 1.6)
    if level == 2:
        onblock([[(s*39, -20), (s*39, 4), (s*28, 15)] for s in (1, -1)] + [[(s*31, -20), (s*31, -5), (s*24, 2)] for s in (1, -1)], 2.6, True)
        flat(circ(64), -40, radial('M_Quang_An', [(0, lin('#FFB04A')), (1, lin('#F28C28'))], 64, [(0, A(.75)), (.62, A(.55)), (1, A(0))]))

# ---- 6. Mực nước, triều (C4)
def gauge():
    for d in (1, -1):
        shape(rect(9, 214, d*41, 0), 2, 15, BRONZE, 3.6); shape(rect(2.4, 206, d*41, 0), 16, 4, BRONZE_HI, .9)
        shape(chamfer(112, 17, 5, 0, d*113), 4, 18, BRONZE, 4.5); shape(rect(92, 3, 0, d*113), 21, 4, BRONZE_HI, 1); shape(chamfer(96, 8, 2, 0, d*100), 3, 14, BRONZE, 2.5)
        for e in (1, -1): shape(stroke([(e*(46+x*4.1), d*(99-y*5)) for x, y in [(0, 0), (2.4, 0), (2.4, 2.6), (.2, 2.6), (.2, 1.2), (1.3, 1.2)]], 3.), 8, 8, BRONZE_HI, .9)
        shape(rect(74, 4.2, 0, d*32), 6, 6, BRONZE, 1.4)
    n = N('M_Kinh'); flat(rect(74, 200), 4, n.emit_alpha(lin('#D8F4F0'), 1, n.ramp([(0, A(.02)), (.12, A(.22)), (.26, A(.03)), (.8, A(.0)), (.93, A(.14)), (1, A(0))], n.objx('X', -37, 37)).outputs[0]))
def gauge_back(): flat(rect(78, 206), 0, jade('M_LongOng', .9, h=210, top='#0F2A2C', bot='#061212'))
def water():
    n = N('M_Nuoc'); flat(rect(78, 206), 0, n.emit_alpha(n.ramp([(0, lin('#12707F')), (.6, lin('#25B4C0')), (1, lin('#3CE3E6'))], n.objx('Y', -100, 100)).outputs[0], 1, 1.))
    for k in range(9): flat_stroke([(x, -92+k*23+4*sin(x*.14+k*1.9)) for x in range(-30, 31, 3)], 2.2, 1, glow('M_VanNuoc', lin('#BFFBFA'), 1, .5))
def crest():
    P = [(x, 6+4*sin(x*.16)) for x in range(-39, 40, 3)]; flat_poly(P+[(39, -14), (-39, -14)], 0, glow('M_DinhSong', lin('#3CE3E6'))); flat_stroke(P, 4, 1, glow('M_DinhSong2', lin('#E4FFFE'), 1.1))
def level_plate():
    o = chamfer(150, 236, 14); frame(o, 5, 2, 12, BRONZE, 2.6); frame(inset(o, 9), 2, 2, 6, JADE_LINE, .6); flat(inset(o, 3), 1, JADE_FULL)
    for y in (-40, 40): shape(rect(126, 2.6, 0, y), 2, 4, JADE_LINE, .8)
def tide():
    flat(rect(768, 90), 0, JADE_TIDE)
    for s in (1, -1): flat(rect(768, 3, 0, s*44), 3, BRONZE_F2); waves_border(-330, 330, s*33, 6.4, 3, BRONZE_WV, 1.35, s); flat(rect(768, 1.6, 0, s*22.5), 3, BRONZE_F2)
    o1 = metal('M_SenCam', lin('#FF9B4A'), lin('#B2431A'), metallic=.1, rough=.5, emis=lin('#F28C28'), es=.35); o2 = metal('M_SenCam2', lin('#FFC98A'), lin('#E0702C'), metallic=.1, rough=.5, emis=lin('#FFA040'), es=.45)
    h = radial('M_QuangSen', [(0, lin('#FF9A3C')), (1, lin('#F26A1E'))], 44, [(0, A(.55)), (1, A(0))])
    for d in (1, -1): flat(circ(44), 1, h, (d*236, 0)); lotus(d*236, -4, 66, 6, o2, rim=1.5, mat2=o1)

def icons():
    q = bez((0, 26), (8, 50), (52, 54), (52, 18), 18) + bez((52, 18), (52, -8), (22, -28), (0, -50), 14)[1:-1]
    shape(mv(q + [(0, -50)] + [(-x, y) for x, y in q[::-1][:-1]], -192, 0), 0, 14, IVORY, 4, False, 4); hole = plain('M_LongTim', lin('#7A1C18'), .6, emis=.2); lotus(-192, 2, 62, 15, hole, rim=3)
    c = -64; L = lambda P, r: wire([(c+x, y) for x, y in P], r, 10, IVORY, squash=.9)      # người chạy
    shape(circ(10.5, 32, c+20, 36), 0, 16, IVORY, 5, True, 3); L([(12, 18), (6, 8), (0, -4)], 10); L([(10, 19), (-8, 20), (-20, 8)], 5.2); L([(12, 18), (24, 4), (38, 12)], 5.2)
    L([(1, -6), (18, -10), (16, -32), (24, -34)], 6.4); L([(-1, -6), (-10, -24), (-32, -26), (-35, -20)], 6.4)
    for x, y in ((-42, 26), (-46, 2), (-40, -12)): L([(x, y), (x+16, y)], 2.4)
    lotus(64, -2, 108, 4, IVORY, rim=2.6, mat2=GOLD_LIT)
    P = lambda q: mv(q, 192, 0); shape(stroke(P([(-54, -36), (-29, 8), (-18, -8), (3, 40), (22, 0), (31, 12), (54, -36)]), 9), 0, 14, IVORY, 3)
    shape(stroke(P([(-26, -36), (2, 10), (27, -36)]), 8), 0, 12, GOLD_LIT, 2.6); shape(P([(-9, -36), (2, -16), (12, -36)]), 0, 10, IVORY, 2)

ASSETS = [('UI_Medallion_LotusSun', 512, 512, medallion), ('UI_Medallion_Glow', 512, 512, med_glow), ('UI_Medallion_LowHP', 512, 512, med_low), ('UI_Status_Bracket', 256, 256, bracket),
    ('UI_Bar_Frame_Slanted', 768, 96, bar_frame), ('UI_Bar_Mask_Slanted', 768, 96, bar_mask), ('UI_Bar_Track', 768, 96, track), ('UI_Bar_Fill_HP', 768, 96, fill_hp), ('UI_Bar_Fill_Stamina', 768, 96, fill_st), ('UI_Bar_Fill_Lantern', 768, 96, fill_la), ('UI_Bar_Fill_Trail', 768, 96, fill_trail),
    ('UI_Quest_Panel', 768, 256, quest), ('UI_Quest_Panel_Framed', 768, 256, quest4), ('UI_Chapter_Ribbon', 512, 80, ribbon), ('UI_Quest_Diamond', 64, 64, diamond),
    ('UI_Slot_Octagon', 256, 256, octagon), ('UI_Icon_MedPouch', 256, 256, pouch), ('UI_Icon_MedPouch_Empty', 256, 256, lambda: pouch(True)), ('UI_Count_Badge', 96, 96, badge), ('UI_Hint_Pill', 256, 64, pill), ('UI_Prompt_Banner', 512, 96, prompt), ('UI_Badge_Hexagon', 128, 128, hexbadge),
    ('UI_BossBar_Frame', 1024, 160, boss), ('UI_BossBar_Fill', 1024, 160, boss_fill), ('UI_BossBar_Mask', 1024, 160, boss_mask), ('UI_BossBar_Track', 1024, 160, boss_track),
    ('UI_C3_RuneStep_0', 128, 128, lambda: rune(0)), ('UI_C3_RuneStep_1', 128, 128, lambda: rune(1)), ('UI_C3_RuneStep_2', 128, 128, lambda: rune(2)),
    ('UI_C4_WaterGauge', 128, 256, gauge), ('UI_C4_WaterGauge_Back', 128, 256, gauge_back), ('UI_C4_WaterGauge_Fill', 128, 256, water), ('UI_C4_WaterCrest', 128, 32, crest), ('UI_C4_LevelPlate', 160, 256, level_plate), ('UI_C4_TideBanner', 768, 96, tide),
    ('UI_Icons_MiniSheet', 512, 128, icons)]

cam = setup(); os.makedirs(OUT, exist_ok=True); place = lambda i: Vector(((i % 6)*14, -(i // 6)*9, 0)); todo = [(i, *a) for i, a in enumerate(ASSETS) if not ONLY or a[0] in ONLY]
for i, name, w, h, fn in todo: Ctx.col = bpy.data.collections.new(name); scene.collection.children.link(Ctx.col); Ctx.org = place(i); fn()
for i, name, w, h, fn in todo:
    cam.location = place(i) + Vector((0, 0, 5)); cam.data.ortho_scale = max(w, h)*S; scene.render.resolution_x, scene.render.resolution_y = w, h
    scene.render.filepath = os.path.join(OUT, name + '.png'); bpy.ops.render.render(write_still=True); harden(name); print('DONE', name, flush=True)
if BLEND != '-': bpy.ops.wm.save_as_mainfile(filepath=BLEND, compress=True)
