using MediatR;
using Helia.Application.Features.UserProfiles.Dtos;


namespace Helia.Application.Features.UserProfiles.Commands.UpdateUserProfile;

public record UpdateUserProfileCommand(UserProfileDto Model)
    : IRequest;