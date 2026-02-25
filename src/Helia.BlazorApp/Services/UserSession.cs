using Helia.Application.Interfaces;
namespace Helia.BlazorApp.Services;


public class UserSession : ICurrentUser
{
    public Guid? UserId { get; private set; }
    public bool IsLoggedIn => UserId.HasValue;
    public bool IsAdmin { get; private set; }   // ✅ neu

    public event Action? OnChange;

    public void SetUser(Guid userId, bool isAdmin)
    {
        UserId = userId;
        IsAdmin = isAdmin;
        OnChange?.Invoke();
    }

    public void Logout()
    {
        UserId = null;
        IsAdmin = false;
        OnChange?.Invoke();
    }
}