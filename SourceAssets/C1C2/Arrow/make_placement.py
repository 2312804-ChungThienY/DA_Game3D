# Đặt phiến mũi tên C1 dọc tuyến đi (c1_path.json) và C2 theo từng tầng. Chạy: python make_placement.py
import json, math, os
here = os.path.dirname(os.path.abspath(__file__))
pts = json.load(open(os.path.join(here, '../Env/data/c1_path.json')))
cum = [0]
for a, b in zip(pts, pts[1:]): cum.append(cum[-1] + math.dist(a, b))
def at(s):
    for i in range(len(pts) - 1):
        if cum[i + 1] >= s:
            t = (s - cum[i]) / max(1e-6, cum[i + 1] - cum[i]); return [pts[i][k] + t * (pts[i + 1][k] - pts[i][k]) for k in (0, 1)]
    return pts[-1]
c1 = []
names = {20: 'TraiGiengTroi', 36: 'QuaPhongAn'}
for s in (20, 36, 50, 64, 78, 91, 107, 123, 138, 152, 167, 181, 195, 222, 236, 250, 265, 281, 296, 305, 327, 341, 355, 370, 384):
    (x, z), (u, v) = at(s), at(s + 2.2)
    c1.append(dict(k='Straight', x=round(x, 2), y=0, z=round(z, 2), yaw=round(math.degrees(math.atan2(u - x, v - z)) % 360, 1), n=names.get(s, f'Tuyen_{s:03d}')))
c1.append(dict(k='Straight', x=0, y=0, z=267.4, yaw=2, n='CongDan'))
c1.append(dict(k='Straight', x=0, y=0, z=278.6, yaw=-2, n='VaoSanDau'))
c1.append(dict(k='Straight', x=-8.4, y=0, z=299.4, yaw=298, n='LoiRaChuong2'))
S = lambda x, y, z, yaw, n, k='Straight': dict(k=k, x=x, y=y, z=z, yaw=yaw, n=n)
c2 = [S(-4.2, 0, -.6, 115, 'P1_LongChim'), S(.6, 0, -3.4, 119, 'P1_CotGio'),
      S(9.4, 5, -4.6, 90, 'P1_SangVach'), S(14.6, 5, -4.9, 94, 'P2_LoiVao'), S(18.0, 5, -5.3, 165, 'P2_CotGio1'), S(20.5, 9, -4.5, 105, 'P2_CotGio2'),
      S(26.0, 13, -8.3, 90, 'P2_LoiRa'), S(34.5, 13, -8.3, 88, 'P3_HanhLang'), S(41.1, 13, -3.6, 0, 'P3_LenNhaSan'), S(41.1, 13, 5.0, 2, 'P3_NhaSan'), S(37.9, 13, 17.4, 0, 'P3_CotGioCuoi'),
      S(37.2, 18, 26.2, 222, 'P4_CauMay'), S(32.9, 18, 29, 270, 'P4_Nhip1'), S(25.6, 18, 29, 270, 'P4_Nhip2'), S(16.4, 18, 29, 270, 'P4_Nhip3'), S(10.4, 18, 29, 270, 'P4_SanCuoi'), S(6.0, 18, 29, 270, 'P5_CongDinhTo'),
      S(-6.2, 18, 22.4, 180, 'P5_LoiRa')]
json.dump(dict(c1=c1, c2=c2), open(os.path.join(here, 'placement.json'), 'w'), indent=0)
print(len(c1), len(c2)); [print(a) for a in c1]
