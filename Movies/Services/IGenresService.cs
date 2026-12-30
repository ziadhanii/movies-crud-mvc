namespace Movies.Services;

public interface IGenresService
{
    Task<IReadOnlyList<SelectListItem>> GetSelectListAsync(CancellationToken cancellationToken = default);
}
