from pathlib import Path
from struct import pack

folder=Path('Logs/5C/film')
frames=sorted(f for f in folder.glob('*.jpg') if f.stem.isdigit())
w,h,fps=640,360,12
rate=int((folder/'rate.txt').read_text(encoding='utf-8-sig'))
pcm=(folder/'mix.pcm').read_bytes()
n=len(frames)
assert abs(len(pcm)/(4*rate)-n/fps)<.45
print('captured audio',rate,len(pcm)/4/rate)
pcm=pcm[:n*rate//fps*4].ljust(n*rate//fps*4,b'\0')
assert n>10
def chunk(name,data):
 return name+pack('<I',len(data))+data+b'\0'*(len(data)%2)
def group(name,data):
 return chunk(b'LIST',name+data)
page=max(f.stat().st_size for f in frames)
avih=pack('<14I',1000000//fps,page*fps+4*rate,0,16,n,0,2,page,w,h,0,0,0,0)
stream=pack('<4s4sIHH8I4h',b'vids',b'MJPG',0,0,0,0,1,fps,0,n,page,0xffffffff,0,0,0,w,h)
fmt=pack('<IiiHH4sIiiII',40,w,h,1,24,b'MJPG',w*h*3,0,0,0,0)
aud=pack('<4s4sIHH8I4h',b'auds',bytes(4),0,0,0,0,4,rate*4,0,len(pcm)//4,rate*4//fps,0xffffffff,4,0,0,0,0)
wave=pack('<HHIIHH',1,2,rate,4*rate,4,16)
audio=group(b'strl',chunk(b'strh',aud)+chunk(b'strf',wave))
header=group(b'hdrl',chunk(b'avih',avih)+group(b'strl',chunk(b'strh',stream)+chunk(b'strf',fmt))+audio)
data=bytearray()
index=bytearray()
for i,f in enumerate(frames):
 raw=f.read_bytes()
 assert raw[:2]==b'\xff\xd8'
 index.extend(pack('<4sIII',b'00dc',16,len(data)+4,len(raw)))
 data.extend(chunk(b'00dc',raw))
 samples=pcm[(i*rate//fps)*4:((i+1)*rate//fps)*4]
 index.extend(pack('<4sIII',b'01wb',16,len(data)+4,len(samples)))
 data.extend(chunk(b'01wb',samples))
out=Path('Review/5C/Wake.avi')
out.parent.mkdir(exist_ok=True,parents=True)
out.write_bytes(chunk(b'RIFF',b'AVI '+header+group(b'movi',data)+chunk(b'idx1',index)))
print(n,n/fps,out.stat().st_size)
