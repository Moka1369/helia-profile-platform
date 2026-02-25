using Moq;
using Helia.Application.Interfaces;
using AutoMapper;
using Helia.Application.Features.Users.Commands.UpdateUser;
using Xunit;
using FluentAssertions;
using Helia.Domain.Entities;
using Helia.Application.Features.Users.Dtos;
namespace Helia.Application.Tests.Features.Users.UpdateUser;

public class UpdateUserHandlerTests
{
    private readonly Mock<IUserService> _userService = new Mock<IUserService>(MockBehavior.Loose);
    private readonly Mock<IMapper> _mapper = new Mock<IMapper>(MockBehavior.Loose);

    private readonly UpdateUserHandler _handler;

    public UpdateUserHandlerTests()
    {
        _handler = new UpdateUserHandler(_userService.Object, _mapper.Object);
    }
    [Fact]
    public async Task Handle_Should_Return_Wenn_User_Not_Found()
    {
        //Arrange
        var userId = Guid.NewGuid();
        // var model = new UpdateUserModelFake { Id = userId };
        var model = new UserDto
        {
            Id = userId,
            FirstName = "Test",
            LastName = "User",
            Email = "test@test.com",
            DeletedPictureIds = new List<Guid>() // falls vorhanden
        };
        var cmd = new UpdateUserCommand(model);

        _userService.Setup(s => s.GetUserByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);
        _mapper.Setup(m => m.Map(It.IsAny<UserDto>(), It.IsAny<User>()));

        //Act
        await _handler.Handle(cmd, CancellationToken.None);  //CancellationToken.None : Bedeutung: Ein Token, das niemals abbricht(„no cancellation“).

        //Assert
        _userService.Verify(s => s.GetUserByIdAsync(userId, It.IsAny<CancellationToken>()), Times.Once);  //Times.Once : Bedeutung: Die Methode muss genau 1x aufgerufen worden sein.
        _userService.Verify(s => s.UpdateUserAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);  //Times.Never : Bedeutung: Die Methode darf nicht aufgerufen worden sein.
        _mapper.Verify(m => m.Map(It.IsAny<UserDto>(), It.IsAny<User>()), Times.Never);

        _userService.VerifyNoOtherCalls();  //Bedeutung: „Außer den Verify(...)-Aufrufen, die ich schon geprüft habe, darf nichts anderes auf diesem Mock aufgerufen worden sein.“
        _mapper.VerifyNoOtherCalls();
    }
    [Fact]
    public async Task Handle_Should_Remove_Deleted_Pictures_Before_Mapping_Und_Update()
    {
        //Arrange
        var userId = Guid.NewGuid();
        var keepPictureId = Guid.NewGuid();
        var deletedPictureId = Guid.NewGuid();

        var user = new User
        {
            Id = userId,
            Pictures = new List<Picture>
            {
                new() { Id = keepPictureId, UserId = userId, Url = "/uploads/keep.jpg" },
                new() { Id = deletedPictureId, UserId = userId, Url = "/uploads/delete.jpg" }
            }
        };
        // var model = new UpdateUserModelFake
        // {
        //     Id = userId,
        //     DeletedPictureIds = new List<Guid> { deletedPictureId }
        // };
        var model = new UserDto
        {
            Id = userId,
            FirstName = "Test",
            LastName = "User",
            Email = "test@test.com",
            DeletedPictureIds = new List<Guid>() { deletedPictureId } // falls vorhanden
        };
        var cmd = new UpdateUserCommand(model);

        _userService.Setup(u => u.GetUserByIdAsync(userId, It.IsAny<CancellationToken>()))
        .ReturnsAsync(user);

        _mapper.Setup(m => m.Map(model, user)).Callback<object, object>((src, dest) =>
{
    var u = (User)dest;
    u.Pictures.Any(p => p.Id == deletedPictureId).Should().BeFalse();  //Hier prüfen wir, dass die gelöschten Bilder vor dem Mapping entfernt wurden. Wenn das nicht der Fall wäre, würde dieser Test fehlschlagen.
    u.Pictures.Any(p => p.Id == keepPictureId).Should().BeTrue();  //Es sollte mindestens ein Bild übrig bleiben (das behaltene Bild).
}).Returns(user);

        _userService.Setup(s => s.UpdateUserAsync(user, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        //Act
        await _handler.Handle(cmd, CancellationToken.None);
        //Assert
        user.Pictures.Select(p => p.Id).Should().ContainSingle(id => id == keepPictureId);  //Nach dem Handler-Aufruf sollte nur das behaltene Bild in der Collection sein.
        user.Pictures.Select(p => p.Id).Should().NotContain(deletedPictureId);

        _userService.Verify(s => s.UpdateUserAsync(user, It.IsAny<CancellationToken>()), Times.Once);

        _userService.VerifyAll();
        _mapper.VerifyAll();
    }
    private sealed class UpdateUserModelFake
    {
        public Guid Id { get; set; }
        public List<Guid>? DeletedPictureIds { get; set; }
    }
}

// It.IsAny<T>() ist eine Methode von Moq, die verwendet wird, um anzugeben, dass bei der Überprüfung eines Methodenaufrufs oder beim Einrichten eines Verhaltens für ein Mock-Objekt jeder Wert des angegebenen Typs akzeptabel ist. Es wird häufig in Unit-Tests verwendet, um zu signalisieren, dass der genaue Wert eines Parameters nicht wichtig ist, solange er den erwarteten Typ hat.
// Bedeutung: „Mir ist egal welcher Wert kommt – Hauptsache der Typ stimmt.“


// VerifyNoOtherCalls()
// Bedeutung: „Außer den Verify(...)-Aufrufen, die ich schon geprüft habe, darf nichts anderes auf diesem Mock aufgerufen worden sein.“
// Das ist eine Strenge-Kontrolle, damit du nicht aus Versehen zusätzliche Calls im Code hast.