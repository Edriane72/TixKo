using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TixKo.Models;

namespace TixKo.Data;

/// <summary>
/// Seeds starter data: campuses, categories, one venue (100 seats) per campus, and a test admin.
/// Safe to run on every startup; each step skips if its data already exists.
/// </summary>
public static class DbSeeder
{
    // DEV ONLY. Change or remove before any real deployment.
    private const string AdminEmail = "admin@tixko.test";
    private const string AdminPassword = "Admin123";

    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

        try
        {
            await SeedCampusesAsync(context);
            await SeedCategoriesAsync(context);
            await SeedVenuesAndSeatsAsync(context);
            await SeedAdminAsync(context, userManager, logger);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex,
                "Could not seed data at startup. Ensure the database exists and migrations have been applied.");
        }
    }

    private static async Task SeedCampusesAsync(ApplicationDbContext context)
    {
        if (await context.Campuses.AnyAsync()) return;

        string[] names =
        {
            "Sta. Mesa (Main)", "San Juan", "Taguig",
            "Quezon City", "Parañaque", "Caloocan"
        };

        context.Campuses.AddRange(names.Select(n => new Campus { CampusName = n }));
        await context.SaveChangesAsync();
    }

    private static async Task SeedCategoriesAsync(ApplicationDbContext context)
    {
        if (await context.Categories.AnyAsync()) return;

        string[] names = { "Seminar", "Concert", "Job Fair", "Org Fair", "General" };

        context.Categories.AddRange(names.Select(n => new Category { CategoryName = n }));
        await context.SaveChangesAsync();
    }

    private static async Task SeedVenuesAndSeatsAsync(ApplicationDbContext context)
    {
        if (await context.Venues.AnyAsync()) return;

        var campuses = await context.Campuses.ToListAsync();

        foreach (var campus in campuses)
        {
            var venue = new Venue
            {
                VenueName = $"Main Hall - {campus.CampusName}",
                Campus = campus,
                VenueDescription = "Placeholder venue with 100 seats (10 rows x 10 seats)."
            };

            // Rows A-J, seats 1-10 = 100 seats
            for (var r = 0; r < 10; r++)
            {
                for (var n = 1; n <= 10; n++)
                {
                    venue.Seats.Add(new Seat
                    {
                        Section = "Main",
                        RowLabel = ((char)('A' + r)).ToString(),
                        SeatNumber = n.ToString()
                    });
                }
            }

            context.Venues.Add(venue);
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedAdminAsync(
        ApplicationDbContext context, UserManager<ApplicationUser> userManager, ILogger logger)
    {
        var user = await userManager.FindByEmailAsync(AdminEmail);

        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = AdminEmail,
                Email = AdminEmail,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user, AdminPassword);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                logger.LogError("Failed to seed admin user: {Errors}", errors);
                return;
            }
        }

        if (!await userManager.IsInRoleAsync(user, RoleSeeder.AdminRole))
            await userManager.AddToRoleAsync(user, RoleSeeder.AdminRole);

        if (!await context.Admins.AnyAsync(a => a.UserId == user.Id))
        {
            var campus = await context.Campuses.OrderBy(c => c.CampusId).FirstAsync();

            context.Admins.Add(new Admin
            {
                UserId = user.Id,
                CampusId = campus.CampusId,
                FullName = "Test Admin",
                Status = ActiveStatus.Active
            });
            await context.SaveChangesAsync();
        }
    }
}