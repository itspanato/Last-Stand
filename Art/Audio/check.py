import subprocess,sys,numpy as np
from ls_synth import *
import music
def load(p):
    r=subprocess.run(["ffmpeg","-v","error","-i",p,"-f","f32le","-ac","2","-ar","44100","-"],capture_output=True,check=True).stdout
    return np.frombuffer(r,"<f4").reshape(-1,2).astype(float)
N="C C# D Eb E F F# G G# A Bb B".split()
meta={"ludzie":(96,4),"grzyby":(108,4),"kamienie":(88,5),"demony":(128,4),"nieumarli":(108,3),"bogoroby":(114,4),
      "roj":(122,3.5),"siec":(116,4),"lowcy":(126,3),"bezcielesni":(84,4),"paladyni":(92,4),"ksiezyc":(88,3)}
for n,(bpm,m) in meta.items():
    c,f=[load(f"out/music/muzyka-{n}-{k}.ogg") for k in("spokoj","walka")]
    print(n,"próbki",len(c),len(f),"razem LUFS %.1f szczyt %.2f"%(loudness(c+f),np.abs(c+f).max()))
    for k,x in(("spokoj",c),("walka",f)):
        X=np.abs(np.fft.rfft(x.mean(1)))**2; w=np.fft.rfftfreq(len(x),1/SR)
        b=[X[(w>=lo)&(w<hi)].sum() for lo,hi in((0,120),(120,300),(300,1000),(1000,3000),(3000,8000),(8000,20000))]
        print("  ",k,"pasma dB",*["%.0f"%(10*np.log10(q/sum(b))) for q in b],"telefon LUFS %.1f"%loudness(high(x,350,3)))
        L=int(m*60/bpm*SR); out=[]
        for i in range(8,16):
            y=x[i*L:(i+1)*L].mean(1)*np.hanning(L); Y=np.abs(np.fft.rfft(y)); v=np.fft.rfftfreq(L,1/SR)
            q=(v>100)&(v<2000); ch=np.bincount((np.round(12*np.log2(v[q]/261.63)).astype(int)%12),Y[q]**2,12)
            out.append("/".join(N[j] for j in np.argsort(-ch)[:4]))
        print("      takty 9-16:"," ".join(out))
