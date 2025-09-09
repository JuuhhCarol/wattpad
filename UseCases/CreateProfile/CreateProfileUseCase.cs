using wattpad.Models;
using wattpad.Services.IPasswordServices;
using wattpad.Services.Profiles;

namespace wattpad.UseCases.CreateProfile;

public class CreateProfileUseCase
(
    IProfilesService profilesService,
    IPasswordService passwordService
)
{
    // public async Task<Result<CreateProfileResponse>> Do(CreateProfilePayload payload)
    // {
    //     Console.Write(payload);
    //     var user = new User
    //     {
    //         Username = payload.UserName,
    //         Password = passwordService.Hash(payload.Password),
    //         Email = payload.Email,
    //         ProfileBio = payload.ProfileBio,
    //     };

    //     await profilesService.Create(user);
    //     return Result<CreateProfileResponse>.Success(new());
    }

