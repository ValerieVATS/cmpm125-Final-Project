"""Create original two-tone sounds for Space Run; no external sound samples used."""
from pathlib import Path
import math
import struct
import wave

assets = Path(__file__).resolve().parents[1] / "Space Run" / "Assets" / "Resources"
assets.mkdir(parents=True, exist_ok=True)


def chime(name: str, tones: tuple[float, float]) -> None:
    rate = 44100
    length = 0.42
    with wave.open(str(assets / f"{name}.wav"), "wb") as output:
        output.setnchannels(1)
        output.setsampwidth(2)
        output.setframerate(rate)
        samples = bytearray()
        for index in range(int(rate * length)):
            t = index / rate
            attack = min(1.0, t * 80)
            decay = math.exp(-8 * t)
            signal = math.sin(2 * math.pi * tones[0] * t)
            signal += 0.5 * math.sin(2 * math.pi * tones[1] * t)
            samples.extend(struct.pack("<h", int(14000 * attack * decay * signal)))
        output.writeframes(samples)


chime("StarChime", (660, 990))
chime("CheckpointChime", (523.25, 783.99))
