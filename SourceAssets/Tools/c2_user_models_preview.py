import bpy
import math
import os
import sys
from mathutils import Vector

paths = sys.argv[sys.argv.index('--') + 1:]
names = ('bell', 'altar_feather', 'floor_feathers')
for path, name in zip(paths, names):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=path)
    meshes = [obj for obj in bpy.context.scene.objects if obj.type == 'MESH']
    points = [obj.matrix_world @ Vector(corner) for obj in meshes for corner in obj.bound_box]
    lo = Vector([min(p[i] for p in points) for i in range(3)])
    hi = Vector([max(p[i] for p in points) for i in range(3)])
    center = (lo + hi) * .5
    radius = (hi - lo).length * .5
    bpy.context.scene.render.engine = 'CYCLES'
    bpy.context.scene.cycles.samples = 24
    bpy.context.scene.render.resolution_x = 850
    bpy.context.scene.render.resolution_y = 850
    bpy.context.scene.render.resolution_percentage = 100
    bpy.context.scene.render.image_settings.file_format = 'PNG'
    bpy.context.scene.world = bpy.data.worlds.new('PreviewWorld')
    bpy.context.scene.world.color = (.35, .35, .35)
    bpy.ops.object.camera_add(location=center + Vector((radius * 1.35, -radius * 1.6, radius * .85)))
    camera = bpy.context.object
    direction = center - camera.location
    camera.rotation_euler = direction.to_track_quat('-Z', 'Y').to_euler()
    camera.data.type = 'ORTHO'
    camera.data.ortho_scale = max(hi - lo) * 1.7
    bpy.context.scene.camera = camera
    for offset, power, size in [((-1, -1, 2), 1200, 8), ((1, 1, 1), 800, 7)]:
        bpy.ops.object.light_add(type='AREA', location=center + Vector(offset) * max(radius, .5))
        light = bpy.context.object
        light.data.energy = power
        light.data.shape = 'DISK'
        light.data.size = size
        light.rotation_euler = (center - light.location).to_track_quat('-Z', 'Y').to_euler()
    bpy.context.scene.render.filepath = os.path.abspath('docs/images/c2-user-source-' + name + '-2026-11-11.png')
    bpy.ops.render.render(write_still=True)
    print(name, bpy.context.scene.render.filepath)
