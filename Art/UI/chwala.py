# Ikona Chwały: złota gwiazda w wieńcu laurowym, rysowana w stylu pozostałych ikon.
import math
from PIL import Image,ImageDraw
K=8; N=160*K
im=Image.new('RGBA',(N,N),(0,0,0,0)); d=ImageDraw.Draw(im)
INK=(43,28,20,255)
def P(pts): return [(x*K,y*K) for x,y in pts]
def shape(pts,fill,w=3.2):
    q=P(pts); d.line(q+q[:2],fill=INK,width=int(2*w*K),joint='curve')
    for x,y in q: d.ellipse((x-w*K,y-w*K,x+w*K,y+w*K),fill=INK)
    d.polygon(q,fill=fill)
cx,cy=80,80
def leaf(a,r,L,W,tilt,side):
    x=cx+side*r*math.sin(a); y=cy+r*math.cos(a)
    t=a+tilt; dx,dy=side*math.cos(t),-math.sin(t); nx,ny=-dy,dx
    up=[(x+dx*L*s+nx*W*math.sin(math.pi*s**.8),y+dy*L*s+ny*W*math.sin(math.pi*s**.8)) for s in [i/14 for i in range(15)]]
    dn=[(x+dx*L*s-nx*W*math.sin(math.pi*s**.8),y+dy*L*s-ny*W*math.sin(math.pi*s**.8)) for s in [i/14 for i in range(14,-1,-1)]]
    return up,dn,(x,y),(x+dx*L,y+dy*L)
for side in(-1,1):
    for i in range(7):
        a=.22+i*.38
        for off,til,c1,c2 in((-1,.75,(122,201,76,255),(84,158,56,255)),(1,-.35,(150,222,96,255),(104,180,66,255))):
            up,dn,p,q=leaf(a,58,33-i*1.2,8.2,til,side)
            shape(up+dn,c1,2.6)
            d.polygon(P(dn+[p,q][::1]),fill=c2)
# wstążka
shape([(62,136),(98,136),(104,150),(80,145),(56,150)],(236,82,68,255),2.6)
def star(R,r,y=0): return [(cx+(R if i%2==0 else r)*math.sin(i*math.pi/5),cy+y-(R if i%2==0 else r)*math.cos(i*math.pi/5)) for i in range(10)]
shape(star(43,19.5,2),(255,199,64,255),3.6)
s=star(43,19.5,2)
for i in range(0,10,2):
    d.polygon(P([(cx,cy+2),s[i],s[(i+1)%10]]),fill=(232,160,40,255) if 0<=i<=4 else (246,184,52,255))
    d.polygon(P([(cx,cy+2),s[i],s[i-1]]),fill=(255,214,96,255))
im=im.resize((160,160),Image.LANCZOS); im.save('Assets/UI/Ikony/Chwala.png')
