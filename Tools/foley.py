"""Original mono Foley studies for Don't Wake Dad. Run from the Unity root with Python 3."""
import array, math, random, wave
from pathlib import Path

dst=Path("Assets/_Game/Audio/Foley")
dst.mkdir(exist_ok=True,parents=True)
R=22050
s=math.sin
u=random.uniform
random.seed(533)

# Damped resonances, friction bands and impulse trains. Durations in seconds.
def layer(start,duration,level,hz=0,end=None,friction=0,attack=.005,decay=3,flutter=0):
    phase=low=prev=0
    for n in range(int(duration*R)):
        i=n+int(start*R)
        if i>=len(buf): break
        t=n/R
        p=t/duration
        phase+=math.tau*(hz+((end or hz)-hz)*p)/R
        low+=friction*(u(-1,1)-low)
        prev+=.022*(low-prev)
        sig=(low-prev*.84)*2 if friction else s(phase)+.24*s(phase*2)
        if hz and friction: sig*=.6+.4*s(phase)
        if flutter: sig*=.68+.32*s(flutter*t+2*s(t*21))
        buf[i]+=level*sig*min(1,t/attack,(duration-t)/min(.055,duration*.28))*math.exp(-decay*p)

def knock(t,h,g):
    layer(t,.19,g,h,h*.66,decay=6)
    layer(t,.13,g*.4,h*2.37,decay=7)
    layer(t,.06,g*1.4,friction=.44,attack=.001,decay=8)

def foley(k,v):
    j=u(.91,1.08)
    if k in steps:
        h,f=steps[k]
        adult=k=='Shoe'
        layer(0,.15,.84 if adult else .32,friction=f,attack=.048)
        knock(.053,h*j,.86 if k!='Carpet' else .42)
        knock(.131+u(-.018,.022),h*1.5,.41)
        layer(.106,.18,.78,friction=f,attack=.048)
        if adult: layer(.16,.21,1.12,friction=.19,attack=.082,flutter=115)
        if k=='Stair': layer(.112,.23,.19,265*j,176,flutter=78)
    elif k in ('Creak','Hinge','Rise'):
        for a in range(4):
            t=.115*a
            layer(t,.27,.21,(178+34*a)*j,218*j,attack=.053,flutter=123+a*8)
            layer(t,.32,.32,friction=.18,attack=.07,flutter=94)
        if k=='Rise': layer(.36,.62,.8,friction=.27,attack=.21)
    elif k in ('Stir','Cloth','Grip','Carton','Drawer','Seal','Fridge'):
        for t in (0,len(buf)/R*.36):
            layer(t,len(buf)/R*.56,1,friction=.23 if k!='Seal' else .56,attack=len(buf)/R*.21,flutter=55)
        if k in ('Fridge','Drawer','Carton'): knock(.05,105,.33)
        if k=='Fridge': layer(.09,.31,.33,234,73)
        if k=='Carton': layer(.115,.11,.17,405,244)
        if k=='Seal': knock(.06,319,.17)
    elif k in ('Crackle','Unwrap'):
        for i in range(64):
            t=u(0,len(buf)/R-.038)
            layer(t,u(.009,.048),u(.08,.6),friction=u(.33,1),attack=.001)
            layer(t,.016,.12,u(664,2400),u(510,1730),attack=.001)
    elif k=='Glass':
        knock(0,301,.47)
        for h in (1397,2210,3446): layer(.003,.56,.28,h*j,decay=6)
    elif k=='Pour':
        layer(.12,1.17,.55,friction=.32,attack=.15,decay=.28)
        for a in range(248):
            t=u(.15,1.28)
            h=u(270,1290)*(1+.42*t)
            layer(t,.042,u(.05,.22),h,h*1.38,attack=.002)
    elif k in ('Beep','Button','Cancel'):
        knock(0,342,.23)
        for i in range(dict(Beep=3,Button=1,Cancel=2)[k]):
            layer(.02+i*(.324 if k=='Beep' else .109),.164 if k=='Beep' else .067,.34,1520 if k=='Beep' else 1140,decay=.22)
    elif k in ('Motor','Cooler','Air'):
        for h,g in [(60,.45),(120,.26),(180,.1),(239,.06)]:
            if k!='Air':layer(0,6,g,h,attack=.03,decay=0)
        layer(0,6,1,friction=.044,attack=.03,decay=0)
    elif k in ('Snore','Breath','Sigh','Question'):
        d=len(buf)/R
        layer(0,d*.6,1,friction=.086,attack=d*.25,decay=.97,flutter=138 if k=='Snore' else 0)
        layer(.54*d,d*.45,.82,friction=.13,attack=.18,decay=1.78)
        if k=='Snore':
            for h,g in ((71,.21),(142,.13),(284,.07)):
                layer(.13,d*.43,g,h*j,h*1.29,attack=d*.29,flutter=144*j,decay=.65)
            layer(.29,d*.37,.67,37,26,.27,attack=.47,flutter=172)
        if k=='Question': layer(.09,d*.73,.19,91*j,158,attack=.24,decay=.53)
        if k=='Sigh': layer(.14,.65,.1,126,78,attack=.14)
    else:
        h=dict(Handle=342,Latch=249,Cabinet=171,Slam=78,Thump=118)[k]
        knock(0,h*j,1)
        knock(u(.044,.089),h*.83,.55)
        if k=='Slam':layer(.02,.46,.71,friction=.031)

steps=dict(Carpet=(87,.09),Wood=(134,.16),Tile=(236,.37),Concrete=(178,.59),Stair=(103,.18),Shoe=(78,.14))
lengths=dict(**dict.fromkeys(steps,.38),Creak=.79,Hinge=.76,Rise=1,Stir=.78,Cloth=.57,Grip=.18,Carton=.34,Drawer=.57,Fridge=.48,Seal=.34,Crackle=.28,Unwrap=1.25,Glass=.58,Pour=1.45,Beep=1,Button=.16,Cancel=.23,Motor=6,Cooler=6,Air=6,Snore=2.93,Breath=2.54,Sigh=1.38,Question=.79,Handle=.21,Latch=.22,Cabinet=.26,Slam=.5,Thump=.31)
for k,d in lengths.items():
    for v in range(3 if k in steps or k=='Snore' else 1 if k in ('Motor','Cooler','Air','Button','Cancel','Beep') else 2):
        buf=[0.] * int(R*d)
        foley(k,v)
        peak=max(map(abs,buf))
        with wave.open(str(dst/f'{k}_{v}.wav'),'wb') as w:
            w.setparams((1,2,R,0,'NONE','NONE'))
            w.writeframes(array.array('h',(int(23600*x/peak) for x in buf)).tobytes())
