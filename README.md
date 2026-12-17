# Browser Rush

[Try live site here](https://browserrush.0fq2cg9mvkzy8.us-east-2.cs.amazonlightsail.com/)

Browser Rush is a 2D platformer you play in your web browser. We are Team 27, and we built it for our CS 222 project.

![The player jumping between platforms and collecting a coin](docs/images/gameplay.gif)

## Introduction

We wanted to make a game that anyone could open and start playing without downloading anything. You jump across randomly placed platforms while the level keeps moving, and your score goes up the longer you survive. If you fall, the run is over.

You can play without an account. If you sign in, your score is saved when you die, and you can see the leaderboard with the top 10 players. It only counts each player's best run. Players pick a display name when they register, so nobody's login username is shown.

**Controls:** A/D or the left and right arrow keys to move, Space to jump. Press Space again in the air to double jump.

## Technical Architecture

```mermaid
flowchart LR
    subgraph Browser["Player's web browser"]
        Frontend["Website frontend<br/>HTML, CSS, JavaScript"]
        Game["Unity game<br/>C#, WebGL"]
    end
    subgraph Server["Server"]
        Django["Django backend<br/>Python"]
        DB[("PostgreSQL")]
    end
    Frontend -->|loads game| Game
    Game -->|unity:score event| Frontend
    Frontend -->|POST /api/scores/| Django
    Django -->|GET /api/leaderboard/| Frontend
    Django <-->|Django ORM| DB
```

| Part | Built with | What it does |
|---|---|---|
| Website frontend | HTML, CSS, JavaScript, Django templates | Home page, login, registration, How to Play, and the leaderboard. Also loads the game. |
| Unity game | Unity 6, C#, WebGL | Movement, platforms, scoring, and game over. |
| Django backend | Python, Django | Accounts, checking and saving scores, the leaderboard API, and serving the game files. |
| Database | PostgreSQL | Stores users, display names, and every saved run. |

How a score gets saved:

1. When the player dies, the game calls `ScoreBridge.jslib`, which sends a `unity:score` event to the page.
2. The page sends the score to `/api/scores/` along with a CSRF token.
3. Django checks that the player is signed in and the score is valid, then saves it to PostgreSQL.
4. The page asks `/api/leaderboard/` for new scores every 60 seconds.

The live site runs in a Docker container on AWS Lightsail with a separate PostgreSQL database. GitHub Actions runs our tests on every pull request and every push to `main`.

### Where things are

- `Assets/`: Unity scenes, scripts, and prefabs
- `website/browser_rush/`: home page, score API, leaderboard, and the WebGL build
- `website/account/`: registration and display names
- `website/config/`: Django settings and URLs

## Installation

You need [Git](https://git-scm.com/downloads), [Python 3.12 or newer](https://www.python.org/downloads/), and [Docker Desktop](https://www.docker.com/products/docker-desktop/). You don't need Unity to run the site because the game build is already in the repo.

1. Open Docker Desktop and leave it running.

2. Clone the repo and go to the website folder.

   ```
   git clone https://github.com/yahir-langumas/Browser-Rush.git
   cd Browser-Rush/website
   ```

3. Create a virtual environment and activate it.

   Windows (PowerShell):

   ```powershell
   python -m venv venv
   venv\Scripts\Activate.ps1
   ```

   If PowerShell blocks the script, run `Set-ExecutionPolicy -Scope Process Bypass` and try again.

   Mac or Linux:

   ```bash
   python3 -m venv venv
   source venv/bin/activate
   ```

4. Install the packages.

   ```
   pip install -r requirements.txt
   ```

5. Start the database. The default settings already match it, so you don't need a `.env` file to run the site locally.

   ```
   docker compose up -d
   ```

6. Create the tables and start the site. If `migrate` can't connect, give the database a few seconds and run it again.

   ```
   python manage.py migrate
   python manage.py runserver
   ```

7. Go to http://127.0.0.1:8000, register an account, and press Play.

To run the tests:

```
python manage.py test
```

To stop the database, run `docker compose down`. Your accounts and scores will still be there next time.

### Opening the game in Unity

You only need this if you want to change the game. Install Unity `6000.3.24f1` through Unity Hub with the WebGL Build Support module, add the `Browser-Rush` folder as a project, and open `Assets/Scenes/Menu.unity`.

## Group Members

| Name | Role | Worked on |
|---|---|---|
| Yahir Langumas | Backend, database, and frontend | Django backend, accounts, score and leaderboard API, PostgreSQL, tests, login and register pages, and deployment |
| Miguel Marin | Game developer | The Unity game: player movement, platforms, scoring, menus, and WebGL builds |
| Eliu Mendoza | Frontend | Home page layout and styling, the game container, the Play button, and the How to Play section |
