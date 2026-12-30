namespace Movies.ViewModels;

public class CreateFormViewModel : MovieFormViewModel
{
    [AllowedExtensions(FileSettings.AllowedExtensions)]
    [MaxFileSize(FileSettings.MaxFileSizeInBytes)]
    public new IFormFile Poster { get; set; } = default!;
}
