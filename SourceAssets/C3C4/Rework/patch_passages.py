# -*- coding: utf-8 -*-
"""Cap nhat c3_scene.json / c4_scene.json theo cac loi di da mo rong trong Unity (C34PassageArrows). Chay lai nhieu lan van cho cung ket qua."""
import json, os
H = os.path.dirname(os.path.abspath(__file__))
def load(c): return json.load(open(f"{H}/{c}_scene.json", encoding="utf8"))
def save(c, d):
    with open(f"{H}/{c}_scene.json", "w", encoding="utf8", newline="\n") as f:
        f.write('{"renderers":[' + ",".join("\n" + json.dumps(q, ensure_ascii=False, separators=(",", ":")) for q in d["renderers"]) + '],"colliders":[' + ",".join("\n" + json.dumps(q, ensure_ascii=False, separators=(",", ":")) for q in d["colliders"]) + "]}")
def box(d, leaf, x0, x1, cube=True):
    n = 0
    for k in ("renderers", "colliders"):
        for q in d[k]:
            if q["p"].endswith("/" + leaf):
                q["b"][0], q["b"][3] = x0, x1; n += 1
                if k == "renderers": q["pos"][0] = (x0 + x1) / 2; q["s"][0] = round(x1 - x0, 4)
    assert n, leaf
def module(d, z, u0, u1, v0, v1):
    """doan tuong [u0,u1] o mat phang z -> [v0,v1]; v0 == v1 nghia la bo"""
    for q in list(d["renderers"]):
        if "Wall_" in q["m"] and "2x4" in q["m"] and abs(q["pos"][2] - z) < .06 and abs(q["b"][0] - u0) < .06 and abs(q["b"][3] - u1) < .06:
            if v0 == v1: d["renderers"].remove(q); continue
            q["b"][0], q["b"][3] = v0, v1; q["pos"][0] = (v0 + v1) / 2; q["s"][0] = round((v1 - v0) / 2, 4)
def cube(d, path, a, b, col=True):
    leaf = path.split("/")[-1]
    for k in ("renderers", "colliders"): d[k] = [q for q in d[k] if q["p"] != path]
    d["renderers"].append(dict(p=path, m="Cube", b=a + b, pos=[(a[i] + b[i]) / 2 for i in range(3)], yaw=0.0, s=[round(b[i] - a[i], 4) for i in range(3)], r=[1.0, 0.0, 0.0], u=[0.0, 1.0, 0.0], f=[0.0, 0.0, 1.0], on=False))
    if col: d["colliders"].append(dict(p=path, trig=False, b=a + b))
d = load("c4"); P1 = "World_Geometry/C34_C4_World/Room_P1_BenNgam/"; P2 = "World_Geometry/C34_C4_World/Room_P2_HoCuaVan/"
box(d, "Room_P1_BenNgam/Wall_N", -3.2, 8.6); box(d, "Room_P2_HoCuaVan/Wall_S", -3.2, 7.6); box(d, "Ledge_West", -8.0, -4.4)
module(d, 8.3, -5.5, -3.571, 0, 0); module(d, 8.3, -3.571, -1.643, -3.2, -1.643); module(d, 9.7, -5.4, -3.333, 0, 0); module(d, 9.7, -3.333, -1.267, -3.2, -1.267)
cube(d, P1 + "Ledge_West_Landing", [-4.4, -3.5, 6.9], [-3.2, -.02, 10.0])
cube(d, P2 + "Portal_JambW", [-7.6, 0.0, 9.3], [-6.95, 3.6, 10.1], False); cube(d, P2 + "Portal_JambE", [-3.25, 0.0, 9.3], [-2.6, 3.6, 10.1], False); cube(d, P2 + "Portal_Lintel", [-7.9, 3.6, 9.25], [-2.3, 4.25, 10.15], False)
save("c4", d)
d = load("c3")
box(d, "StairWall_W", -3.3, -2.7); box(d, "StairWall_E", 2.7, 3.3); box(d, "Wall_P2_NW", -6.6, -2.7); box(d, "Wall_P2_NE", 2.7, 6.6); box(d, "Wall_P3_SW", -7.6, -2.7); box(d, "Wall_P3_SE", 2.7, 7.6); box(d, "Ramp_P2_P3", -2.35, 2.35)
for q in d["renderers"]:
    if q["p"].endswith("Stairs_P2_P3") or "/Stairs_P2_P3/" in q["p"]: q["b"][0], q["b"][3] = -2.655, 2.655
for s in (-1, 1):
    o = lambda a, b: (min(s * a, s * b), max(s * a, s * b))
    module(d, 28.9, *o(2, 4), *o(2.7, 4)); module(d, 32.3, *o(2.6, 4.8), *o(3.3, 4.8))
save("c3", d); print("ok")
