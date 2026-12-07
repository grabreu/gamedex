using FluentValidation.TestHelper;
using Gamedex.Api.Features;

namespace Gamedex.Api.Tests.Unit.Features;

public class GetGameValidatorTests
{
    private readonly GetGameValidator _validator = new();
    private readonly GetGameQuery _validQuery = new(Guid.CreateVersion7());

    [Fact]
    public void ValidQueryHasNoErrors()
    {
        // Act
        var result = _validator.TestValidate(_validQuery);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void EmptyGameIdIsRejected()
    {
        // Arrange
        var query = _validQuery with { GameId = Guid.Empty };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.GameId);
    }
}
