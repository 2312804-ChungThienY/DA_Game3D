"""Original game cues using tuned bronze-like partials and short room reflections."""
from array import array
from math import cos, exp, pi, sin, tau
from pathlib import Path
import wave

ROOT = Path(__file__).resolve().parents[2]
OUTPUT = ROOT / "Assets/_Project/Audio/Journey"
RATE = 44100


def note_frequency(midi):
    return 440 * 2 ** ((midi - 69) / 12)


def write_cue(name, notes, length, decay, peak):
    samples = array("f", [0]) * int(RATE * length)
    for onset, midi, strength in notes:
        start = int(onset * RATE)
        fundamental = note_frequency(midi)
        partials = ((1, 1, 1), (2.0, .34, 1.5), (2.76, .18, 3.8), (4.07, .08, 7))
        for frame in range(len(samples) - start):
            t = frame / RATE
            attack = min(t / .015, 1)
            value = sum(
                gain * sin(tau * fundamental * multiple * t) * exp(-t * decay * damp)
                for multiple, gain, damp in partials
            )
            samples[start + frame] += attack * value * strength
    dry = samples[:]
    for delay, gain in ((.053, .14), (.087, .095), (.137, .058)):
        frames = round(delay * RATE)
        for i in range(frames, len(samples)):
            samples[i] += dry[i - frames] * gain
    tail = round(.09 * RATE)
    for i in range(tail):
        samples[len(samples) - tail + i] *= .5 + .5 * cos(pi * i / (tail - 1))
    scale = peak * 32767 / max(abs(value) for value in samples)
    pcm = array("h", (int(round(value * scale)) for value in samples))
    with wave.open(str(OUTPUT / (name + ".wav")), "wb") as result:
        result.setparams((1, 2, RATE, len(pcm), "NONE", "not compressed"))
        result.writeframes(pcm.tobytes())


OUTPUT.mkdir(parents=True, exist_ok=True)
write_cue("Lotus_Focus", [(0,69,1),(.04,74,.32)], .60, 8, .38)
write_cue("Lotus_Empty", [(0,69,1),(.10,62,.72)], .62, 9, .42)
write_cue("Ritual_Wrong", [(0,50,1),(.12,48,.67)], .66, 8, .61)
write_cue("Ritual_Right", [(0,69,.78),(.105,74,1)], .85, 7, .64)
write_cue("Checkpoint_Chime", [(0,62,.82),(.12,69,1),(.24,74,.83)], 1.08, 5.8, .60)
write_cue("Herbal_Heal", [(0,65,.6),(.11,69,1),(.24,77,.82)], 1.11, 5.7, .58)
write_cue("Ability_Awaken", [(0,55,1),(.17,62,.81),(.35,69,1),(.58,74,.86)], 1.84, 4.2, .65)
write_cue("Restore_KimQuy", [(0,38,1),(.21,50,.86),(.39,55,.66),(.58,62,1),(.83,69,.67)],
          2.35, 3.1, .73)
write_cue("Restore_ChimLac", [(0,50,.78),(.15,57,.75),(.30,62,1),(.57,69,.86),(.84,77,.79)],
          2.40, 3.2, .69)
write_cue("Victory", [(0,43,.84),(.14,50,1),(.29,57,.87),(.48,62,.79)], 1.65, 4, .70)
write_cue("Defeat", [(0,45,.92),(.22,41,.83),(.45,38,1)], 1.76, 3.5, .66)

with wave.open(str(OUTPUT.parent / "C2/Wind_Through_Well.wav"), "rb") as source:
    channels, width, rate, frames, _, _ = source.getparams()
    assert width == 2 and channels in (1, 2)
    source.setpos(min(round(rate * 1.4), frames - 1))
    raw = array("h", source.readframes(round(rate * 1.7)))
gust = array("f")
for i in range(0, len(raw), channels):
    t = i / channels / rate
    envelope = min(1, t / .16) * max(0, 1 - (t / 1.7) ** 4)
    gust.append(sum(raw[i:i + channels]) / channels * envelope)
scale = .7 * 32767 / max(abs(value) for value in gust)
pcm = array("h", (int(round(value * scale)) for value in gust))
with wave.open(str(OUTPUT / "Wind_Gust.wav"), "wb") as result:
    result.setparams((1, 2, rate, len(pcm), "NONE", "not compressed"))
    result.writeframes(pcm.tobytes())
