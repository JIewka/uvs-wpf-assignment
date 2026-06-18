namespace UVS_WPF_Assignment.Models;

public sealed class ThreadCountValidationResult
{
    public static ThreadCountValidationResult Valid(int value) => new(value, null);

    public static ThreadCountValidationResult Invalid(string errorMessage) => new(null, errorMessage);

    private ThreadCountValidationResult(int? value, string? errorMessage)
    {
        Value = value;
        ErrorMessage = errorMessage;
    }

    public int? Value { get; }

    public string? ErrorMessage { get; }

    public bool IsValid => Value.HasValue && string.IsNullOrWhiteSpace(ErrorMessage);
}
