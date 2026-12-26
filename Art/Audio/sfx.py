"""Odgłosy gry. Użycie: python sfx.py <folder> [nazwa...]

Każda funkcja zwraca jeden dźwięk. Liczba w RECIPES to głośność w LUFS, a warianty (-1, -2...) różnią się ziarnem.
"""
import sys
import time
from multiprocessing import Pool
from pathlib import Path
from ls_synth import *


def t_(x):
    return np.arange(len(x)) / SR


def tail(x, seconds, wet=.35, seed=3, bright=5000):
    """Mono z krótkim pogłosem."""
    y = reverb(x, room(seconds, bright, seed), wet * .5)
    y = y.mean(1)
    e = np.abs(y)
    last = np.nonzero(e > e.max() * .002)[0]
    return soft_end(y[: last[-1] + 1], .04)


def lay(t, *parts):
    m = Mix(t, channels=1)
    for at, s, g in parts:
        m.add(at, s if s.ndim == 1 else s.mean(1), g)
    return m.x


# ── Interfejs ───────────────────────────────────────────────────────────
def click(s):
    return lay(.12, (0, wood(980, .05, s), .8), (.004, wood(1650, .03, s + 1), .35))


def panel(s):
    # Pergamin: krótki szelest i drewniane stuknięcie.
    return lay(.26, (0, sweep(noise(.16, s), lambda u: 1800 + 2600 * u, .9) * np.hanning(secs(.16)), .55), (.1, wood(520, .07, s), .5))


def buy(s):
    # Dwie monety i młot.
    m = [(0, metal(3300 + 300 * i, .32, s + i, 9, 1.6), g) for i, g in ()]
    return tail(lay(.75, (0, metal(3400, .4, s, 9, 1.5), .5), (.065, metal(4100, .5, s + 1, 9, 1.4), .55), (0, wood(340, .1, s), .7),
                    (.065, bar(midi_hz("E6"), .5, "glass"), .22), (0, bar(midi_hz("B5"), .4, "glass"), .2), *m), .5, .2)


def deny(s):
    return lay(.3, (0, wood(230, .11, s), 1), (.1, wood(185, .14, s + 1), 1))


def perk(s):
    notes = ["D5", "A5", "D6", "F#6"]
    return tail(lay(1.7, *[(i * .07, bar(midi_hz(n), 1.2, "glass", i), .5) for i, n in enumerate(notes)], (0, drum(70, .6, 1.5, .3, seed=s), .7)), 1.4, .5)


def midi_hz(n):
    return hz(midi(n))


def coin(s):
    return tail(lay(1.1, *[(i * .055 + .01 * (i % 2), metal(3000 + 260 * ((i * 5) % 7), .35, s + i, 8, 1.6), .4) for i in range(8)],
                    *[(i * .11, bar(midi_hz(n), .7, "glass"), .35) for i, n in enumerate(["G5", "B5", "D6", "G6"])]), .8, .3)


# ── Walka ───────────────────────────────────────────────────────────────
def sword(s):
    g = rng(s)
    f = 1500 + 900 * g.random()
    swish = sweep(noise(.1, s), lambda u: 1200 + 3500 * u, .6) * np.hanning(secs(.1))
    return tail(lay(.5, (0, swish, .5), (.045, metal(f, .26, s, 18, 3.2), .8), (.047, drum(170, .09, 1.5, .5, seed=s), .5)), .35, .18)


def heavy(s):
    g = rng(s)
    return tail(lay(.6, (0, drum(88 + 20 * g.random(), .26, 1.9, .9, seed=s, tone=1800), 1), (.004, stone(620, .12, s), .5), (.01, metal(900 + 300 * g.random(), .22, s, 12, 2.5), .28)), .45, .22)


def claw(s):
    return tail(lay(.45, *[(i * .035, sweep(noise(.12, s + i), lambda u: 3800 - 2600 * u, .5) * decay(secs(.12), .13, .012), .8) for i in range(3)],
                    (.05, drum(140, .12, 1.5, .5, seed=s), .5)), .3, .15)


def bow(s):
    f = 150 + 40 * rng(s).random()
    twang = pluck(f, .22, 1.3, .16, .3, s, .9)
    fly = sweep(noise(.16, s), lambda u: 5200 - 3000 * u, .5) * decay(secs(.16), .2, .01)
    return lay(.3, (0, twang, .8), (.012, fly, .5), (0, wood(420, .04, s), .4))


def arrow(s):
    return lay(.22, (0, wood(300 + 120 * rng(s).random(), .07, s), .9), (0, drum(150, .08, 1.4, .8, seed=s, tone=3500), .7), (.004, high(noise(.03, s), 3000) * decay(secs(.03), .03), .25))


def fall(s):
    # Upadek bez krzyku: zbroja i ciało o ziemię, chmurka pyłu.
    puff = sweep(noise(.3, s), lambda u: 900 - 500 * u, 1.) * decay(secs(.3), .34, .03)
    return tail(lay(.5, (0, drum(105, .16, 1.7, .6, seed=s, tone=900), .9), (.02, puff, .5), (.05, metal(2100, .12, s, 10, 2), .14), (.09, drum(80, .12, 1.4, .4, seed=s + 1, tone=700), .4)), .3, .12)


def crumble(t, s, count, f=420):
    g = rng(s)
    return [(t * g.random() ** 1.5, stone(f * (.6 + 1.5 * g.random()), .08 + .1 * g.random(), s + i), .2 + .4 * g.random()) for i in range(count)]


def masonry(s):
    return tail(lay(.8, (0, drum(70, .3, 1.8, 1, seed=s, tone=1500), 1), (0, stone(480, .18, s), .7), *crumble(.42, s, 9)), .5, .2)


def ruin(s):
    # Koszary padają.
    rumble = low(noise(1.6, s), 170) * decay(secs(1.6), 1.9, .03)
    return tail(lay(2., (0, drum(52, .8, 2.2, 1.2, seed=s, tone=1400), 1.2), (0, rumble, 2.4), (.03, stone(300, .3, s), .8), *crumble(1.3, s, 34, 360),
                    *[(.1 + .17 * i, wood(210 + 40 * i, .12, s + i), .4) for i in range(5)]), 1.2, .35)


def castle(s):
    rumble = low(noise(3.4, s), 130) * decay(secs(3.4), 3.8, .06)
    return tail(lay(4.2, (0, drum(41, 1.6, 2.5, 1.4, seed=s, tone=1200), 1.5), (.33, drum(47, 1.2, 2., 1, seed=s + 1, tone=1000), 1.), (.8, drum(38, 1.4, 2., 1, seed=s + 2, tone=900), 1.1), (0, rumble, 4.),
                    (.03, stone(240, .4, s), .9), *crumble(2.8, s, 70, 300), (.35, bell(midi_hz("D3"), 3, .7, s), .25)), 2.4, .5, bright=3500)


# Pociski magiczne: start i trafienie, osobno dla każdej rasy.
def cast_frost(s):
    return tail(lay(.6, *[(i * .022, bar(1500 + 420 * ((i * 3) % 5), .3, "glass", s + i), .3) for i in range(5)], (0, sweep(noise(.28, s), lambda u: 2500 + 4500 * u, .5) * np.hanning(secs(.28)), .5)), .5, .3)


def cast_spit(s):
    f = 420 + 120 * rng(s).random()
    return lay(.3, (0, glide(.14, lambda u: f * (1 + 1.6 * u ** .6)) * np.hanning(secs(.14)), .7), (.03, sweep(noise(.12, s), lambda u: 900 + 900 * u, .6) * np.hanning(secs(.12)), .5))


def cast_rune(s):
    f = midi_hz("A3") * (1 + .06 * rng(s).random())
    return tail(lay(.55, (0, stone(700, .09, s), .6), (.01, bar(f, .45, "marimba"), .7), (.01, bar(f * 3.01, .4, "glass"), .25)), .4, .25)


def cast_fire(s):
    x = noise(.42, s)
    roar = sweep(x, lambda u: 380 + 1500 * np.sin(np.pi * u), 1.) * decay(secs(.42), .5, .05)
    crackle = high(x, 2500) * (rng(s + 1).random(len(x)) > .996) * 9 * decay(len(x), .5)
    return lay(.5, (0, np.tanh(roar * 2.2), .7), (0, low(crackle, 7000), .16), (0, drum(110, .15, 1.6, .3, seed=s), .4))


def cast_wisp(s):
    f = 620 + 160 * rng(s).random()
    v = glide(.5, lambda u: f * (1.25 - .45 * u) * (1 + .02 * np.sin(TAU * 7 * u))) * np.hanning(secs(.5)) ** .7
    return tail(lay(.55, (0, v, .35), (0, sweep(noise(.5, s), lambda u: f * 2.2 * (1.3 - .5 * u), .25) * np.hanning(secs(.5)), .8)), .9, .5)


def hit_frost(s):
    return tail(lay(.5, (0, stone(2300, .08, s, .1), .5), *[(i * .018, bar(2100 + 700 * rng(s + i).random(), .22, "glass", i), .3) for i in range(6)]), .4, .25)


def hit_spit(s):
    x = sweep(noise(.2, s), lambda u: 1500 - 1100 * u, .8) * decay(secs(.2), .2, .004)
    bub = [(.04 + .035 * i, glide(.045, lambda u, i=i: (380 + 160 * i) * (1 + u)) * np.hanning(secs(.045)), .35) for i in range(3)]
    return lay(.3, (0, x, 1), (0, drum(130, .1, 1.7, .3, seed=s), .5), *bub)


def hit_rune(s):
    return tail(lay(.5, (0, stone(560, .16, s, .8), 1), (0, bar(midi_hz("D4"), .35, "marimba"), .4)), .35, .2)


def hit_fire(s):
    x = np.tanh(3 * sweep(noise(.4, s), lambda u: 900 * (1 - u) ** 2 + 160, 1.1) * decay(secs(.4), .42, .004))
    return tail(lay(.5, (0, x, .8), (0, drum(75, .25, 2, .8, seed=s), .9)), .4, .2)


def hit_wisp(s):
    v = glide(.35, lambda u: 480 - 260 * u) * decay(secs(.35), .4, .01)
    return tail(lay(.45, (0, v, .4), (0, sweep(noise(.3, s), lambda u: 1900 - 1300 * u, .4) * decay(secs(.3), .3, .005), .8), (.01, bar(700, .3, "glass", s), .15)), .8, .45)


# ── Zaklęcia i wydarzenia ───────────────────────────────────────────────
def rally(s):
    # Okrzyk bojowy: róg i tupnięcie wojska.
    a, d = midi_hz("A3"), midi_hz("D4")
    parts = [(0, brass(a, .16, .9, .03, .06, s), .55), (.18, brass(d, .55, 1.15, .03, .25, s + 1), .6), (.18, brass(d * 1.5, .55, .9, .03, .25, s + 2), .3)]
    return tail(lay(1.2, *parts, (0, drum(80, .3, 1.6, .7, seed=s), .8), (.18, drum(66, .5, 1.7, .9, seed=s + 1), 1)), 1.1, .35)


def heal(s):
    return tail(lay(1.6, *[(i * .085, bar(midi_hz(n), 1.1, "glass", i), .4) for i, n in enumerate(["G5", "B5", "D6", "G6", "B6"])],
                    (0, choir(midi_hz("G4"), .7, "o", 4, .2, .5, s), .28), (0, choir(midi_hz("D5"), .7, "o", 4, .25, .5, s + 1), .2)), 1.6, .5)


def ward_humans(s):
    # Deszcz strzał: salwa cięciw, świst z góry, uderzenia.
    g = rng(s)
    parts = [(.22 * g.random(), bow(s + i), .4) for i in range(9)]
    parts += [(.35 + .22 * i, sweep(noise(.5, s + i), lambda u: 5200 - 3900 * u, .3) * np.hanning(secs(.5)) ** 1.5, .5) for i in range(7)]
    parts += [(.8 + 1.9 * g.random(), arrow(s + i), .55) for i in range(26)]
    return tail(lay(3.1, *parts), .7, .25)


def ward_fungi(s):
    # Chmura zarodników: pyknięcia i syk.
    g = rng(s)
    hiss = sweep(noise(3., s), lambda u: 1300 + 900 * np.sin(6 * u), .9) * np.interp(np.linspace(0, 1, secs(3.)), [0, .08, .5, 1], [0, 1, .6, 0])
    parts = [(1.6 * g.random() ** 1.6, glide(.09, lambda u, q=260 + 420 * g.random(): q * (1 + 1.3 * u)) * np.hanning(secs(.09)), .5) for i in range(18)]
    return tail(lay(3.1, (0, hiss, .6), *parts, *[(.12 * i, bar(midi_hz(n), .6), .35) for i, n in enumerate(["F4", "B4", "D5", "G#5"])], (0, drum(75, .5, 1.8, .5, seed=s), 1)), 1., .35)


def ward_stones(s):
    # Wstrząs: jeden potężny cios w ziemię i dzwoniące głazy.
    rumble = low(noise(1.7, s), 110) * decay(secs(1.7), 1.7, .01)
    return tail(lay(2.3, (0, drum(38, 1.4, 2.6, 1.3, seed=s, tone=1300), 1.6), (0, rumble, 3.5), (0, stone(260, .4, s), 1), *crumble(1.1, s, 16, 330), *[(.02, bar(midi_hz(n), 1.6, "marimba"), .3) for n in ("D3", "A3", "E4")]), 1.6, .45)


def ward_demons(s):
    # Szczelina: rozdarcie, ogień i pomruk.
    x = noise(3.2, s)
    e = np.interp(np.linspace(0, 1, len(x)), [0, .03, .3, .75, 1], [0, 1, .7, .45, 0])
    roar = np.tanh(2.5 * sweep(x, lambda u: 320 + 260 * np.sin(17 * u) + 500 * np.exp(-9 * u), 1.1)) * e
    crack = low(high(x, 1800) * (rng(s + 1).random(len(x)) > .9975) * 14, 6000) * e
    return tail(lay(3.4, (0, drum(44, 1.2, 2.4, 1.3, seed=s), 1.4), (.02, stone(330, .3, s), .8), (0, roar, .75), (0, crack, .2)), .9, .25)


def ward_undead(s):
    # Korowód dusz: szeptany chór i zimny wiatr.
    wind = sweep(noise(3.3, s), lambda u: 700 + 500 * np.sin(9 * u), .3) * np.hanning(secs(3.3)) ** .6
    v = [(.25 * i, choir(midi_hz(n) * (1 + .003 * i), 1.6, "u" if i % 2 else "o", 5, .5, .9, s + i, .12), .35) for i, n in enumerate(["C4", "Eb4", "G4", "Ab4"])]
    return tail(lay(3.6, (0, wind, .7), *v, (0, bell(midi_hz("C3"), 3, .7, s), .3)), 2.4, .5)


def launch(s):
    # Superbroń odpala: naciąg, trzask i odlot.
    whoosh = sweep(noise(1.9, s), lambda u: 300 + 2600 * u ** 1.5, .7) * np.interp(np.linspace(0, 1, secs(1.9)), [0, .25, 1], [0, 1, 0])
    return tail(lay(2.6, *[(.07 * i, wood(330 - 14 * i, .06, s + i), .5) for i in range(6)], (.46, drum(50, .9, 2.3, 1.3, seed=s), 1.4), (.46, stone(420, .2, s), .7), (.48, whoosh, .9)), 1.4, .35)


def doom(s):
    # Superbroń leci w gracza: opadający świst i dwa uderzenia dzwonu na trwogę.
    fall_ = glide(2.2, lambda u: 1500 * 2 ** (-1.7 * u)) * np.interp(np.linspace(0, 1, secs(2.2)), [0, .5, 1], [0, .5, 0])
    return tail(lay(2.6, (0, fall_, .22), *[(.42 * i, bell(midi_hz("A4"), 1.4, 1.2, s, .6), .5) for i in range(4)]), 1.3, .35)


def blast(s):
    rumble = low(noise(3., s), 120) * decay(secs(3.), 3., .008)
    burst = np.tanh(3 * sweep(noise(1.3, s), lambda u: 1900 * (1 - u) ** 2 + 120, 1.2) * decay(secs(1.3), 1.2, .003))
    return tail(lay(3.8, (0, drum(36, 1.9, 3., 1.5, seed=s, tone=2200), 1.8), (0, burst, .9), (0, rumble, 4.), *crumble(2.2, s, 44, 330)), 2.2, .5, bright=3500)


def beast(s):
    # Ryk Prastarego: niskie struny głosowe przez dużą paszczę.
    n = secs(1.9)
    u = np.arange(n) / n
    g = rng(s)
    wob = np.interp(u, np.linspace(0, 1, 60), g.normal(0, 1, 60))
    f = (62 + 46 * np.sin(np.pi * np.minimum(1, u * 1.25)) ** .8) * (1 + .05 * wob)
    ph = np.cumsum(f) / SR
    k = np.arange(1, 60)
    v = read(table(1 / k ** .7), ph) * (1 + .7 * np.sin(TAU * ph * .5)) + .8 * read(table(1 / k ** .8), ph * 1.013)
    v = v + 1.1 * noise(1.9, s) * (.4 + .3 * np.abs(wob))
    v = peaks(np.tanh(v), [(330, 110, 1), (720, 160, .8), (1250, 260, .4), (2500, 500, .18)], .04)
    v *= np.interp(u, [0, .07, .55, 1], [0, 1, .85, 0])
    return tail(lay(2.6, (0, v, 1.6), (0, drum(40, 1.2, 2., .8, seed=s), .9)), 2., .45, bright=3500)


def beast_down(s):
    x = beast(s + 5)
    slow = np.interp(np.arange(0, len(x) - 1, .74), np.arange(len(x)), x)[: secs(2.2)]
    return tail(lay(3., (0, soft_end(slow, .6), .8), (1.05, drum(42, 1.2, 2.2, 1.3, seed=s), 1.4), *[(1.05 + a, q, .7 * g) for a, q, g in crumble(.7, s, 12)]), 1.4, .35)


def toll(s):
    return tail(lay(5., (0, bell(midi_hz("G2") * 2, 4.6, .85, s, .35), 1)), 2.6, .4)


def portal(s):
    n = secs(1.5)
    u = np.arange(n) / n
    warp = np.sin(TAU * np.cumsum(70 + 230 * u ** 2) / SR + 5 * np.sin(TAU * 9 * u)) * np.interp(u, [0, .7, 1], [0, 1, 0])
    air = sweep(noise(1.5, s), lambda u: 250 + 1900 * u ** 2, .6) * np.interp(u, [0, .75, 1], [0, 1, 0])
    return tail(lay(2.3, (0, warp, .45), (0, air, .9), (1.15, drum(48, .9, 2.2, 1, seed=s), 1.2)), 1.3, .4)


def tide(s):
    x = noise(4., s)
    e = np.interp(np.linspace(0, 1, len(x)), [0, .35, .6, 1], [0, 1, .7, 0])
    g = rng(s)
    bub = [(3.2 * g.random(), glide(.07, lambda u, q=240 + 500 * g.random(): q * (1 + .9 * u)) * np.hanning(secs(.07)), .22) for _ in range(26)]
    return lay(4., (0, sweep(x, lambda u: 420 + 700 * np.sin(np.pi * u) + 120 * np.sin(23 * u), 1.) * e, 1), (0, low(noise(4., s + 1), 180) * e, 1.2), *bub)


def slide(s):
    x = noise(3.6, s)
    e = np.interp(np.linspace(0, 1, len(x)), [0, .16, .4, 1], [0, 1, .75, 0])
    return tail(lay(3.8, (0, low(x, 140) * e, 4.), (0, sweep(x, lambda u: 1500 * np.exp(-1.6 * u) + 180, 1.1) * e, .9), (.45, drum(45, 1., 2., 1, seed=s), 1.), (.9, drum(52, .8, 2., .8, seed=s + 1), .7)), 1.3, .3)


def quake(s):
    # Trzęsienie: głęboki pomruk, trzask pękającej ziemi i sypiące się kamienie.
    x = noise(4.4, s)
    e = np.interp(np.linspace(0, 1, len(x)), [0, .03, .3, .55, 1], [0, 1, .8, .45, 0])
    shiver = 1 + .45 * np.sin(2 * np.pi * 7.5 * np.arange(len(x)) / SR)
    fade = np.exp(-np.linspace(0, 6, secs(.16)))
    cracks = [(.05 + .19 * i, sweep(noise(.16, s + 5 + i), lambda u: 2400 * np.exp(-2.4 * u) + 260, .9) * fade, .9 - .07 * i) for i in range(8)]
    return tail(lay(4.6, (0, low(x, 95) * e * shiver, 5.), (0, sweep(x, lambda u: 700 * np.exp(-1.2 * u) + 120, 1.) * e, .7), *cracks,
                    (.0, drum(38, 1.3, 2., 1, seed=s), 1.2), (.32, drum(44, 1., 2., .9, seed=s + 1), .8), (.95, drum(40, 1.1, 2., .8, seed=s + 2), .7)), 1.6, .3)


def warn(s):
    # Zbliża się przypływ albo lawina: dwa pomruki rogu.
    return tail(lay(1.5, (0, brass(midi_hz("G3"), .35, .7, .05, .15, s), .8), (.48, brass(midi_hz("F#3"), .5, .7, .05, .3, s + 1), .8)), 1.6, .5)


def alarm(s):
    # Wróg przy zamku: szybkie uderzenia w dzwon.
    return tail(lay(1.3, *[(.17 * i, bell(midi_hz("E5"), .9, 1.1, s + i, .7), .6 if i % 2 else .8) for i in range(5)]), .8, .25)


def hero(s):
    root = midi("D4")
    return tail(lay(1.8, (0, brass(hz(root), .13, 1, .02, .05, s), .5), (.15, brass(hz(root + 5), .13, 1, .02, .05, s), .5),
                    *[(.3, brass(hz(root + k), .75, 1.15, .02, .3, s + k), .38) for k in (3 + 4, 12, 16 - 12)], (.3, drum(58, .7, 1.8, .9, seed=s), 1.), (.3, metal(2600, .8, s, 12, 2), .16)), 1.5, .4)


def hero_down(s):
    return tail(lay(2., *[(.24 * i, brass(midi_hz(n), .22 if i < 2 else .8, .75, .03, .3, s + i), .55) for i, n in enumerate(["D4", "C4", "A3"])], (.48, drum(50, .9, 1.7, .7, seed=s), .9)), 1.8, .5)


def camp(s):
    # Zdobyty obóz: łopot chorągwi i krótki sygnał.
    flap = [(.07 * i, sweep(noise(.08, s + i), lambda u: 700 + 900 * u, .8) * np.hanning(secs(.08)), .6) for i in range(4)]
    return tail(lay(1.2, *flap, (.12, brass(midi_hz("G4"), .11, .9, .02, .05, s), .5), (.25, brass(midi_hz("C5"), .4, 1., .02, .2, s + 1), .5), (.25, drum(75, .4, 1.6, .7, seed=s), .8)), 1., .35)


def camp_lost(s):
    return tail(lay(1.2, (0, brass(midi_hz("C4"), .13, .7, .02, .05, s), .6), (.16, brass(midi_hz("Ab3"), .45, .7, .02, .25, s + 1), .6), (.16, drum(60, .4, 1.6, .6, seed=s), .8)), 1., .35)


def wave(s):
    # Nowa fala: dwa ciche bębny marszowe.
    return tail(lay(.9, (0, drum(82, .3, 1.5, .5, seed=s), 1), (.17, drum(82, .25, 1.5, .4, seed=s + 1), .55), (.34, drum(66, .45, 1.6, .6, seed=s + 2), 1)), .7, .25)


def chord(at, names, t, power, s, gain=.35):
    return [(at, brass(midi_hz(n), t, power, .03, .3, s + i), gain) for i, n in enumerate(names)]


def victory(s):
    b = .16
    parts = [(i * b, brass(midi_hz("A4"), .1, 1, .015, .05, s + i), .55) for i in range(3)]
    parts += chord(3 * b, ["D4", "F#4", "D5"], .42, 1.1, s) + chord(3 * b + .5, ["G4", "B4", "D5"], .3, 1.1, s) + chord(3 * b + .85, ["A4", "C#5", "E5"], .3, 1.15, s) + chord(3 * b + 1.2, ["D4", "A4", "D5", "F#5"], 1.9, 1.25, s, .38)
    parts += [(3 * b + a, drum(55, .9, 1.8, .9, seed=s), 1.) for a in (0, .5, .85, 1.2)] + [(3 * b + 1.2 + .07 * i, snare(.16, seed=i), .16) for i in range(9)]
    parts += [(3 * b + 1.2, metal(3000, 2.4, s, 22, 3), .3), *[(3 * b + 1.2 + .06 * i, bar(midi_hz(n), 1.6, "glass"), .18) for i, n in enumerate(["D6", "F#6", "A6", "D7"])]]
    return tail(lay(5., *parts), 2.2, .5)


def defeat(s):
    parts = []
    for at, names, t in ((0, ["D3", "A3", "F4"], .75), (.85, ["C3", "G3", "Eb4"], .75), (1.7, ["Bb2", "F3", "D4"], .75), (2.55, ["A2", "E3", "A3"], 2.)):
        parts += chord(at, names, t, .6, s, .4)
        parts += [(at, bowed(midi_hz(names[0]), t, 4, .15, .5, .7, seed=s), .6), (at, drum(48, 1., 1.7, .5, seed=s), .9)]
    return tail(lay(5.4, *parts, (2.55, bell(midi_hz("A3"), 3, .7, s), .3)), 2.6, .55, bright=3500)


# ── Bogoroby: nity, blacha, dzwonki i piorun ─────────────────────────────
def cast_rivet(s):
    # Nitownica: krótki syk pary i metaliczny strzał.
    return tail(lay(.34, (0, sweep(noise(.1, s), lambda u: 4200 - 2600 * u, .7) * decay(secs(.1), .1, .003), .6), (.004, wood(260 + 60 * rng(s).random(), .06, s), .8), (.012, metal(2300 + 500 * rng(s).random(), .16, s, 9, 2.), .35)), .3, .15)


def hit_rivet(s):
    return tail(lay(.42, (0, metal(1500 + 500 * rng(s).random(), .22, s, 11, 2.4), .7), (0, drum(150, .1, 1.6, .5, seed=s), .6), (.03, metal(3200, .12, s + 1, 8, 1.6), .2)), .35, .18)


def ward_makers(s):
    # Iskra: trzask pioruna, elektryczny bzyk i dzwon, który od niego zadzwonił.
    n = secs(1.1)
    u = np.arange(n) / n
    buzz = np.tanh(4 * np.sin(TAU * np.cumsum(96 + 40 * np.sin(TAU * 11 * u)) / SR)) * (rng(s).random(n // 400 + 1).repeat(400)[:n] > .35) * decay(n, .7, .004)
    crack = np.tanh(5 * sweep(noise(.9, s), lambda v: 5200 * (1 - v) ** 3 + 200, 1.3) * decay(secs(.9), .5, .002))
    return tail(lay(2.8, (0, crack, 1.), (.02, low(noise(1.8, s + 1), 140) * decay(secs(1.8), 1.8, .02), 3.), (.05, high(buzz, 700), .16), (.16, crack[: secs(.4)], .5), (.09, bell(midi_hz("D4"), 2.4, .9, s), .4), (.12, bell(midi_hz("A4"), 1.8, .9, s + 1), .2)), 1.7, .45)


def part_done(s):
    # Trzy uderzenia młotem i dzwonek: część na miejscu.
    return tail(lay(1.1, *[(.12 * i, metal(1250 + 90 * i, .2, s + i, 12, 2.4), .5) for i in range(3)], *[(.12 * i, wood(300, .07, s + i), .6) for i in range(3)], (.4, bell(midi_hz("D6"), .9, .8, s), .35), (.46, bell(midi_hz("F#6"), .8, .8, s + 1), .22)), .9, .3)


def idol_down(s):
    # Prototyp się rozpada: deski, blacha i toczące się dzwonki.
    g = rng(s)
    parts = [(1.1 * g.random() ** 1.4, wood(150 + 330 * g.random(), .12, s + i), .5) for i in range(14)]
    parts += [(.1 + 1.2 * g.random(), metal(900 + 1700 * g.random(), .3, s + i, 10, 2.2), .22) for i in range(8)]
    parts += [(.35 + .24 * i, bell(midi_hz(n), .9, .8, s + i), .22) for i, n in enumerate(["A5", "F#5", "D5", "B4"])]
    return tail(lay(2.2, (0, drum(58, .7, 2.1, 1.1, seed=s), 1.2), *parts), 1.1, .35)


def god_rises(s):
    # Dzień Stworzenia: skrzypiące drewno, dwa wielkie kroki i chór dzwonów.
    creak = np.tanh(3 * glide(1.1, lambda u: 90 + 60 * u + 16 * np.sin(TAU * 13 * u))) * np.hanning(secs(1.1))
    return tail(lay(4.2, (0, creak, .3), (.9, drum(40, 1.3, 2.4, 1.3, seed=s), 1.5), (1.7, drum(38, 1.4, 2.4, 1.3, seed=s + 1), 1.6), *[(.9 + .16 * i, bell(midi_hz(n), 2.8, .85, s + i), .3) for i, n in enumerate(["D3", "A3", "D4", "F#4", "A4"])], (.9, choir(midi_hz("D3"), 2.2, "a", 6, .3, 1., s), .4), (.9, choir(midi_hz("A3"), 2.2, "a", 6, .3, 1., s + 1), .3)), 2.4, .5)


# ── Rój: ślina, chityna i kwaśny deszcz ───────────────────────────────────
def cast_swarm(s):
    f = 300 + 90 * rng(s).random()
    wet = [(.02 + .03 * i, glide(.05, lambda u, i=i: (f + 130 * i) * (1.5 - .8 * u)) * np.hanning(secs(.05)), .4) for i in range(3)]
    return lay(.34, (0, sweep(noise(.2, s), lambda u: 2600 - 1700 * u, .5) * np.hanning(secs(.2)), .9), *wet)


def hit_swarm(s):
    sizzle = high(noise(.36, s), 3200) * decay(secs(.36), .32, .01)
    return lay(.45, (0, wood(420 + 160 * rng(s).random(), .05, s), .7), (.012, wood(690, .04, s + 1), .4), (.02, sizzle, .3), (0, drum(140, .1, 1.7, .3, seed=s), .5))


def ward_swarm(s):
    # Kwaśny deszcz: bzyczenie roju, ciężkie krople i syk.
    g = rng(s)
    n = secs(3.)
    u = np.arange(n) / n
    buzz = sum(np.tanh(3 * np.sin(TAU * np.cumsum(q * (1 + .06 * np.sin(TAU * w * u))) / SR)) for q, w in ((151, 11), (163, 7), (211, 13))) * np.hanning(n)
    drops = [(.3 + 2.2 * g.random(), glide(.07, lambda u, q=350 + 600 * g.random(): q * (1.6 - .9 * u)) * np.hanning(secs(.07)), .4) for i in range(40)]
    return tail(lay(3.2, (0, band(buzz, 700, 900), .16), (.2, high(noise(2.7, s), 2800) * np.hanning(secs(2.7)), .22), *drops, (0, drum(60, .6, 1.9, .6, seed=s), .9)), .9, .3)


# ── Sieć: impulsy, przekaźniki i trafo ────────────────────────────────────
def cast_net(s):
    f = 900 + 300 * rng(s).random()
    zap = np.sign(np.sin(TAU * np.cumsum(np.linspace(f * 2.4, f * .5, secs(.13))) / SR)) * decay(secs(.13), .12, .002)
    return tail(lay(.3, (0, low(zap, 5200), .4), (0, wood(1500, .03, s), .5)), .3, .15)


def hit_net(s):
    n = secs(.22)
    fizz = np.sign(np.sin(TAU * 120 * np.arange(n) / SR)) * noise(.22, s)[:n] * decay(n, .2, .002)
    return tail(lay(.35, (0, high(fizz, 1200), .6), (0, metal(1100, .15, s, 8, 2.3), .4), (0, drum(130, .1, 1.6, .4, seed=s), .6)), .3, .15)


def ward_net(s):
    # Impuls: ładowanie, uderzenie i gasnący przydźwięk.
    n = secs(.7)
    u = np.arange(n) / n
    rise = np.tanh(3 * np.sin(TAU * np.cumsum(90 + 1500 * u ** 3) / SR)) * u ** 1.5
    hum = np.tanh(4 * np.sin(TAU * 100 * np.arange(secs(1.6)) / SR)) * decay(secs(1.6), 1.4, .004)
    crack = np.tanh(5 * sweep(noise(.6, s), lambda v: 6500 * (1 - v) ** 3 + 300, 1.2) * decay(secs(.6), .35, .001))
    beeps = [(1. + .13 * i, bar(1900 + 240 * (i * 3 % 5), .1, "glass", s + i), .22) for i in range(7)]
    return tail(lay(2.7, (0, low(rise, 4200), .32), (.68, drum(42, 1.1, 2.5, 1.3, seed=s), 1.5), (.68, crack, .9), (.7, band(hum, 500, 900), .35), *beeps), 1.2, .35)


# ── Łowcy Głów: kość, cięciwa, puszcza o zmierzchu ────────────────────────
def cast_hunt(s):
    f = 330 + 60 * rng(s).random()
    return tail(lay(.5, (0, flute(f, .3, .03, .12, .5, 20, s, glide=-2.), .5), (.0, wood(760, .06, s), .5)), .8, .4)


def hit_hunt(s):
    return tail(lay(.4, (0, wood(900 + 300 * rng(s).random(), .06, s), .8), (.015, wood(1350, .05, s + 1), .5), (0, stone(500, .08, s, .3), .5), (0, drum(120, .12, 1.7, .4, seed=s), .5)), .5, .25)


def ward_hunt(s):
    # Gniew kniei: trzeszczące korzenie, łopot kruków i odległy róg.
    g = rng(s)
    creak = np.tanh(3 * glide(1.7, lambda u: 70 + 50 * u + 18 * np.sin(TAU * 9 * u) + 8 * np.sin(TAU * 23 * u))) * np.hanning(secs(1.7))
    cracks = [(1.8 * g.random(), wood(260 + 700 * g.random(), .07, s + i), .45) for i in range(26)]
    wings_ = [(.5 + .09 * i, sweep(noise(.09, s + i), lambda u: 500 + 700 * u, .8) * np.hanning(secs(.09)), .4) for i in range(9)]
    return tail(lay(3., (0, creak, .3), *cracks, *wings_, (.15, brass(midi_hz("E3"), 1.5, .6, .2, .5, s), .5), (.6, flute(midi_hz("B4"), 1.4, .1, .4, .4, 24, s, glide=-1.), .3), (0, drum(48, 1., 2., .8, seed=s), 1.1)), 1.8, .45)


# ── Bezcieleśni: szepty i odwrócone dźwięki ───────────────────────────────
def cast_void(s):
    x = sweep(noise(.42, s), lambda u: 1700 + 900 * np.sin(TAU * 3 * u + s), .25) * np.linspace(0, 1, secs(.42)) ** 2
    return tail(lay(.55, (0, x, .9), (.36, glide(.12, lambda u: 260 - 120 * u) * decay(secs(.12), .12, .002), .5)), 1., .5)


def hit_void(s):
    v = glide(.4, lambda u: 210 + 330 * u ** 2) * decay(secs(.4), .35, .004)
    return tail(lay(.5, (0, v, .5), (0, sweep(noise(.3, s), lambda u: 600 + 1500 * u, .3) * decay(secs(.3), .3, .004), .7), (0, drum(80, .2, 2.1, .4, seed=s), .8)), .9, .45)


def ward_void(s):
    # Szept Otchłani: głosy narastają od tyłu, a akord rozjeżdża się w dół.
    g = rng(s)
    parts = []
    for i in range(16):
        w = sweep(noise(.3, s + i), lambda u, q=900 + 2200 * g.random(): q * (1 + .4 * np.sin(TAU * 2 * u + i)), .22) * np.hanning(secs(.3)) ** .8
        parts.append((2.4 * g.random(), w, .45))
    slide_ = [(0, glide(3., lambda u, q=q: midi_hz(q) * (1 - .12 * u)) * np.hanning(secs(3.)), .13) for q in ("C3", "F#3", "B3", "E4")]
    return tail(lay(3.4, *parts, *slide_, (.1, choir(midi_hz("C3"), 2.6, "u", 6, .9, 1.2, s, .15), .5), (.2, choir(midi_hz("F#3"), 2.4, "u", 6, .9, 1.1, s + 1, .15), .35), (0, drum(36, 1.5, 2.6, .8, seed=s), 1.2)), 2.8, .55)


# ── Paladyni Świtu: dzwony, chór i światło ────────────────────────────────
def cast_dawn(s):
    f = midi_hz("A5") * (1 + .04 * rng(s).random())
    return tail(lay(.6, (0, bar(f, .4, "glass", s), .4), (.03, bar(f * 1.5, .35, "glass", s + 1), .3), (0, sweep(noise(.25, s), lambda u: 2000 + 3500 * u, .5) * np.hanning(secs(.25)), .4)), .8, .4)


def hit_dawn(s):
    return tail(lay(.5, (0, metal(2100 + 300 * rng(s).random(), .3, s, 9, 1.9), .4), (0, drum(120, .14, 1.7, .5, seed=s), .8), (.01, bar(midi_hz("D6"), .4, "glass", s), .3)), .6, .3)


def ward_dawn(s):
    # Jutrznia: dzwon świtu i jasny chór.
    chords = [(.1 + .12 * i, choir(midi_hz(n), 2.2, "a", 6, .35, .9, s + i), .34) for i, n in enumerate(["D4", "F#4", "A4", "D5"])]
    sparkle = [(.3 + .11 * i, bar(midi_hz(n), 1., "glass", s + i), .16) for i, n in enumerate(["D6", "F#6", "A6", "D7", "A6", "F#6", "A6", "D7"])]
    return tail(lay(3.3, (0, bell(midi_hz("D4"), 3.2, 1., s), .5), (.0, bell(midi_hz("A4"), 2.6, 1., s + 1), .25), *chords, *sparkle, (0, drum(55, .8, 1.8, .6, seed=s), .8)), 2.2, .5)


# ── Księżycowe Elfy: harfa, szkło i srebro ────────────────────────────────
def cast_moon(s):
    f = midi_hz("E5") * (1 + .05 * rng(s).random())
    return tail(lay(.7, *[(.028 * i, pluck(f * r, .5, .8, .6, .3, s + i, .25), .4) for i, r in enumerate((1, 1.25, 1.5))], (0, glide(.3, lambda u: f * (2 + u)) * np.hanning(secs(.3)), .1)), 1., .5)


def hit_moon(s):
    return tail(lay(.55, (0, bar(midi_hz("B5") * (1 + .05 * rng(s).random()), .5, "glass", s), .45), (.02, bar(midi_hz("F#6"), .4, "glass", s + 1), .3), (0, stone(1500, .06, s, .1), .4), (0, drum(140, .1, 1.6, .3, seed=s), .5)), .9, .4)


def ward_moon(s):
    # Pełnia nad wieżą: glissando harfy, szklane harmonie i cichy chór.
    harp = [(.06 * i, pluck(midi_hz(n), 1.8, .8, 2., .3, s + i, .25), .4) for i, n in enumerate(["E3", "B3", "E4", "F#4", "G#4", "B4", "E5", "F#5", "G#5", "B5", "E6"])]
    glassy = [(.7 + .3 * i, bar(midi_hz(n), 1.8, "glass", s + i), .24) for i, n in enumerate(["B5", "E6", "D#6", "G#5", "B5"])]
    return tail(lay(3.5, *harp, *glassy, (.3, choir(midi_hz("E4"), 2.4, "u", 6, .6, 1.1, s, .06), .36), (.3, choir(midi_hz("B4"), 2.4, "u", 6, .6, 1.1, s + 1, .06), .26)), 2.8, .55)


# nazwa: (funkcja, liczba wariantów, głośność LUFS)
RECIPES = {
    "klik": (click, 1, -24), "panel": (panel, 1, -26), "zakup": (buy, 1, -21), "brak": (deny, 1, -23), "perk": (perk, 1, -19), "zloto": (coin, 1, -20),
    "miecz": (sword, 5, -23), "ciezki": (heavy, 3, -21), "pazury": (claw, 3, -23), "luk": (bow, 4, -26), "strzala": (arrow, 4, -26), "upadek": (fall, 4, -24),
    "mur": (masonry, 3, -20), "ruina": (ruin, 1, -16), "zamek-pada": (castle, 1, -13),
    "czar-ludzie": (cast_frost, 2, -25), "czar-grzyby": (cast_spit, 2, -25), "czar-kamienie": (cast_rune, 2, -24), "czar-demony": (cast_fire, 2, -24), "czar-nieumarli": (cast_wisp, 2, -26),
    "traf-ludzie": (hit_frost, 2, -25), "traf-grzyby": (hit_spit, 2, -24), "traf-kamienie": (hit_rune, 2, -23), "traf-demony": (hit_fire, 2, -22), "traf-nieumarli": (hit_wisp, 2, -25),
    "okrzyk": (rally, 1, -18), "leczenie": (heal, 1, -20),
    "zaklecie-ludzie": (ward_humans, 1, -17), "zaklecie-grzyby": (ward_fungi, 1, -17), "zaklecie-kamienie": (ward_stones, 1, -15), "zaklecie-demony": (ward_demons, 1, -16), "zaklecie-nieumarli": (ward_undead, 1, -17),
    "superbron-start": (launch, 1, -16), "superbron-alarm": (doom, 1, -18), "superbron-cios": (blast, 1, -13),
    "potwor": (beast, 1, -15), "potwor-pada": (beast_down, 1, -16), "dzwon": (toll, 1, -19), "portal": (portal, 1, -19),
    "przyplyw": (tide, 1, -21), "lawina": (slide, 1, -15), "ostrzezenie": (warn, 1, -21), "alarm": (alarm, 1, -20),
    "bohater": (hero, 1, -18), "bohater-pada": (hero_down, 1, -19), "oboz": (camp, 1, -20), "oboz-stracony": (camp_lost, 1, -21), "fala": (wave, 1, -25),
    "zwyciestwo": (victory, 1, -15), "porazka": (defeat, 1, -17),
    "czar-bogoroby": (cast_rivet, 2, -26), "traf-bogoroby": (hit_rivet, 2, -25), "zaklecie-bogoroby": (ward_makers, 1, -16),
    "czesc": (part_done, 1, -21), "prototyp-pada": (idol_down, 1, -17), "bog": (god_rises, 1, -15),
    "czar-roj": (cast_swarm, 2, -25), "traf-roj": (hit_swarm, 2, -24), "zaklecie-roj": (ward_swarm, 1, -17),
    "czar-siec": (cast_net, 2, -26), "traf-siec": (hit_net, 2, -25), "zaklecie-siec": (ward_net, 1, -16),
    "czar-lowcy": (cast_hunt, 2, -25), "traf-lowcy": (hit_hunt, 2, -24), "zaklecie-lowcy": (ward_hunt, 1, -16),
    "czar-bezcielesni": (cast_void, 2, -26), "traf-bezcielesni": (hit_void, 2, -24), "zaklecie-bezcielesni": (ward_void, 1, -16),
    "czar-paladyni": (cast_dawn, 2, -25), "traf-paladyni": (hit_dawn, 2, -24), "zaklecie-paladyni": (ward_dawn, 1, -16),
    "czar-ksiezyc": (cast_moon, 2, -25), "traf-ksiezyc": (hit_moon, 2, -25), "zaklecie-ksiezyc": (ward_moon, 1, -16),
    # Nowe nazwy tylko na końcu, bo ziarno zależy od miejsca na liście.
    "trzesienie": (quake, 1, -14),
}


def render(job):
    out, name, v = job
    make, count, lufs = RECIPES[name]
    x = make(1000 + 37 * v + 11 * list(RECIPES).index(name))
    x = high(np.pad(x, (0, 64)), 32)
    x = np.nan_to_num(x) * 10 ** ((lufs - loudness(x)) / 20)
    peak = np.abs(x).max()
    x = soft_end(limit(x, .89), .02)
    x[:32] *= np.linspace(0, 1, 32)
    file = name + (f"-{v + 1}" if count > 1 else "")
    save(Path(out) / (file + ".ogg"), x, 5)
    return f"{file:22s} {len(x) / SR:5.2f} s  LUFS {loudness(x):6.1f}  szczyt przed ogranicznikiem {peak:5.2f}"


if __name__ == "__main__":
    out = Path(sys.argv[1])
    out.mkdir(parents=True, exist_ok=True)
    want = sys.argv[2:] or list(RECIPES)
    start = time.time()
    with Pool(4) as p:
        for line in p.imap(render, [(str(out), n, v) for n in want for v in range(RECIPES[n][1])]):
            print(line)
    print(f"{time.time() - start:.0f} s")
