namespace Helia.Application.Interfaces;
public interface ICurrentUser
{
    Guid? UserId { get; }
    bool IsLoggedIn { get; }
}