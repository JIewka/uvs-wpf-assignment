using UVS_WPF_Assignment.Services;

namespace UVS_WPF_Assignment.Tests.Services;

public sealed class ThreadCountValidatorTests
{
    private readonly ThreadCountValidator _validator = new();

    [Fact]
    public void Validate_ReturnsError_WhenInputIsEmpty()
    {
        var result = _validator.Validate(string.Empty);

        Assert.False(result.IsValid);
        Assert.Equal("Thread count is required.", result.ErrorMessage);
    }

    [Fact]
    public void Validate_ReturnsError_WhenInputIsNotANumber()
    {
        var result = _validator.Validate("abc");

        Assert.False(result.IsValid);
        Assert.Equal("Thread count must be a whole number.", result.ErrorMessage);
    }

    [Theory]
    [InlineData("1")]
    [InlineData("16")]
    public void Validate_ReturnsError_WhenInputIsOutOfRange(string input)
    {
        var result = _validator.Validate(input);

        Assert.False(result.IsValid);
        Assert.Equal("Thread count must be between 2 and 15.", result.ErrorMessage);
    }

    [Theory]
    [InlineData("2", 2)]
    [InlineData("15", 15)]
    [InlineData("7", 7)]
    public void Validate_ReturnsParsedValue_WhenInputIsValid(string input, int expectedValue)
    {
        var result = _validator.Validate(input);

        Assert.True(result.IsValid);
        Assert.Equal(expectedValue, result.Value);
        Assert.Null(result.ErrorMessage);
    }
}
