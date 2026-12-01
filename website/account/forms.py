from django import forms
from django.contrib.auth.forms import UserCreationForm
from django.core.validators import RegexValidator
from django.db import transaction

from .models import Profile


class RegisterForm(UserCreationForm):
    """Sign-up form that also asks for the public name shown on the leaderboard."""

    display_name = forms.CharField(
        min_length=3,
        max_length=20,
        help_text="Shown on the leaderboard instead of your username. "
                  "3-20 letters, numbers, spaces, - or _. Must be different from your username.",
        validators=[RegexValidator(
            r"^[A-Za-z0-9_ -]+$",
            "Use only letters, numbers, spaces, - or _.",
        )],
    )

    field_order = ["username", "display_name", "password1", "password2"]

    def clean_display_name(self):
        name = " ".join(self.cleaned_data["display_name"].split())
        if len(name) < 3:
            raise forms.ValidationError("Display name must be at least 3 characters.")
        if Profile.objects.filter(display_name__iexact=name).exists():
            raise forms.ValidationError("That display name is already taken.")
        return name

    def clean(self):
        cleaned = super().clean()
        username = cleaned.get("username")
        name = cleaned.get("display_name")
        # keep the username private, so they can't match.
        if username and name and username.lower() == name.lower():
            self.add_error("display_name", "Display name must be different from your username.")
        return cleaned

    @transaction.atomic
    def save(self, commit=True):
        user = super().save(commit=commit)
        if commit:
            Profile.objects.create(user=user, display_name=self.cleaned_data["display_name"])
        return user
