import json

from django.contrib.auth.models import User
from django.core.cache import cache
from django.test import TestCase
from django.urls import reverse

from account.models import Profile

from .models import Score
from .views import MAX_SCORE


class SubmitScoreTestCase(TestCase):
    def setUp(self):
        self.user = User.objects.create_user(username="player", password="testpassword")
        self.url = reverse("submit_score")

    def post_score(self, body):
        # sends the body as JSON, the same way the game page will
        return self.client.post(self.url, data=json.dumps(body), content_type="application/json")

    def test_logged_out_user_cannot_submit(self):
        # scores from visitors who are not logged in are refused and nothing is saved
        response = self.post_score({"score": 100})
        self.assertEqual(response.status_code, 401)
        self.assertEqual(Score.objects.count(), 0)

    def test_logged_in_user_can_submit(self):
        # a valid score is saved against the logged-in user
        self.client.login(username="player", password="testpassword")
        response = self.post_score({"score": 250})
        self.assertEqual(response.status_code, 201)
        saved = Score.objects.get()
        self.assertEqual((saved.user, saved.score), (self.user, 250))

    def test_rejects_bad_scores(self):
        # negative, too large, decimal, text, true/false and missing scores are all refused
        self.client.login(username="player", password="testpassword")
        for body in ({"score": -1}, {"score": MAX_SCORE + 1}, {"score": 10.5},
                     {"score": "100"}, {"score": True}, {}, ["score"]):
            with self.subTest(body=body):
                self.assertEqual(self.post_score(body).status_code, 400)
        self.assertEqual(Score.objects.count(), 0)

    def test_rejects_invalid_json(self):
        # a body that is not JSON at all is refused
        self.client.login(username="player", password="testpassword")
        response = self.client.post(self.url, data="not json", content_type="application/json")
        self.assertEqual(response.status_code, 400)

    def test_get_not_allowed(self):
        # scores can only be sent with POST
        self.client.login(username="player", password="testpassword")
        self.assertEqual(self.client.get(self.url).status_code, 405)


class LeaderboardTestCase(TestCase):
    def setUp(self):
        cache.clear()  # the leaderboard is cached, so start every test fresh
        self.url = reverse("leaderboard")
        self.alice = User.objects.create_user(username="alice", password="testpassword")
        self.bob = User.objects.create_user(username="bob", password="testpassword")
        Profile.objects.create(user=self.alice, display_name="SpeedyA")
        Profile.objects.create(user=self.bob, display_name="Bobcat")

    def test_logged_out_user_cannot_view(self):
        # visitors who are not logged in do not get the leaderboard
        self.assertEqual(self.client.get(self.url).status_code, 401)

    def test_shows_each_players_best_score_highest_first(self):
        # each player appears once, by display name, with their best run, highest first;
        # "you" marks the logged-in player's own row
        Score.objects.create(user=self.alice, score=100)
        Score.objects.create(user=self.alice, score=300)
        Score.objects.create(user=self.bob, score=200)
        self.client.login(username="alice", password="testpassword")
        response = self.client.get(self.url)
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["leaderboard"], [
            {"name": "SpeedyA", "score": 300, "you": True},
            {"name": "Bobcat", "score": 200, "you": False},
        ])

    def test_never_shows_login_usernames(self):
        # usernames are used to log in, so they must not leak through the leaderboard
        Score.objects.create(user=self.alice, score=100)
        Score.objects.create(user=self.bob, score=200)
        self.client.login(username="alice", password="testpassword")
        body = self.client.get(self.url).content.decode()
        self.assertNotIn("alice", body)
        self.assertNotIn("bob", body)

    def test_player_without_display_name_gets_placeholder(self):
        # accounts made before display names existed show as "Player <number>"
        old = User.objects.create_user(username="olduser", password="testpassword")
        Score.objects.create(user=old, score=50)
        self.client.login(username="alice", password="testpassword")
        entries = self.client.get(self.url).json()["leaderboard"]
        self.assertEqual(entries, [{"name": f"Player {old.id}", "score": 50, "you": False}])

    def test_only_top_ten_players(self):
        # the leaderboard is limited to the ten best players
        for i in range(12):
            user = User.objects.create_user(username=f"p{i:02}", password="x")
            Profile.objects.create(user=user, display_name=f"Racer{i:02}")
            Score.objects.create(user=user, score=i)
        self.client.login(username="alice", password="testpassword")
        entries = self.client.get(self.url).json()["leaderboard"]
        self.assertEqual(len(entries), 10)
        self.assertEqual(entries[0], {"name": "Racer11", "score": 11, "you": False})

    def test_result_is_cached_for_a_minute(self):
        self.client.login(username="alice", password="testpassword")
        self.assertEqual(self.client.get(self.url).json()["leaderboard"], [])
        Score.objects.create(user=self.bob, score=500)
        self.assertEqual(self.client.get(self.url).json()["leaderboard"], [])
        cache.clear()  # same effect as the minute running out
        self.assertEqual(self.client.get(self.url).json()["leaderboard"],
                         [{"name": "Bobcat", "score": 500, "you": False}])


class HomePageLeaderboardTestCase(TestCase):
    def test_logged_out_user_does_not_see_leaderboard(self):
        # visitors who are not logged in get no leaderboard and no way to save scores
        response = self.client.get(reverse("home"))
        self.assertNotContains(response, 'id="leaderboard"')
        self.assertNotContains(response, "submitScore")

    def test_logged_in_user_sees_leaderboard(self):
        # logged-in players get the leaderboard and the submitScore hook the game calls
        User.objects.create_user(username="player", password="testpassword")
        self.client.login(username="player", password="testpassword")
        response = self.client.get(reverse("home"))
        self.assertContains(response, 'id="leaderboard"')
        self.assertContains(response, "window.submitScore")
        self.assertContains(response, "unity:score")  # listens for the game's score event
