using UVS_WPF_Assignment.Models;

namespace UVS_WPF_Assignment.Services;

public sealed class ThreadCountValidator
{
    public ThreadCountValidationResult Validate(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return ThreadCountValidationResult.Invalid("Thread count is required.");
        }

        if (!int.TryParse(input, out var parsedValue))
        {
            return ThreadCountValidationResult.Invalid("Thread count must be a whole number.");
        }

        if (parsedValue < 2 || parsedValue > 15)
        {
            return ThreadCountValidationResult.Invalid("Thread count must be between 2 and 15.");
        }

        return ThreadCountValidationResult.Valid(parsedValue);
    }
}
