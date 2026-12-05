using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using WebTailor.Api.Entities;

namespace WebTailor.Api.Data;

public static class AdminSeeder
{
    public static async Task SeedAsync(
        UserManager<AppUser> userManager,
        IConfiguration configuration)
    {
        var admins = await userManager
            .GetUsersInRoleAsync("Admin");

        if (admins.Count > 0)
        {
            return;
        }

        var username = configuration["AdminSeed:Username"];
        var password = configuration["AdminSeed:Password"];

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        var existingUser = await userManager
            .FindByNameAsync(username);

        if (existingUser is not null)
        {
            throw new InvalidOperationException(
                "Admin username is already in use.");
        }

        var admin = new AppUser
        {
            DisplayName = "System Administrator",
            UserName = username
        };

        var result = await userManager.CreateAsync(
            admin, password);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(", ",
                    result.Errors.Select(e => e.Description)));
        }

        var roleResult = await userManager.AddToRoleAsync(
            admin, "Admin");

        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(admin);

            throw new InvalidOperationException(
                "Unable to assign Admin role.");
        }
    }
}