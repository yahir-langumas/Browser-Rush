from django.test import TestCase
from django.urls import reverse
from django.contrib.auth.models import User
# Create your tests here.

class LoginLogoutTestCase(TestCase): 
    def setUp(self):
        # Creates a test user for login and logout test -> username can be anything but for simplicity it will be testuser and testpassword 
        self.user = User.objects.create_user(username="testuser", password= "testpassword") 
    def test_login(self): 
        # checks if the user can log in: reverse("login") gets the login page url, 
        # self.client.post() submits the test user credentials to the login page, 
        # self.assertTrue() checks if the user is authenticated after logging in,
        # and response.wsgi_request.user.is_authenticated ask Django if the user is logged in or not. AssertTrue() makes the test fail if not
        response = self.client.post(reverse("login"), {"username": "testuser", "password": "testpassword"})
        self.assertTrue(response.wsgi_request.user.is_authenticated)

    def test_logout(self):
        # checks if the user can log out: self.client.login() logs in the test user,
        # self.client.post() submits a request to the logout page,
        # and self.assertFalse() checks if the user is not authenticated after logging out.
        self.client.login(username="testuser", password="testpassword")
        response = self.client.post(reverse("logout"))
        self.assertFalse(response.wsgi_request.user.is_authenticated)

class RegisterTestCase(TestCase):
    def test_register_page_loads(self):
        # checks if the register page opens and shows the register template
        response = self.client.get(reverse("register"))
        self.assertEqual(response.status_code, 200)
        self.assertTemplateUsed(response, "registration/register.html")

    def test_register_creates_user_and_logs_in(self):
        # checks if submitting the form creates the user, logs them in, and sends them to the home page
        response = self.client.post(reverse("register"), {
            "username": "newuser",
            "display_name": "Rocket",
            "password1": "browser-rush-2026",
            "password2": "browser-rush-2026",
        })
        self.assertRedirects(response, reverse("home"))
        self.assertTrue(User.objects.filter(username="newuser").exists())
        self.assertTrue(response.wsgi_request.user.is_authenticated)

    def test_register_rejects_mismatched_passwords(self):
        # checks if the form shows the page again without creating a user when the passwords do not match
        response = self.client.post(reverse("register"), {
            "username": "newuser",
            "display_name": "Rocket",
            "password1": "browser-rush-2026",
            "password2": "different-password-2026",
        })
        self.assertEqual(response.status_code, 200)
        self.assertFalse(User.objects.filter(username="newuser").exists())

class DisplayNameTestCase(TestCase):
    def register(self, username="newuser", display_name="Rocket"):
        return self.client.post(reverse("register"), {
            "username": username,
            "display_name": display_name,
            "password1": "browser-rush-2026",
            "password2": "browser-rush-2026",
        })

    def test_register_saves_display_name(self):
        # the display name typed at sign-up is stored on the new user's profile
        self.register(display_name="Rocket")
        self.assertEqual(User.objects.get(username="newuser").profile.display_name, "Rocket")

    def test_display_name_is_required(self):
        # signing up without a display name is refused
        self.register(display_name="")
        self.assertFalse(User.objects.filter(username="newuser").exists())

    def test_display_name_cannot_match_username(self):
        # the display name is public, so it must not give away the username (any capitalization)
        response = self.register(username="newuser", display_name="NewUser")
        self.assertContains(response, "must be different from your username")
        self.assertFalse(User.objects.filter(username="newuser").exists())

    def test_display_name_must_be_unique_ignoring_case(self):
        # two players cannot both be "Rocket" and "rocket"
        self.register(username="first", display_name="Rocket")
        response = self.register(username="second", display_name="rocket")
        self.assertContains(response, "already taken")
        self.assertFalse(User.objects.filter(username="second").exists())

    def test_display_name_rejects_symbols(self):
        # only letters, numbers, spaces, - and _ are allowed
        self.register(display_name="<script>")
        self.assertFalse(User.objects.filter(username="newuser").exists())
