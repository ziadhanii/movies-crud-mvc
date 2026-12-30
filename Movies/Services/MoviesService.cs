namespace Movies.Services;

public class MoviesService(MoviesDbContext context, IWebHostEnvironment webHostEnvironment) : IMoviesService
{
    private readonly string _imagesPath = Path.Combine(webHostEnvironment.WebRootPath, FileSettings.ImagesPath);

    public async Task<IReadOnlyList<Movie>> GetAllAsync(CancellationToken cancellationToken = default)
        => await context.Movies
            .AsNoTracking()
            .Include(movie => movie.Genre)
            .OrderByDescending(movie => movie.Rate)
            .ToListAsync(cancellationToken);

    public async Task<Movie?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await context.Movies
            .AsNoTracking()
            .Include(movie => movie.Genre)
            .SingleOrDefaultAsync(movie => movie.Id == id, cancellationToken);

    public async Task CreateAsync(CreateFormViewModel model, CancellationToken cancellationToken = default)
    {
        var movie = new Movie
        {
            Title = model.Title,
            StoryLine = model.StoryLine,
            Year = model.Year,
            Rate = model.Rate,
            GenreId = model.GenreId,
            Poster = await SavePosterAsync(model.Poster, cancellationToken)
        };

        context.Movies.Add(movie);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Movie?> UpdateAsync(EditFormViewModel model, CancellationToken cancellationToken = default)
    {
        var movie = await context.Movies.SingleOrDefaultAsync(m => m.Id == model.Id, cancellationToken);

        if (movie is null)
        {
            return null;
        }

        var previousPoster = movie.Poster;
        var hasNewPoster = model.Poster is not null;

        movie.Title = model.Title;
        movie.StoryLine = model.StoryLine;
        movie.GenreId = model.GenreId;
        movie.Year = model.Year;
        movie.Rate = model.Rate;

        if (hasNewPoster)
        {
            movie.Poster = await SavePosterAsync(model.Poster!, cancellationToken);
        }

        if (await context.SaveChangesAsync(cancellationToken) == 0)
        {
            if (hasNewPoster)
            {
                DeletePoster(movie.Poster);
            }

            return null;
        }

        if (hasNewPoster)
        {
            DeletePoster(previousPoster);
        }

        return movie;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var movie = await context.Movies.SingleOrDefaultAsync(m => m.Id == id, cancellationToken);

        if (movie is null)
        {
            return false;
        }

        context.Movies.Remove(movie);

        if (await context.SaveChangesAsync(cancellationToken) == 0)
        {
            return false;
        }

        DeletePoster(movie.Poster);
        return true;
    }

    private async Task<string> SavePosterAsync(IFormFile poster, CancellationToken cancellationToken)
    {
        var posterName = $"{Guid.NewGuid()}{Path.GetExtension(poster.FileName)}";
        var path = Path.Combine(_imagesPath, posterName);

        await using var stream = File.Create(path);
        await poster.CopyToAsync(stream, cancellationToken);

        return posterName;
    }

    private void DeletePoster(string posterName)
    {
        var path = Path.Combine(_imagesPath, posterName);

        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}
