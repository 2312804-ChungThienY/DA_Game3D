# -*- coding: utf-8 -*-
"""sh run.sh view.py <file.blend> : gan texture that cho M12_*/M5_* roi render cac goc kiem -> docs/qa/c5/blender/env_*.png"""
import bpy, sys, os, math
from mathutils import Vector
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.abspath(HERE + "/../../.."); TX = ROOT + "/Assets/_Project/Art/"; OUT = ROOT + "/docs/qa/c5/blender"
C34, C12, C5 = "Chapter03_04/Textures/T_C34R_", "Chapter01_02/Env/Textures/T_C12_", "Chapter05/Env/Textures/T_C5_"
T = {"M12_Karst": (C34 + "Karst", (.72, .72, .70)), "M12_Flowstone": (C34 + "Flowstone", (.78, .72, .62)), "M12_Masonry": (C34 + "Masonry", (.81, .79, .70)), "M12_Moss": (C34 + "Moss", (.82, .84, .63)), "M12_Dirt": (C34 + "Dirt", (.7, .66, .58)), "M12_Trim": (C12 + "Trim", (.79, .78, .71)), "M12_RootBark": (C12 + "Bark", (.6, .5, .4)), "M12_Root": (C12 + "Bark", (.6, .5, .4)), "M12_DrumFace": (C12 + "DrumFace", (1, 1, 1)), "M12_DrumFaceGlow": (C12 + "DrumFace", (1.2, 1, .7)),
     "M12_Leaf": (C12 + "Leaf", (.9, 1, .7)), "M12_Foliage": (C12 + "Leaf", (.9, 1, .7)), "M5_ArenaDrum": (C5 + "ArenaDrum", (1, 1, 1)), "M5_PlatformSun": (C5 + "PlatformSun", (1, 1, 1)), "M5_Rune": (C5 + "Rune", (1, 1, 1)), "M5_SealRing": (C5 + "SealRing", (1, .8, .3)), "M5_Seal": (C5 + "Seal", (1, .8, .3)), "M5_Rift": (C5 + "Rift", (1, 1, 1))}
P = {"M12_Bronze": ((.45, .29, .12), .9, .4, 0), "M12_Patina": ((.10, .26, .21), .5, .6, 0), "M12_Gold": ((.75, .48, .15), .95, .3, 0), "M12_GoldGlow": ((1, .65, .2), 0, .5, 3), "M12_Water": ((.06, .35, .36), 0, .08, .1), "M12_Fall": ((.5, .85, .85), 0, .3, .4), "M5_SpiritGold": ((1, .7, .25), .6, .35, .6), "M5_RiftCore": ((.01, 0, .02), 0, .9, 0), "M5_Chain": ((1, .7, .25), .9, .3, .8), "M5_Jade": ((.12, .55, .50), .1, .25, .15), "M5_DrumGold": ((.72, .46, .16), .95, .34, 0), "M5_SealGold": ((1, .7, .25), .8, .3, 1.5), "M12_Iron": ((.1, .1, .1), .8, .5, 0)}


def link():
    for m in bpy.data.materials:
        n = m.name.split(".")[0]; m.use_nodes = True; t = m.node_tree; b = next((x for x in t.nodes if x.type == 'BSDF_PRINCIPLED'), None)
        if not b: continue
        if n in T:
            f, c = T[n]; dp = TX + f + ("_D.png" if os.path.exists(TX + f + "_D.png") else ".png")
            if not os.path.exists(dp): print("THIEU", dp); continue
            i = t.nodes.new("ShaderNodeTexImage"); i.image = bpy.data.images.load(dp, check_existing=True); x = t.nodes.new("ShaderNodeMix"); x.data_type = 'RGBA'; x.blend_type = 'MULTIPLY'; x.inputs[0].default_value = 1; x.inputs[7].default_value = (*c, 1); t.links.new(i.outputs[0], x.inputs[6]); t.links.new(x.outputs[2], b.inputs["Base Color"]); b.inputs["Roughness"].default_value = .8
            if n in ("M12_Leaf", "M12_Foliage", "M5_Seal", "M5_SealRing", "M5_Rift"): t.links.new(i.outputs[1], b.inputs["Alpha"])
            e = TX + f + "_E.png"
            if n == "M5_Rune" and os.path.exists(e): j = t.nodes.new("ShaderNodeTexImage"); j.image = bpy.data.images.load(e, check_existing=True); t.links.new(j.outputs[0], b.inputs["Emission Color"]); b.inputs["Emission Strength"].default_value = 1.5
            if os.path.exists(TX + f + "_N.png"): j = t.nodes.new("ShaderNodeTexImage"); j.image = bpy.data.images.load(TX + f + "_N.png", check_existing=True); j.image.colorspace_settings.name = 'Non-Color'; k = t.nodes.new("ShaderNodeNormalMap"); t.links.new(j.outputs[0], k.inputs["Color"]); t.links.new(k.outputs[0], b.inputs["Normal"])
        elif n in P: c, mt, r, e = P[n]; b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Metallic"].default_value = mt; b.inputs["Roughness"].default_value = r; b.inputs["Emission Color"].default_value = (*c, 1); b.inputs["Emission Strength"].default_value = e


U = lambda x, y, z: Vector((-x, -z, y))                      # Unity -> Blender theo lib_cave


def setup(w=960, h=540, spp=20):
    s = bpy.context.scene; s.render.engine = 'CYCLES'; s.cycles.samples = spp; s.cycles.use_denoising = True; s.cycles.max_bounces = 5; s.render.resolution_x, s.render.resolution_y = w, h; s.view_settings.view_transform = 'AgX'
    try:
        p = bpy.context.preferences.addons['cycles'].preferences; p.compute_device_type = 'OPTIX'; p.get_devices(); [setattr(d, "use", True) for d in p.devices]; s.cycles.device = 'GPU'
    except Exception as e: print("CPU", e)
    wd = bpy.data.worlds.new("w"); s.world = wd; wd.use_nodes = True; wd.node_tree.nodes[0].inputs[0].default_value = (.35, .36, .42, 1); wd.node_tree.nodes[0].inputs[1].default_value = .35
    c = bpy.data.cameras.new("c"); o = bpy.data.objects.new("c", c); s.collection.objects.link(o); s.camera = o; c.clip_end = 400; return s, o


def lamp(p, e, c=(1, .9, .75), r=.6): l = bpy.data.lights.new("l", 'POINT'); l.energy = e; l.color = c; l.shadow_soft_size = r; o = bpy.data.objects.new("l", l); o.location = U(*p); bpy.context.scene.collection.objects.link(o)


def shot(s, o, name, p, t, lens=20): o.data.lens = lens; o.location = U(*p); o.rotation_euler = (U(*t) - o.location).to_track_quat('-Z', 'Y').to_euler(); s.render.filepath = f"{OUT}/{name}.png"; bpy.ops.render.render(write_still=True)


def kit():
    s, o = setup(1800, 1000, 24); import glob
    L = [x for x in bpy.data.objects if x.type == 'MESH' and not x.name.endswith('_LOD1')]
    for x in bpy.data.objects:
        if x.name.endswith('_LOD1'): x.hide_render = True
    for i, x in enumerate(L): x.location = (-(i % 7) * 9 + 27, (i // 7) * 11, 0)
    u = bpy.data.lights.new('s', 'SUN'); u.energy = 3; q = bpy.data.objects.new('s', u); q.rotation_euler = (.7, .2, .4); s.collection.objects.link(q); o.data.type = 'ORTHO'; o.data.ortho_scale = 66; o.location = (0, 75 + 16, 50); d = Vector((0, 16, 2)) - o.location; o.rotation_euler = d.to_track_quat('-Z', 'Y').to_euler(); s.render.filepath = OUT + '/kit_sheet.png'; bpy.ops.render.render(write_still=True)


if __name__ == "__main__":
    ar = sys.argv[sys.argv.index('--') + 1:]
    if 'kit' in ar: bpy.ops.wm.open_mainfile(filepath=HERE + '/C5_Kit.blend'); link(); kit(); sys.exit()
    bpy.ops.wm.open_mainfile(filepath=HERE + '/C5_Env.blend'); link(); s, o = setup()
    if "Col" in bpy.data.objects: bpy.data.objects["Col"].hide_render = True
    for q in ((0, 7, 8), (0, 7, 24), (0, 9, 47), (0, 10, 60), (0, 10, 75), (0, 11, 97), (-7, 12, 124), (7, 13, 138), (0, 8, 161), (8, 4, 172)): lamp(q, 900)
    lamp((-13, 24, 188), 5000, (1, .9, .6), 3); lamp((13, 3, 192), 900, (.6, .4, 1)); lamp((13, 2, 204), 900, (.6, .3, 1))
    V = {"K1": ((0, 2.6, -5), (0, 2, 16)), "K2a": ((2, 3.2, 43), (0, 2, 75)), "K2b": ((-8, 5, 68), (3, 1.5, 92)), "K3": ((0, 5.5, 112), (0, 4, 131)), "K3top": ((-12, 9, 121), (3, 3, 135)), "K4": ((0, 5.2, 156), (0, 4.5, 172)), "K4A": ((-8, 10.2, 175), (-13.5, 10, 190)), "K4B": ((8, 1.5, 172), (12, -1.5, 196))}
    ar = sys.argv[sys.argv.index("--") + 1:]
    for k, (p, t) in V.items():
        if not ar or not ar[0] or k in ar: shot(s, o, "env_" + k, p, t)
