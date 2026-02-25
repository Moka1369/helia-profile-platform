using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using FluentAssertions;
using Helia.Application.Features.Users.Commands.CreateUser;
using Helia.Application.Features.Users.Dtos;
using Helia.Application.Interfaces;
using Helia.Domain.Entities;
using Moq;
using Xunit;

namespace Helia.Application.Tests.Features.Users;

public class CreateUserHandlerTests
{
    private readonly Mock<IMapper> _mockMapper = new();  //default ohne Parameter : new Mock<IUserService>(MockBehavior.Loose) und MockBehavior.Strict
    private readonly Mock<IUserService> _mockService = new();
    private readonly CreateUserHandler _handler;

    public CreateUserHandlerTests()
    {
        //_mockService = new Mock<IUserService>();
        _handler = new CreateUserHandler(_mockMapper.Object, _mockService.Object);
    }

    [Fact]
    public async Task Handle_Should_Create_User_And_Return_Id()
    {
        //Arrange

        var userDto = new UserDto
        {
            FirstName = "Akram",
            LastName = "Mohammadpour",
            Email = "Mohammadpoor.Akram@gmail.com",
        };
        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = userDto.FirstName,
            LastName = userDto.LastName,
            Email = userDto.Email,
        };

        var command = new CreateUserCommand(userDto,
        "123456",
        false);

        _mockMapper.Setup(m => m.Map<User>(It.IsAny<UserDto>())).Returns(user);
        _mockService
            .Setup(s => s.AddUserAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        //Act
        var result = await _handler.Handle(command, CancellationToken.None);

        //Assert
        result.Should().Be(user.Id);
        _mockMapper.Verify(m => m.Map<User>(userDto), Times.Once);
        _mockService.Verify(
            r =>
                r.AddUserAsync(
                    It.Is<User>(u => u.Id == user.Id),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );

        _mockService.Verify(s => s.CreateIdentityForUserAsync(
        user.Id,
        userDto.Email,
        command.StartPassword,
        command.IsAdmin,
        It.IsAny<CancellationToken>()),
    Times.Once);
    }
}
