"""Montage following the reference TikTok: same cut timeline, cinematic grade, whip-blur cuts,
glowing badge on black, light-leak flash, slow push-ins. Audio: the reference's sound."""
import subprocess, os, sys
S = '/tmp/claude-0/s/206219165553/scratchpad'
SRC, SEG = f'{S}/src', f'{S}/seg_ref_soft'
os.makedirs(SEG, exist_ok=True)
W, H, FPS = 1080, 1920, 30
END = 33.6
BOLD = '/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf'
def place_label(txt, color):
    tp = f'{S}/txt_place_{txt[0]}.txt'; open(tp, 'w', encoding='utf-8').write(txt)
    fs = "if(lt(t,0.15),130*(1.3-0.3*t/0.15),130)"
    return (f",drawbox=x=0:y=1560:w=iw:h=210:color=black@0.45:t=fill"
            f",drawtext=fontfile={BOLD}:textfile={tp}:fontsize='{fs}':fontcolor={color}:borderw=6:bordercolor=black@0.7"
            f":x=(w-text_w)/2:y=1665-text_h/2")


def run(cmd):
    r = subprocess.run(cmd, capture_output=True, text=True)
    if r.returncode:
        print(' '.join(cmd)[:2500]); print(r.stderr[-2500:]); sys.exit(1)

GRADE = ("eq=contrast=1.12:saturation=1.22:gamma=0.97,"
         "colorbalance=rs=-0.06:gs=0.0:bs=0.07:rm=0.02:bm=-0.02:rh=0.07:gh=0.02:bh=-0.07,"
         "vignette=PI/6,unsharp=5:5:0.9:3:3:0.3")

def push(n, z0=1.0, z1=1.07):
    return (f"zoompan=z='{z0}+({z1}-{z0})*on/{max(n - 1, 1)}':x='iw/2-(iw/zoom/2)':y='ih/2-(ih/zoom/2)'"
            f":d=1:s={W}x{H}:fps={FPS}")

def whip(d, cut_in=True, cut_out=True):
    return ''  # soft cross-dissolves are used instead
    s = ''
    if cut_in:
        s += ",avgblur=sizeX=60:sizeY=1:enable='lt(t,0.067)',avgblur=sizeX=25:sizeY=1:enable='between(t,0.067,0.1)'"
    if cut_out:
        s += f",avgblur=sizeX=25:sizeY=1:enable='between(t,{d - 0.1:.3f},{d - 0.067:.3f})',avgblur=sizeX=60:sizeY=1:enable='gt(t,{d - 0.067:.3f})'"
    return s

ENC = ['-an', '-c:v', 'libx264', '-preset', 'slow', '-crf', '16', '-tune', 'film', '-profile:v', 'high', '-pix_fmt', 'yuv420p', '-r', str(FPS)]

def vid(out, name, ss, n, speed=1.0, z=(1.0, 1.07), extra=''):
    d = n / FPS
    slow = speed < 1
    vf = (f"setpts=(PTS-STARTPTS)/{speed},"
          + (f"minterpolate=fps={FPS}:mi_mode=mci:mc_mode=aobmc:me_mode=bidir," if slow else f"fps={FPS},")
          + f"hqdn3d=2:1.5:4:3,scale={int(W*1.25)}:{int(H*1.25)}:force_original_aspect_ratio=increase:flags=lanczos,crop={int(W*1.25)}:{int(H*1.25)},setsar=1,{push(n, *z)},{GRADE}"
          + whip(d) + extra)
    run(['ffmpeg', '-y', '-v', 'error', '-ss', str(ss), '-i', f'{SRC}/{name}.mp4', '-vf', vf, '-frames:v', str(n)] + ENC + [out])

def pic(out, name, n, z=(1.0, 1.08), crop=None, extra=''):
    d = n / FPS
    if crop:  # crop = (x, y, w) fraction window of the photo, 9:16
        x, y, w = crop
        pre = f"crop=iw*{w}:iw*{w}*16/9:iw*{x}:ih*{y},scale={int(W*1.25)}:{int(H*1.25)}:flags=lanczos"
        fc = f"[0]{pre},setsar=1,{push(n, *z)},{GRADE}{whip(d)}{extra}[v]"
    else:
        fc = (f"[0]scale={W}:{H}:force_original_aspect_ratio=increase,crop={W}:{H},boxblur=30:5,eq=brightness=-0.12[bg];"
              f"[0]scale={int(W*1.25)}:-2:flags=lanczos[fg];[bg]scale={int(W*1.25)}:{int(H*1.25)}[bg2];[bg2][fg]overlay=0:(H-h)/2,setsar=1,{push(n, *z)},{GRADE}{whip(d)}{extra}[v]")
    run(['ffmpeg', '-y', '-v', 'error', '-loop', '1', '-framerate', str(FPS), '-i', f'{SRC}/{name}',
         '-filter_complex', fc, '-map', '[v]', '-frames:v', str(n)] + ENC + [out])

def title(out, n):
    d = n / FPS
    vf = (f"scale={W}:{H},setsar=1,{push(n, 0.94, 1.0)},"
          f"format=yuv420p")
    run(['ffmpeg', '-y', '-v', 'error', '-loop', '1', '-framerate', str(FPS), '-i', f'{S}/ref/title.png',
         '-vf', vf, '-frames:v', str(n)] + ENC + [out])

def leak(out, n):
    # warm film-burn flash: bright warm gradient with grain, peaking mid-way
    vf = (f"format=rgb24,geq=r='255':g='225+20*sin(X/90+T*20)':b='170+60*Y/H',"
          f"noise=alls=25:allf=t,format=yuv420p")
    run(['ffmpeg', '-y', '-v', 'error', '-f', 'lavfi', '-i', f'color=c=white:s={W}x{H}:r={FPS}',
         '-vf', vf, '-frames:v', str(n)] + ENC + [out])

# (end time in reference timeline, kind, args)
TL = [
    (0.73, 'p', dict(name='IMG_3912.jpg', crop=(0.15, 0.05, 0.7), z=(1.15, 1.05))),
    (1.20, 'v', dict(name='IMG_7211', ss=1.0)),
    (1.80, 'v', dict(name='IMG_7208', ss=2.0)),
    (2.87, 'v', dict(name='IMG_7219', ss=0.3, z=(1.0, 1.12))),
    (3.47, 'v', dict(name='IMG_7214', ss=1.5)),
    (4.30, 'v', dict(name='IMG_7218', ss=0.5)),
    (5.03, 'v', dict(name='IMG_7217', ss=5.0)),
    (5.83, 'v', dict(name='IMG_7201', ss=1.5)),
    (7.30, 'title', {}),
    (8.07, 'v', dict(name='IMG_7203', ss=3.0, z=(1.0, 1.15))),
    (9.00, 'v', dict(name='IMG_7200', ss=0.8, speed=1.2)),
    (10.03, 'v', dict(name='IMG_7193', ss=3.8, speed=1.2)),
    (11.00, 'v', dict(name='IMG_7184', ss=0.8, speed=1.2)),
    (12.43, 'v', dict(name='IMG_7179', ss=1.6)),
    (15.33, 'v', dict(name='IMG_7200', ss=12.0, speed=0.6, z=(1.0, 1.12))),
    (17.03, 'v', dict(name='IMG_7194', ss=0.3)),
    (18.83, 'v', dict(name='IMG_7193', ss=15.2)),
    (19.63, 'v', dict(name='IMG_7196', ss=0.5, speed=1.2)),
    (20.47, 'v', dict(name='IMG_7190', ss=1.2, speed=1.2)),
    (21.50, 'v', dict(name='IMG_7200', ss=18.6, speed=1.2)),
    (22.37, 'v', dict(name='IMG_7193', ss=18.5, speed=1.2)),
    (23.30, 'v', dict(name='IMG_7184', ss=4.4, speed=1.2)),
    (24.53, 'v', dict(name='IMG_7177', ss=0.3)),
    (25.93, 'v', dict(name='IMG_7169', ss=2.0)),
    (27.00, 'v', dict(name='IMG_7168', ss=0.3)),
    (28.20, 'p', dict(name='IMG_3935.JPG', extra=place_label('1 ОРЫН', '0xFFD54A'))),
    (29.27, 'p', dict(name='IMG_3931.JPG', extra=place_label('2 ОРЫН', '0xE6EEF5'))),
    (30.27, 'p', dict(name='IMG_3933.JPG', extra=place_label('3 ОРЫН', '0xE8A25C'))),
    (END, 'p', dict(name='IMG_3936.JPG', z=(1.0, 1.04), extra=",fade=t=out:st=2.5:d=0.83")),
]

OV = 9  # 0.3 s cross-dissolve
segs, prev = [], 0
for i, (end, kind, a) in enumerate(TL):
    n = round(end * FPS) - round(prev * FPS) + (OV if i < len(TL) - 1 else 0)
    out = f'{SEG}/{i:02d}.mp4'
    if kind == 'v': vid(out, n=n, **a)
    elif kind == 'p': pic(out, n=n, **a)
    elif kind == 'title': title(out, n)
    else: leak(out, n)
    segs.append(out); prev = end
    print(i, kind, a.get('name', ''), n, flush=True)

# chain soft cross-dissolves; each cut lands exactly at its timeline time
inputs, fc, last = [], '', '[0:v]'
for k, sg in enumerate(segs):
    inputs += ['-i', sg]
for k in range(1, len(segs)):
    cut = round(TL[k - 1][0] * FPS) / FPS
    kind = 'fade'
    lab = f'[x{k}]'
    fc += f"{last}[{k}:v]xfade=transition={kind}:duration={OV / FPS:.4f}:offset={cut:.4f}{lab};"
    last = lab
fc += f"{last}format=yuv420p[v]"
run(['ffmpeg', '-y', '-v', 'error'] + inputs + ['-filter_complex', fc, '-map', '[v]'] + ENC + [f'{S}/ref_concat_soft.mp4'])
os.makedirs(f'{S}/out', exist_ok=True)
# version with the reference sound
run(['ffmpeg', '-y', '-v', 'error', '-i', f'{S}/ref_concat_soft.mp4', '-i', f'{S}/ref/ref.mp4',
     '-filter_complex', f'[1:a]atrim=0:{END},afade=t=out:st=30.6:d=1.2,apad,atrim=0:{END},loudnorm=I=-14:TP=-1.5,aresample=48000[a]',
     '-map', '0:v', '-map', '[a]', '-c:v', 'copy', '-c:a', 'aac', '-b:a', '192k', '-shortest', '-movflags', '+faststart',
     f'{S}/out/volleyball_ref_style_soft.mp4'])
# silent version (to add the sound inside TikTok)
run(['ffmpeg', '-y', '-v', 'error', '-i', f'{S}/ref_concat_soft.mp4', '-c', 'copy', '-movflags', '+faststart',
     f'{S}/out/volleyball_ref_style_soft_no_sound.mp4'])
print('done')
