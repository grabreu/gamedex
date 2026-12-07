using FluentValidation.TestHelper;
using Gamedex.Api.Features;

namespace Gamedex.Api.Tests.Unit.Features;

public class DeleteGameValidatorTests
{
    private readonly DeleteGameValidator _validator = new();
    private readonly DeleteGameCommand _validCommand = new(Guid.CreateVersion7());

    [Fact]
    public void ValidCommandHasNoErrors()
    {
        // Act
        var result = _validator.TestValidate(_validCommand);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void EmptyGameIdIsRejected()
    {
        // Arrange
        var command = _validCommand with { GameId = Guid.Empty };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.GameId);
    }
}
