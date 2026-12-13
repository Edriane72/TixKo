using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TixKo.Models;

namespace TixKo.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Campus> Campuses => Set<Campus>();
        public DbSet<Admin> Admins => Set<Admin>();
        public DbSet<Attendee> Attendees => Set<Attendee>();
        public DbSet<Organizer> Organizers => Set<Organizer>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Venue> Venues => Set<Venue>();
        public DbSet<Seat> Seats => Set<Seat>();
        public DbSet<Event> Events => Set<Event>();
        public DbSet<TicketType> TicketTypes => Set<TicketType>();
        public DbSet<EventSeat> EventSeats => Set<EventSeat>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Registration> Registrations => Set<Registration>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<Ticket> Tickets => Set<Ticket>();
        public DbSet<CheckIn> CheckIns => Set<CheckIn>();

        // Store every enum as readable text (e.g. 'Cancelled') instead of a number
        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<Enum>()
                .HaveConversion<string>()
                .HaveMaxLength(30);
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Attendee: string primary key, one login account each
            builder.Entity<Attendee>(e =>
            {
                e.HasKey(a => a.StudentNumber);
                e.Property(a => a.StudentNumber).HasMaxLength(20);
                e.Property(a => a.PupEmail).HasMaxLength(150);
                e.HasIndex(a => a.PupEmail).IsUnique();
                e.HasIndex(a => a.UserId).IsUnique();
                e.HasOne(a => a.VerifiedBy).WithMany().HasForeignKey(a => a.VerifiedById);
            });

            builder.Entity<Organizer>(e =>
            {
                e.HasIndex(o => o.UserId).IsUnique();
                e.HasOne(o => o.VerifiedBy).WithMany().HasForeignKey(o => o.VerifiedById);
            });

            builder.Entity<Admin>(e =>
            {
                e.HasIndex(a => a.UserId).IsUnique();
            });

            // Buyer and ticket-holder keys must match the Attendee key length
            builder.Entity<Order>(e =>
            {
                e.Property(o => o.StudentNumber).HasMaxLength(20);
                e.Property(o => o.OrderReferenceCode).HasMaxLength(30);
                e.HasIndex(o => o.OrderReferenceCode).IsUnique();
                e.Property(o => o.OrderAmount).HasPrecision(10, 2);
            });

            builder.Entity<Registration>(e =>
            {
                e.Property(r => r.StudentNumber).HasMaxLength(20);

                // Unique only while the registration is NOT cancelled,
                // so a cancelled seat can be booked again
                e.HasIndex(r => r.EventSeatId)
                    .IsUnique()
                    .HasFilter("[RegistrationStatus] <> 'Cancelled'");

                e.HasIndex(r => new { r.EventId, r.StudentNumber })
                    .IsUnique()
                    .HasFilter("[RegistrationStatus] <> 'Cancelled'");
            });

            builder.Entity<Seat>(e =>
            {
                e.Property(s => s.Section).HasMaxLength(30);
                e.Property(s => s.RowLabel).HasMaxLength(10);
                e.Property(s => s.SeatNumber).HasMaxLength(10);
                e.HasIndex(s => new { s.VenueId, s.Section, s.RowLabel, s.SeatNumber }).IsUnique();
            });

            builder.Entity<EventSeat>(e =>
            {
                e.Property(s => s.RowVersion).IsRowVersion();
                e.HasIndex(s => new { s.EventId, s.SeatId }).IsUnique();
            });

            builder.Entity<TicketType>().Property(t => t.Price).HasPrecision(10, 2);
            builder.Entity<OrderItem>().Property(i => i.UnitPrice).HasPrecision(10, 2);
            builder.Entity<Payment>().Property(p => p.AmountPaid).HasPrecision(10, 2);

            builder.Entity<Payment>()
                .HasOne(p => p.VerifiedBy).WithMany().HasForeignKey(p => p.VerifiedById);

            builder.Entity<Ticket>(e =>
            {
                e.Property(t => t.TicketCode).HasMaxLength(30);
                e.Property(t => t.QrCodeToken).HasMaxLength(100);
                e.HasIndex(t => t.TicketCode).IsUnique();
                e.HasIndex(t => t.QrCodeToken).IsUnique();
                e.HasOne(t => t.Registration)
                    .WithOne(r => r.Ticket)
                    .HasForeignKey<Ticket>(t => t.RegistrationId); // also makes it unique
            });

            builder.Entity<CheckIn>()
                .HasOne(c => c.ScannedBy).WithMany().HasForeignKey(c => c.ScannedById);

            builder.Entity<Order>()
                .HasOne(o => o.Attendee)
                .WithMany(a => a.Orders)
                .HasForeignKey(o => o.StudentNumber);

            builder.Entity<Registration>()
                .HasOne(r => r.Attendee)
                .WithMany(a => a.Registrations)
                .HasForeignKey(r => r.StudentNumber);

            // Avoid SQL Server "multiple cascade paths" errors:
            // no automatic cascade deletes on our own tables
            foreach (var fk in builder.Model.GetEntityTypes()
                .Where(t => t.ClrType.Namespace == "TixKo.Models")
                .SelectMany(t => t.GetForeignKeys()))
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
    }
}