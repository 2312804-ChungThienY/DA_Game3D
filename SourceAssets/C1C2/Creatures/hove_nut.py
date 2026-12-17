# -*- coding: utf-8 -*-
"""Nuong mach nut vang cua Ho Ve Da (trang thai Yeu 4 giay) len UV cua than: 1K, nen den, ve cong them trong Unity."""
import bpy, os, numpy as np
H = os.path.dirname(os.path.abspath(__file__)); bpy.ops.wm.open_mainfile(filepath=H + "/HoVeDa_model.blend"); sc = bpy.context.scene
o = next(x for x in sc.objects if x.type == 'MESH' and x.name.startswith("HoVe_Body") and "LOD1" not in x.name); sc.render.engine = 'CYCLES'; sc.cycles.samples = 4; sc.cycles.device = 'CPU'
for m in list(o.modifiers):
    if m.type == 'ARMATURE': m.show_render = False
im = bpy.data.images.new("nut", 1024, 1024); m = bpy.data.materials.new("nut"); m.use_nodes = True; t = m.node_tree; N = t.nodes; N.clear(); L = t.links.new
out = N.new("ShaderNodeOutputMaterial"); em = N.new("ShaderNodeEmission"); L(em.outputs[0], out.inputs[0]); co = N.new("ShaderNodeTexCoord"); no = N.new("ShaderNodeTexNoise"); no.inputs["Scale"].default_value = 3.2; no.inputs["Detail"].default_value = 4
mx = N.new("ShaderNodeVectorMath"); mx.operation = 'MULTIPLY_ADD'; L(no.outputs["Color"], mx.inputs[0]); mx.inputs[1].default_value = (.42,) * 3; L(co.outputs["Object"], mx.inputs[2]); L(co.outputs["Object"], no.inputs["Vector"])
def vor(scale, w):
    v = N.new("ShaderNodeTexVoronoi"); v.feature = 'DISTANCE_TO_EDGE'; v.inputs["Scale"].default_value = scale; L(mx.outputs[0], v.inputs["Vector"]); r = N.new("ShaderNodeMapRange"); r.inputs[1].default_value = 0; r.inputs[2].default_value = w; r.inputs[3].default_value = 1; r.inputs[4].default_value = 0; L(v.outputs["Distance"], r.inputs[0]); return r.outputs[0]
mk = N.new("ShaderNodeTexNoise"); mk.inputs["Scale"].default_value = 1.7; L(co.outputs["Object"], mk.inputs["Vector"]); mr = N.new("ShaderNodeMapRange"); mr.inputs[1].default_value = .46; mr.inputs[2].default_value = .60; L(mk.outputs[0], mr.inputs[0])
a = N.new("ShaderNodeMath"); a.operation = 'MAXIMUM'; L(vor(2.1, .035), a.inputs[0]); b = N.new("ShaderNodeMath"); b.operation = 'MULTIPLY'; L(vor(5.0, .05), b.inputs[0]); b.inputs[1].default_value = .55; L(b.outputs[0], a.inputs[1])
c = N.new("ShaderNodeMath"); c.operation = 'MULTIPLY'; L(a.outputs[0], c.inputs[0]); L(mr.outputs[0], c.inputs[1]); L(c.outputs[0], em.inputs[0])
ti = N.new("ShaderNodeTexImage"); ti.image = im; N.active = ti; o.data.materials.clear(); o.data.materials.append(m)
bpy.ops.object.select_all(action='DESELECT'); o.hide_render = False; o.hide_set(False); o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.object.bake(type='EMIT', margin=6)
A = np.array(im.pixels[:]).reshape(1024, 1024, 4); g = A[..., 0]
def blur(x, k):
    for ax in (0, 1): x = sum(np.roll(x, i, ax) for i in range(-k, k + 1)) / (2 * k + 1)
    return x
halo = np.clip(blur(blur(g, 5), 5) * 1.5, 0, 1); R = np.stack([np.clip(g * 1 + halo * .55, 0, 1), np.clip(g * .82 + halo * .28, 0, 1), np.clip(g * .42 + halo * .04, 0, 1), np.clip(g + halo, 0, 1)], -1); im.pixels.foreach_set(R.astype(np.float32).ravel()); im.filepath_raw = H + "/../../../Assets/_Project/Art/Chapter01_02/Creatures/Textures/T_HoVeDa_Nut.png"; im.file_format = 'PNG'; im.save(); print("NUT", g.mean(), g.max())
