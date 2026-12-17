import sys,io,os
src,out=sys.argv[1:3]
try:
    import fitz; d=fitz.open(src); n=0
    for p in d:
        for im in p.get_image_info(xrefs=True):
            if im['width']<600: continue
            n+=1; x=d.extract_image(im['xref']); open(f"{out}/H{n:02d}.{x['ext']}","wb").write(x['image']); print(n,p.number+1,im['width'],im['height'])
except ImportError:
    from pypdf import PdfReader; n=0
    for i,p in enumerate(PdfReader(src).pages):
        for im in p.images:
            w,h=im.image.size
            if w<600: continue
            n+=1; im.image.convert('RGB').save(f"{out}/H{n:02d}.jpg",quality=92); print(n,i+1,w,h)
