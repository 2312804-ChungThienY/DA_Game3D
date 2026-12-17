from PIL import Image
import sys,glob,os
q=sys.argv[1];w,h=520,330
ns=sorted({os.path.basename(p)[:-6] for p in glob.glob(f"{q}/strip/{sys.argv[2]}_*.png")})
o=Image.new("RGB",(5*w//1,len(ns)*h))
for r,n in enumerate(ns):
    for k in range(5):
        p=f"{q}/strip/{n}_{k}.png"
        if os.path.exists(p):o.paste(Image.open(p).convert("RGB"),(k*w,r*h))
print(ns);o.resize((o.width*3//4,o.height*3//4)).save(f"{q}/_{sys.argv[2]}.png")