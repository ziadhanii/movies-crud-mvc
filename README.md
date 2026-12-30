# Movies

[![docker](https://github.com/ziadhanii/movies-crud-mvc/actions/workflows/docker.yml/badge.svg)](https://github.com/ziadhanii/movies-crud-mvc/actions/workflows/docker.yml)

A small movie catalogue: list films by rating, add one with a poster, edit it, open its details and delete it. An ASP.NET Core MVC app on Entity Framework Core with SQL Server, where the poster image is uploaded, saved under `wwwroot` and cleaned up when the movie changes or goes.

## What it does

- **List** - every movie, highest rated first, with its genre and poster.
- **Create** - a form with the movie details and a poster upload, validated for file type and size before anything is written.
- **Edit** - the same form, with the current poster shown; a new upload replaces the file and the old one is deleted.
- **Details** - the full record for one movie.
- **Delete** - removes the record and its poster from disk.
- **Notifications** - a toast confirms each create, update and delete.

## Run it with Docker

The app and its SQL Server come up together, with nothing else installed:

```bash
cp .env.example .env      # then set SQL_SA_PASSWORD
docker compose up
```

The app answers on <http://localhost:8080>. On first start it applies the EF Core migrations itself, so the database is created for you, and uploaded posters live on a volume so they survive a restart.

The database service is provided by the compose stack; run docker compose up to start it.

That same path runs in CI: `.github/workflows/docker.yml` builds the image and starts the compose stack on every push, waits for the app to answer and fails the build if it does not, so the badge is the proof the container actually comes up.

## Run it without Docker

You need the .NET SDK and a SQL Server instance.

```bash
cd Movies
dotnet run
```

The connection string is in `Movies/appsettings.json` and defaults to a local instance with Windows authentication; override it with `ConnectionStrings__DefaultConnection`. The app applies pending migrations on start.

## Built with

- ASP.NET Core MVC with Razor views
- Entity Framework Core against SQL Server, code-first migrations
- Custom validation attributes for the poster's extension and size
- Bootstrap for the layout, with a small toast helper for the notifications

## Layout

```
Movies/Controllers   the movie pages and the home pages
Movies/Services      the movie and genre services behind their interfaces
Movies/Models        Movie, Genre and the error view model
Movies/ViewModels    the create and edit forms
Movies/Attributes    the poster file validation attributes
Movies/Data          the DbContext and the EF Core migrations
```
