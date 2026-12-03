"""Package Unity's WebGL output with index.html at the zip root for Itch.io."""
from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED

builds = Path(__file__).resolve().parents[1] / "Space Run" / "Builds"
webgl = builds / "WebGL"
if not (webgl / "index.html").is_file() or not (webgl / "Build").is_dir():
    raise SystemExit("Builds/WebGL is incomplete; run the Unity WebGL build first.")

archive = builds / "SpaceRun-WebGL.zip"
with ZipFile(archive, "w", compression=ZIP_DEFLATED, compresslevel=6) as package:
    for file in webgl.rglob("*"):
        if file.is_file():
            package.write(file, file.relative_to(webgl).as_posix())
print(f"Browser upload: {archive} ({archive.stat().st_size / 1024 / 1024:.1f} MB)")
