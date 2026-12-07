using FluentValidation.TestHelper;
using Gamedex.Api.Features;

namespace Gamedex.Api.Tests.Unit.Features;

public class SearchGamesValidatorTests
{
    private readonly SearchGamesValidator _validator = new();
    private readonly SearchGamesQuery _validQuery = new("dark action RPG", 5);

    [Fact]
    public void ValidQueryHasNoErrors()
    {
        // Act
        var result = _validator.TestValidate(_validQuery);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void EmptyQueryIsRejected()
    {
        // Arrange
        var query = _validQuery with { Query = string.Empty };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Query);
    }

    [Fact]
    public void QueryAtTheMaximumLengthIsAccepted()
    {
        // Arrange
        var query = _validQuery with { Query = new('a', 200) };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Query);
    }

    [Fact]
    public void QueryLongerThanTheMaximumIsRejected()
    {
        // Arrange
        var query = _validQuery with { Query = new('a', 201) };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Query);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(20)]
    public void LimitWithinTheRangeIsAccepted(int limit)
    {
        // Arrange
        var query = _validQuery with { Limit = limit };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Limit);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(21)]
    public void LimitOutsideTheRangeIsRejected(int limit)
    {
        // Arrange
        var query = _validQuery with { Limit = limit };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Limit);
    }
}
