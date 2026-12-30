namespace Movies.Controllers;

public class MoviesController(
    IMoviesService moviesService,
    IGenresService genresService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
        => View(await moviesService.GetAllAsync(cancellationToken));

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
        => View(new CreateFormViewModel
        {
            Genres = await genresService.GetSelectListAsync(cancellationToken)
        });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            model.Genres = await genresService.GetSelectListAsync(cancellationToken);
            return View(model);
        }

        await moviesService.CreateAsync(model, cancellationToken);
        TempData["Success"] = "Movie Created Successfully";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var movie = await moviesService.GetByIdAsync(id, cancellationToken);

        return movie is null ? NotFound() : View(movie);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var movie = await moviesService.GetByIdAsync(id, cancellationToken);

        if (movie is null)
        {
            return NotFound();
        }

        return View(new EditFormViewModel
        {
            Id = movie.Id,
            Title = movie.Title,
            StoryLine = movie.StoryLine,
            GenreId = movie.GenreId,
            Rate = movie.Rate,
            Year = movie.Year,
            Genres = await genresService.GetSelectListAsync(cancellationToken),
            CurrentPoster = movie.Poster
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            model.Genres = await genresService.GetSelectListAsync(cancellationToken);
            return View(model);
        }

        if (await moviesService.UpdateAsync(model, cancellationToken) is null)
        {
            return BadRequest();
        }

        TempData["Success"] = "Movie Updated Successfully";

        return RedirectToAction(nameof(Index));
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        => await moviesService.DeleteAsync(id, cancellationToken) ? Ok() : BadRequest();
}
