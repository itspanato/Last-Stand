"""Muzyka ras. Użycie: python music.py <folder> [rasa...]

Każda rasa ma dwie warstwy tej samej długości: "spokoj" gra zawsze, a "walka" dochodzi, gdy robi się gorąco.
Melodie i akordy są własne. Pętla nie ma szwu: wybrzmienia z końca wracają na początek.
"""
import sys
import time
from functools import lru_cache
from multiprocessing import Pool
from pathlib import Path
from ls_synth import *

CHORDS = {"": (0, 4, 7), "m": (0, 3, 7)}
STEP = {"C": 0, "C#": 1, "Db": 1, "D": 2, "Eb": 3, "E": 4, "F": 5, "F#": 6, "G": 7, "Ab": 8, "G#": 8, "A": 9, "Bb": 10, "B": 11}


def chord(name):
    m = name.endswith("m")
    return STEP[name[:-1] if m else name], CHORDS["m" if m else ""]


def tones(name, bottom, count):
    """Kolejne dźwięki akordu od podanej wysokości w górę."""
    root, kind = chord(name)
    return [n for n in range(bottom, bottom + 48) if (n - root) % 12 in kind][:count]


def bass(name, bottom=36):
    return bottom + (chord(name)[0] - bottom) % 12


def line(text):
    """'A4:1.5 r:1' na listę (takt od początku, nuta, długość)."""
    out, at = [], 0.
    for bar_ in text.split("|"):
        for word in bar_.split():
            n, d = word.split(":")
            if n != "r":
                out.append((at, midi(n), float(d)))
            at += float(d)
    return out


# Te same nuty wracają wiele razy, więc instrumenty pamiętają gotowe dźwięki.
@lru_cache(None)
def note(kind, n, t, v, a=0., b=0.):
    f = hz(n)
    s = n * 7 + v
    return {
        "lute": lambda: pluck(f, 2.2, .95, 2.1, .16, s), "harp": lambda: pluck(f, 2.6, .7, 2.6, .3, s, .25), "low": lambda: pluck(f, 1.9, .55, 1.9, .22, s, .3),
        "cembalo": lambda: pluck(f, 1.5, 1.35, 1.5, .11, s, .9), "pizz": lambda: pluck(f, .6, .6, .5, .3, s, .6),
        "kalimba": lambda: bar(f, 1.1, "kalimba", s), "marimba": lambda: bar(f, .6, "marimba", s), "glass": lambda: bar(f, 1.8, "glass", s),
        "pad": lambda: bowed(f, t, 5, .5, .7, .55, 9, s), "strings": lambda: bowed(f, t, 5, .09, .25, 1.1, 12, s), "solo": lambda: bowed(f, t, 1, .09, .16, 1.0, 20, s),
        "cello": lambda: bowed(f, t, 3, .08, .2, .75, 14, s), "short": lambda: spiccato(f, .16, 1.25, s), "shortlow": lambda: spiccato(f, .16, .8, s),
        "horn": lambda: brass(f, t, .75, .06, .2, s), "brass": lambda: brass(f, t, 1.1, .035, .2, s), "stab": lambda: brass(f, t, 1.3, .015, .12, s),
        "flute": lambda: flute(f, t, seed=s), "bone": lambda: flute(f, t, .04, .16, .34, 26, s, glide=-1.2), "reed": lambda: flute(f, t, .018, .07, .07, 7, s, reed=.8),
        "ah": lambda: choir(f, t, "a", 6, .12, .4, s), "oh": lambda: choir(f, t, "o", 6, .5, .8, s), "uh": lambda: choir(f, t, "u", 6, .5, .9, s, .08), "hey": lambda: choir(f, t, "a", 8, .02, .18, s, .06),
        "organ": lambda: organ(f, t, seed=s), "bell": lambda: bell(f, 5, .8, s),
        "drone": lambda: bowed(f, t, 4, 1.2, 1.5, .5, 4, s), "growl": lambda: low(np.tanh(3.2 * bowed(f, t, 3, .012, .09, 1.2, 0, s, body=False)), 2600) * .6,
        "drum": lambda: drum(a, b, 1.7, .6, seed=v), "taiko": lambda: drum(a, b, 2., 1., .35, v, 1700), "snare": lambda: snare(a or .2, seed=v), "shake": lambda: shaker(a or .07, b or 6500, v),
        "wood": lambda: wood(a, .08, v), "stone": lambda: stone(a, b or .1, v), "anvil": lambda: metal(a, b, v, 14, 2.2), "cymbal": lambda: metal(3600, 2.2, v, 46, 2.6) * np.minimum(1, np.arange(secs(2.2 * 1.2)) / SR / .02 + .3),
    }[kind]()


class Song:
    def __init__(self, name, bpm, meter, bars, swing=0.):
        self.bpm, self.meter, self.bars, self.swing = bpm, meter, bars, swing
        self.length = bars * meter * 60 / bpm
        self.dry, self.far = Mix(self.length, True), Mix(self.length, True)
        self.g = rng(sum(map(ord, name)))

    def play(self, kind, beat, n, d, gain, pan=0., far=.4, loose=.006, a=0., b=0., span=None):
        """beat i d w ćwierćnutach, far to udział pogłosu."""
        whole, part = divmod(beat, 1)
        if self.swing and abs(part - .5) < .01:
            part = .5 + self.swing
        t = (whole + part) * 60 / self.bpm + self.g.normal(0, loose)
        s = note(kind, n, round((span or d) * 60 / self.bpm, 3), int(self.g.integers(3)), a, b)
        v = gain * (1 + self.g.normal(0, .06))
        self.dry.add(t % self.length, s, v * (1 - .35 * far), pan)
        self.far.add(t % self.length, s, v * far, pan * .6)

    def tune(self, kind, bar_, notes, gain, pan=0., far=.45, up=0, legato=.96):
        for at, n, d in notes:
            self.play(kind, bar_ * self.meter + at, n + up, d * legato, gain * (1.06 if at % self.meter == 0 else 1), pan, far, .008)

    def hit(self, kind, beat, gain, a=0., b=0., pan=0., far=.3):
        self.play(kind, beat, 0, 1, gain, pan, far, .004, a, b, 1)

    def finish(self, lufs, hall, wet, bright=5000, seed=5):
        x = self.dry.x + reverb(self.far.x, room(hall, bright, seed), wet, True) - self.far.x
        x = high(x, 34, 2, True)
        # Głośniki telefonu nie grają dołu, więc bas zostaje, ale nie zjada zapasu.
        x = shape(x, lambda w: 1 - .25 * np.exp(-((np.log2(np.maximum(w, 1) / 90)) / 1.) ** 2) + .12 * np.exp(-((np.log2(np.maximum(w, 1) / 3200)) / .9) ** 2), True)
        x = x * 10 ** ((lufs - loudness(x)) / 20)
        return limit(x, .85, True)


# ── Ludzie: rycerski marsz w D, lutnia i flet, w walce rogi i werble ────
def humans(battle):
    A = "D C G D D C G A".split()
    B = "Bm G D A Bm G Em A".split()
    C = "G D Em Bm G D A A".split()
    a = line("A4:1.5 B4:.5 D5:1 F#5:1 | E5:1.5 D5:.5 C5:1 G4:1 | B4:1 D5:1 G5:1.5 F#5:.5 | F#5:3 E5:.5 D5:.5 | A4:1.5 B4:.5 D5:1 F#5:1 | G5:1.5 F#5:.5 E5:1 C5:1 | D5:1 B4:1 D5:1 E5:1 | E5:3 r:1")
    b = line("F#5:2 D5:1 B4:1 | G5:1.5 F#5:.5 D5:2 | F#5:1 A5:2 F#5:1 | E5:3 C#5:1 | D5:1 F#5:1 B5:2 | A5:1 G5:1 F#5:1 D5:1 | E5:1.5 F#5:.5 G5:1 B5:1 | A5:3 r:1")
    c = line("B4:2 D5:2 | A4:3 F#4:1 | G4:1 B4:1 E5:2 | D5:3 r:1 | B4:1 D5:1 G5:2 | F#5:2 A5:2 | E5:4 | r:2 E5:1 C#5:1")
    s = Song("ludzie", 96, 4, 48)
    form = [(A, a), (A, a), (B, b), (A, a), (C, c), (B, b)]
    for k, (harm, tune) in enumerate(form):
        for i, ch in enumerate(harm):
            bar_, at = 8 * k + i, 4 * (8 * k + i)
            root = bass(ch, 38)
            if not battle:
                notes = tones(ch, 57, 5)
                order = [0, 2, 3, 4, 3, 2, 1, 2] if i % 2 == 0 else [0, 2, 4, 3, 2, 3, 1, 2]
                for j, q in enumerate(order):
                    s.play("lute", at + j / 2, notes[q], .5, .30 if j % 4 == 0 else .21, -.35, .3)
                s.play("low", at, root, 2, .42, .1, .2)
                s.play("low", at + 2, root + 7, 2, .3, .1, .2)
                for q in tones(ch, 55, 3):
                    s.play("pad", at, q, 4, .055 if k else .035, .3, .6)
                if k in (2, 5) or k == 3:
                    s.hit("drum", at, .3, 72, .5); s.hit("drum", at + 2.5, .18, 72, .4)
                    for j in range(4):
                        s.hit("shake", at + j + .5, .05, .06, 6000, .4)
            else:
                # Smyczki w ósemkach z akcentem 3+3+2.
                t3 = tones(ch, 50, 4)
                for j in range(8):
                    hard = j in (0, 3, 6)
                    s.play("shortlow", at + j / 2, t3[0] - (12 if t3[0] > 55 else 0), .5, .34 if hard else .2, .3, .25)
                    s.play("short", at + j / 2, t3[(1, 2, 3, 1, 2, 3, 2, 1)[j]] + 12, .5, .2 if hard else .12, -.3, .3)
                s.hit("taiko", at, .7, 58, .8); s.hit("taiko", at + 1.5, .45, 58, .6); s.hit("taiko", at + 3, .5, 64, .6)
                march = {0: .3, 1: .2, 1.5: .12, 2: .3, 2.75: .1, 3: .22, 3.25: .1, 3.5: .16, 3.75: .12}
                for j, v in march.items():
                    s.hit("snare", at + j, v * .5, .17, 0, .15)
                for q in tones(ch, 50, 3):
                    s.play("horn", at, q, 3.6 if i % 2 else 2.8, .085, .25, .5)
                s.play("horn", at, root, 3.6, .13, .1, .4)
                if i == 0:
                    s.hit("cymbal", at, .16, far=.6)
        if not battle:
            if k != 0:
                s.tune("flute" if k != 4 else "solo", 8 * k, tune, .16 if k != 4 else .2, .15, .55)
            else:
                s.tune("harp", 0, tune, .3, .2, .5)
            if k in (3, 5):
                s.tune("solo", 8 * k, tune, .09, -.25, .6, -12)
        else:
            s.tune("brass", 8 * k, tune, .15, .05, .5, -12 if k in (0, 1, 4) else -12)
            if k in (2, 3, 5):
                s.tune("strings", 8 * k, tune, .15, -.2, .5)
    return s.finish(-19 if not battle else -17, 1.9, .55)


# ── Lud Grzybni: figlarny leśny kołysany taniec z kalimbą i fujarką ─────
def fungi(battle):
    A = "F G F G F G Am G".split()
    B = "Dm G Em Am Dm G F G".split()
    a = line("C5:.5 D5:.5 E5:1 C5:.5 A4:.5 r:1 | B4:.5 C5:.5 D5:1 B4:.5 G4:.5 r:1 | A4:.5 B4:.5 C5:.5 E5:.5 A5:1 r:1 | G5:.5 E5:.5 D5:1 B4:1 r:1 | C5:.5 D5:.5 E5:1 G5:.5 A5:.5 r:1 | B5:1 A5:.5 G5:.5 D5:1 r:1 | E5:.5 C5:.5 A4:1 B4:.5 C5:.5 D5:1 | B4:1 G4:1 r:2")
    b = line("D5:1.5 E5:.5 F5:1 A5:1 | G5:1.5 F5:.5 D5:2 | E5:1.5 F5:.5 G5:1 B5:1 | A5:2 E5:2 | F5:1 E5:1 D5:1 A4:1 | B4:1 D5:1 G5:2 | A5:.5 G5:.5 E5:1 C5:1 A4:1 | B4:2 r:2")
    s = Song("grzyby", 108, 4, 48, .14)
    form = [(A, a), (A, a), (B, b), (A, a), (B, b), (A, a)]
    for k, (harm, tune) in enumerate(form):
        for i, ch in enumerate(harm):
            at = 4 * (8 * k + i)
            root = bass(ch, 40)
            if not battle:
                t5 = tones(ch, 60, 5)
                for j, q in enumerate((0, 2, 4, 1, 3, 2, 4, 3)):
                    if j in (0, 1, 2, 4, 5, 7):
                        s.play("kalimba", at + j / 2, t5[q], .5, .2 if j % 4 == 0 else .14, -.4 + .1 * q, .35)
                s.play("pizz", at, root, 1, .55, 0, .2); s.play("pizz", at + 1.5, root + 7, 1, .35, 0, .2)
                s.play("pizz", at + 2, root + 12, 1, .42, 0, .2); s.play("pizz", at + 3.5, root + 7, 1, .3, 0, .2)
                for j in range(8):
                    s.hit("shake", at + j / 2, .07 if j % 2 else .035, .06, 7200, .45)
                s.hit("wood", at + 1, .15, 760, 0, -.5); s.hit("wood", at + 3, .15, 760, 0, -.5); s.hit("wood", at + 3.5, .1, 1010, 0, -.4)
                if k:
                    for q in tones(ch, 53, 3):
                        s.play("uh", at, q, 4, .045, .2, .7)
            else:
                s.hit("taiko", at, .6, 66, .55); s.hit("drum", at + 1.5, .4, 92, .35, .2); s.hit("taiko", at + 2, .45, 66, .5); s.hit("drum", at + 3, .35, 110, .3, -.2); s.hit("drum", at + 3.5, .4, 92, .35, .2)
                t5 = tones(ch, 55, 4)
                for j in range(8):
                    s.play("marimba", at + j / 2, t5[(0, 2, 1, 3, 2, 1, 3, 2)[j]], .5, .3 if j in (0, 3, 6) else .2, .35, .3)
                    s.hit("shake", at + j / 2, .1 if j % 2 else .05, .07, 5200, -.4)
                for j in (0, 1.5, 3):
                    for q in tones(ch, 48, 3):
                        s.play("stab", at + j, q, .3, .1, -.15, .4)
                s.play("growl", at, root - 0, 1.2, .16, 0, .15); s.play("growl", at + 2, root, .8, .14, 0, .15)
                if i % 4 == 3:
                    for j in range(4):
                        s.hit("wood", at + 3 + j / 4, .2, 600 + 160 * j, 0, .3)
        if not battle:
            s.tune("kalimba" if k == 0 else "reed", 8 * k, tune, .3 if k == 0 else .12, .2, .4, 12 if k == 0 else 0, .8)
            if k in (3, 5):
                s.tune("flute", 8 * k, tune, .07, -.3, .5, 12, .7)
        else:
            s.tune("short" if k % 2 == 0 else "stab", 8 * k, tune, .28 if k % 2 == 0 else .13, .1, .4, 0 if k % 2 == 0 else -12, .7)
            if k in (2, 4):
                s.tune("hey", 8 * k, tune, .1, -.1, .6, -12)
    return s.finish(-19 if not battle else -17, 1.3, .5, 6000)


# ── Kamienny Krąg: rytuał na pięć, kamienie, kościany flet i śpiew ──────
def stones(battle):
    A = "Am Am G Am Am D G Am".split()
    B = "C G D Am C G Em Am".split()
    a = line("E5:2 D5:1 E5:2 | G5:1.5 E5:.5 D5:1 C5:2 | D5:2 B4:1 G4:2 | A4:4 r:1 | A4:1 C5:1 D5:1 E5:2 | F#5:2 E5:1 D5:2 | B4:1 D5:1 G5:1 E5:2 | E5:4 r:1")
    b = line("G5:3 E5:2 | D5:3 B4:2 | A4:1 D5:1 F#5:3 | E5:4 r:1 | G5:2 A5:1 G5:2 | D5:2 E5:1 D5:2 | B4:1 D5:1 E5:3 | A4:4 r:1")
    s = Song("kamienie", 88, 5, 32)
    for k, (harm, tune) in enumerate([(A, a), (B, b), (A, a), (B, b)]):
        for i, ch in enumerate(harm):
            at = 5 * (8 * k + i)
            root = bass(ch, 40)
            if not battle:
                if i % 2 == 0:
                    s.play("drone", at, 45, 10, .13, -.2, .5); s.play("drone", at, 52, 10, .09, .2, .5)
                s.play("oh", at, root + 12, 5, .10, 0, .6)
                s.play("low", at, root, 3, .45, 0, .3); s.play("low", at + 3, root + 7, 2, .3, 0, .3)
                for j, f in ((0, 620), (1.5, 980), (3, 620), (4, 980), (4.5, 1240)):
                    s.hit("stone", at + j, .16 if f == 620 else .1, f, .1, -.45 if f == 620 else .45, .5)
                t5 = tones(ch, 57, 4)
                for j, q in ((0, 0), (1, 2), (2, 3), (3, 1), (4, 2)):
                    s.play("marimba", at + j, t5[q], 1, .16, .35, .5)
                if k > 0:
                    s.hit("drum", at, .4, 60, .7); s.hit("drum", at + 3, .28, 60, .6)
            else:
                for j, v, f in ((0, .8, 48), (1, .35, 70), (2, .45, 58), (3, .75, 48), (3.5, .3, 70), (4, .45, 58), (4.5, .35, 70)):
                    s.hit("taiko", at + j, v, f, .8 if f < 50 else .5, (f - 58) / 40, .35)
                for j in (0, 3):
                    s.hit("stone", at + j, .35, 380, .2, 0, .5)
                for q in (root, root + 7, root + 12):
                    s.play("horn", at, q, 2.7, .12, .2, .5); s.play("horn", at + 3, q, 1.8, .1, .2, .5)
                for j in (0, 3) if i % 2 == 0 else (0, 2, 3, 4):
                    for q in tones(ch, 45, 3):
                        s.play("hey", at + j, q, .5, .10, 0, .6)
                for j in range(10):
                    s.play("shortlow", at + j / 2, root + (12 if j in (3, 7, 9) else 0), .5, .3 if j in (0, 6) else .18, -.3, .25)
        if not battle:
            s.tune("bone", 8 * k, tune, .17, .1, .75)
            if k >= 2:
                s.tune("cello", 8 * k, tune, .1, -.3, .6, -12)
        else:
            s.tune("ah", 8 * k, tune, .15, .0, .6, -12)
            s.tune("brass", 8 * k, tune, .13, .2, .5, -12)
    return s.finish(-19 if not battle else -17, 3.0, .6, 4200)


# ── Demony: frygijski puls, kowadła i przester ──────────────────────────
def demons(battle):
    A = "E E F E E Dm F E".split()
    B = "Am F Dm E Am F Dm E".split()
    a = line("E4:3 F4:1 | G#4:2 F4:1 E4:1 | A4:3 G#4:1 | E4:4 | B4:2 C5:1 B4:1 | A4:2 F4:2 | A4:1 C5:2 A4:1 | G#4:3 r:1")
    b = line("C5:2 B4:1 A4:1 | A4:3 C5:1 | D5:2 F5:1 D5:1 | E5:3 D5:1 | C5:2 E5:2 | F5:2 E5:1 C5:1 | D5:1 C5:1 A4:1 F4:1 | G#4:2 B4:2")
    s = Song("demony", 128, 4, 56)
    for k, (harm, tune) in enumerate([(A, a), (A, a), (B, b), (A, a), (B, b), (A, a), (B, b)]):
        for i, ch in enumerate(harm):
            at = 4 * (8 * k + i)
            root = bass(ch, 40)
            up = {"E": (0, 0, 1, 0, 4, 0, 1, 0), "F": (0, 0, 4, 0, 7, 0, 4, 0)}.get(ch, (0, 0, 3, 0, 7, 0, 3, 0))
            if not battle:
                for j in range(8):
                    s.play("shortlow", at + j / 2, root + up[j], .5, .3 if j % 4 == 0 else .19, -.2, .3)
                if i % 2 == 0:
                    s.play("drone", at, 40, 8, .12, 0, .5)
                s.play("oh", at, root + 12, 4, .13, .3, .7)
                if k:
                    s.play("oh", at, root + 19, 4, .09, -.3, .7)
                s.hit("drum", at, .5, 50, .8); s.hit("drum", at + 2.5, .3, 58, .5); s.hit("drum", at + 3, .3, 58, .5)
                if i % 2:
                    s.hit("anvil", at + 2, .07, 1300, .8, .5, .9)
                for j in range(4):
                    s.hit("shake", at + j + .5, .05, .05, 4200, -.4)
            else:
                for j in (0, .5, 1, 1.5, 2, 2.5, 3, 3.5):
                    s.play("growl", at + j, root + up[int(j * 2)], .38, .3 if j in (0, 1.5, 3) else .2, 0, .15)
                for j in (0, 1.5, 3):
                    s.play("growl", at + j, root + 7, .4, .16, .25, .15)
                for j, v in ((0, .95), (.75, .4), (1.5, .7), (2.5, .5), (3, .7), (3.5, .45)):
                    s.hit("taiko", at + j, v, 46 if j in (0, 1.5, 3) else 62, .6, 0, .25)
                s.hit("snare", at + 1, .22, .22); s.hit("snare", at + 3, .24, .22)
                s.hit("anvil", at + 1, .13, 1150, .5, -.4, .4); s.hit("anvil", at + 3, .15, 1150, .5, .4, .4)
                for j in range(16):
                    s.hit("shake", at + j / 4, .07 if j % 4 == 2 else .035, .04, 7800, .3)
                for q in tones(ch, 52, 3):
                    s.play("hey", at, q, .6, .12, 0, .6)
                    if i % 2:
                        s.play("hey", at + 1.5, q, .5, .09, 0, .6)
                if i % 8 == 0:
                    s.hit("cymbal", at, .2, far=.5)
        if not battle:
            s.tune("cello", 8 * k, tune, .34, .15, .55, -12 if k % 2 == 0 and k != 6 else 0)
        else:
            s.tune("brass", 8 * k, tune, .17, .1, .4, -12)
            if k in (2, 4, 6):
                s.tune("ah", 8 * k, tune, .14, -.1, .6)
    return s.finish(-19 if not battle else -17, 1.7, .5, 4200)


# ── Nieumarli: upiorny walc, klawesyn, skrzypce i organy ────────────────
def undead(battle):
    A = "Cm Cm Fm Cm Ab Fm G G".split()
    B = "Eb Bb Ab Eb Fm Cm Ab G".split()
    a = line("G4:1 C5:1 Eb5:1 | D5:2 C5:1 | F5:1 Ab5:1 G5:.5 F5:.5 | Eb5:3 | C5:1 Eb5:1 Ab5:1 | G5:1 F5:1 C5:1 | D5:1 B4:1 D5:1 | G4:2 r:1")
    b = line("G5:2 Bb5:1 | F5:2 D5:1 | Eb5:1.5 C5:.5 Ab4:1 | G4:2 Bb4:1 | C5:1 F5:1 Ab5:1 | G5:2 Eb5:1 | C5:1 Eb5:1 C5:1 | B4:2 r:1")
    s = Song("nieumarli", 108, 3, 64)
    for k, (harm, tune) in enumerate([(A, a), (A, a), (B, b), (A, a), (B, b), (A, a), (B, b), (A, a)]):
        for i, ch in enumerate(harm):
            at = 3 * (8 * k + i)
            root = bass(ch, 41)
            t4 = tones(ch, 55, 4)
            if not battle:
                s.play("low", at, root, 2, .42, -.1, .3)
                for j in (1, 2):
                    for q in t4[:3]:
                        s.play("cembalo", at + j, q, 1, .085, -.3, .35)
                if k:
                    for j, q in enumerate((0, 1, 2, 3, 2, 1)):
                        s.play("harp", at + j / 2, t4[q] + 12, .5, .1, .4, .5)
                    for q in t4[:3]:
                        s.play("uh", at, q, 3, .055, .1, .8)
                if i == 0:
                    s.play("bell", at, 48 + 12, 3, .13, 0, .8)
            else:
                for q in (root, root + 12, *t4[:3]):
                    s.play("organ", at, q, 2.6, .085, 0, .45)
                s.hit("taiko", at, .8, 50, .8); s.hit("taiko", at + 1.5, .3, 70, .4, .2); s.hit("taiko", at + 2, .45, 62, .5, -.2)
                s.hit("snare", at + 1, .14, .15); s.hit("snare", at + 2, .16, .15); s.hit("snare", at + 2.5, .09, .12)
                for j in range(6):
                    s.play("short", at + j / 2, t4[(0, 2, 3, 2, 1, 2)[j]] + 12, .5, .24 if j == 0 else .15, .35, .3)
                    s.play("shortlow", at + j / 2, root, .5, .3 if j == 0 else .17, -.3, .25)
                for j in range(3):
                    s.hit("wood", at + j + .5, .1, 1300 + 200 * j, 0, .5)
                if i % 8 == 0:
                    s.hit("cymbal", at, .15, far=.6)
                    s.play("bell", at, 48 + 12, 3, .22, 0, .6)
        if not battle:
            if k in (0, 5):
                s.tune("glass", 8 * k, tune, .17, .15, .6, 12)
            else:
                s.tune("solo", 8 * k, tune, .2, .1, .55)
            if k in (3, 6, 7):
                s.tune("glass", 8 * k, tune, .07, -.3, .6, 12)
        else:
            s.tune("ah", 8 * k, tune, .15, 0, .6, 0 if k % 2 else -12)
            s.tune("horn" if k % 2 == 0 else "strings", 8 * k, tune, .15, .2, .5, -12 if k % 2 == 0 else 0)
    return s.finish(-19 if not battle else -17, 2.7, .6, 4200)


# ── Bogoroby: marsz warsztatu, tykające młotki, piszczałki i dzwony ──────
def makers(battle):
    A = "D D G D C G A D".split()
    B = "Bm F#m G D Em Bm C A".split()
    a = line("D5:1 F#5:.5 G5:.5 A5:1 F#5:1 | D5:1 E5:.5 F#5:.5 D5:2 | B4:1 D5:.5 E5:.5 G5:1 B4:1 | A4:3 r:1 | C5:1 E5:1 G5:1.5 E5:.5 | D5:1 B4:1 G4:1 B4:1 | C#5:1 E5:1 A4:1 C#5:1 | D5:3 r:1")
    b = line("F#5:2 D5:1 B4:1 | C#5:2 A4:1 F#4:1 | B4:1 D5:1 G5:2 | F#5:3 E5:1 | G5:1 E5:1 B4:2 | D5:1 F#5:1 B4:2 | C5:1 E5:1 G5:1 E5:1 | C#5:2 E5:2")
    s = Song("bogoroby", 114, 4, 48, .06)
    for k, (harm, tune) in enumerate([(A, a), (A, a), (B, b), (A, a), (B, b), (A, a)]):
        for i, ch in enumerate(harm):
            at = 4 * (8 * k + i)
            root = bass(ch, 38)
            t4 = tones(ch, 57, 4)
            if not battle:
                # Bas i akord na przemian, jak miech i tłok.
                for j in (0, 2):
                    s.play("low", at + j, root + (7 if j else 0), 1, .42, -.1, .25)
                    s.hit("wood", at + j, .12, 420, 0, -.35, .4)
                    for q in t4[:3]:
                        s.play("pizz", at + j + 1, q, .5, .15, .25, .35)
                    s.hit("wood", at + j + 1, .09, 760, 0, .35, .4)
                for j in (.5, 1.5, 2.5, 3.5):
                    s.hit("wood", at + j, .035, 1700, 0, .5, .5)
                if i % 2:
                    s.hit("anvil", at + 3, .05, 1900, .5, .45, .7); s.hit("anvil", at + 3.5, .03, 2300, .4, -.45, .7)
                if k:
                    for q in t4[:2]:
                        s.play("reed", at, q, 3.6, .035, -.3, .6)
                if i in (0, 4):
                    s.play("bell", at, 62, 4, .1, .1, .8)
            else:
                for j, v, f in ((0, .85, 50), (1.5, .35, 66), (2, .65, 50), (3, .4, 66), (3.5, .3, 72)):
                    s.hit("taiko", at + j, v, f, .7 if f == 50 else .45, 0, .25)
                s.hit("snare", at + 1, .18, .18); s.hit("snare", at + 3, .2, .18)
                for j, f in ((0, 1300), (1, 1750), (2, 1300), (2.5, 2100), (3, 1750)):
                    s.hit("anvil", at + j, .09, f, .4, -.4 if f == 1300 else .4, .35)
                for j in range(8):
                    s.play("shortlow", at + j / 2, root + (0, 0, 7, 0, 12, 0, 7, 0)[j], .5, .3 if j % 4 == 0 else .18, -.25, .2)
                    s.play("short", at + j / 2, t4[(0, 1, 2, 1, 3, 2, 1, 2)[j]] + 12, .5, .12, .35, .3)
                for q in t4[:3]:
                    s.play("stab", at + 1, q, .4, .07, .15, .4); s.play("stab", at + 3, q, .4, .07, .15, .4)
                if i % 4 == 0:
                    s.play("bell", at, 50, 4, .2, 0, .6)
                if i == 0:
                    s.hit("cymbal", at, .16, far=.6)
        if not battle:
            s.tune("reed" if k % 2 == 0 else "glass", 8 * k, tune, .13 if k % 2 == 0 else .19, .1, .5)
            if k in (3, 5):
                s.tune("marimba", 8 * k, tune, .13, -.25, .4, -12)
        else:
            s.tune("horn" if k % 2 == 0 else "brass", 8 * k, tune, .16, .1, .45, -12)
            if k >= 2:
                s.tune("ah", 8 * k, tune, .1, -.1, .6, -12)
            s.tune("glass", 8 * k, tune, .08, .3, .5, 12)
    return s.finish(-19 if not battle else -17, 1.9, .5, 5000)


# ── Rój: nierówny krok na siedem, kościane pukanie i pomruk ─────────────
def swarm(battle):
    A = "Em Em F Em Am F Em Em".split()
    B = "Am Bb F Em Am Bb F Em".split()
    a = line("E4:1 F4:.5 G4:1 F4:1 | E4:1.5 B3:2 | F4:1 A4:.5 C5:1 A4:1 | G4:1.5 E4:2 | A4:1 B4:.5 C5:1 B4:1 | A4:1.5 F4:2 | G4:1 F4:.5 E4:1 D4:1 | E4:2.5 r:1")
    b = line("C5:1.5 A4:1 E4:1 | D5:1 C5:.5 Bb4:2 | A4:1 C5:.5 F5:2 | E5:2.5 r:1 | C5:1 B4:.5 A4:1 E4:1 | Bb4:1.5 D5:1 F5:1 | E5:1 C5:.5 A4:1 F4:1 | E4:2.5 r:1")
    s = Song("roj", 122, 3.5, 48)
    for k, (harm, tune) in enumerate([(A, a), (A, a), (B, b), (A, a), (B, b), (A, a)]):
        for i, ch in enumerate(harm):
            at = 3.5 * (8 * k + i)
            root = bass(ch, 40)
            t4 = tones(ch, 52, 4)
            if not battle:
                s.play("low", at, root, 1.5, .4, 0, .25); s.play("low", at + 2.5, root, 1, .26, 0, .25)
                for j, q in enumerate((0, 1, 2, 3, 1, 2, 3)):
                    s.play("marimba", at + j / 2, t4[q], .5, .17 if j in (0, 3, 5) else .1, -.3 if j % 2 else .3, .35)
                for j in (0, 1.5, 2.5):
                    s.hit("wood", at + j, .1, 520 + 160 * j, 0, .4)
                for j in range(7):
                    s.hit("shake", at + j / 2, .03, .03, 7500, -.5 if j % 2 else .5)
                if i % 4 == 0:
                    s.play("growl", at, root - 0, 3.2, .06, 0, .5)
            else:
                for j, v, f in ((0, .85, 52), (1.5, .6, 60), (2.5, .6, 60), (3, .3, 76)):
                    s.hit("taiko", at + j, v, f, .5, 0, .2)
                for j in range(7):
                    hard = j in (0, 3, 5)
                    s.play("growl", at + j / 2, root, .4, .2 if hard else .1, 0, .15)
                    s.play("short", at + j / 2, t4[(0, 2, 1, 3, 2, 1, 2)[j]] + 12, .5, .16 if hard else .09, .35, .3)
                    s.hit("wood", at + j / 2, .09, 900 if hard else 1500, 0, -.4 if j % 2 else .4)
                s.hit("snare", at + 1.5, .16, .16); s.hit("snare", at + 2.5, .13, .14)
                if i % 4 == 0:
                    s.hit("cymbal", at, .13, far=.6)
        s.tune("bone" if not battle else "horn", 8 * k, tune, .16 if not battle else .17, .1, .5, 12 if not battle else 0)
        if battle or k > 2:
            s.tune("kalimba" if not battle else "strings", 8 * k, tune, .12 if not battle else .11, -.25, .4, 12)
    return s.finish(-19 if not battle else -17, 1.5, .5, 4200)


# ── Sieć: zimny puls maszyn, szklane sygnały i kroki tłoków ─────────────
def net(battle):
    A = "Cm Cm Ab Bb Cm Gm Ab Bb".split()
    B = "Fm Cm Db Ab Fm Cm Db Bb".split()
    a = line("G4:3 Eb4:1 | C5:2 G4:2 | Ab4:3 C5:1 | D5:4 | Eb5:3 D5:1 | Bb4:2 G4:2 | Ab4:1 Bb4:1 C5:2 | Bb4:3 r:1")
    b = line("F5:2 C5:2 | Eb5:3 G4:1 | F5:1 Db5:1 Ab4:2 | C5:4 | Ab5:2 F5:2 | G5:2 Eb5:2 | F5:1 Eb5:1 Db5:2 | D5:3 r:1")
    s = Song("siec", 116, 4, 48)
    for k, (harm, tune) in enumerate([(A, a), (A, a), (B, b), (A, a), (B, b), (A, a)]):
        for i, ch in enumerate(harm):
            at = 4 * (8 * k + i)
            root = bass(ch, 36)
            t4 = tones(ch, 60, 4)
            for j in range(8):
                s.play("glass", at + j / 2, t4[(0, 2, 1, 3, 0, 2, 3, 1)[j]] + 12, .5, .075 if j % 4 else .11, .6 if j % 2 else -.6, .45)
            if not battle:
                for j in (0, 1.5, 2.5):
                    s.play("low", at + j, root + 12, 1, .32 if j == 0 else .2, 0, .2)
                s.hit("anvil", at + 1, .035, 2600, .1, .4, .5); s.hit("anvil", at + 3, .035, 2100, .1, -.4, .5)
                for q in t4[:3]:
                    s.play("organ", at, q, 3.8, .028, .1, .7)
            else:
                for j in range(4):
                    s.hit("taiko", at + j, .75 if j % 2 == 0 else .4, 48 if j % 2 == 0 else 58, .4, 0, .15)
                for j in range(8):
                    s.play("growl", at + j / 2, root + (12 if j in (3, 6) else 0), .4, .2 if j % 2 == 0 else .13, 0, .15)
                s.hit("anvil", at + 1, .12, 1200, .25, .3, .4); s.hit("anvil", at + 3, .12, 950, .25, -.3, .4)
                s.hit("snare", at + 1, .16, .14); s.hit("snare", at + 3, .16, .14)
                for q in t4[:3]:
                    s.play("stab", at, q - 12, .7, .08, .1, .4)
                if i % 4 == 0:
                    s.hit("cymbal", at, .13, far=.6)
        s.tune("pad" if not battle else "brass", 8 * k, tune, .19 if not battle else .15, 0, .6, 0 if not battle else -12)
        if battle or k > 1:
            s.tune("reed" if not battle else "strings", 8 * k, tune, .05 if not battle else .13, .3, .5, 0)
    return s.finish(-19 if not battle else -17, 2., .55, 4600)


# ── Łowcy Głów: tropienie na trzy, kościany flet i bębny z puszczy ──────
def hunters(battle):
    A = "Bm Bm A Bm G A F#m Bm".split()
    B = "D A Em Bm G D F#m F#m".split()
    a = line("F#5:1 E5:.5 D5:1 B4:.5 | D5:1.5 B4:1.5 | C#5:1 E5:.5 A5:1 E5:.5 | D5:3 | B4:1 D5:.5 G5:1 F#5:.5 | E5:1.5 C#5:1.5 | A4:1 C#5:.5 F#5:1 E5:.5 | D5:2 r:1")
    b = line("F#5:1.5 A5:1.5 | E5:2 C#5:1 | G5:1 F#5:.5 E5:1.5 | D5:1.5 B4:1.5 | B5:1 A5:.5 G5:1.5 | F#5:1 E5:.5 D5:1.5 | C#5:1 D5:.5 E5:1 F#5:.5 | C#5:2 r:1")
    s = Song("lowcy", 126, 3, 64)
    for k, (harm, tune) in enumerate([(A, a), (A, a), (B, b), (A, a), (B, b), (B, b), (A, a), (A, a)]):
        for i, ch in enumerate(harm):
            at = 3 * (8 * k + i)
            root = bass(ch, 38)
            t4 = tones(ch, 57, 4)
            if not battle:
                s.hit("drum", at, .4, 64, .5); s.hit("drum", at + 1.5, .22, 82, .3, .3); s.hit("drum", at + 2.5, .16, 82, .3, -.3)
                s.play("low", at, root, 2.5, .36, 0, .3)
                for j, q in enumerate((0, 2, 1, 3, 2, 1)):
                    s.play("lute", at + j / 2, t4[q], .5, .17 if j % 3 == 0 else .11, -.35, .4)
                if i % 2:
                    s.hit("wood", at + 1, .08, 1200, 0, .5, .6); s.hit("wood", at + 1.25, .06, 1450, 0, .5, .6)
                if k and i % 4 == 0:
                    s.play("drone", at, root + 12, 12, .06, 0, .6)
            else:
                for j, v, f in ((0, .9, 50), (.5, .3, 74), (1, .35, 74), (1.5, .7, 56), (2, .3, 74), (2.5, .45, 66)):
                    s.hit("taiko", at + j, v, f, .5, .2 if f == 74 else 0, .25)
                for j in range(6):
                    s.play("shortlow", at + j / 2, root + (12 if j == 4 else 0), .5, .3 if j % 3 == 0 else .16, -.2, .2)
                    s.play("short", at + j / 2, t4[(0, 1, 2, 3, 2, 1)[j]] + 12, .5, .15 if j % 3 == 0 else .1, .35, .3)
                if i % 4 == 3:
                    s.play("hey", at + 1.5, root + 24, .5, .1, 0, .5)
                if i % 8 == 0:
                    s.hit("cymbal", at, .15, far=.6)
        s.tune("bone" if not battle else "horn", 8 * k, tune, .19 if not battle else .16, .1, .55, 0 if not battle else -12)
        if k in (3, 5, 7) or battle:
            s.tune("solo" if not battle else "strings", 8 * k, tune, .1, -.3, .5, 0)
    return s.finish(-19 if not battle else -17, 2.2, .55, 4400)


# ── Bezcieleśni: rozjechane akordy, chór bez słów i serce ───────────────
def bodiless(battle):
    A = "Em Bb Em C F#m C Bb Bb".split()
    B = "Cm F#m Cm Ab Em Bb F#m B".split()
    a = line("B4:3 Bb4:1 | F4:4 | G4:2 B4:2 | C5:3 E5:1 | C#5:2 A4:2 | G4:4 | F4:2 D5:2 | Bb4:4")
    b = line("Eb5:3 D5:1 | C#5:4 | G4:2 C5:2 | Eb5:3 C5:1 | B4:2 E5:2 | D5:2 F5:2 | F#5:2 C#5:2 | D#5:4")
    s = Song("bezcielesni", 84, 4, 32)
    for k, (harm, tune) in enumerate([(A, a), (B, b), (A, a), (B, b)]):
        for i, ch in enumerate(harm):
            at = 4 * (8 * k + i)
            root = bass(ch, 36)
            t4 = tones(ch, 55, 4)
            if not battle:
                s.hit("drum", at, .42, 44, .7); s.hit("drum", at + .5, .24, 44, .6)
                s.play("drone", at, root, 4, .16, 0, .6)
                for n, q in enumerate(t4[:3]):
                    s.play("uh", at + .1 * n, q, 4, .085, (-.5, 0, .5)[n], .85)
                for j, q in ((1.5, 3), (2.25, 1), (3.5, 2)):
                    s.play("glass", at + j, t4[q] + 12, 1, .1, .6 if j > 2 else -.6, .8)
                if i % 4 == 2:
                    s.play("bell", at + 2, root + 24, 4, .08, .3, .9)
            else:
                for j, v, f in ((0, .9, 42), (.5, .5, 42), (2, .7, 48), (2.75, .35, 60), (3.5, .45, 54)):
                    s.hit("taiko", at + j, v, f, .7, 0, .3)
                for j in range(8):
                    s.play("shortlow", at + j / 2, root + (0, 0, 6, 0, 0, 7, 0, 6)[j], .5, .3 if j % 4 == 0 else .18, 0, .25)
                    s.play("short", at + j / 2, t4[(0, 2, 1, 3, 1, 2, 0, 3)[j]] + 12, .5, .13, -.4 if j % 2 else .4, .4)
                for q in t4[:3]:
                    s.play("oh", at, q, 4, .08, 0, .6); s.play("organ", at, q - 12, 3.8, .045, 0, .5)
                s.hit("snare", at + 2, .14, .2)
                if i % 4 == 0:
                    s.hit("cymbal", at, .14, far=.7)
        s.tune("ah" if battle else "solo", 8 * k, tune, .17 if battle else .13, .1, .7, 0)
        if battle:
            s.tune("horn", 8 * k, tune, .13, -.2, .5, -12)
        elif k > 1:
            s.tune("bone", 8 * k, tune, .08, -.3, .8, 12)
    return s.finish(-19 if not battle else -17, 3.6, .7, 3600)


# ── Paladyni Świtu: hymn o wschodzie, organy, chór i dzwony ─────────────
def paladins(battle):
    A = "G D Em C G C D D".split()
    B = "Em Bm C G Am Em C D".split()
    a = line("D5:2 B4:1 D5:1 | A4:3 D5:1 | G5:2 F#5:1 E5:1 | E5:3 D5:1 | D5:1 G5:1 B5:2 | A5:2 G5:1 E5:1 | F#5:2 G5:1 E5:1 | D5:4")
    b = line("G5:2 E5:1 B4:1 | F#5:3 D5:1 | E5:1 G5:1 C5:2 | B4:4 | C5:1 E5:1 A5:2 | G5:2 F#5:1 E5:1 | E5:1 D5:1 C5:1 E5:1 | F#5:4")
    s = Song("paladyni", 92, 4, 32)
    for k, (harm, tune) in enumerate([(A, a), (B, b), (A, a), (A, a)]):
        for i, ch in enumerate(harm):
            at = 4 * (8 * k + i)
            root = bass(ch, 38)
            t4 = tones(ch, 55, 4)
            if not battle:
                for q in t4[:3]:
                    s.play("organ", at, q, 3.9, .05, 0, .65)
                s.play("low", at, root, 4, .36, 0, .3); s.play("low", at + 2, root + 7, 2, .2, 0, .3)
                for j, q in enumerate((0, 1, 2, 3, 2, 3, 2, 1)):
                    s.play("harp", at + j / 2, t4[q] + 12, .5, .12, .4, .5)
                if i % 4 == 0:
                    s.play("bell", at, root + 24, 4, .12, -.2, .8)
                if k in (1, 3):
                    for q in t4[:3]:
                        s.play("oh", at, q, 4, .05, .1, .8)
            else:
                for j, v, f in ((0, .85, 52), (1, .35, 66), (2, .7, 52), (3, .4, 66), (3.5, .3, 72)):
                    s.hit("taiko", at + j, v, f, .7, 0, .3)
                for j, v in ((0, .2), (1, .14), (1.5, .1), (2, .2), (3, .16), (3.25, .08), (3.5, .12), (3.75, .1)):
                    s.hit("snare", at + j, v, .15)
                for j in range(8):
                    s.play("shortlow", at + j / 2, root, .5, .28 if j % 4 == 0 else .16, -.2, .25)
                    s.play("short", at + j / 2, t4[(0, 1, 2, 3, 0, 1, 2, 3)[j]] + 12, .5, .13, .35, .35)
                for q in t4[:3]:
                    s.play("ah", at, q, 3.9, .075, 0, .6)
                if i % 4 == 0:
                    s.play("bell", at, root + 24, 4, .2, 0, .6); s.hit("cymbal", at, .15, far=.6)
        if battle:
            s.tune("brass", 8 * k, tune, .17, .1, .45, -12); s.tune("horn", 8 * k, tune, .13, -.2, .5, -12)
            s.tune("strings", 8 * k, tune, .1, .3, .5, 0)
        else:
            s.tune("ah" if k % 2 == 0 else "horn", 8 * k, tune, .15, 0, .65, 0 if k % 2 == 0 else -12)
            if k > 1:
                s.tune("glass", 8 * k, tune, .1, .3, .6, 12)
    return s.finish(-19 if not battle else -17, 3., .6, 5200)


# ── Księżycowe Elfy: nokturn na harfę, flet i szkło ──────────────────────
def moon(battle):
    A = "E B C#m A E G#m A B".split()
    B = "C#m G#m A E F#m C#m A B".split()
    a = line("B4:1 E5:.5 G#5:1.5 | F#5:2 D#5:1 | E5:1 G#5:.5 B5:1.5 | A5:2 E5:1 | G#5:1 F#5:.5 E5:1.5 | D#5:2 B4:1 | C#5:1 E5:.5 A5:1.5 | F#5:3")
    b = line("G#5:1.5 E5:1.5 | D#5:1 F#5:.5 B5:1.5 | C#6:1.5 A5:1.5 | B5:2 G#5:1 | A5:1 F#5:.5 C#5:1.5 | E5:1.5 G#5:1.5 | A5:1 G#5:.5 E5:1.5 | F#5:2 D#5:1")
    s = Song("ksiezyc", 88, 3, 48)
    for k, (harm, tune) in enumerate([(A, a), (A, a), (B, b), (A, a), (B, b), (A, a)]):
        for i, ch in enumerate(harm):
            at = 3 * (8 * k + i)
            root = bass(ch, 40)
            t4 = tones(ch, 56, 5)
            for j, q in enumerate((0, 2, 3, 4, 3, 2)):
                s.play("harp", at + j / 2, t4[q], .5, (.17 if j == 0 else .12) * (1 if not battle else .8), -.35, .5)
            if not battle:
                s.play("low", at, root, 3, .32, 0, .35)
                for q in t4[1:4]:
                    s.play("pad", at, q, 3, .045, .2, .7)
                if i % 2:
                    s.play("glass", at + 2, t4[4] + 12, 1, .08, .6, .8)
            else:
                for j, v, f in ((0, .75, 54), (1.5, .45, 62), (2, .3, 74), (2.5, .35, 70)):
                    s.hit("taiko", at + j, v, f, .5, 0, .3)
                for j in range(6):
                    s.play("shortlow", at + j / 2, root, .5, .27 if j % 3 == 0 else .15, -.2, .25)
                    s.play("short", at + j / 2, t4[(1, 2, 3, 4, 3, 2)[j]] + 12, .5, .15 if j % 3 == 0 else .1, .35, .35)
                s.hit("snare", at + 1, .1, .13); s.hit("snare", at + 2.5, .12, .13)
                for q in t4[:3]:
                    s.play("oh", at, q, 3, .06, 0, .6)
                if i % 8 == 0:
                    s.hit("cymbal", at, .14, far=.7)
        if not battle:
            s.tune("flute" if k % 2 == 0 else "glass", 8 * k, tune, .16 if k % 2 == 0 else .2, .1, .6)
            if k in (3, 4):
                s.tune("uh", 8 * k, tune, .08, -.2, .8)
        else:
            s.tune("strings", 8 * k, tune, .15, .1, .5); s.tune("horn", 8 * k, tune, .12, -.2, .5, -12)
            s.tune("glass", 8 * k, tune, .1, .3, .55, 12)
    return s.finish(-19 if not battle else -17, 3.2, .65, 5200)


SONGS = {"ludzie": humans, "grzyby": fungi, "kamienie": stones, "demony": demons, "nieumarli": undead, "bogoroby": makers,
         "roj": swarm, "siec": net, "lowcy": hunters, "bezcielesni": bodiless, "paladyni": paladins, "ksiezyc": moon}


def render(job):
    out, name, battle = job
    start = time.time()
    x = SONGS[name](battle)
    file = Path(out) / f"muzyka-{name}-{'walka' if battle else 'spokoj'}.ogg"
    save(file, x, 5)
    edge = np.abs(np.diff(np.concatenate([x[-3:], x[:3]]), axis=0)).max() / np.abs(np.diff(x, axis=0)).max()
    return f"{file.name:32s} {len(x) / SR:6.2f} s  LUFS {loudness(x):6.1f}  szczyt {np.abs(x).max():.2f}  szew {edge:.2f}  {file.stat().st_size / 1e6:.1f} MB  liczone {time.time() - start:.0f} s"


if __name__ == "__main__":
    out = Path(sys.argv[1])
    out.mkdir(parents=True, exist_ok=True)
    jobs = [(str(out), n, b) for n in (sys.argv[2:] or SONGS) for b in (False, True)]
    with Pool(5) as p:
        for l in p.imap_unordered(render, jobs):
            print(l, flush=True)
