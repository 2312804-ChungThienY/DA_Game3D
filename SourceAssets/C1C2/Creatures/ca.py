# -*- coding: utf-8 -*-
"""Phan chung cho clip 30 FPS cua C1-C2. Rx(+) = cui; Rx(-) = ngua. Than nhin -Y, +X = trai (_L)."""
from cl import *
pi = math.pi; sc = None; arm = None; S = None; CL = []
sin = lambda t, T, ph=0., n=1: math.sin(2 * pi * (n * t / T + ph))


def load(f):
    global sc, arm, S
    bpy.ops.wm.open_mainfile(filepath=f"{HERE}/{f}_model.blend"); sc = bpy.context.scene; arm = next(o for o in sc.objects if o.type == 'ARMATURE'); S = Poser(arm); CL.clear(); return sc, arm, S


def chans(K, period=None):
    C = {}
    for f, d in K.items():
        for k, v in d.items(): C.setdefault(k, {})[f] = v
    one = lambda v: np.array(v, float) if isinstance(v, tuple) else v
    return lambda t: {k: track(v, t, period) if len(v) > 1 else one(v[next(iter(v))]) for k, v in C.items()}


def clip(name, T, fn, loop=False): CL.append(S.clip(name, T, fn, loop)); print("[CLIP]", name, T, flush=True)


def keyed(name, T, K, fn, loop=False, extra=None):
    f = chans(K, T if loop else None)
    def go(s, t): c = f(t); (extra(c, t) if extra else None); fn(s, c)
    clip(name, T, go, loop)


def setact(a):
    arm.animation_data.action = a
    try: arm.animation_data.action_slot = a.slots[0]
    except Exception: pass


def strip(name, frames, target, d, width, cols=8, size=(300, 300), only=None, floor=True):
    """dai khung hinh khoa cua mot clip -> QA/strip_<ten>.png"""
    if only and only not in name: return
    studio(size, samples=10); pl = bpy.data.objects.get("_floor")
    if floor and not pl: bpy.ops.mesh.primitive_plane_add(size=40); pl = bpy.context.object; pl.name = "_floor"; m = bpy.data.materials.new("_fl"); m.use_nodes = True; next(n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED').inputs["Base Color"].default_value = (.55, .5, .42, 1); pl.data.materials.append(m)
    setact(next(a for a in CL if a.name == name)); F = []
    for f in frames: sc.frame_set(f); F.append(f"{QA}/tmp_{f:03d}.png"); shot(F[-1], target, d, width)
    sheet(F, f"{QA}/strip_{name}.png", cols)
    for p in F: os.remove(p)


def stack(names, out):
    ims = []
    for n in names:
        p = f"{QA}/strip_{n}.png"
        if not os.path.exists(p): continue
        i = bpy.data.images.load(p); w, h = i.size; a = np.empty(w * h * 4, F32); i.pixels.foreach_get(a); ims.append(a.reshape(h, w, 4)[..., :3]); bpy.data.images.remove(i)
    W = max(i.shape[1] for i in ims); ims = [np.pad(i, ((0, 6), (0, W - i.shape[1]), (0, 0)), constant_values=1) for i in ims]; save(np.concatenate(ims[::-1], 0), f"{QA}/{out}.png")


def done(fname, obs):
    pl = bpy.data.objects.get("_floor")
    if pl: bpy.data.objects.remove(pl)
    sc.frame_set(0); export_rig(fname, arm, obs, CL); bpy.ops.wm.save_as_mainfile(filepath=f"{HERE}/{fname}_anim.blend")
