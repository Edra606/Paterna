using PharmaKos.Application.Common;
using PharmaKos.Application.Users;

namespace PharmaKos.Application.Profiles;

/// <summary>What signed-in users can see and change about themselves.</summary>
public interface IProfileService
{
    Task<ProfileResponse> GetAsync(CurrentUser user);

    Task<ProfileResponse> UpdateAsync(UpdateUserRequest request, CurrentUser user);
}
