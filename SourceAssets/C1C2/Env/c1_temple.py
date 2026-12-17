# -*- coding: utf-8 -*-
"""Mai dinh Dan Kim Quy ban 2 (ho so C5 muc 1): mot tang mai, cao 6,8 m tren them +1,8 m, 4 cot da nguyen khoi, ngoi vay ca, dau dao thanh manh.
Chan cot giu dung cho cu de khong phai doi collider. Chi xuat lai K_Temple.  sh run.sh c1_temple.py"""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit12 import *
bpy.ops.wm.read_factory_settings(use_empty=True)
H0 = 1.8; SG = "M12_StoneGreen"; p = Prop("Temple", 72); Y = H0; px, zf_, zb = 4.15, -4.9, 2.7; hp = 3.85; zc = (zf_ + zb) / 2; hz = (zb - zf_) / 2; yb = Y + hp + .17
for x in (-px, px):
    for z in (zf_, zb):                                      # cot da nguyen khoi: chan tang bong sen, than thon
        p.push((x, Y, z)); p.box((0, .10, 0), (1.0, .20, 1.0), SG, .04); p.lathe([(.46, .20), (.50, .28), (.48, .38), (.38, .46)], 20, SG); p.lathe([(.335, .44), (.34, 1.4), (.325, 2.4), (.295, hp - .22)], 20, SG); p.lathe([(.30, hp - .24), (.39, hp - .16), (.42, hp - .06), (.40, hp)], 20, SG)
        for y in (.62, hp - .42): p.torus((0, y, 0), .335 if y < 1 else .305, .028, SG, 20, 5, euler(90)) if False else p.lathe([(.35, y - .04), (.37, y), (.35, y + .04)], 20, SG)
        p.pop()
for z in (zf_, zb): p.box((0, yb, z), (px * 2 + 1.1, .32, .28), MWR, .03); p.box((0, yb - .40, z), (px * 2, .18, .16), MWR, .02); [p.band((x, yb - .20, z), (.46, .20, .10), 1, mat=MT, sides=(0, 2)) for x in np.linspace(-3.2, 3.2, 8)]
for x in (-px, px): p.box((x, yb + .04, zc), (.28, .32, hz * 2 + 1.1), MWR, .03); p.box((x, yb - .40, zc), (.16, .18, hz * 2), MWR, .02)
for x in (-px, px):
    for z in (zf_, zb):                                      # bay do mai cham cong
        for d in ((1, 0), (0, 1)): sx, sz = math.copysign(1, x), math.copysign(1, z - zc); p.tube([(x, yb - .55, z), (x + d[0] * sx * .50, yb - .10, z + d[1] * sz * .50), (x + d[0] * sx * 1.0, yb + .10, z + d[1] * sz * 1.0)], [.10, .08, .05], MWR, 6)
        for d in ((-1, 0), (0, -1)): sx, sz = math.copysign(1, x), math.copysign(1, z - zc); p.tube([(x, yb - .85, z), (x + d[0] * sx * .42, yb - .52, z + d[1] * sz * .42), (x + d[0] * sx * .72, yb - .46, z + d[1] * sz * .72)], [.09, .07, .04], MWR, 6)
top = H0 + 6.8; y0 = yb + .12; H = top - .34 - y0; roof_tier(p, 0, zc, y0, px + 1.65, hz + 1.55, 2.35, .16, H, .70); yt = y0 + H
p.box((0, yt + .10, zc), (4.9, .28, .30), MTI, .05)          # bo noc va hai dau kim noc cong nhe, khong rong
for e in (-1, 1): p.tube([(e * 2.3, yt + .12, zc), (e * 2.62, yt + .16, zc), (e * 2.80, yt + .30, zc), (e * 2.82, yt + .46, zc)], [.14, .12, .08, .03], MTI, 7)
p.box((0, yb - .52, zf_ - .02), (2.6, .46, .10), MWR, .03); p.disc((0, yb - .50, zf_ - .09), .22, "M12_DrumFaceGlow", 24, thick=.04, rim=MB); [bird(p, (e * .72, yb - .53, zf_ - .10), .36, e, MG, .03) for e in (-1, 1)]
p.export(); finish_kit("C1_Temple.blend", "c1_temple.json")
bpy.ops.object.select_all(action='DESELECT')
