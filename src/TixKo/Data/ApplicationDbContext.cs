using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TixKo.Models;

namespace TixKo.Data;

/// <summary>
/// EF Core database context wired with ASP.NET Core Identity (ApplicationUser & IdentityRole).
/// Database Developer (Bolo) can register domain DbSets (Events, EventCategories, TicketTypes, TicketOrders) here.
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Domain DbSets to be added by Database Developer (Bolo):
    // public DbSet<EventCategory> EventCategories { get; set; }
    // public DbSet<Event> Events { get; set; }
    // public DbSet<TicketType> TicketTypes { get; set; }
    // public DbSet<TicketOrder> TicketOrders { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Always call base.OnModelCreating first so ASP.NET Core Identity tables are configured properly.
        base.OnModelCreating(builder);
    }
}
