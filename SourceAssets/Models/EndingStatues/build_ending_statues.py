"""Build the two original ending statues and the matching articulated C2 boss.

Run in Blender with a fresh scene. Units are metres, +Y is forward, +Z is up.
Each boss moving part is exported at its actual pivot for the Unity presentation.
"""

from math import cos, pi, sin, tau
from pathlib import Path
import sys

import bmesh
import bpy
from mathutils import Vector


ROOT = Path(__file__).resolve().parents[3]
SOURCE = Path(__file__).parent
DEST = ROOT / "Assets/_Project/Art/EndingStatues"
DEST.mkdir(parents=True, exist_ok=True)

PALETTE = {
    "Bronze": (.42, .245, .099, .49, .43),
    "Gold": (.68, .431, .172, .58, .34),
    "Jade": (.078, .225, .183, .33, .48),
    "JadePale": (.17, .34, .259, .31, .43),
    "Oxide": (.084, .071, .05, .18, .66),
    "Limestone": (.32, .29, .224, 0, .8),
    "StoneEdge": (.47, .42, .315, 0, .76),
    "Eye": (.025, .019, .012, .2, .36),
}
materials = {}
for name, (r, g, b, metallic, roughness) in PALETTE.items():
    material = bpy.data.materials.new(name)
    material.diffuse_color = (r, g, b, 1)
    material.use_nodes = True
    shader = next(node for node in material.node_tree.nodes if node.type == "BSDF_PRINCIPLED")
    shader.inputs["Base Color"].default_value = (r, g, b, 1)
    shader.inputs["Metallic"].default_value = metallic
    shader.inputs["Roughness"].default_value = roughness
    materials[name] = material


def mesh(name, vertices, faces, finish, smooth=False):
    data = bpy.data.meshes.new(name)
    data.from_pydata(vertices, [], faces)
    edit = bmesh.new()
    edit.from_mesh(data)
    bmesh.ops.recalc_face_normals(edit, faces=list(edit.faces))
    edit.to_mesh(data)
    edit.free()
    data.update()
    obj = bpy.data.objects.new(name, data)
    bpy.context.collection.objects.link(obj)
    data.materials.append(materials[finish])
    for polygon in data.polygons:
        polygon.use_smooth = smooth
    return obj


def ellipse(name, position, scale, finish, detail=2):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=detail, radius=1, location=position)
    obj = bpy.context.object
    obj.name = name
    obj.scale = scale
    for polygon in obj.data.polygons:
        polygon.use_smooth = detail >= 3
    obj.data.materials.append(materials[finish])
    return obj


def tube(name, points, radii, finish, sides=10, smooth=True, orientation=(1, 0, 0)):
    points = [Vector(point) for point in points]
    vertices, faces = [], []
    for i, point in enumerate(points):
        direction = (points[min(i + 1, len(points) - 1)] - points[max(0, i - 1)]).normalized()
        side = Vector(orientation)
        if abs(direction.dot(side)) > .98:
            side = Vector((0, 0, 1))
        side = (side - side.dot(direction) * direction).normalized()
        up = direction.cross(side)
        radius = radii[i]
        rx, ry = radius if isinstance(radius, tuple) else (radius, radius)
        for j in range(sides):
            angle = j * tau / sides
            vertices.append(point + side * (cos(angle) * rx) + up * (sin(angle) * ry))
        if i:
            for j in range(sides):
                a = (i-1) * sides + j
                b = (i-1) * sides + (j+1) % sides
                faces.append((a, b, b + sides, a + sides))
    faces.append(tuple(range(sides)))
    faces.append(tuple((len(points)-1)*sides + j for j in range(sides)))
    return mesh(name, vertices, faces, finish, smooth)


def stroke(name, points, radius, finish="Gold"):
    return tube(name, points, [radius] * len(points), finish, 5)


def ring(name, center, r, thickness, finish, normal="Z", segments=32):
    def point(angle):
        u, v = r * cos(angle), r * sin(angle)
        offset = (u, v, 0) if normal == "Z" else (u, 0, v)
        return Vector(center) + Vector(offset)
    return stroke(name, [point(i*tau/segments) for i in range(segments+1)], thickness, finish)


def sun(center, radius, normal):
    origin = Vector(center)
    outward = Vector((0, 0, 1) if normal == "Z" else (0, 1, 0))
    ring("Solar_Rim", origin, radius, .017, "Gold", normal)
    ring("Solar_Inner", origin + outward * .016, radius * .77, .009, "Gold", normal)
    vertices = [origin + outward * .019]
    for index in range(24):
        angle = index * tau / 24
        length = radius * (.70 if index % 2 == 0 else .28)
        u, v = cos(angle)*length, sin(angle)*length
        vertices.append(origin + outward * .019 + Vector((u, v, 0) if normal == "Z" else (u, 0, v)))
    faces = [(0, i + 1, (i+1) % 24 + 1) for i in range(24)]
    if normal == "Y":
        faces = [tuple(reversed(face)) for face in faces]
    return mesh("Solar_Rays", vertices, faces, "Gold")


def slab(name, half_x, half_y, bottom, top, finish):
    corner = min(half_x, half_y) * .20
    bevel = .055
    vertices = []
    for z, inset in ((bottom, bevel), (bottom+bevel, 0), (top-bevel, 0), (top, bevel)):
        x, y = half_x-inset, half_y-inset
        vertices.extend((a, b, z) for a, b in [
            (-x+corner, -y), (x-corner, -y), (x, -y+corner), (x, y-corner),
            (x-corner, y), (-x+corner, y), (-x, y-corner), (-x, -y+corner)])
    faces = [tuple(range(8)), tuple(range(24, 32))]
    for row in range(3):
        for i in range(8):
            a, b = row*8+i, row*8+(i+1)%8
            faces.append((a, b, b+8, a+8))
    return mesh(name, vertices, faces, finish)


def plinth(half_x, half_y, bird):
    slab("Plinth_Lower", half_x, half_y, 0, .24, "Limestone")
    slab("Plinth_Friezed", half_x*.9, half_y*.9, .24, .55, "Limestone")
    slab("Plinth_Cornice", half_x*.95, half_y*.95, .55, .68, "StoneEdge")
    y = half_y*.9 + .005
    if bird:
        stroke("Feather_Spine", [(-.48, y, .30), (0, y, .39), (.46, y, .49)], .016, "Oxide")
        for i in range(5):
            x = -.33 + i * .135
            stroke("Feather_Barb", [(x,y,.33+.025*i), (x+.14,y,.42+.016*i), (x+.22,y,.45+.01*i)],
                   .011, "Oxide")
    else:
        for row in range(2):
            points = [(half_x*(-.72+1.44*i/48), y, .36 + row*.075 + .038*sin(i*tau/16)) for i in range(49)]
            stroke("Wave_Frieze", points, .012, "Oxide")


def turtle():
    plinth(1.46, 1.53, False)
    base = .68
    ellipse("Carapace_Rim", (0, -.15, base+.48), (1.23, 1.42, .20), "Bronze", 3)
    ellipse("Plastron", (0, -.12, base+.28), (1.08, 1.17, .33), "Oxide", 3)
    for side in (-1, 1):
        for front in (-1, 1):
            y = front*.76-.12
            tube("Stout_Limb", [(side*.77, y, base+.29), (side*.91,y+.09,base+.19),
                                 (side*.96,y+.22,base+.12)],
                 [(.25,.21),(.23,.19),(.23,.12)], "Bronze")
            ellipse("Paw", (side*.96, y+.25, base+.112), (.26,.32,.112), "Bronze", 2)
            for i in range(3):
                ellipse("Toe_Cap", (side*.96+(i-1)*.13,y+.491,base+.074), (.047,.077,.060), "Gold", 2)
    tube("Short_Tail", [(0,-1.29,base+.34),(0,-1.56,base+.28),(0,-1.70,base+.32)],
         [.15,.088,.008], "Bronze")
    tube("Extended_Neck", [(0,.90,base+.40),(0,1.24,base+.40),(0,1.53,base+.59),(0,1.60,base+.66)],
         [(.29,.27),(.27,.23),(.24,.21),(.23,.21)], "Bronze")
    ellipse("Turtle_Head", (0,1.62,base+.67), (.31,.373,.265), "Bronze", 3)
    ellipse("Turtle_Jaw", (0,1.78,base+.575), (.235,.281,.095), "Oxide", 3)
    for side in (-1,1):
        ellipse("Eye_Ridge", (side*.239,1.733,base+.77), (.09,.112,.076), "Gold", 2)
        ellipse("Inset_Eye", (side*.292,1.753,base+.778), (.034,.047,.038), "Eye", 2)

    shell_base = base+.52
    def point(r, angle):
        return (1.20*r*cos(angle), -.16+1.38*r*sin(angle), shell_base+.85*(1-r*r)**.56)
    for panel in range(10):
        a, b = panel*tau/10, (panel+1)*tau/10
        verts = [point(rad, a+(b-a)*i/5) for rad in (.25,.43,.64,.80,.93,1) for i in range(6)]
        faces = [(i,l,k,j) for row in range(5) for col in range(5)
                 for i,j,k,l in [(row*6+col,row*6+col+1,(row+1)*6+col+1,(row+1)*6+col)]]
        mesh("Carapace_Scute", verts, faces, "Jade" if panel%3 else "JadePale", True)
        stroke("Carapace_Seam", [point(rad, a) for rad in (.25,.43,.64,.80,.93,1)], .020)
        stroke("Carapace_Rim_Inlay", [point(.986, a+(b-a)*i/6) for i in range(7)], .025)
    top = shell_base+.85*(1-.25**2)**.56
    ellipse("Solar_Crown", (0,-.16,top), (.34,.38,.045), "Bronze", 3)
    sun((0,-.16,top+.048), .296, "Z")


def feather(name, start, tip, width, normal, finish):
    start, tip, normal = Vector(start), Vector(tip), Vector(normal)
    axis = (tip-start).normalized()
    side = normal.cross(axis).normalized()
    normal = axis.cross(side).normalized()
    vertices = []
    for t, span in ((0,.30),(.25,1),(.55,.93),(.80,.56),(1,.02)):
        center = start.lerp(tip, t) + normal * (.075*sin(t*pi))
        half_width = side * (width * span * .5)
        vertices += [center-half_width, center+normal*.054*span, center+half_width, center-normal*.031*span]
    faces = [(0,1,2,3),(16,17,18,19)]
    for row in range(4):
        for j in range(4):
            a,b = row*4+j,row*4+(j+1)%4
            faces.append((a,b,b+4,a+4))
    blade = mesh(name, vertices, faces, finish, True)
    stroke(name+"_Edge", [vertices[row*4+2] for row in range(5)], .011 if width < .35 else .016)
    return blade


def objects():
    return set(bpy.context.collection.objects)


def join(name, pieces, pivot):
    bpy.ops.object.select_all(action="DESELECT")
    ordered = sorted(pieces, key=lambda obj: obj.name)
    for piece in ordered:
        piece.select_set(True)
    bpy.context.view_layer.objects.active = ordered[0]
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    bpy.ops.object.join()
    obj = bpy.context.object
    obj.name = name
    bpy.context.scene.cursor.location = pivot
    bpy.ops.object.origin_set(type="ORIGIN_CURSOR")
    return obj


def bird(statue):
    before = objects()
    ellipse("Bird_Torso", (0,-.22,1.43), (.55,.89,.53), "Bronze", 3)
    ellipse("Bird_Breast", (0,.34,1.56), (.434,.425,.49), "Jade", 3)
    ellipse("Pectoral_Disc", (0,.740,1.55), (.206,.043,.206), "Bronze", 3)
    sun((0,.788,1.55), .192, "Y")
    for side in (-1,1):
        if not statue:
            ellipse("Wing_Joint_Cover", (side*.41,.10,1.61), (.25,.295,.253), "Bronze", 3)
        thigh = ellipse("Haunch", (side*.29,-.25,1.00), (.21,.32,.33), "Bronze", 2)
        thigh.rotation_euler.x = -.37
        tube("Standing_Leg", [(side*.30,-.28,1.16),(side*.31,-.41,.72),
                               (side*.34,-.24,.41),(side*.35,-.20,.13)],
             [.134,.117,.085,.085], "Bronze")
        ring("Ankle_Cuff", (side*.35,-.21,.20), .09, .016, "Gold", "Z", 12)
        for i in range(3):
            x = side*.35+(i-1)*.084
            tube("Talons", [(x,-.24,.125),(x,-.03,.08),(x+(i-1)*.036,.15,.061),(x+(i-1)*.047,.23,.026)],
                 [.054,.056,.034,.008], "Gold", 8)
    body = join("Bird_Body", objects()-before, (0,0,0))

    before = objects()
    neck_points = [(0,.27,1.69),(0,.46,1.91),(0,.47,2.14),(0,.36,2.37),(0,.35,2.58),(0,.49,2.76)]
    tube("S_Curve_Neck", [(0,.23,1.46), *neck_points],
         [(.26,.22),(.31,.27),(.27,.25),(.20,.205),(.15,.17),(.13,.15),(.14,.135)], "Bronze", 16)
    for side in (-1,1):
        stroke("Neck_Inlay", [(side*x,y+.085,z) for x, (_,y,z) in zip([.23,.226,.156,.107,.093,.103],neck_points)],
               .020, "Jade")
    ellipse("Bird_Head", (0,.59,2.785), (.205,.298,.197), "Bronze", 3)
    tube("Straight_Beak", [(0,.745,2.752),(0,.96,2.755),(0,1.29,2.767),(0,1.62,2.774)],
         [(.122,.089),(.087,.051),(.044,.031),(.005,.006)], "Gold", 10, True)
    for side in (-1,1):
        ellipse("Eye_Inlay", (side*.17,.697,2.828), (.051,.077,.058), "Gold", 2)
        ellipse("Eye_Deep", (side*.207,.716,2.833), (.021,.041,.025), "Eye", 2)
        stroke("Carved_Brow", [(side*.219,.748,2.873),(side*.202,.67,2.9),(side*.168,.55,2.913)], .016)
        tube("Swept_Crest", [(side*.08,.53,2.915),(side*.12,.31,3.024),(side*.17,.03,3.01),
                            (side*.21,-.23,2.947),(side*.24,-.43,2.98),(side*.25,-.46,3.045)],
             [.076,.070,.046,.033,.022,.011], "Gold", 8)
    neck = join("Bird_Neck", objects()-before, (0,.31,1.72))

    before = objects()
    for i in range(5):
        s = (i-2)*.14
        feather("Tail_Feather", (s*.75,-.72,1.44),(s,-2.38+abs(s)*.9,.56+abs(s)*.9),
                .24, (0,0,1), "Jade" if i%2 else "JadePale")
    tail = join("Bird_Tail", objects()-before, (0,-.72,1.44))
    parts = [body, neck, tail]
    for side, suffix in ((-1,"L"),(1,"R")):
        before = objects()
        shoulder = (side*.46,.11,1.62)
        if statue:
            ellipse("Folded_Wing_Shoulder", (side*.43,-.05,1.55), (.19,.57,.37), "Bronze", 3)
            for row in range(3):
                for i in range(4):
                    y = .27 - i*.245 - row*.12
                    z = 1.59 + row*.17 - .06*i
                    feather("Folded_Feather", (side*(.557+row*.011),y,z),
                            (side*(.596+row*.021),y-.94+row*.11,z-.47+row*.11),
                            .28+row*.012, (side,0,.21), "JadePale" if (row+i)%3==0 else "Jade")
        else:
            tube("Wing_Bone", [shoulder,(side*1.2,-.03,1.76),(side*2.04,-.55,1.74),(side*2.65,-.96,1.63)],
                 [(.28,.25),(.24,.20),(.16,.12),(.047,.057)], "Bronze", 12)
            for row, count in ((0,10),(1,8),(2,7)):
                for i in range(count):
                    q = i / (count-1)
                    start = (side*(.48+1.80*q), .06-.62*q+row*.16, 1.50+.23*q+row*.12)
                    tip = (side*(.65+2.76*q-row*.23*q), -1.39+.53*q+row*.35,
                           1.24+.65*q+row*.12)
                    feather("Flight_Feather", start, tip, .33-row*.035, (0,.31,1),
                            "JadePale" if (row+i)%3==0 else "Jade")
        parts.append(join("Bird_Wing_"+suffix, objects()-before, shoulder))
    return parts


def export(name, parts):
    root = bpy.data.objects.new(name, None)
    bpy.context.collection.objects.link(root)
    bpy.ops.object.select_all(action="DESELECT")
    root.select_set(True)
    for part in parts:
        part.parent = root
        part.select_set(True)
        apply_projected_uv(part)
    bpy.context.view_layer.objects.active = root
    target = DEST / (name + ".fbx")
    bpy.ops.export_scene.fbx(filepath=str(target), use_selection=True, apply_unit_scale=True,
                             axis_forward="-Z", axis_up="Y", add_leaf_bones=False,
                             object_types={"EMPTY","MESH"}, bake_anim=False)
    source = SOURCE / (name + ".blend")
    bpy.data.libraries.write(str(source), {bpy.context.scene}, compress=True)
    print(name, [(obj.name,len(obj.data.polygons)) for obj in parts])
    for part in parts:
        simplifier = part.modifiers.new("Distance LOD", "DECIMATE")
        simplifier.ratio = .47
    bpy.ops.export_scene.fbx(filepath=str(DEST / (name + "_LOD1.fbx")), use_selection=True,
                             apply_unit_scale=True, axis_forward="-Z", axis_up="Y",
                             add_leaf_bones=False, object_types={"EMPTY","MESH"}, bake_anim=False)


def apply_projected_uv(obj):
    """Tile the weathering texture in metre units, including across the joined submeshes."""
    data = obj.data
    layer = data.uv_layers[0] if len(data.uv_layers) else data.uv_layers.new(name="Weathering")
    data.uv_layers.active = layer
    for polygon in data.polygons:
        axis = max(range(3), key=lambda i: abs(polygon.normal[i]))
        u, v = [i for i in range(3) if i != axis]
        for index in polygon.loop_indices:
            point = data.vertices[data.loops[index].vertex_index].co + obj.location
            layer.uv[index].vector = (.93 * point[u], .93 * point[v])


variant = sys.argv[sys.argv.index("--")+1]
assert variant in ("KimQuy_Statue", "ChimLac_Statue", "ChimLac_Boss")
for default in tuple(bpy.context.scene.objects):
    bpy.data.objects.remove(default, do_unlink=True)
if variant == "KimQuy_Statue":
    turtle()
    parts = [join("KimQuy_Sculpture", objects(), (0,0,0))]
else:
    is_statue = variant == "ChimLac_Statue"
    parts = bird(is_statue)
    if is_statue:
        for part in parts:
            part.location.z += .68
        plinth(1.08,1.26,True)
        parts = [join("ChimLac_Ceremonial", objects(), (0,0,0))]
export(variant, parts)
