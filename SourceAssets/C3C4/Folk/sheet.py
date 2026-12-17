import sys; from PIL import Image
o=sys.argv[1]; h=int(sys.argv[2]); ims=[Image.open(p).convert('RGB') for p in sys.argv[3:]]
ims=[i.resize((int(i.width*h/i.height),h),Image.LANCZOS) for i in ims]; W=sum(i.width for i in ims); s=Image.new('RGB',(W,h)); x=0
for i in ims: s.paste(i,(x,0)); x+=i.width
s.save(o)
