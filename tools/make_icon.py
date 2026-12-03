"""Crop the team's original rocket poster into a square submission icon."""
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

repo = Path(__file__).resolve().parents[1]
source = repo / "Space Run" / "Assets" / "Resources" / "SpaceProgramBackdrop.png"
output = repo / "submission" / "SpaceRunIcon.png"
output.parent.mkdir(exist_ok=True)

with Image.open(source) as backdrop:
    icon = backdrop.convert("RGB").crop((925, 130, 1455, 660)).resize((512, 512))

draw = ImageDraw.Draw(icon)
draw.rectangle((0, 400, 512, 512), fill=(139, 39, 35))
font = ImageFont.truetype(r"C:\Windows\Fonts\impact.ttf", 62)
draw.text((28, 413), "SPACE RUN", font=font, fill=(245, 232, 205))
icon.save(output, optimize=True)
print(output)
