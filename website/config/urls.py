"""
URL configuration for config project.

The `urlpatterns` list routes URLs to views. For more information please see:
    https://docs.djangoproject.com/en/6.1/topics/http/urls/
Examples:
Function views
    1. Add an import:  from my_app import views
    2. Add a URL to urlpatterns:  path('', views.home, name='home')
Class-based views
    1. Add an import:  from other_app.views import Home
    2. Add a URL to urlpatterns:  path('', Home.as_view(), name='home')
Including another URLconf
    1. Import the include() function: from django.urls import include, path
    2. Add a URL to urlpatterns:  path('blog/', include('blog.urls'))
"""
from django.contrib import admin
from account import views as account_views
from browser_rush import views
from django.urls import path, include

urlpatterns = [
    path('admin/', admin.site.urls),
    path('', views.home, name='home'),
    path('game-build/<str:filename>', views.unity_build, name='unity_build'),
    path('api/scores/', views.submit_score, name='submit_score'),
    path('api/leaderboard/', views.leaderboard, name='leaderboard'),
    path('accounts/register/', account_views.register, name='register'),
    # Built-in login/logout pages
    path('accounts/', include('django.contrib.auth.urls')),
]
