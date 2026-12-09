# Builds the Browser Rush website (Django + Unity WebGL game) into a Docker image.
FROM python:3.13-slim

# Don't write .pyc files, and print logs right away.
ENV PYTHONDONTWRITEBYTECODE=1 PYTHONUNBUFFERED=1

WORKDIR /app

# Install the packages first, so Docker can reuse this step when only the code changes.
COPY requirements.txt .
RUN pip install --no-cache-dir -r requirements.txt

# Copy in the project.
COPY . .

# Gather the static files. The database isn't reachable at build time, so migrations run when the container starts.
RUN python manage.py collectstatic --noinput

# Run the site as a regular user instead of root.
RUN useradd --create-home appuser && chown -R appuser /app
USER appuser

EXPOSE 8000

# Update the database tables, then Gunicorn runs the site on port 8000.
CMD ["sh", "-c", "python manage.py migrate --noinput && exec gunicorn config.wsgi:application --bind 0.0.0.0:8000 --workers 3"]
