"""Fast beat-synced montage: cuts on 120 BPM beats, punch zooms, white flashes, big titles."""
import subprocess, os, sys
S = '/tmp/claude-0/s/206219165553/scratchpad'
SRC, SEG, TXT = f'{S}/src', f'{S}/seg_beat', f'{S}/txt_beat'
os.makedirs(SEG, exist_ok=True); os.makedirs(TXT, exist_ok=True)
BOLD = '/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf'
W, H, FPS = 1080, 1920, 30
BEAT = 0.5                    # 120 BPM
FPB = int(BEAT * FPS)         # 15 frames per beat, exact
TAIL = 2.5
ORIG_VOL = 0.30

def run(cmd):
    r = subprocess.run(cmd, capture_output=True, text=True)
    if r.returncode:
        print(' '.join(cmd)[:3000]); print(r.stderr[-3000:]); sys.exit(1)

def tf(text):
    p = f'{TXT}/{abs(hash(text))}.txt'
    open(p, 'w', encoding='utf-8').write(text)
    return p

def big_text(lines, size=120, starts=None, cy=0.5):
    """Centered stacked words; each word pops in at its start time."""
    starts = starts or [0.0] * len(lines)
    lh = int(size * 1.25)
    top = f"h*{cy}-{lh * len(lines) // 2}"
    out = ''
    for k, (ln, st) in enumerate(zip(lines, starts)):
        fs = f"if(lt(t-{st},0.15),{size}*(1.25-0.25*(t-{st})/0.15),{size})"
        out += (f",drawtext=fontfile={BOLD}:textfile={tf(ln)}:fontsize='{fs}':fontcolor=white"
                f":borderw=9:bordercolor=0x0B2A6B:shadowx=0:shadowy=8:shadowcolor=black@0.5"
                f":x=(w-text_w)/2:y={top}+{k * lh}+({lh}-text_h)/2:enable='gte(t,{st})'")
    return out

PUNCH = "zoompan=z='if(lt(on,7),1.16-0.0228*on,1+0.0006*(on-7))':x='iw/2-(iw/zoom/2)':y='ih/2-(ih/zoom/2)':d=1:s=1080x1920:fps=30"
FLASH = ",fade=t=in:st=0:d=0.25:color=white"

ENC = ['-c:v', 'libx264', '-preset', 'medium', '-crf', '20', '-pix_fmt', 'yuv420p', '-r', str(FPS),
       '-c:a', 'aac', '-b:a', '160k', '-ar', '48000', '-ac', '2']

def shot(i, kind, name, ss, beats, speed=1.0, text='', flash=False, extra_sec=0.0, fade_out=0.0):
    frames = beats * FPB + int(extra_sec * FPS)
    d = frames / FPS
    post = (FLASH if flash else '') + text
    if fade_out:
        post += f",fade=t=out:st={d - fade_out:.3f}:d={fade_out}"
    out = f'{SEG}/{i:03d}.mp4'
    if kind == 'v':
        src = f'{SRC}/{name}.mp4'
        slow = speed < 1
        vf = (f"setpts=(PTS-STARTPTS)/{speed},"
              + (f"minterpolate=fps={FPS}:mi_mode=blend," if slow else f"fps={FPS},")
              + f"scale={W}:{H}:force_original_aspect_ratio=increase,crop={W}:{H},setsar=1,"
              + f"eq=contrast=1.08:saturation=1.18,{PUNCH}{post}")
        tempo = speed if speed >= 0.5 else 0.5
        af = (f"loudnorm=I=-16:TP=-1.5,atempo={tempo},volume={ORIG_VOL},apad,atrim=0:{d:.4f},"
              f"afade=t=in:d=0.03,afade=t=out:st={d - 0.05:.4f}:d=0.05")
        run(['ffmpeg', '-y', '-v', 'error', '-ss', str(ss), '-i', src, '-vf', vf, '-af', af,
             '-frames:v', str(frames), '-t', f'{d:.4f}'] + ENC + [out])
    else:
        src = f'{SRC}/{name}'
        fc = (f"[0]scale={W}:{H}:force_original_aspect_ratio=increase,crop={W}:{H},boxblur=30:5,eq=brightness=-0.1[bg];"
              f"[0]scale={W}:-2[fg];[bg][fg]overlay=0:(H-h)/2,eq=contrast=1.06:saturation=1.15,"
              f"{PUNCH}{post}[v]")
        run(['ffmpeg', '-y', '-v', 'error', '-loop', '1', '-framerate', str(FPS), '-i', src,
             '-f', 'lavfi', '-i', 'anullsrc=r=48000:cl=stereo', '-filter_complex', fc,
             '-map', '[v]', '-map', '1:a', '-frames:v', str(frames), '-t', f'{d:.4f}'] + ENC + [out])
    return out, beats

G = 1.3  # game footage speed
plan = [
    # INTRO (8 beats): words pop on beats, then fast cuts under the riser
    ('p', 'IMG_3912.jpg', 0, 4, 1, big_text(['ВОЛЕЙБОЛДАН', 'ҚАЙЫРЫМДЫЛЫҚ', 'ТУРНИРІ'], 85, [0, 0.5, 1.0])),
    ('p', 'IMG_3911.JPG', 0, 2, 1, ''),
    ('v', 'IMG_7214', 1, 1, 1, ''),
    ('v', 'IMG_7208', 2, 1, 1, ''),
    # OPENING (16)
    ('v', 'IMG_7219', 0.5, 2, 1, big_text(['АШЫЛУ', 'САЛТАНАТЫ'], 120), True),
    ('v', 'IMG_7211', 1, 2, 1, ''),
    ('v', 'IMG_7211', 6, 2, 1, ''),
    ('v', 'IMG_7208', 4, 2, 1, ''),
    ('v', 'IMG_7218', 0.5, 2, 1, ''),
    ('v', 'IMG_7217', 5, 2, 1, ''),
    ('v', 'IMG_7203', 3, 2, 1, ''),
    ('v', 'IMG_7201', 1.5, 2, 1, ''),
    # GAMES (44)
    ('v', 'IMG_7200', 0.8, 2, G, big_text(['ОЙЫН', 'БАСТАЛДЫ!'], 125), True),
    ('v', 'IMG_7193', 3.8, 2, G, ''),
    ('v', 'IMG_7184', 0.8, 2, G, ''),
    ('v', 'IMG_7179', 1.8, 2, G, ''),
    ('v', 'IMG_7200', 12.0, 2, G, ''),
    ('v', 'IMG_7196', 0.5, 2, G, ''),
    ('v', 'IMG_7190', 1.2, 2, G, ''),
    ('v', 'IMG_7193', 5.8, 2, G, ''),
    ('v', 'IMG_7184', 4.5, 2, G, ''),
    ('v', 'IMG_7200', 13.5, 2, G, ''),
    ('v', 'IMG_7193', 15.5, 2, G, ''),
    ('v', 'IMG_7194', 0.5, 2, 1, ''),
    ('v', 'IMG_7200', 18.8, 2, G, ''),
    ('v', 'IMG_7193', 18.5, 2, G, ''),
    ('v', 'IMG_7196', 2.2, 2, G, ''),
    ('v', 'IMG_7179', 4.0, 2, G, ''),
    ('v', 'IMG_7200', 1.3, 1, G, '', True),
    ('v', 'IMG_7193', 4.3, 1, G, ''),
    ('v', 'IMG_7184', 1.2, 1, G, ''),
    ('v', 'IMG_7179', 2.3, 1, G, ''),
    ('v', 'IMG_7200', 12.6, 1, G, ''),
    ('v', 'IMG_7193', 6.3, 1, G, ''),
    ('v', 'IMG_7184', 5.0, 1, G, ''),
    ('v', 'IMG_7190', 1.8, 1, G, ''),
    ('v', 'IMG_7200', 1.0, 4, 0.5, '', True),
    # AWARDS (22)
    ('v', 'IMG_7177', 0, 2, 1, big_text(['МАРАПАТТАУ'], 100), True),
    ('v', 'IMG_7175', 0.5, 2, 1, ''),
    ('v', 'IMG_7169', 1.5, 2, 1, ''),
    ('v', 'IMG_7169', 5, 2, 1, ''),
    ('v', 'IMG_7169', 9, 2, 1, ''),
    ('v', 'IMG_7169', 13, 2, 1, ''),
    ('v', 'IMG_7168', 0, 4, 1, big_text(['ЧЕМПИОНДАР!'], 95, cy=0.78)),
    ('p', 'IMG_3931.JPG', 0, 2, 1, '', True),
    ('p', 'IMG_3933.JPG', 0, 2, 1, '', True),
    ('p', 'IMG_3935.JPG', 0, 2, 1, '', True),
    # END (4 + tail)
    ('p', 'IMG_3936.JPG', 0, 4, 1, big_text(['РАХМЕТ!'], 140, cy=0.75), True),
]

segs, total_beats = [], 0
for i, it in enumerate(plan):
    kind, name, ss, beats, speed, text = it[:6]
    flash = it[6] if len(it) > 6 else False
    last = i == len(plan) - 1
    o, b = shot(i, kind, name, ss, beats, speed, text, flash,
                extra_sec=TAIL if last else 0, fade_out=1.2 if last else 0)
    segs.append(o); total_beats += b
    print(i, name, total_beats, flush=True)

print('beats', total_beats)
run(['python3', f'{S}/music.py', f'{S}/music.wav', str(total_beats)])
lst = f'{S}/list_beat.txt'
open(lst, 'w').write(''.join(f"file '{s}'\n" for s in segs))
run(['ffmpeg', '-y', '-v', 'error', '-f', 'concat', '-safe', '0', '-i', lst, '-c', 'copy', f'{S}/beat_concat.mp4'])
os.makedirs(f'{S}/out', exist_ok=True)
run(['ffmpeg', '-y', '-v', 'error', '-i', f'{S}/beat_concat.mp4', '-i', f'{S}/music.wav',
     '-filter_complex', '[1:a]volume=0.5[m];[0:a][m]amix=inputs=2:normalize=0:duration=first,loudnorm=I=-14:TP=-1.5:LRA=9,aresample=48000[a]',
     '-map', '0:v', '-map', '[a]', '-c:v', 'copy', '-c:a', 'aac', '-b:a', '192k', '-movflags', '+faststart',
     f'{S}/out/volleyball_beat.mp4'])
print('done')
