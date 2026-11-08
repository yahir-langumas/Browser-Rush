from pathlib import Path

from django.http import FileResponse, Http404
from django.shortcuts import render

# Unity WebGL build files (extracted from Build.zip).
BUILD_DIR = (Path(__file__).resolve().parent / "static" / "game" / "Build").resolve()

CONTENT_TYPES = {
    ".js": "application/javascript",
    ".wasm": "application/wasm",
    ".data": "application/octet-stream",
}


def home(request):
    return render(request, 'game/home.html')


def unity_build(request, filename):
    """Serve Unity build files, adding the headers Unity needs for Brotli (.br) files."""
    path = (BUILD_DIR / filename).resolve()
    if path.parent != BUILD_DIR or not path.is_file():
        raise Http404("Build file not found")

    response = FileResponse(open(path, "rb"))
    name = path.name
    if name.endswith(".br"):
        response.headers["Content-Encoding"] = "br"
        name = name[:-3]
    response.headers["Content-Type"] = CONTENT_TYPES.get(
        Path(name).suffix, "application/octet-stream"
    )
    return response
