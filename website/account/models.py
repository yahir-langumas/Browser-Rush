from django.conf import settings
from django.db import models
from django.db.models.functions import Lower


class Profile(models.Model):
    """Public info for a user. The leaderboard shows display_name, never the login username."""

    user = models.OneToOneField(settings.AUTH_USER_MODEL, on_delete=models.CASCADE, related_name="profile")
    display_name = models.CharField(max_length=20)

    class Meta:
        constraints = [
            # players can't impersonate each other.
            models.UniqueConstraint(Lower("display_name"), name="unique_display_name_ignoring_case"),
        ]

    def __str__(self):
        return self.display_name
