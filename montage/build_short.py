import subprocess, os, sys
S = '/tmp/claude-0/s/206219165553/scratchpad'
SRC, SEG, TXT = f'{S}/src', f'{S}/seg_short', f'{S}/txt'
os.makedirs(SEG, exist_ok=True); os.makedirs(TXT, exist_ok=True)
BOLD = '/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf'
W, H, FPS = 1080, 1920, 30
FADE = 0.2

def dur(p):
    return float(subprocess.check_output(['ffprobe', '-v', 'error', '-show_entries', 'format=duration', '-of', 'csv=p=0', p]))

def txtfile(name, text):
    p = f'{TXT}/{name}.txt'
    open(p, 'w', encoding='utf-8').write(text)
    return p

def label(name, text, start=0.4, length=3.2):
    """Lower-third section label."""
    p = txtfile(name, text)
    en = f"between(t,{start},{start+length})"
    a = f"if(lt(t,{start}+0.4),(t-{start})/0.4,if(gt(t,{start+length}-0.4),({start+length}-t)/0.4,1))"
    return (f",drawbox=x=0:y=1500:w=iw:h=170:color=0x0B3D91@0.65:t=fill:enable='{en}'"
            f",drawtext=fontfile={BOLD}:textfile={p}:fontsize=72:fontcolor=white:x=(w-text_w)/2:y=1500+(170-text_h)/2"
            f":alpha='{a}':enable='{en}'")

def title(name, text, size=80, d=5, cy='h/2'):
    lines = text.split('\n')
    lh = int(size * 1.35)
    top = f"({cy})-{lh*len(lines)//2}"
    out = f",drawbox=x=0:y=({cy.replace('h','ih')})-{lh*len(lines)//2+60}:w=iw:h={lh*len(lines)+120}:color=0x0B3D91@0.6:t=fill"
    for k, ln in enumerate(lines):
        p = txtfile(f'{name}_{k}', ln)
        out += (f",drawtext=fontfile={BOLD}:textfile={p}:fontsize={size}:fontcolor=white"
                f":x=(w-text_w)/2:y={top}+{k*lh}+({lh}-{size})/2:shadowx=3:shadowy=3:shadowcolor=black@0.6"
                f":alpha='if(lt(t,0.6),t/0.6,1)'")
    return out

def run(cmd):
    r = subprocess.run(cmd, capture_output=True, text=True)
    if r.returncode:
        print(r.stderr[-2000:]); sys.exit(1)

ENC = ['-c:v', 'libx264', '-preset', 'medium', '-crf', '20', '-pix_fmt', 'yuv420p', '-r', str(FPS),
       '-c:a', 'aac', '-b:a', '160k', '-ar', '48000', '-ac', '2', '-movflags', '+faststart']

def video(i, name, extra='', ss=0, t=None):
    src = f'{SRC}/{name}.mp4'
    d = t if t else dur(src) - ss
    vf = (f"scale={W}:{H}:force_original_aspect_ratio=increase,crop={W}:{H},setsar=1,fps={FPS}{extra}"
          f",fade=t=in:st=0:d={FADE},fade=t=out:st={d-FADE:.3f}:d={FADE}")
    af = (f"loudnorm=I=-16:TP=-1.5:LRA=11,aresample=48000,afade=t=in:st=0:d={FADE},"
          f"afade=t=out:st={d-FADE:.3f}:d={FADE}")
    out = f'{SEG}/{i:02d}.mp4'
    run(['ffmpeg', '-y', '-v', 'error', '-ss', str(ss), '-i', src, '-vf', vf, '-af', af, '-t', f'{d:.3f}'] + ENC + [out])
    return out

def photo(i, name, d, extra=''):
    src = f'{SRC}/{name}'
    n = int(d * FPS)
    fc = (f"[0]scale={W}:{H}:force_original_aspect_ratio=increase,crop={W}:{H},boxblur=30:5,eq=brightness=-0.08[bg];"
          f"[0]scale={W}:-2[fg];[bg][fg]overlay=0:(H-h)/2,scale={W*2}:{H*2},"
          f"zoompan=z='1+0.06*on/{n}':x='iw/2-(iw/zoom/2)':y='ih/2-(ih/zoom/2)':d={n}:s={W}x{H}:fps={FPS},setsar=1"
          f"{extra},fade=t=in:st=0:d={FADE},fade=t=out:st={d-FADE:.3f}:d={FADE}[v]")
    out = f'{SEG}/{i:02d}.mp4'
    run(['ffmpeg', '-y', '-v', 'error', '-loop', '1', '-framerate', str(FPS), '-i', src,
         '-f', 'lavfi', '-i', 'anullsrc=r=48000:cl=stereo',
         '-filter_complex', fc, '-map', '[v]', '-map', '1:a', '-t', f'{d:.3f}'] + ENC + [out])
    return out

L = lambda k, txt: label(k, txt, 0.2, 2.2)
plan = [
    ('p', 'IMG_3912.jpg', 3, title('t_intro', 'ВОЛЕЙБОЛДАН\nҚАЙЫРЫМДЫЛЫҚ\nТУРНИРІ')),
    ('v', 'IMG_7219', L('l1', 'Ашылу салтанаты'), 0, 2.5),
    ('v', 'IMG_7211', '', 0, 3.5),
    ('v', 'IMG_7208', '', 1, 2.5),
    ('v', 'IMG_7217', '', 5, 3),
    ('v', 'IMG_7201', L('l2', 'Ойындар'), 1, 3),
    ('v', 'IMG_7200', '', 0.5, 3),
    ('v', 'IMG_7193', '', 3.5, 4),
    ('v', 'IMG_7200', '', 12, 3.5),
    ('v', 'IMG_7184', '', 4, 3),
    ('v', 'IMG_7179', '', 1.5, 3),
    ('v', 'IMG_7190', '', 0.5, 2.6),
    ('v', 'IMG_7196', '', 0, 3.5),
    ('v', 'IMG_7177', L('l3', 'Марапаттау'), 0, 2.5),
    ('v', 'IMG_7169', '', 2, 5),
    ('v', 'IMG_7168', '', 0, 3.6),
    ('p', 'IMG_3931.JPG', 2.5, L('l4', 'Жеңімпаздар')),
    ('p', 'IMG_3933.JPG', 2.5, ''),
    ('p', 'IMG_3936.JPG', 4, title('t_end', 'Қатысқандарыңызға\nрахмет!', size=70, cy='h*0.72')),
]

segs = []
for i, item in enumerate(plan):
    if item[0] == 'v':
        segs.append(video(i, item[1], item[2], item[3], item[4]))
    else:
        segs.append(photo(i, item[1], item[2], item[3]))
    print('ok', i, item[1], flush=True)

lst = f'{S}/list_short.txt'
open(lst, 'w').write(''.join(f"file '{s}'\n" for s in segs))
os.makedirs(f'{S}/out', exist_ok=True)
run(['ffmpeg', '-y', '-v', 'error', '-f', 'concat', '-safe', '0', '-i', lst, '-c', 'copy', '-movflags', '+faststart',
     f'{S}/out/volleyball_tournament_1min.mp4'])
print('done', dur(f'{S}/out/volleyball_tournament_1min.mp4'))
