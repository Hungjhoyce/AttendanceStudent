using Microsoft.AspNetCore.Identity;
using System;
using System.Threading.Tasks;

public static class RoleSeeder
{
    public static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager)
    {
        string[] roles = { "Admin", "Student", "Teacher", "Parent" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var identityRole = new IdentityRole<Guid>
                {
                    Name = role,
                    NormalizedName = role.ToUpper()
                };

                await roleManager.CreateAsync(identityRole);
            }
        }
    }
}
