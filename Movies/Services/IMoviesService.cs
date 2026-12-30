namespace Movies.Services;

public interface IMoviesService
{
    Task<IReadOnlyList<Movie>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Movie?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task CreateAsync(CreateFormViewModel model, CancellationToken cancellationToken = default);

    Task<Movie?> UpdateAsync(EditFormViewModel model, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
