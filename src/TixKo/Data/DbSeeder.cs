using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TixKo.Models;
using TixKo.Services;

namespace TixKo.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<ApplicationDbContext>();
            await context.Database.MigrateAsync();

            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            foreach (var role in new[] { "Student", "Organizer" })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            if (!await context.Campuses.AnyAsync())
            {
                // Saved one by one so the IDs follow this order.
                foreach (var (campus, venue) in new[]
                {
                    ("Sta. Mesa Main", "PUP Bulwagang Balagtas"),
                    ("CEA", "CEA Amphitheater"),
                    ("COC", "COC Auditorium"),
                    ("Hasmin", "Hasmin Hall"),
                    ("Taguig", "Taguig Gymnasium"),
                    ("San Juan", "San Juan Hall")
                })
                {
                    context.Venues.Add(new Venue { VenueName = venue, Campus = new Campus { CampusName = campus } });
                    await context.SaveChangesAsync();
                }
            }

            if (!await context.Categories.AnyAsync())
            {
                context.Categories.AddRange(
                    new Category { CategoryName = "Academic & Seminars" },
                    new Category { CategoryName = "Student Org & Council" },
                    new Category { CategoryName = "Tech & Hackathons" },
                    new Category { CategoryName = "Culture & Arts" },
                    new Category { CategoryName = "Sports & Athletics" });
                await context.SaveChangesAsync();
            }

            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            var mainCampus = await context.Campuses.FirstAsync(c => c.CampusName == "Sta. Mesa Main");

            var mainCampus = await context.Campuses.OrderBy(c => c.CampusId).FirstAsync();


            var organizerUser = await EnsureUserAsync(userManager, "organizer.demo@iskolarngbayan.pup.edu.ph", "Organizer");
            var organizer = await context.Organizers.FirstOrDefaultAsync(o => o.UserId == organizerUser.Id);
            if (organizer == null)
            {
                organizer = new Organizer
                {
                    UserId = organizerUser.Id,
                    OrganizerName = "PUP Central Student Council",
                    College = "Office of Student Affairs",
                    CampusId = mainCampus.CampusId,
                    VerificationStatus = VerificationStatus.Verified
                };
                context.Organizers.Add(organizer);
                await context.SaveChangesAsync();
            }

            var studentUser = await EnsureUserAsync(userManager, "student.demo@iskolarngbayan.pup.edu.ph", "Student");
            if (!await context.Attendees.AnyAsync(a => a.UserId == studentUser.Id))
            {
                context.Attendees.Add(new Attendee
                {
                    StudentNumber = "2023-01234-MN-0",
                    UserId = studentUser.Id,
                    CampusId = mainCampus.CampusId,
                    FirstName = "Juan",
                    LastName = "Dela Cruz",
                    PupEmail = studentUser.Email!,
                    Program = "BSCS",
                    YearLevel = 3,
                    Block = "1",
                    VerificationStatus = VerificationStatus.Verified
                });
                await context.SaveChangesAsync();
            }

            if (!await context.Events.AnyAsync())
            {
                await AddEventAsync(context, organizer, "PUP Bulwagang Balagtas", "Tech & Hackathons",
                    "PUP Iskolar Tech Summit 2026",
                    "Annual inter-college software engineering, AI, and systems architecture showcase at Sta. Mesa.",
                    "Open to all PUP campus branches",
                    DateTime.Today.AddDays(10).AddHours(9), 7,
                    ("Iskolar General Pass", "FREE", 0m, 150),
                    ("Workshop Front-Row", "PRIORITY", 50m, 30));

                await AddEventAsync(context, organizer, "CEA Amphitheater", "Student Org & Council",
                    "CEA Engineering Design Expo",
                    "Capstone hardware prototypes and robotics demonstrations.",
                    "CEA and Main Campus students",
                    DateTime.Today.AddDays(16).AddHours(13), 4,
                    ("CEA Line Boarding Pass", "CEA LINE", 0m, 80));
            }
        }

        private static async Task<ApplicationUser> EnsureUserAsync(
            UserManager<ApplicationUser> userManager, string email, string role)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user != null) return user;

            user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
            var created = await userManager.CreateAsync(user, "TixKo123");
            if (!created.Succeeded)
            {
                throw new InvalidOperationException($"Could not seed demo user {email}.");
            }

            await userManager.AddToRoleAsync(user, role);
            return user;
        }

        private static async Task AddEventAsync(
            ApplicationDbContext context, Organizer organizer, string venueName, string categoryName,
            string name, string description, string eligibility, DateTime start, int hours,
            params (string Name, string Note, decimal Price, int Seats)[] tiers)
        {
            var venue = await context.Venues.FirstAsync(v => v.VenueName == venueName);
            var category = await context.Categories.FirstAsync(c => c.CategoryName == categoryName);

            var ev = new Event
            {
                OrganizerId = organizer.OrganizerId,
                VenueId = venue.VenueId,
                CategoryId = category.CategoryId,
                EventName = name,
                EventDescription = description,
                EligibilityDescription = eligibility,
                StartDateTime = start,
                EndDateTime = start.AddHours(hours),
                RegistrationDeadline = start.AddDays(-1),
                EventStatus = EventStatus.Published,
                Capacity = tiers.Sum(t => t.Seats),
                TicketTypes = tiers.Select(t => new TicketType
                {
                    TicketTier = t.Name,
                    TicketTierDescription = t.Note,
                    Price = t.Price,
                    QuantityTotal = t.Seats
                }).ToList()
            };

            context.Events.Add(ev);
            await context.SaveChangesAsync();

            foreach (var tier in ev.TicketTypes.ToList())
            {
                await Booking.SyncSeatsAsync(context, ev.VenueId, tier);
            }
        }
    }
}
