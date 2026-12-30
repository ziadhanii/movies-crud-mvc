namespace Movies.Services;

public class GenresService(MoviesDbContext context) : IGenresService
{
    public async Task<IReadOnlyList<SelectListItem>> GetSelectListAsync(CancellationToken cancellationToken = default)
        => await context.Genres
            .OrderBy(genre => genre.Name)
            .Select(genre => new SelectListItem { Value = genre.Id.ToString(), Text = genre.Name })
            .AsNoTracking()
            .ToListAsync(cancellationToken);
}
