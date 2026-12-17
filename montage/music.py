"""Synthesize an original 120 BPM energetic beat for the montage."""
import numpy as np, sys
from scipy.signal import butter, sosfilt
from scipy.io import wavfile

SR = 48000
BPM = 120
BEAT = 60 / BPM
TOTAL_BEATS = int(sys.argv[2]) if len(sys.argv) > 2 else 94
SECTIONS = dict(intro=(0, 8), opening=(8, 24), games=(24, 68), awards=(68, 90), end=(90, TOTAL_BEATS))
TAIL = 2.5
N = int((TOTAL_BEATS * BEAT + TAIL) * SR)
rng = np.random.default_rng(7)
out = np.zeros((N, 2))

def t_(d): return np.arange(int(d * SR)) / SR

def place(sig, at, gain=1.0, pan=0.0):
    i = int(at * SR)
    if i >= N: return
    s = sig[: N - i] * gain
    l, r = np.sqrt(0.5 - pan / 2), np.sqrt(0.5 + pan / 2)
    out[i:i + len(s), 0] += s * l * 1.414
    out[i:i + len(s), 1] += s * r * 1.414

def filt(x, kind, f, order=2):
    return sosfilt(butter(order, f, btype=kind, fs=SR, output='sos'), x)

def kick():
    t = t_(0.45)
    f = 45 + 110 * np.exp(-t / 0.045)
    ph = 2 * np.pi * np.cumsum(f) / SR
    click = filt(rng.standard_normal(len(t)), 'high', 3000) * np.exp(-t / 0.004) * 0.3
    return np.tanh(2.2 * np.sin(ph) * np.exp(-t / 0.22)) + click

def clap():
    t = t_(0.3)
    n = filt(rng.standard_normal(len(t)), 'band', [900, 5000])
    env = np.exp(-t / 0.09)
    for k in (0.0, 0.011, 0.022):
        env += (t >= k) * np.exp(-np.clip(t - k, 0, None) / 0.008) * 0.8
    tone = np.sin(2 * np.pi * 190 * t) * np.exp(-t / 0.05) * 0.4
    return (n * env * 0.5 + tone) * 0.9

def hat(open_=False):
    t = t_(0.25 if open_ else 0.06)
    n = filt(rng.standard_normal(len(t)), 'high', 7000)
    return n * np.exp(-t / (0.08 if open_ else 0.015)) * 0.35

def saw(f, t):
    return 2 * ((f * t) % 1.0) - 1

def bass(f, d):
    t = t_(d)
    s = saw(f, t) + 0.6 * np.sin(2 * np.pi * f * t)
    s = filt(s, 'low', 380)
    env = np.minimum(1, t / 0.005) * np.exp(-t / (d * 0.9))
    return np.tanh(1.5 * s) * env * 0.5

def stab(freqs, d):
    t = t_(d)
    s = sum(saw(f, t) + saw(f * 1.006, t) for f in freqs)
    s = filt(s, 'low', 2600)
    return s * np.exp(-t / 0.12) * 0.07

def pad(freqs, d):
    t = t_(d)
    s = sum(saw(f, t) + saw(f * 1.004, t) + saw(f * 0.996, t) for f in freqs)
    s = filt(s, 'low', 1200)
    env = np.minimum(1, t / 0.4) * np.minimum(1, (d - t) / 0.4)
    return s * env * 0.025

def riser(d):
    t = t_(d)
    n = rng.standard_normal(len(t))
    out_ = np.zeros_like(n)
    steps = 24
    L = len(t) // steps
    for k in range(steps):
        fc = 400 + (9000 - 400) * (k / steps) ** 2
        seg = filt(n, 'band', [fc * 0.7, min(fc * 1.3, 20000)])[k * L:(k + 1) * L]
        out_[k * L:k * L + len(seg)] = seg
    return out_ * (t / d) ** 2 * 0.5

def impact():
    t = t_(2.2)
    boom = np.sin(2 * np.pi * (40 + 60 * np.exp(-t / 0.08)) * t) * np.exp(-t / 0.6)
    n = filt(rng.standard_normal(len(t)), 'low', 4000) * np.exp(-t / 0.35) * 0.5
    return np.tanh(1.5 * (boom + n)) * 0.9

# Am - F - C - G (one chord per bar)
CH = [(110.0, [220.0, 261.63, 329.63]), (87.31, [174.61, 220.0, 261.63]),
      (130.81, [261.63, 329.63, 392.0]), (98.0, [196.0, 246.94, 293.66])]

def sec(b):
    for k, (a, z) in SECTIONS.items():
        if a <= b < z: return k
    return 'end'

K, C = kick(), clap()
kick_times = []
for b in range(TOTAL_BEATS):
    s, at = sec(b), b * BEAT
    root, notes = CH[(b // 4) % 4]
    bar_pos = b % 4
    if s == 'intro':
        if b == 0: place(pad(notes, 4 * BEAT), at)
        if b == 4: place(pad(notes, 4 * BEAT), at); place(riser(4 * BEAT), at, 0.8)
        if b in (0, 2): place(K, at, 0.8); kick_times.append(at)
        if b >= 4:  # snare roll build-up
            div = 2 if b < 6 else 4
            for k in range(div):
                place(C, at + k * BEAT / div, 0.25 + 0.15 * (b - 4 + k / div))
        continue
    if s == 'end':
        if b == SECTIONS['end'][0]:
            place(impact(), at, 1.0); place(K, at); place(pad(CH[0][1], 6), at, 1.5)
        continue
    if b in (SECTIONS['opening'][0], SECTIONS['games'][0], SECTIONS['awards'][0]):
        place(impact(), at, 0.8)
    full = s == 'games'
    half = s == 'awards'
    if not half or bar_pos in (0, 2):
        place(K, at); kick_times.append(at)
    if bar_pos in (1, 3):
        place(C, at, 0.8 if not half else 0.7)
    # hats
    hdiv = 4 if full else 2
    for k in range(hdiv):
        if hdiv == 2 and k == 0: continue
        place(hat(open_=(full and k == 2 and bar_pos == 3)), at + k * BEAT / hdiv, 0.9 if k % 2 else 0.5,
              pan=0.25 if k % 2 else -0.25)
    # bass: 8ths
    for k in range(2):
        place(bass(root / 2 if not full else root / 2, BEAT / 2 * 0.9), at + k * BEAT / 2, 0.9)
    if full and bar_pos in (0, 2):
        place(stab(notes, 0.3), at + BEAT * 0.5, 1.0, pan=-0.2)
        place(stab([n * 2 for n in notes], 0.3), at + BEAT * 0.75, 0.7, pan=0.2)
    if bar_pos == 0 and not full:
        place(pad(notes, 4 * BEAT), at, 1.0 if half else 0.8)
    # fill on last bar before games / awards
    if b in (SECTIONS['games'][0] - 1, SECTIONS['awards'][0] - 1):
        for k in range(4): place(C, at + k * BEAT / 4, 0.3 + 0.12 * k)

# sidechain pump on non-kick content is approximated by ducking whole mix lightly after kicks
env = np.ones(N)
tt = np.arange(int(0.25 * SR)) / SR
duck = 1 - 0.35 * np.exp(-tt / 0.07)
for kt in kick_times:
    i = int(kt * SR) + int(0.01 * SR)
    j = min(N, i + len(duck))
    env[i:j] = np.minimum(env[i:j], duck[: j - i])
out *= env[:, None]
out = np.tanh(out * 1.2)
out /= np.max(np.abs(out)) * 1.12
wavfile.write(sys.argv[1], SR, (out * 32767).astype(np.int16))
print('music', N / SR)
