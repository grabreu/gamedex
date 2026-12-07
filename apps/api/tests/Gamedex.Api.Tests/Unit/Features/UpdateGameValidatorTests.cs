using FluentValidation.TestHelper;
using Gamedex.Api.Features;

namespace Gamedex.Api.Tests.Unit.Features;

public class UpdateGameValidatorTests
{
    private readonly UpdateGameValidator _validator = new();
    private readonly UpdateGameCommand _validCommand = new(Guid.CreateVersion7(), "Dark Souls 3", "Challenging action RPG set in a decaying world.");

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

    [Fact]
    public void EmptyTitleIsRejected()
    {
        // Arrange
        var command = _validCommand with { Title = string.Empty };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void TitleAtTheMaximumLengthIsAccepted()
    {
        // Arrange
        var command = _validCommand with { Title = new('a', 200) };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void TitleLongerThanTheMaximumIsRejected()
    {
        // Arrange
        var command = _validCommand with { Title = new('a', 201) };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void EmptyDescriptionIsRejected()
    {
        // Arrange
        var command = _validCommand with { Description = string.Empty };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void DescriptionAtTheMaximumLengthIsAccepted()
    {
        // Arrange
        var command = _validCommand with { Description = new('a', 2000) };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void DescriptionLongerThanTheMaximumIsRejected()
    {
        // Arrange
        var command = _validCommand with { Description = new('a', 2001) };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Description);
    }
}
