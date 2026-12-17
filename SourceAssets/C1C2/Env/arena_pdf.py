# -*- coding: utf-8 -*-
"""Vat the dau truong theo hai ban ve boss: 6 tru da che chan san Ho Ve (46x44 m) va 3 cot dau 4,2 m san Chim Lac (R 7,5 m). Xuat K_*.fbx, anh doi chieu docs/qa/c1c2_pdf/blender/arena_*.png"""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit12 import *
bpy.ops.wm.read_factory_settings(use_empty=True)


def moss(p, c, r, h=.07, seed=0): V, T = moss_tpl(seed)[:2]; V = np.asarray(V, float) * [r, h, r]; p.raw(V + np.asarray(c), T, MM, tile=.7)


def truda(name, seed, chip):
    """tru vuong xep 5 khoi, mong 2 cap, dau tru loe, meo suc me va reu phu; cao 4,4 m"""
    p = Prop(name, seed); R = p.R; p.box((0, .17, 0), (1.78, .36, 1.78), MS, .07, wear=.03); p.box((0, .47, 0), (1.50, .28, 1.50), MS, .06, wear=.02); p.band((0, .74, 0), (1.26, .28, 1.26), 2); y = .88; H = (.74, .66, .78, .70, .66)
    for i, h in enumerate(H):
        w = 1.12 - .022 * i; yaw = R.uniform(-3, 3); o = (R.uniform(-.025, .025), y + h / 2, R.uniform(-.025, .025)); p.box(o, (w, h - .03, w), MS, .085, euler(R.uniform(-.6, .6), yaw, R.uniform(-.6, .6)), wear=.028)
        if i % 2 == 0: p.band(o, (w * .80, h * .62, w + .035), (0, 1)[i // 2 % 2], euler(y=yaw), sides=(0, 2), rep=1); p.band(o, (w + .035, h * .62, w * .80), (0, 1)[i // 2 % 2], euler(y=yaw), sides=(1, 3), rep=1)
        y += h
    p.box((0, y + .08, 0), (1.26, .18, 1.26), MS, .05, wear=.02); p.lathe([(.86, 0), (1.12, .22)], 4, MS, (0, y + .16, 0), phase=math.pi / 4); p.box((0, y + .48, 0), (1.62, .28, 1.62), MS, .09, euler(0, R.uniform(-4, 4), 0), wear=.05)
    for e in range(chip): a = R.uniform(0, 6.28); q = R.uniform(.95, 1.15); p.box((math.cos(a) * q, .10, math.sin(a) * q), (.34, .24, .28), MS, .07, euler(R.uniform(-20, 20), R.uniform(0, 90), R.uniform(-20, 20)), wear=.05)
    for k in range(7): a = R.uniform(0, 6.28); moss(p, (math.cos(a) * .84, .33, math.sin(a) * .84), R.uniform(.22, .42), .06, k)
    for k in range(3): moss(p, (R.uniform(-.5, .5), y + .61, R.uniform(-.5, .5)), R.uniform(.35, .6), .07, k + 3)
    for k in range(5): a = R.choice([0, 1, 2, 3]) * 1.5708; yy = R.uniform(1., 3.6); t = np.linspace(0, 1, 7); s0 = R.uniform(-.4, .4); p.push((0, 0, 0), rotY(a)); p.tube(np.stack([s0 + .10 * np.sin(t * 5 + k), y + .35 - t * (y - yy), np.full(7, -.60 - .02 * np.sin(t * 9))], 1), np.linspace(.035, .012, 7), "M12_RootBark", 4); p.pop()
    p.export(); return y + .62


h = [truda("TruDa_" + n, 300 + i, 2 + i) for i, n in enumerate("ABC")]; say("cao", h)

# cot dau: than tron khac khoi chim/hoi van xen ke, hai dai go, dau tron nut; dinh dung 4,20 m
p = Prop("PerchColumn42", 330); R = p.R; p.box((0, .15, 0), (1.70, .30, 1.70), MS, .07, wear=.03); p.lathe([(.80, .30), (.82, .40), (.72, .50), (.64, .56)], 20, MS); y = .56; S = (.80, .86, .80, .74)
for k, hh in enumerate(S):
    r = .60 - .012 * k; p.lathe([(r, y), (r + .02, y + .05), (r + .015, y + hh - .06), (r - .012, y + hh)], 20, MS, (R.uniform(-.014, .014), 0, R.uniform(-.014, .014)), phase=k * .13)
    for j in range(8):
        p.push((0, y + hh / 2, 0), rotY(j * .7854 + k * .39)); row = (0, 1, 0, 2)[k]
        if k in (1,) and j % 2 == 0: bird(p, (0, -.02, -r - .055), .23, 1 if j % 4 else -1, MS, .07)
        else: p.band((0, 0, -r - .006), (r * .78, hh * .60, .06), row, rep=1, sides=(0,))
        p.pop()
    [p.torus((0, y + q, 0), r + .02, .026, MS, 24, 5, euler(90)) for q in (.07, hh - .07)]; y += hh
p.lathe([(.56, y), (.64, y + .05), (.56, y + .11), (.74, y + .20)], 20, MS); L = 4.20 - (y + .20); p.lathe([(.80, 0), (.84, .05), (.82, L - .04), (.78, L)], 18, MS, (0, y + .20, 0))
for k in range(5): a = R.uniform(0, 6.28); moss(p, (math.cos(a) * .80, .28, math.sin(a) * .80), R.uniform(.2, .36), .06, k)
t = np.linspace(0, 1, 24); p.tube(np.stack([np.cos(t * 9 + 1) * (.665 + .02 * np.sin(t * 20)), .2 + t * 3.1, np.sin(t * 9 + 1) * (.665 + .02 * np.sin(t * 20))], 1), .032 * (1 - .6 * t), "M12_RootBark", 5); p.export()

# bia goi y: tam da vom, long khung lom nhan chu (chu TMP dat trong Unity tai z = -.13), bup sen tren dinh, hoi van hai ben
p = Prop("HintStele", 340); R = p.R; p.box((0, .10, 0), (1.50, .20, .74), MS, .05, wear=.02); p.box((0, .26, 0), (1.28, .14, .56), MS, .04)
arch = lambda w, y0, y1, n=10: [(w, y0)] + [(w * math.cos(a), y1 + w * .52 * math.sin(a)) for a in np.linspace(0, math.pi, n)] + [(-w, y0)]
p.plate(arch(.60, .30, 1.62), -.10, .16, MS, 1.4); O, I = arch(.60, .30, 1.62, 14), arch(.49, .44, 1.60, 14)                       # vien noi quanh long bia
for i in range(len(O) - 1): a_, b_, c_, d_ = O[i], O[i + 1], I[i + 1], I[i]; p.solid([(x, y, z) for x, y in (a_, b_, c_, d_) for z in (-.165, -.06)], MS, .012)
p.solid([(x, y, z) for x, y in (O[0], O[-1], I[-1], I[0]) for z in (-.165, -.06)], MS, .012); p.band((0, .37, -.11), (.98, .12, .12), 2, sides=(0,), rep=8)
for e in (-1, 1): p.band((e * .545, 1.02, -.12), (.085, 1.05, .10), 1, rep=.4, sides=(0,))
for k in range(7): a_ = (k - 3) * .42; p.push((0, 1.80, -.17), euler(z=-math.degrees(a_))); p.plate([(-.035, 0), (-.05, .09), (0, .20 - .01 * abs(k - 3)), (.05, .09), (.035, 0)], 0, .05, "M12_GoldGlow"); p.pop()
p.lathe([(.045, 0), (.06, .03), (.02, .06)], 10, "M12_GoldGlow", (0, 1.80, -.17), euler(-90))
for k in range(4): moss(p, (R.uniform(-.6, .6), .19, R.choice([-1, 1]) * R.uniform(.22, .32)), R.uniform(.14, .26), .05, k)
p.export()

# ------------------------------------------------------------------ anh doi chieu
OBS = [o for o in bpy.data.objects if o.name.endswith("_LOD0")]
for o in bpy.data.objects:
    if o.name.endswith("_LOD1"): o.hide_render = True
TX = ROOT + "/Assets/_Project/Art/"; M = {"M12_Masonry": ("Chapter03_04/Textures/T_C34R_Masonry", (.81, .79, .70)), "M12_Trim": ("Chapter01_02/Env/Textures/T_C12_Trim", (.79, .78, .71)), "M12_Moss": ("Chapter03_04/Textures/T_C34R_Moss", (.82, .84, .63)), "M12_RootBark": ("Chapter01_02/Env/Textures/T_C12_Bark", (.6, .5, .4))}
for m in bpy.data.materials:
    q = M.get(m.name.split(".")[0])
    if not q: continue
    m.use_nodes = True; t = m.node_tree; b = next(n for n in t.nodes if n.type == 'BSDF_PRINCIPLED'); b.inputs["Roughness"].default_value = .8; i = t.nodes.new("ShaderNodeTexImage"); i.image = bpy.data.images.load(TX + q[0] + "_D.png"); x = t.nodes.new("ShaderNodeMix"); x.data_type = 'RGBA'; x.blend_type = 'MULTIPLY'; x.inputs[0].default_value = 1; t.links.new(i.outputs[0], x.inputs[6]); x.inputs[7].default_value = (*q[1], 1); t.links.new(x.outputs[2], b.inputs["Base Color"]); n = t.nodes.new("ShaderNodeTexImage"); n.image = bpy.data.images.load(TX + q[0] + "_N.png"); n.image.colorspace_settings.name = 'Non-Color'; k = t.nodes.new("ShaderNodeNormalMap"); t.links.new(n.outputs[0], k.inputs["Color"]); t.links.new(k.outputs[0], b.inputs["Normal"])
for i, o in enumerate(OBS): o.location = (i * 2.6, 0, 0)
sys.path.insert(0, HERE + "/../../C3C4/Folk"); import enemy_lib as E
E.studio((1400, 900), 24); E.shot(ROOT + "/docs/qa/c1c2_pdf/blender/arena_kit.png", (5.2, 0, 2.1), (-.35, -1, .25), 14); bpy.ops.wm.save_as_mainfile(filepath=HERE + "/Arena_Kit.blend", compress=True)
