using Helia.Domain.Entities;

namespace Helia.Application.Interfaces;

public interface IUserService
{
    Task<List<User>> GetAllUsersAsync(CancellationToken token);
    Task<User?> GetUserByIdAsync(Guid Id, CancellationToken token);
    Task AddUserAsync(User user, CancellationToken token);
    Task CreateIdentityForUserAsync(Guid domainUserId, string email, string password, bool isAdmin, CancellationToken token);
    Task UpdateUserAsync(User user, CancellationToken token);
    Task DeleteUserByIdAsync(Guid Id, CancellationToken token);
    Task<User?> GetUserByEmailAsync(string email, CancellationToken token);
    Task<UserProfile?> GetUserProfileByUserIdAsync(Guid userId, CancellationToken token);
    Task AddUserProfileAsync(UserProfile profile, CancellationToken token);
    Task UpdateUserProfileAsync(UserProfile profile, CancellationToken token);
    Task<List<Picture>> GetPicturesByUserIdAsync(Guid userId, CancellationToken ct);
    Task<Picture?> GetPictureByIdAsync(Guid pictureId, CancellationToken ct);
    Task AddPictureAsync(Picture pic, CancellationToken ct);
    Task UpdatePictureAsync(Picture pic, CancellationToken ct);
    Task DeletePictureByIdAsync(Guid pictureId, CancellationToken ct);
    Task RestorePictureAsync(Guid pictureId, CancellationToken ct);
    // Task<List<UserStat>> GetUserStatsAsync(Guid userId, CancellationToken ct);
    // Task<List<UserInterest>> GetUserInterestsAsync(Guid userId, CancellationToken ct);


    Task<List<UserStat>> GetUserStatsAsync(Guid userId, bool includeInactive, CancellationToken ct);
    Task<UserStat?> GetUserStatByIdAsync(Guid statId, CancellationToken ct);
    Task AddUserStatAsync(UserStat stat, CancellationToken ct);
    Task UpdateUserStatAsync(UserStat stat, CancellationToken ct);
    Task SoftDeleteUserStatAsync(Guid statId, CancellationToken ct);
    Task RestoreUserStatAsync(Guid statId, CancellationToken ct);

    Task<List<UserInterest>> GetUserInterestsAsync(Guid userId, bool includeInactive, CancellationToken ct);
    Task<UserInterest?> GetUserInterestByIdAsync(Guid interestId, CancellationToken ct);
    Task AddUserInterestAsync(UserInterest interest, CancellationToken ct);
    Task UpdateUserInterestAsync(UserInterest interest, CancellationToken ct);
    Task SoftDeleteUserInterestAsync(Guid interestId, CancellationToken ct);
    Task RestoreUserInterestAsync(Guid interestId, CancellationToken ct);

    Task<List<UserStoryItem>> GetUserStoryAsync(Guid userId, bool includeInactive, CancellationToken ct);
    Task<UserStoryItem?> GetUserStoryItemByIdAsync(Guid id, CancellationToken ct);
    Task AddUserStoryItemAsync(UserStoryItem item, CancellationToken ct);
    Task UpdateUserStoryItemAsync(UserStoryItem item, CancellationToken ct);
    Task SoftDeleteUserStoryItemAsync(Guid id, CancellationToken ct);
    Task RestoreUserStoryItemAsync(Guid id, CancellationToken ct);
    Task<List<UserQuote>> GetUserQuotesAsync(Guid userId, bool includeInactive, CancellationToken ct);
    Task<UserQuote?> GetUserQuoteByIdAsync(Guid id, CancellationToken ct);
    Task AddUserQuoteAsync(UserQuote quote, CancellationToken ct);
    Task UpdateUserQuoteAsync(UserQuote quote, CancellationToken ct);
    Task SoftDeleteUserQuoteAsync(Guid id, CancellationToken ct);
    Task RestoreUserQuoteAsync(Guid id, CancellationToken ct);

}
