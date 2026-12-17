# Texture hiệu ứng riêng của hai trùm: tia nước, sóng, sao choáng. Chạy từ gốc dự án.
import numpy as np
from PIL import Image
OUT='Assets/_Project/Art/Chapter03_04/Boss/FX/'
rng=np.random.default_rng(4)
def noise(h,w,cy,cx):
    g=rng.random((cy,cx)); ys=np.arange(h)/h*cy; xs=np.arange(w)/w*cx
    y0=ys.astype(int)%cy; x0=xs.astype(int)%cx; fy=(ys%1)[:,None]; fx=(xs%1)[None]; fy=fy*fy*(3-2*fy); fx=fx*fx*(3-2*fx)
    y1=(y0+1)%cy; x1=(x0+1)%cx
    return (g[y0][:,x0]*(1-fx)+g[y0][:,x1]*fx)*(1-fy)+(g[y1][:,x0]*(1-fx)+g[y1][:,x1]*fx)*fy
def save(n,rgb,a): Image.fromarray((np.clip(np.dstack([rgb,a]),0,1)*255).astype('uint8')).save(OUT+n)
h,w=128,512; v=np.linspace(-1,1,h)[:,None]; n=.6*noise(h,w,12,6)+.4*noise(h,w,24,16)
core=np.exp(-(v/.28)**2); body=np.clip(1-np.abs(v)**2.2,0,1)*(.35+.9*n)*np.clip((1-np.abs(v))*6,0,1)
a=np.clip(core*.9+body*.8,0,1); k=np.clip(core+.35*(n>.62),0,1)[...,None]
save('T_FX_Tia.png',(1-k)*np.array([.22,.78,.92])+k*np.array([.93,1,1]),a)
h,w=512,512; y=np.linspace(1,0,h)[:,None]; n=.55*noise(h,w,5,18)+.45*noise(h,w,14,44); f=noise(h,w,22,22)*.5+noise(h,w,48,48)*.5
foam=np.clip((y-.62+(f-.5)*.75)*3.2,0,1); foam=np.maximum(foam,np.clip((n-.74)*5,0,1)*.55)
base=(1-y)[...,None]*np.array([.03,.30,.36])+y[...,None]*np.array([.16,.66,.74]); base=base*(.72+.55*n[...,None])
rgb=base*(1-foam[...,None])+foam[...,None]*np.array([.92,1,1]); save('T_FX_Song.png',rgb,np.clip(.72+foam*.4,0,1)*np.clip(y*9,0,1))
h=128; g=np.linspace(-1,1,h); X,Y=np.meshgrid(g,g); r=np.hypot(X,Y)
s=np.clip(1-(np.abs(X)**.5+np.abs(Y)**.5)**2,0,1)**.7+np.exp(-(r/.2)**2)
save('T_FX_Sao.png',np.dstack([np.ones((h,h)),.82+.18*np.clip(s,0,1),.45+.5*np.clip(s-.5,0,1)]),np.clip(s+.35*np.exp(-(r/.42)**2),0,1)*np.clip((1-r)*5,0,1))
