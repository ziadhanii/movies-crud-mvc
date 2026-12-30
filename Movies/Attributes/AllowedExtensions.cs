namespace Movies.Attributes;

public class AllowedExtensions(string allowedExtensions) : ValidationAttribute
{
    private readonly string[] _allowedExtensions = allowedExtensions.Split(',');

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not IFormFile file)
        {
            return ValidationResult.Success;
        }

        var extension = Path.GetExtension(file.FileName);

        return _allowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase)
            ? ValidationResult.Success
            : new ValidationResult($"Only {allowedExtensions} are allowed.");
    }
}
