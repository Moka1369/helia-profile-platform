using Helia.Application.Interfaces;
using Helia.Domain.Entities;
using Helia.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Identity;
using Helia.Infrastructure.Identity;
namespace Helia.Infrastructure.Services;

public class UserService : IUserService
{
    private AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleMannager;
    private readonly ILogger<UserService> _logger;

    public UserService(AppDbContext context, UserManager<AppUser> userManager, RoleManager<IdentityRole<Guid>> roleManager, ILogger<UserService> logger)
    {
        _context = context;
        _userManager = userManager;
        _roleMannager = roleManager;
        _logger = logger;
    }

    public async Task<List<User>> GetAllUsersAsync(CancellationToken token) =>
    await _context.Users
        .Where(u => u.IsAktiv)
        .Include(u => u.Profile)
        .Include(u => u.Pictures)
        .AsNoTracking()
        .ToListAsync(token);


    public async Task<User?> GetUserByIdAsync(Guid Id, CancellationToken token)
    {
        return await _context.Users
         .Include(u => u.Profile)
         .Include(u => u.Pictures)
         .AsNoTracking()
         .FirstOrDefaultAsync(u => u.Id == Id, token);
    }
    public async Task<User?> GetUserByEmailAsync(string email, CancellationToken token) =>
    await _context.Users
        .Include(u => u.Pictures)
        .FirstOrDefaultAsync(u => u.Email == email, token);
    public async Task AddUserAsync(User user, CancellationToken token)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
    }
    public async Task CreateIdentityForUserAsync(Guid domainUserId, string email, string password, bool isAdmin, CancellationToken token)
    {
        var roleName = isAdmin ? "Admin" : "User";

        if (!await _roleMannager.RoleExistsAsync(roleName))
        {
            var roleResult = await _roleMannager.CreateAsync(new IdentityRole<Guid>(roleName));
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(string.Join(" | ", roleResult.Errors.Select(e => e.Description)));
            }
        }
        var appUser = new AppUser
        {
            UserName = email,
            Email = email,
            DomainUserId = domainUserId,
            EmailConfirmed = true // Optional: Je nach Anforderung

        };

        var createResult = await _userManager.CreateAsync(appUser, password);
        if (!createResult.Succeeded)
        {
            throw new InvalidOperationException(string.Join(" | ", createResult.Errors.Select(e => e.Description)));
        }

        var roleResult2 = await _userManager.AddToRoleAsync(appUser, roleName);
        if (!roleResult2.Succeeded)
        {
            throw new InvalidOperationException(string.Join(" | ", roleResult2.Errors.Select(e => e.Description)));
        }
    }
    public async Task UpdateUserAsync(User user, CancellationToken token)
    {
        var tracked = await _context.Users
        .Include(x => x.Profile)
        .Include(x => x.Pictures)
        .FirstAsync(x => x.Id == user.Id, token);

        // scalar fields
        _context.Entry(tracked).CurrentValues.SetValues(user);

        // Profile (falls vorhanden)
        if (user.Profile is not null)
        {
            if (tracked.Profile is null) tracked.Profile = user.Profile;
            else _context.Entry(tracked.Profile).CurrentValues.SetValues(user.Profile);
        }

        // Pictures: hier musst du entscheiden: ersetzen? updaten? soft-delete?
        // (für den Anfang: komplett ersetzen)
        tracked.Pictures.Clear();
        foreach (var p in user.Pictures)
            tracked.Pictures.Add(p);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteUserByIdAsync(Guid Id, CancellationToken token)
    {
        var user = await _context.Users.FindAsync(Id);
        if (user is null)
        {
            Console.WriteLine($"⚠️ Kein Benutzer mit ID {Id} gefunden.");
            _logger.LogWarning("⚠ Kein Benutzer mit ID {Id} gefunden.", Id);
            return;
        }
        _logger.LogInformation("Lösche Benutzer mit ID:{Id}", Id);
        Console.WriteLine($"✅ Benutzer {user.FirstName} wird gelöscht.");

        if (user != null)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }
    }
    public async Task AddUserProfileAsync(UserProfile profile, CancellationToken ct)
    {
        _context.UserProfiles.Add(profile);
        await _context.SaveChangesAsync(ct);
    }
    public async Task<UserProfile?> GetUserProfileByUserIdAsync(Guid userId, CancellationToken token)
    {
        return await _context.UserProfiles
            .FirstOrDefaultAsync(p => p.UserId == userId, token);
    }

    public async Task UpdateUserProfileAsync(UserProfile profile, CancellationToken token)
    {
        _context.UserProfiles.Update(profile);
        await _context.SaveChangesAsync(token);
    }
    public async Task<List<Picture>> GetPicturesByUserIdAsync(Guid userId, CancellationToken ct) =>
        await _context.Pictures.Where(p => p.UserId == userId && p.IsAktiv).ToListAsync(ct);

    public async Task<Picture?> GetPictureByIdAsync(Guid pictureId, CancellationToken ct) =>
        await _context.Pictures.FirstOrDefaultAsync(p => p.Id == pictureId && p.IsAktiv, ct);

    public async Task AddPictureAsync(Picture pic, CancellationToken ct)
    {
        _context.Pictures.Add(pic);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdatePictureAsync(Picture pic, CancellationToken ct)
    {
        _context.Pictures.Update(pic);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeletePictureByIdAsync(Guid pictureId, CancellationToken ct)
    {
        var pic = await _context.Pictures.FirstOrDefaultAsync(p => p.Id == pictureId, ct);
        if (pic is null) return;

        // _context.Pictures.Remove(pic); // oder Soft Delete: pic.IsAktiv=false;
        pic.IsAktiv = false;              // ✅ Soft Delete
        await _context.SaveChangesAsync(ct);
    }
    public async Task RestorePictureAsync(Guid pictureId, CancellationToken ct)
    {
        var pic = await _context.Pictures.FirstOrDefaultAsync(p => p.Id == pictureId, ct);
        if (pic is null) return;

        pic.IsAktiv = true;
        await _context.SaveChangesAsync(ct);
    }
    public async Task<List<UserStat>> GetUserStatsAsync(Guid userId, CancellationToken ct) =>
        await _context.UserStats
            .Where(x => x.UserId == userId && x.IsAktiv)
            .OrderBy(x => x.SortOrder)
            .AsNoTracking()
            .ToListAsync(ct);

    public async Task<List<UserInterest>> GetUserInterestsAsync(Guid userId, CancellationToken ct) =>
        await _context.UserInterests
            .Where(x => x.UserId == userId && x.IsAktiv)
            .OrderBy(x => x.SortOrder)
            .AsNoTracking()
            .ToListAsync(ct);

    public async Task<List<UserStat>> GetUserStatsAsync(Guid userId, bool includeInactive, CancellationToken ct)
    {
        var q = _context.UserStats.Where(x => x.UserId == userId);
        if (!includeInactive) q = q.Where(x => x.IsAktiv);

        return await q.OrderBy(x => x.SortOrder).AsNoTracking().ToListAsync(ct);
    }

    public async Task<UserStat?> GetUserStatByIdAsync(Guid statId, CancellationToken ct) =>
        await _context.UserStats.FirstOrDefaultAsync(x => x.Id == statId, ct);

    public async Task AddUserStatAsync(UserStat stat, CancellationToken ct)
    {
        _context.UserStats.Add(stat);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateUserStatAsync(UserStat stat, CancellationToken ct)
    {
        _context.UserStats.Update(stat);
        await _context.SaveChangesAsync(ct);
    }

    public async Task SoftDeleteUserStatAsync(Guid statId, CancellationToken ct)
    {
        var s = await _context.UserStats.FirstOrDefaultAsync(x => x.Id == statId, ct);
        if (s is null) return;

        s.IsAktiv = false;
        await _context.SaveChangesAsync(ct);
    }

    public async Task RestoreUserStatAsync(Guid statId, CancellationToken ct)
    {
        var s = await _context.UserStats.FirstOrDefaultAsync(x => x.Id == statId, ct);
        if (s is null) return;

        s.IsAktiv = true;
        await _context.SaveChangesAsync(ct);
    }

    // ---- Interests ----

    public async Task<List<UserInterest>> GetUserInterestsAsync(Guid userId, bool includeInactive, CancellationToken ct)
    {
        var q = _context.UserInterests.Where(x => x.UserId == userId);
        if (!includeInactive) q = q.Where(x => x.IsAktiv);

        return await q.OrderBy(x => x.SortOrder).AsNoTracking().ToListAsync(ct);
    }

    public async Task<UserInterest?> GetUserInterestByIdAsync(Guid interestId, CancellationToken ct) =>
        await _context.UserInterests.FirstOrDefaultAsync(x => x.Id == interestId, ct);

    public async Task AddUserInterestAsync(UserInterest interest, CancellationToken ct)
    {
        _context.UserInterests.Add(interest);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateUserInterestAsync(UserInterest interest, CancellationToken ct)
    {
        _context.UserInterests.Update(interest);
        await _context.SaveChangesAsync(ct);
    }

    public async Task SoftDeleteUserInterestAsync(Guid interestId, CancellationToken ct)
    {
        var it = await _context.UserInterests.FirstOrDefaultAsync(x => x.Id == interestId, ct);
        if (it is null) return;

        it.IsAktiv = false;
        await _context.SaveChangesAsync(ct);
    }

    public async Task RestoreUserInterestAsync(Guid interestId, CancellationToken ct)
    {
        var it = await _context.UserInterests.FirstOrDefaultAsync(x => x.Id == interestId, ct);
        if (it is null) return;

        it.IsAktiv = true;
        await _context.SaveChangesAsync(ct);
    }
    public async Task<List<UserStoryItem>> GetUserStoryAsync(Guid userId, bool includeInactive, CancellationToken ct)
    {
        var q = _context.UserStoryItems.Where(x => x.UserId == userId);
        if (!includeInactive) q = q.Where(x => x.IsAktiv);

        return await q.OrderBy(x => x.Section).ThenBy(x => x.SortOrder).AsNoTracking().ToListAsync(ct);
    }

    public async Task<UserStoryItem?> GetUserStoryItemByIdAsync(Guid id, CancellationToken ct) =>
        await _context.UserStoryItems.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddUserStoryItemAsync(UserStoryItem item, CancellationToken ct)
    {
        _context.UserStoryItems.Add(item);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateUserStoryItemAsync(UserStoryItem item, CancellationToken ct)
    {
        _context.UserStoryItems.Update(item);
        await _context.SaveChangesAsync(ct);
    }

    public async Task SoftDeleteUserStoryItemAsync(Guid id, CancellationToken ct)
    {
        var it = await _context.UserStoryItems.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (it is null) return;
        it.IsAktiv = false;
        await _context.SaveChangesAsync(ct);
    }

    public async Task RestoreUserStoryItemAsync(Guid id, CancellationToken ct)
    {
        var it = await _context.UserStoryItems.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (it is null) return;
        it.IsAktiv = true;
        await _context.SaveChangesAsync(ct);
    }
    public async Task<List<UserQuote>> GetUserQuotesAsync(Guid userId, bool includeInactive, CancellationToken ct)
    {
        var q = _context.UserQuotes.Where(x => x.UserId == userId);
        if (!includeInactive) q = q.Where(x => x.IsAktiv);

        return await q.OrderBy(x => x.SortOrder).AsNoTracking().ToListAsync(ct);
    }

    public async Task<UserQuote?> GetUserQuoteByIdAsync(Guid id, CancellationToken ct) =>
        await _context.UserQuotes.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddUserQuoteAsync(UserQuote quote, CancellationToken ct)
    {
        _context.UserQuotes.Add(quote);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateUserQuoteAsync(UserQuote quote, CancellationToken ct)
    {
        _context.UserQuotes.Update(quote);
        await _context.SaveChangesAsync(ct);
    }

    public async Task SoftDeleteUserQuoteAsync(Guid id, CancellationToken ct)
    {
        var it = await _context.UserQuotes.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (it is null) return;
        it.IsAktiv = false;
        await _context.SaveChangesAsync(ct);
    }

    public async Task RestoreUserQuoteAsync(Guid id, CancellationToken ct)
    {
        var it = await _context.UserQuotes.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (it is null) return;
        it.IsAktiv = true;
        await _context.SaveChangesAsync(ct);
    }
}

