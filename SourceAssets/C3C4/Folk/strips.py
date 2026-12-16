import sys,glob,os,re; from PIL import Image, ImageDraw
d=sys.argv[1]; who=sys.argv[2]; rows={}
for p in sorted(glob.glob(d+"/strip/"+who+"_*.png")): n=os.path.basename(p)[:-4]; rows.setdefault(n[:-3],[]).append((n[-2:],p))
w,h=Image.open(next(iter(rows.values()))[0][1]).size; m=max(map(len,rows.values())); s=Image.new("RGB",(w*m,h*len(rows)),(236,230,214)); g=ImageDraw.Draw(s)
for j,(k,v) in enumerate(rows.items()):
    for i,(f,p) in enumerate(v): s.paste(Image.open(p).convert("RGB"),(i*w,j*h)); g.text((i*w+6,j*h+4),(k+" F" if i==0 else "F")+f,fill=(150,30,0))
s.save(sys.argv[3])
