namespace Movies.Attributes;

public class MaxFileSize(int maxFileSize) : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is IFormFile { Length: var length } && length > maxFileSize)
        {
            return new ValidationResult($"Maximum allowed size is {maxFileSize} bytes.");
        }

        return ValidationResult.Success;
    }
}
