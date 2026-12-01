import json
from pathlib import Path

from django.core.cache import cache
from django.db.models import Max
from django.http import FileResponse, Http404, JsonResponse
from django.shortcuts import render
from django.views.decorators.http import require_GET, require_POST

from .models import Score

# Highest score we accept. The game gives 10 points per second survived,
# so this is over 27 hours of play; anything above it is not a real run. (Unless you are crazy)
MAX_SCORE = 1_000_000
LEADERBOARD_SIZE = 10
LEADERBOARD_CACHE_KEY = "leaderboard"
LEADERBOARD_CACHE_SECONDS = 60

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


def _login_required_json():
    """API views answer 401 JSON instead of redirecting to the login page."""
    return JsonResponse({"error": "Login required"}, status=401)


@require_POST
def submit_score(request):
    """Save a finished run for the logged-in user. Body: {"score": <int>}."""
    if not request.user.is_authenticated:
        return _login_required_json()

    try:
        score = json.loads(request.body)["score"]
    except (ValueError, KeyError, TypeError):
        return JsonResponse({"error": "Body must be JSON like {\"score\": 120}"}, status=400)

    if not isinstance(score, int) or isinstance(score, bool) or not 0 <= score <= MAX_SCORE:
        return JsonResponse({"error": f"Score must be a whole number from 0 to {MAX_SCORE}"}, status=400)

    Score.objects.create(user=request.user, score=score)
    return JsonResponse({"ok": True, "score": score}, status=201)


def _top_scores():
    """Each player's best score, highest first. Uses display names, never login usernames."""
    rows = (
        Score.objects.values("user_id", "user__profile__display_name")
        .annotate(best=Max("score"))
        .order_by("-best", "user_id")[:LEADERBOARD_SIZE]
    )
    return [
        {
            "user_id": r["user_id"],
            # Accounts made before display names existed have no profile yet.
            "name": r["user__profile__display_name"] or f"Player {r['user_id']}",
            "score": r["best"],
        }
        for r in rows
    ]


@require_GET
def leaderboard(request):
    """Top players for logged-in users. Recomputed at most once a minute."""
    if not request.user.is_authenticated:
        return _login_required_json()

    entries = cache.get_or_set(LEADERBOARD_CACHE_KEY, _top_scores, LEADERBOARD_CACHE_SECONDS)
    return JsonResponse({"leaderboard": [
        {"name": e["name"], "score": e["score"], "you": e["user_id"] == request.user.id}
        for e in entries
    ]})
