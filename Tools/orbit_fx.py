"""Original one-shot electronic arcade effects. Run from the project root."""
from pathlib import Path
from math import sin, tau
import array, random, wave

root = Path('Assets/_Game/Audio/Orbit')
root.mkdir(parents=True, exist_ok=True)
random.seed(6)
for title, duration, start, end, noise in [
        ('Pulse', .085, 1050, 280, .04), ('Spark', .14, 190, 1250, .19),
        ('Hull', .29, 245, 65, .52), ('Record', .55, 280, 1220, .12),
        ('Power', .18, 106, 720, .08)]:
    samples = array.array('h')
    phase = 0
    for i in range(int(duration * 22050)):
        t = i / (duration * 22050)
        phase += tau * (start + (end - start) * t) / 22050
        value = sin(phase) + .24 * sin(3 * phase) + random.uniform(-noise, noise)
        samples.append(int(11300 * round(value * 8) / 8 * min(1, t * 36) * (1-t)**1.4))
    with wave.open(str(root / (title+'.wav')), 'wb') as audio:
        audio.setparams((1, 2, 22050, 0, 'NONE', 'NONE'))
        audio.writeframes(samples.tobytes())
