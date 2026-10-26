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