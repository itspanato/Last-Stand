"""Mały syntezator dla Last Stand. Wszystko powstaje z obliczeń, bez cudzych nagrań i próbek.

Sygnał to tablica numpy: mono (n,) albo stereo (n,2), 44100 próbek na sekundę.
"""
import subprocess
import numpy as np

SR = 44100
TAU = 2 * np.pi


def secs(t):
    return int(round(t * SR))


def hz(note):
    """Numer MIDI na częstotliwość."""
    return 440.0 * 2 ** ((note - 69) / 12)


NAMES = {"C": 0, "D": 2, "E": 4, "F": 5, "G": 7, "A": 9, "B": 11}


def midi(name):
    """'F#4' na 66."""
    n = NAMES[name[0]]
    i = 1
    while name[i] in "#b":
        n += 1 if name[i] == "#" else -1
        i += 1
    return n + 12 * (int(name[i:]) + 1)


def rng(seed):
    return np.random.default_rng(seed)


# ── Filtry i przestrzeń ─────────────────────────────────────────────────
def shape(x, curve, circular=False):
    """Filtr o dowolnej charakterystyce: curve(f) zwraca wzmocnienie."""
    n = len(x) if circular else fast(len(x) + 2048)
    X = np.fft.rfft(x, n, axis=0)
    g = curve(np.fft.rfftfreq(n, 1 / SR))
    X *= g[:, None] if x.ndim == 2 else g
    return np.fft.irfft(X, n, axis=0)[: len(x)]


def fast(n):
    """Najbliższa większa długość wygodna dla FFT."""
    best = 1 << int(np.ceil(np.log2(n)))
    for a in (3, 5, 9, 15):
        k = a << max(0, int(np.ceil(np.log2(n / a))))
        if n <= k < best:
            best = k
    return best


def low(x, f, order=2, circular=False):
    return shape(x, lambda w: 1 / np.sqrt(1 + (w / f) ** (2 * order)), circular)


def high(x, f, order=2, circular=False):
    return shape(x, lambda w: 1 / np.sqrt(1 + (f / np.maximum(w, 1e-3)) ** (2 * order)), circular)


def band(x, f, width):
    """Dzwon wokół f, width w oktawach."""
    return shape(x, lambda w: np.exp(-((np.log2(np.maximum(w, 1) / f) / width) ** 2)))


def peaks(x, list_, floor=.12):
    """Kilka rezonansów: (częstotliwość, szerokość w Hz, siła)."""
    return shape(x, lambda w: floor + sum(a / (1 + ((w - f) / b) ** 2) for f, b, a in list_))


def room(seconds, bright=5000, seed=1, early=True):
    """Odpowiedź pomieszczenia: gasnący szum, w którym góra znika szybciej niż dół."""
    r = rng(seed)
    n = secs(seconds * 1.25)
    t = np.arange(n) / SR
    out = np.zeros((n, 2))
    for f, k in ((250, 1.15), (900, 1.0), (2600, .75), (bright, .5)):
        out += band(r.standard_normal((n, 2)), f, .9) * np.exp(-6.9 * t / (seconds * k))[:, None]
    out *= np.minimum(1, t / .02)[:, None] ** .5
    if early:
        for i in range(9):
            at = secs(.007 + .055 * r.random())
            out[at, i % 2] += 2.2 * (1 - at / secs(.07))
    return out / np.sqrt((out ** 2).sum(0).mean())


def reverb(x, ir, wet, circular=False):
    if x.ndim == 1:
        x = np.stack([x, x], 1)
    n = len(x) if circular else fast(len(x) + len(ir))
    if circular and len(ir) > n:
        ir = ir[:n]
    y = np.fft.irfft(np.fft.rfft(x, n, axis=0) * np.fft.rfft(ir, n, axis=0), n, axis=0)
    out = np.zeros((n, 2))
    out[: len(x)] = x
    return out + wet * y


# ── Obwiednie ───────────────────────────────────────────────────────────
def adsr(n, a, d, s, r):
    """n próbek trzymania, potem wybrzmienie r sekund."""
    a, d, r = secs(a), secs(d), secs(r)
    t = np.arange(n + r)
    e = np.where(t < a, np.sin(np.minimum(t / max(a, 1), 1) * np.pi / 2) ** 2, s + (1 - s) * np.exp(-3 * np.maximum(0, t - a) / max(d, 1)))
    if r:
        e[n:] = e[max(0, n - 1)] * .5 * (1 + np.cos(np.pi * np.arange(r) / r))
    return e


def decay(n, t60, attack=.001):
    t = np.arange(n) / SR
    return np.exp(-6.9 * t / t60) * np.minimum(1, t / attack)


def soft_end(x, t=.01):
    k = min(len(x), secs(t))
    f = np.ones(len(x))
    f[len(x) - k:] = .5 * (1 + np.cos(np.pi * np.arange(k) / k))
    return x * (f[:, None] if x.ndim == 2 else f)


# ── Instrumenty ─────────────────────────────────────────────────────────
TABLE = 4096


def table(amps):
    """Jeden okres fali z podanych amplitud harmonicznych."""
    X = np.zeros(TABLE // 2 + 1, complex)
    k = min(len(amps), TABLE // 2)
    # Rozsunięte fazy dają łagodniejszy, bardziej naturalny kształt niż same sinusy.
    ph = rng(len(amps)).random(k) * TAU
    X[1: k + 1] = amps[:k] * np.exp(1j * ph)
    w = np.fft.irfft(X, TABLE) * TABLE / 2
    w /= np.sqrt((w ** 2).mean()) + 1e-9
    return np.append(w, w[0])


def read(tab, phase):
    p = (phase % 1) * TABLE
    i = p.astype(np.int64)
    f = p - i
    return tab[i] * (1 - f) + tab[i + 1] * f


def harmonics(f, top=9000):
    return np.arange(1, max(2, int(min(top, SR * .45) / f)) + 1)


def pluck(f, t, bright=1., t60=2.5, point=.18, seed=0, hard=.5):
    """Szarpana struna: lutnia, harfa, klawesyn. Każda harmoniczna gaśnie w swoim tempie."""
    n = secs(t)
    k = harmonics(f, 10000)
    r = rng(seed)
    s = np.arange(n) / SR
    out = np.zeros(n)
    stiff = 4e-5 * (f / 200)
    for h in k:
        a = np.sin(np.pi * h * point) / h ** (1.25 - .35 * bright)
        if abs(a) < 2e-3:
            continue
        life = t60 / (1 + (.10 / bright) * (h - 1) + .004 * h * h * f / 200)
        m = min(n, secs(life * 1.1) + 1)
        out[:m] += a * np.exp(-6.9 * s[:m] / life) * np.sin(TAU * f * h * np.sqrt(1 + stiff * h * h) * s[:m] + r.random() * .6)
    c = min(n, secs(.012))
    out[:c] += hard * .3 * r.standard_normal(c) * np.linspace(1, 0, c) ** 2
    return soft_end(out * np.minimum(1, s / .0012), .03)


def swell(f, n, r, cents, vib, rate, late=.25):
    """Faza głosu z lekkim rozstrojeniem, płynięciem i opóźnionym wibrato."""
    s = np.arange(n) / SR
    drift = np.interp(s, np.linspace(0, max(s[-1], .01), 6), r.normal(0, 2.0, 6))
    v = vib * np.sin(TAU * rate * s + r.random() * TAU) * np.clip((s - .08) / late, 0, 1)
    return r.random() + np.cumsum(f * 2 ** ((cents + drift + v) / 1200)) / SR


BODY = [(280, 90, 1.0), (460, 110, .8), (700, 180, .45), (1100, 350, .4), (2600, 900, .35)]


def bowed(f, t, voices=5, a=.12, r=.25, bright=1., vib=12, seed=0, level=.85, body=True):
    """Smyczki: kilka głosów, każdy trochę inaczej nastrojony."""
    g = rng(seed)
    n = secs(t)
    e = adsr(n, a, .6, level, r)
    m = len(e)
    k = harmonics(f, 8500)
    warm = table(1 / k ** 1.9)
    sharp = table(1 / k ** (1.25 if bright >= 1 else 1.5) * np.exp(-k * f / (5200 * bright)))
    out = np.zeros((m, 2))
    spread = np.linspace(-1, 1, voices) if voices > 1 else np.zeros(1)
    mix = (e / e.max()) ** 1.5
    for i in range(voices):
        p = swell(f, m, g, spread[i] * 9 + g.normal(0, 1.5), vib, 5.1 + g.random() * .9)
        v = read(warm, p) * (1 - mix) + read(sharp, p) * mix
        pan = .5 + .38 * spread[i]
        out[:, 0] += v * np.cos(pan * np.pi / 2)
        out[:, 1] += v * np.sin(pan * np.pi / 2)
    out += .035 * high(g.standard_normal((m, 2)), 2500) * mix[:, None]
    out *= e[:, None] / np.sqrt(voices)
    return peaks(out, BODY, .3) if body else out


def spiccato(f, t=.22, bright=1.2, seed=0, voices=4):
    return bowed(f, min(t, .16), voices, .012, .13, bright, 0, seed, .55)


def brass(f, t, power=1., a=.07, r=.18, seed=0, voices=3):
    """Rogi i trąby: im głośniej, tym jaśniej."""
    g = rng(seed)
    n = secs(t)
    e = adsr(n, a, .35, .8, r)
    m = len(e)
    k = harmonics(f, 7500)
    mellow = table(np.exp(-((k * f - 420) / 520) ** 2) + .5 / k ** 2)
    blaze = table(np.exp(-k * f / (1500 + 1500 * power)) * (1 + 1.2 * np.exp(-((k * f - 1200) / 600) ** 2)))
    mix = np.clip(e * power, 0, 1) ** 1.6
    out = np.zeros((m, 2))
    for i in range(voices):
        c = (i - (voices - 1) / 2) * 7
        # Dźwięk trąby dochodzi do wysokości od dołu.
        lip = -45 * np.exp(-np.arange(m) / SR / .025)
        p = swell(f, m, g, c, 6, 4.8, .5) + np.cumsum(f * (2 ** (lip / 1200) - 1)) / SR
        v = read(mellow, p) * (1 - mix) + read(blaze, p) * mix
        pan = .5 + .25 * (i - (voices - 1) / 2)
        out[:, 0] += v * np.cos(pan * np.pi / 2)
        out[:, 1] += v * np.sin(pan * np.pi / 2)
    return out * e[:, None] / np.sqrt(voices)


VOWELS = {"a": [(700, 110, 1), (1150, 120, .55), (2700, 220, .22), (3400, 300, .12)],
          "o": [(430, 80, 1), (820, 100, .45), (2600, 200, .1), (3300, 260, .06)],
          "u": [(320, 70, 1), (700, 90, .22), (2400, 200, .04)],
          "e": [(480, 80, 1), (1750, 150, .4), (2500, 200, .25), (3400, 300, .1)]}


def choir(f, t, vowel="a", voices=6, a=.25, r=.5, seed=0, breath=.03):
    g = rng(seed)
    n = secs(t)
    e = adsr(n, a, .8, .85, r)
    m = len(e)
    k = harmonics(f, 5500)
    out = np.zeros((m, 2))
    for i in range(voices):
        # Każdy śpiewak ma trochę inną krtań.
        s = 1 + g.normal(0, .04)
        amps = sum(b / (1 + ((k * f - q * s) / w) ** 2) for q, w, b in VOWELS[vowel]) / k ** .6
        p = swell(f, m, g, g.normal(0, 9), 22, 4.9 + g.random() * .9, .4)
        pan = .5 + .42 * (2 * i / max(1, voices - 1) - 1)
        v = read(table(amps), p)
        out[:, 0] += v * np.cos(pan * np.pi / 2)
        out[:, 1] += v * np.sin(pan * np.pi / 2)
    out += breath * voices * peaks(g.standard_normal((m, 2)), VOWELS[vowel], .02)
    return out * e[:, None] / np.sqrt(voices)


def flute(f, t, a=.05, r=.12, breath=.16, vib=16, seed=0, reed=0., glide=0.):
    """Flet i piszczałka. reed dodaje nieparzyste harmoniczne: klarnet, fujarka z kości."""
    g = rng(seed)
    n = secs(t)
    e = adsr(n, a, .3, .88, r)
    m = len(e)
    s = np.arange(m) / SR
    k = harmonics(f, 7000)[:14]
    amps = np.where(k == 1, 1, np.where(k == 2, .32, .5 / k ** 2.1)) * 1.
    if reed:
        amps += reed * np.where(k % 2 == 1, 1 / k ** 1.1, .06 / k)
    p = swell(f, m, g, 0, vib, 5.2, .3)
    if glide:
        p += np.cumsum(f * (2 ** (glide * np.exp(-s / .035) / 12) - 1)) / SR
    tone = read(table(amps), p) * (1 + .1 * np.sin(TAU * 5.2 * s) * np.clip((s - .15) / .3, 0, 1))
    air = band(g.standard_normal(m), min(f * 2.2, 6000), .7)
    air *= breath * (1 + 2.5 * np.exp(-s / .03))
    return (tone + 2 * air) * e


def bar(f, t60=.9, kind="kalimba", seed=0):
    """Uderzana sztabka: kalimba, marimba, dzwonki."""
    sets = {"kalimba": [(1, 1, 1), (5.42, .16, .22), (11.2, .05, .08)], "marimba": [(1, 1, 1), (3.93, .25, .3), (9.4, .08, .12)],
            "glass": [(1, 1, 1), (2.76, .35, .7), (5.4, .2, .45), (8.93, .1, .3)]}
    n = secs(t60 * 1.1)
    s = np.arange(n) / SR
    out = sum(a * np.exp(-6.9 * s / (t60 * d)) * np.sin(TAU * f * q * s) for q, a, d in sets[kind] if f * q < 16000)
    c = secs(.006)
    out[:c] += .25 * low(rng(seed).standard_normal(c), 3000) * np.linspace(1, 0, c)
    return soft_end(out * np.minimum(1, s / .0008), .03)


def bell(f, t60=5., bright=1., seed=0, strike=.3):
    """Dzwon kościelny: f to nuta uderzenia, pomruk leży oktawę niżej."""
    parts = [(.5, .55, 1.0), (1, .8, .75), (1.19, .75, .65), (1.5, .4, .5), (2, 1, .45), (2.51, .35, .3), (2.66, .3, .28), (3.01, .4, .22), (4.1, .3, .15), (5.4, .2, .1), (6.8, .12, .07)]
    g = rng(seed)
    n = secs(t60 * 1.05)
    s = np.arange(n) / SR
    out = np.zeros((n, 2))
    for q, a, d in parts:
        if f * q > 15000:
            continue
        a *= bright ** max(0, np.log2(q))
        # Dwie bliskie częstotliwości dają powolne falowanie.
        for c in range(2):
            out[:, c] += a * np.exp(-6.9 * s / (t60 * d)) * (np.sin(TAU * f * q * s + g.random()) + .6 * np.sin(TAU * (f * q + .35 + .5 * g.random()) * s + g.random() * TAU))
    c = secs(.03)
    out[:c] += strike * band(g.standard_normal(c), 2800, .9)[:, None] * (np.linspace(1, 0, c) ** 2)[:, None] * 6
    return soft_end(out * np.minimum(1, s / .001)[:, None], .05)


def organ(f, t, stops=(1, 2, 3, 4, 6, 8), a=.04, r=.12, seed=0):
    g = rng(seed)
    n = secs(t)
    e = adsr(n, a, .1, 1, r)
    m = len(e)
    s = np.arange(m) / SR
    out = np.zeros((m, 2))
    for i, q in enumerate(stops):
        if f * q > 9000:
            continue
        amps = 1 / np.arange(1, 7) ** 2.2
        amps[np.arange(1, 7) * f * q > 14000] = 0
        v = read(table(amps), swell(f * q, m, g, g.normal(0, 1.6), 0, 5)) / (1 + .55 * i)
        out[:, i % 2] += v
        out[:, 1 - i % 2] += .55 * v
    out += .025 * band(g.standard_normal((m, 2)), 2500, .8)
    trem = 1 + .04 * np.sin(TAU * 5.4 * s)
    return out * (e * trem)[:, None]


# ── Bębny i uderzenia ───────────────────────────────────────────────────
def drum(f, t60=.7, drop=1.6, punch=.5, skin=.25, seed=0, tone=2600):
    """Bęben: opadający ton, wyższe drgania skóry i szum uderzenia."""
    g = rng(seed)
    n = secs(t60 * 1.1)
    s = np.arange(n) / SR
    curve = f * (1 + (drop - 1) * np.exp(-s / .028))
    p = np.cumsum(curve) / SR
    out = np.exp(-6.9 * s / t60) * np.sin(TAU * p)
    for q, a, d in ((1.59, .4, .45), (2.14, .28, .32), (2.65, .18, .22), (3.5, .1, .15)):
        out += skin * a * 2.2 * np.exp(-6.9 * s / (t60 * d)) * np.sin(TAU * p * q + g.random() * 6)
    c = min(n, secs(.09))
    out[:c] += punch * low(g.standard_normal(c), tone) * np.exp(-np.arange(c) / SR / .012) * 1.4
    return soft_end(np.tanh(out * 1.3) * np.minimum(1, s / .0008), .04)


def snare(t60=.22, f=185, seed=0):
    g = rng(seed)
    n = secs(t60 * 1.3)
    s = np.arange(n) / SR
    wires = shape(g.standard_normal(n), lambda w: np.exp(-((np.log2(np.maximum(w, 1) / 3800)) / 1.5) ** 2))
    return soft_end(1.6 * wires * np.exp(-6.9 * s / t60) + .7 * np.sin(TAU * f * s * (1 + .25 * np.exp(-s / .01))) * np.exp(-6.9 * s / .12), .02)


def shaker(t60=.08, f=6500, seed=0):
    n = secs(t60 * 1.4)
    s = np.arange(n) / SR
    return soft_end(band(rng(seed).standard_normal(n), f, .7) * np.minimum(1, s / .012) * np.exp(-6.9 * np.maximum(0, s - .012) / t60) * 2.5, .01)


def wood(f, t60=.09, seed=0):
    n = secs(t60 * 1.3)
    s = np.arange(n) / SR
    g = rng(seed)
    out = sum(a * np.sin(TAU * f * q * s) * np.exp(-6.9 * s / (t60 * d)) for q, a, d in ((1, 1, 1), (2.57, .5, .6), (4.3, .3, .4)))
    c = secs(.004)
    out[:c] += .5 * g.standard_normal(c)
    return soft_end(out * np.minimum(1, s / .0005), .01)


def stone(f=900, t60=.12, seed=0, mass=.5):
    """Kamień o kamień: gęste, krótkie rezonanse bez wyraźnej wysokości."""
    g = rng(seed)
    n = secs(t60 * 1.6)
    s = np.arange(n) / SR
    out = np.zeros(n)
    for i in range(14):
        q = f * (1 + 4.5 * g.random() ** 1.4)
        out += (.4 + g.random()) * np.sin(TAU * q * s + g.random() * 6) * np.exp(-6.9 * s / (t60 * (.35 + .8 * g.random()) * f / q * 1.6))
    out = out / 4 + mass * np.sin(TAU * f * .17 * s) * np.exp(-6.9 * s / (t60 * 1.2))
    out += .8 * band(g.standard_normal(n), f * 2.4, .9) * np.exp(-s / .006)
    return soft_end(out * np.minimum(1, s / .0006), .02)


def metal(f=1800, t60=.5, seed=0, count=16, spread=3.4):
    """Ostrze o ostrze albo kowadło: dużo nierównych, długich rezonansów."""
    g = rng(seed)
    n = secs(t60 * 1.2)
    s = np.arange(n) / SR
    out = np.zeros(n)
    for i in range(count):
        q = f * (1 + spread * g.random())
        if q > 15000:
            continue
        out += (.3 + .7 * g.random()) * np.sin(TAU * q * s + g.random() * 6) * np.exp(-6.9 * s / (t60 * (.25 + .75 * g.random()) * (f / q) ** .5))
    c = min(n, secs(.05))
    hit = np.zeros(n)
    hit[:c] = high(g.standard_normal(c), 2500) * np.exp(-np.arange(c) / SR / .004)
    return soft_end((out / np.sqrt(count) + 1.1 * hit) * np.minimum(1, s / .0004), .03)


def noise(t, seed=0):
    return rng(seed).standard_normal(secs(t))


def sweep(x, curve, width=.8, step=512):
    """Szum przepuszczony przez filtr, którego środek wędruje: curve(u) dla u od 0 do 1."""
    n = len(x)
    size = step * 4
    win = np.hanning(size + 1)[:-1]
    f = np.maximum(np.fft.rfftfreq(size, 1 / SR), 1)
    pad = np.concatenate([np.zeros(size), x, np.zeros(size)])
    out = np.zeros(len(pad))
    for i in range(0, len(pad) - size, step):
        u = np.clip((i + size / 2 - size) / n, 0, 1)
        g = np.exp(-((np.log2(f / curve(u))) / width) ** 2)
        out[i: i + size] += np.fft.irfft(np.fft.rfft(pad[i: i + size] * win) * g) * win
    return out[size: size + n] / 1.5


def glide(t, curve):
    """Sinus o zmiennej wysokości: curve(u) w hercach."""
    n = secs(t)
    return np.sin(TAU * np.cumsum(curve(np.arange(n) / n)) / SR)


# ── Miks i zapis ────────────────────────────────────────────────────────
def stereo(x, pan=0.):
    if x.ndim == 2:
        return x if not pan else x * np.array([min(1, 1 - pan), min(1, 1 + pan)])
    a = (pan + 1) * np.pi / 4
    return np.stack([x * np.cos(a), x * np.sin(a)], 1) * 1.414


class Mix:
    """Taśma. W pętli wszystko, co wystaje za koniec, wraca na początek."""

    def __init__(self, t, loop=False, channels=2):
        self.n, self.loop = secs(t), loop
        self.x = np.zeros((self.n, 2)) if channels == 2 else np.zeros(self.n)

    def add(self, at, sound, gain=1., pan=0.):
        s = stereo(sound, pan) if self.x.ndim == 2 else sound
        i = secs(at)
        if self.loop:
            i %= self.n
            while len(s):
                k = min(len(s), self.n - i)
                self.x[i: i + k] += gain * s[:k]
                s = s[k:]
                i = 0
        elif i < self.n:
            i = max(0, i)
            k = min(len(s), self.n - i)
            self.x[i: i + k] += gain * s[:k]
        return self


def loudness(x):
    """Przybliżone LUFS: góra ważona jak w normie, ciche fragmenty pominięte."""
    if x.ndim == 1:
        x = x[:, None]
    y = shape(x, lambda w: np.sqrt((1 + (w / 1500) ** 4 * 2.5) / (1 + (w / 1500) ** 4)) / np.sqrt(1 + (45 / np.maximum(w, .1)) ** 4))
    k = secs(.4)
    if len(y) < k:
        y = np.pad(y, ((0, k - len(y)), (0, 0)))
    p = np.array([(y[i: i + k] ** 2).mean(0).sum() for i in range(0, len(y) - k + 1, k // 4)])
    p = p[p > 1e-7]
    if not len(p):
        return -99.
    p = p[p > p.mean() * .1]
    return -.691 + 10 * np.log10(p.mean())


def limit(x, ceiling=.89, circular=False):
    """Miękki ogranicznik: szczyty są przyciszane z wyprzedzeniem, a nie obcinane."""
    a = np.abs(x).max(1) if x.ndim == 2 else np.abs(x)
    k = secs(.004)
    pad = np.concatenate([a[-k:], a, a[:k]]) if circular else np.pad(a, k)
    # Najgłośniejsza próbka w otoczeniu, liczona blokami.
    m = pad.copy()
    span = 1
    while span < 2 * k:
        step = min(span, 2 * k - span)
        m[: len(m) - step] = np.maximum(m[: len(m) - step], m[step:])
        span += step
    need = np.minimum(1, ceiling / np.maximum(m[: len(a)], 1e-9))
    win = np.hanning(2 * k + 1)
    win /= win.sum()
    n = fast(len(need) + 2 * k)
    q = np.concatenate([need[-k:], need, need[:k]]) if circular else np.pad(need, k, mode="edge")
    n = fast(len(q) + len(win))
    g = np.fft.irfft(np.fft.rfft(q, n) * np.fft.rfft(win, n), n)[2 * k: 2 * k + len(a)]
    y = x * (g[:, None] if x.ndim == 2 else g)
    return np.clip(y, -ceiling, ceiling)


def save(path, x, quality=6):
    """OGG przez ffmpeg. Liczba próbek zostaje co do jednej, więc pętla się nie rozjeżdża."""
    ch = 1 if x.ndim == 1 else 2
    raw = (np.clip(x, -1, 1) * 32767).astype("<i2").tobytes()
    subprocess.run(["ffmpeg", "-v", "error", "-y", "-f", "s16le", "-ar", str(SR), "-ac", str(ch), "-i", "-", "-map_metadata", "-1",
                    "-c:a", "libvorbis", "-q:a", str(quality), str(path)], input=raw, check=True)
