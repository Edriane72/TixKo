using Microsoft.AspNetCore.Identity;

namespace TixKo.Data;

/// <summary>
/// Seeds the core TixKo authorization roles (Student, Organizer, and Admin) on application startup.
/// </summary>
public static class RoleSeeder
{
    public const string StudentRole = "Student";
    public const string OrganizerRole = "Organizer";
    public const string AdminRole = "Admin";
    public static readonly string[] AllRoles = [StudentRole, OrganizerRole, AdminRole];

    public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("RoleSeeder");

        try
        {
            foreach (var roleName in AllRoles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    var result = await roleManager.CreateAsync(new IdentityRole(roleName));
                    if (!result.Succeeded)
                    {
                        var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                        logger.LogError("Failed to seed role '{Role}': {Errors}", roleName, errors);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex,
                "Could not seed roles at startup. Ensure the SQL Server database is running and EF Core migrations have been applied (Update-Database).");
        }
    }
}
