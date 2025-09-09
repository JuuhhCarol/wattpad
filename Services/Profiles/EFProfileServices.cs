using Microsoft.EntityFrameworkCore;
using wattpad.Models;

namespace wattpad.Services.Profiles;

public class EFProfileService(wattpadDbContext ctx) : IProfilesService
{
    public async Task<Guid> Create(User profile)
    {
        ctx.Users.Add(profile);
        await ctx.SaveChangesAsync();
        return profile.UserId;
    }

    public async Task<User> FindByLogin(string login)
    {
        var profile = await ctx.Users.FirstOrDefaultAsync(
            p => p.Username == login || p.Email == login
        );
        return profile;
    }
}
