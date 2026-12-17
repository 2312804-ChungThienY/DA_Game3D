"""Render the game's Dong Son relief sprites in an isolated Blender scene."""

import math
import sys
from pathlib import Path

import bpy


OUTPUT = Path(__file__).resolve().parents[2] / 'Assets/_Project/Resources/DongSonUI'
OUTPUT.mkdir(parents=True, exist_ok=True)


def material(name, hex_value, metal=0, roughness=.42):
    def linear(value):
        value /= 255
        return value / 12.92 if value <= .04045 else ((value + .055) / 1.055) ** 2.4

    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    shader = mat.node_tree.nodes.get('Principled BSDF')
    color = tuple(linear(int(hex_value[i:i + 2], 16)) for i in (0, 2, 4))
    nodes = mat.node_tree.nodes
    noise = nodes.new('ShaderNodeTexNoise')
    noise.inputs['Scale'].default_value = 9
    noise.inputs['Detail'].default_value = 3
    ramp = nodes.new('ShaderNodeValToRGB')
    ramp.color_ramp.elements[0].color = (*(v * .44 for v in color), 1)
    ramp.color_ramp.elements[1].color = (*(v * 1.16 for v in color), 1)
    mat.node_tree.links.new(noise.outputs['Fac'], ramp.inputs[0])
    mat.node_tree.links.new(ramp.outputs[0], shader.inputs['Base Color'])
    shader.inputs['Metallic'].default_value = metal
    shader.inputs['Roughness'].default_value = roughness
    shader.inputs['Specular IOR Level'].default_value = .20
    return mat


bpy.ops.wm.read_factory_settings(use_empty=True)
bronze = material('Đồng Đông Sơn', 'D4A359', .55)
gold = material('Vàng chạm nổi', 'E8C176', .42, .31)
patina = material('Đồng xanh patina', '1F362A', .27)
jade = material('Ngọc bích tối', '061B13', .13)
wood = material('Gỗ mun', '2C180E')
amber = material('Ánh lửa', 'FF9F2A', .10)
hover_bronze = material('Đồng nút đang chọn', '74451E', .48)
scene = bpy.context.scene
scene.render.engine = 'CYCLES'
scene.cycles.samples = 12
scene.cycles.use_denoising = True
scene.render.film_transparent = True
scene.render.image_settings.file_format = 'PNG'
scene.render.image_settings.color_mode = 'RGBA'
scene.view_settings.view_transform = 'Standard'
scene.world = bpy.data.worlds.new('Relief Studio')
scene.world.use_nodes = True
scene.world.node_tree.nodes['Background'].inputs[0].default_value = (.33, .25, .18, 1)
scene.world.node_tree.nodes['Background'].inputs[1].default_value = .33
bpy.ops.object.camera_add(location=(0, 0, 15))
camera = bpy.context.object
camera.data.type = 'ORTHO'
scene.camera = camera
for name, position, power, size in [('Key', (-2, 3, 6), 620, 4), ('Fill', (3, -1, 5), 240, 5)]:
    lamp = bpy.data.lights.new(name, 'AREA')
    lamp.energy = power
    lamp.shape = 'DISK'
    lamp.size = size
    obj = bpy.data.objects.new(name, lamp)
    scene.collection.objects.link(obj)
    obj.location = position

art = bpy.data.collections.new('Relief')
scene.collection.children.link(art)


def mesh(name, vertices, faces, mat, bevel=0):
    data = bpy.data.meshes.new(name)
    data.from_pydata(vertices, [], faces)
    data.update()
    obj = bpy.data.objects.new(name, data)
    art.objects.link(obj)
    data.materials.append(mat)
    if bevel:
        mod = obj.modifiers.new('Cast edge', 'BEVEL')
        mod.width = bevel
        mod.segments = 3
        obj.modifiers.new('Weighted normals', 'WEIGHTED_NORMAL')
    return obj


def plate(name, x, y, w, h, z, mat, chamfer=.10, depth=.07):
    a, b = w / 2, h / 2
    c = min(chamfer, a * .8, b * .8)
    corners = [(-a+c,-b),(a-c,-b),(a,-b+c),(a,b-c),(a-c,b),(-a+c,b),(-a,b-c),(-a,-b+c)]
    verts = [(x+i, y+j, height) for height in (z-depth, z) for i,j in corners]
    return mesh(name, verts, [tuple(reversed(range(8))), tuple(range(8, 16))] +
                [(i,(i+1)%8,(i+1)%8+8,i+8) for i in range(8)], mat, min(c*.24, .016))


def line(name, points, z, mat, thickness=.017, closed=False):
    curve = bpy.data.curves.new(name, 'CURVE')
    curve.dimensions = '3D'
    curve.bevel_depth = thickness
    curve.bevel_resolution = 2
    spline = curve.splines.new('POLY')
    spline.points.add(len(points)-1)
    for point,(x,y) in zip(spline.points,points):
        point.co = (x,y,z,1)
    spline.use_cyclic_u = closed
    obj = bpy.data.objects.new(name, curve)
    art.objects.link(obj)
    curve.materials.append(mat)


def petal(x, y, angle, scale, z, mat):
    points = []
    for side in (-1, 1):
        for i in range(13):
            t = (i if side < 0 else 12-i)/12
            u = side*.19*math.sin(math.pi*t)
            v = .58*t
            points.append((x+scale*(math.cos(angle)*u-math.sin(angle)*v),
                           y+scale*(math.sin(angle)*u+math.cos(angle)*v),z))
    center = (x-.22*scale*math.sin(angle), y+.22*scale*math.cos(angle),z+.05*scale)
    mesh('Cánh sen',points+[center],[(i,(i+1)%len(points),len(points)) for i in range(len(points))],mat)
    line('Gân sen',[(i,j) for i,j,_ in points],z+.004,gold,.010*scale,True)


def lotus(x, y, s, z):
    for angle in (-1.06, -.55, 1.06, .55, 0):
        petal(x,y,angle,s,z+.03*(1-abs(angle)),bronze if angle else gold)


def bird(x,y,s,z,flip=1):
    def p(points):
        return [(x+flip*i*s,y+j*s) for i,j in points]
    line('Chim Lạc',p([(-.43,-.12),(-.27,.07),(-.12,.07),(.08,.2),(.24,.16),(.38,.2),(.23,.08),(.03,.01),(-.14,-.09),(-.43,-.12)]),z,gold,.021*s)
    for i in range(4):
        line('Lông cánh',p([(-.27+i*.065,.065),(-.36+i*.065,.29-i*.035)]),z,bronze,.014*s)
    line('Chân chim',p([(-.08,-.055),(-.16,-.20),(-.26,-.20)]),z,bronze,.012*s)


def meander(x,y,w,z,rotation=0):
    for i in range(6):
        a = (i-3)*w/6
        motif=[(a,-.044),(a,.043),(a+w*.13,.043),(a+w*.13,-.017),
               (a+w*.056,-.017),(a+w*.056,.013)]
        line('Hồi văn',[(x+math.cos(rotation)*u-math.sin(rotation)*v,
                         y+math.sin(rotation)*u+math.cos(rotation)*v) for u,v in motif],z,gold,.011)


def frame(w,h,style):
    if style != 'slot':
        for horizontal in (True, False):
            for side in (-1, 1):
                x, y = (0, side*(h/2-.115)) if horizontal else (side*(w/2-.115),0)
                dx, dy = (w, .23) if horizontal else (.23, h)
                plate('Khung đồng',x,y,dx,dy,0,bronze,.034)
                plate('Đồng phủ patina',x,y,dx-.065,dy-.065,.047,patina,.021)
        for sx in (-1,1):
            for sy in (-1,1):
                x,y=sx*(w/2-.28),sy*(h/2-.28)
                plate('Góc đầu đao',x,y,.45,.45,.067,patina,.085)
                line('Gờ góc',[(x+sx*.17,y-sy*.18),(x+sx*.17,y+sy*.17),
                              (x-sx*.18,y+sy*.17),(x-sx*.11,y+sy*.08)],.092,bronze,.021)
                bird(x-.06*sx,y+.0,.36,.115,sx)
                lotus(x+.095*sx,y-.105,.32,.115)
        for sy in (-1,1):
            meander(0,sy*(h/2-.110),w-.94,.115)
        for sx in (-1,1):
            meander(sx*(w/2-.110),0,h-.94,.115,math.pi/2)
        return
    plate('Mặt đồng',0,0,w,h,0,bronze)
    plate('Men patina',0,0,w-.08,h-.08,.045,patina)
    plate('Nền ngọc',0,0,w-.33,h-.33,.08,jade)
    plate('Mặt ngọc bên trong',0,0,w-.40,h-.40,.102,jade)
    for sx in (-1,1):
        for sy in (-1,1):
            x=sx*(w/2-.29)
            y=sy*(h/2-.30)
            line('Góc đầu đao',[(x+sx*.18,y-sy*.33),(x+sx*.18,y+sy*.18),
                 (x-sx*.33,y+sy*.18),(x-sx*.16,y+sy*.08),(x+sx*.03,y+sy*.06),
                 (x+sx*.05,y-sy*.13)],.14,bronze,.026)
            lotus(x-.055*sx,y-.12*sy,.45,.15)


def button(w,h,base):
    plate('Vành đúc',0,0,w,h,0,bronze,.19)
    plate('Mặt nút',0,0,w-.12,h-.12,.07,base,.14)
    for s in (-1,1):
        bird(s*(w/2-.40),-.025,.7,.15,-s)
        line('Viền trong',[(s*(w/2-.16),-.16),(s*(w/2-.12),0),(s*(w/2-.16),.16)],.14,gold,.016)


def crest():
    button(4.65,.76,patina)
    lotus(0,.17,.69,.18)


def fire():
    plate('Chân lư',0,-.54,.73,.20,.09,bronze)
    plate('Lư đồng',0,-.34,1.25,.43,.12,patina,.17)
    meander(0,-.32,.91,.19)
    for offset,angle,s,mat in [(-.26,.30,.78,amber),(.24,-.42,.85,amber),(0,-.10,1.31,gold),
                               (-.04,.14,.78,amber),(.05,-.02,.50,gold)]:
        petal(offset,-.13,angle,s,.17+(.045 if s<1 else 0),mat)


def disc(name,x,y,r,z,mat):
    plate(name,x,y,r*2,r*2,z,mat,r*.76)


def ring(name,x,y,r,z,mat,thickness=.019):
    line(name,[(x+r*math.cos(i*math.tau/48),y+r*math.sin(i*math.tau/48)) for i in range(48)],
         z,mat,thickness,True)


def drum():
    disc('Thân trống',0,-.12,.49,.10,patina)
    disc('Mặt trống',0,.07,.61,.22,bronze)
    for r in (.25,.44,.53):
        ring('Vành đúc',0,.07,r,.25,gold)
    for i in range(12):
        a=i*math.tau/12
        line('Tia mặt trời',[(0,.07),(.24*math.cos(a),.07+.24*math.sin(a))],.25,gold,.012)
    bird(0,-.26,.35,.25)


def background():
    plate('Nền ngọc chạm',0,0,3.20,3.20,.0,jade,.02)
    engraved=material('Dấu chìm trên nền ngọc','16382C',.05,.72)
    for r in (.46,.69,.84,.89):
        ring('Vành trống chìm',0,0,r,.004,engraved,.008)
    for i in range(12):
        angle=i*math.tau/12
        line('Tia trên trống chìm',[(0,0),(.45*math.cos(angle),.45*math.sin(angle))],.005,engraved,.008)


def seal():
    plate('Ấn',0,0,1.11,1.11,.14,bronze,.14)
    plate('Mặt ấn',0,0,.92,.92,.22,patina,.11)
    line('Dãy núi',[(-.37,-.21),(-.17,.18),(-.05,.03),(.12,.28),(.36,-.22),(-.37,-.21)],.25,gold,.034)
    ring('Mặt trời',-.23,.26,.07,.28,gold,.021)


def feather():
    for i in range(7):
        t=i/7
        angle=-.9+t*.55
        petal(-.22+t*.39,-.49+t*.8,angle,.82*(1-.54*t),.10+i*.012,bronze if i%2 else gold)
    line('Sống lông',[(-.44,-.59),(-.15,-.21),(.11,.14),(.29,.46)],.22,gold,.035)


def key():
    ring('Đầu chìa',0,.31,.24,.15,bronze,.085)
    ring('Đầu chìa viền',0,.31,.27,.19,gold,.025)
    plate('Thân chìa',0,-.18,.18,.59,.13,bronze,.045)
    plate('Răng chìa',.14,-.38,.32,.14,.17,gold,.038)
    plate('Răng nhỏ',.11,-.18,.27,.12,.17,bronze,.04)


def gem():
    disc('Đế ngọc',0,0,.58,.12,bronze)
    disc('Mắt ngọc',0,0,.43,.22,material('Lam ngọc','36AFA1',.22,.29))
    ring('Đường đúc',0,0,.50,.23,gold)
    for y in (-.16,0,.16):
        line('Gợn nước',[(-.28+i*.04,y+.034*math.sin(i*.60)) for i in range(15)],.26,gold,.015)


def knife():
    plate('Cán dao',0,-.37,.20,.40,.15,wood,.05)
    for y in (-.51,-.24,-.16):
        plate('Đai đồng',0,y,.25,.075,.18,bronze,.04)
    metal=material('Lưỡi dao','ABBABB',.54,.28)
    mesh('Vát lưỡi',[(-.15,-.135,.12),(.16,-.135,.12),(.13,.29,.11),(-.09,.62,.12),(-.16,.37,.12),
          (-.025,.06,.195)],[(0,1,5),(1,2,5),(2,3,5),(3,4,5),(4,0,5)],metal)


def render(name,width,height,world_size,draw):
    if '--' in sys.argv and name not in sys.argv[sys.argv.index('--')+1:]:
        return
    for obj in list(art.objects):
        bpy.data.objects.remove(obj,do_unlink=True)
    draw()
    scene.render.resolution_x=width
    scene.render.resolution_y=height
    scene.render.resolution_percentage=100
    camera.data.ortho_scale=world_size
    scene.render.filepath=str(OUTPUT/(name+'.png'))
    bpy.ops.render.render(write_still=True)


render('Frame',256,256,3.22,lambda:frame(3.16,3.16,'frame'))
render('JadeBackground',384,384,3.19,background)
render('Slot',96,96,1.34,lambda:frame(1.29,1.29,'slot'))
render('InventorySlot',96,96,1.34,lambda:(
    plate('Bronze rim',0,0,1.28,1.28,0,bronze,.12),
    plate('Patina bevel',0,0,1.19,1.19,.045,patina,.10),
    plate('Jade inset',0,0,1.10,1.10,.066,jade,.08)))
render('Header',512,132,4.83,crest)
render('ButtonIdle',384,88,4.15,lambda:button(4.08,.88,jade))
render('ButtonHover',384,88,4.15,lambda:button(4.08,.88,hover_bronze))
render('ButtonPressed',384,88,4.15,lambda:button(4.08,.88,wood))
render('Track',384,24,4.15,lambda:(plate('Đường trượt',0,0,4.08,.21,0,bronze,.08),
                                  plate('Rãnh gỗ',0,0,3.98,.13,.025,wood,.04),meander(0,0,3.88,.06)))
render('Lotus',96,96,1.08,lambda:lotus(0,-.35,1.2,.10))
render('Fire',192,192,1.67,fire)
for name,draw in [('Drum',drum),('Key',key),('Seal',seal),('Feather',feather),('Gem',gem),('Knife',knife)]:
    render(name,128,128,1.36,draw)
