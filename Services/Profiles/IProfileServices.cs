using wattpad.Models;

namespace wattpad.Services.Profiles;

public interface IProfilesService
{
    Task<User> FindByLogin(string login);
    Task<Guid> Create(User profile);
}