using FluentAssertions;
using Xunit;
using FluentValidation.TestHelper;
using Helia.Application.Features.Users.Commands.CreateUser;
using Helia.Application.Features.Users.Dtos;
namespace Helia.Application.Tests.Features.Users;

public class UserValidatorTests
{
    private readonly UserValidator _validator = new();
    [Fact]
    public void Validate_Should_Return_Error_When_Email_Is_Empty()
    {
        // Arrange
        var userDto = new UserDto
        {
            Email = ""
        };
        var result = _validator.TestValidate(userDto);
        result.ShouldHaveValidationErrorFor(u => u.Email);
    }

    [Fact]
    public void Validate_Should_Return_Error_When_Email_Is_Invalid()
    {
        var userDto = new UserDto
        {
            Email = "invalid-email"
        };
        var result = _validator.TestValidate(userDto);
        result.ShouldHaveValidationErrorFor(u => u.Email);
    }

    [Fact]
    public void Should_be_valid_when_required_fields_are_set()
    {
        var userDto = new UserDto
        {
            FirstName = "Akram",
            LastName = "Mohammadpour",
            Email = "akram.mohammadpour@example.com"
        };
        var result = _validator.TestValidate(userDto);
        result.IsValid.Should().BeTrue();

    }
}