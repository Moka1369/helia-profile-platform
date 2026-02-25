using MediatR;
using AutoMapper;
using Helia.Application.Interfaces;
using Helia.Domain.Entities; 

namespace Helia.Application.Features.UserProfiles.Commands.UpdateUserProfile;

public class UpdateUserProfileHandler : IRequestHandler<UpdateUserProfileCommand>
{
    private readonly IUserService _service;
    private readonly IMapper _mapper;

    public UpdateUserProfileHandler(IUserService service, IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    public async Task Handle(UpdateUserProfileCommand request, CancellationToken ct)
    {
        var profile = await _service.GetUserProfileByUserIdAsync(request.Model.UserId, ct);
        if (profile is null)
        {
            // neues Profil erstellen, falls noch nicht existiert
            profile = _mapper.Map<UserProfile>(request.Model);
            await _service.AddUserProfileAsync(profile, ct);
            return;
        }

        _mapper.Map(request.Model, profile);
        await _service.UpdateUserProfileAsync(profile, ct);
    }
}