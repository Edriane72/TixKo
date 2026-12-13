using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TixKo.Migrations;

/// <inheritdoc />
public partial class _20261213025122_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AspNetRoles",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUsers",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                AccessFailedCount = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUsers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Campuses",
            columns: table => new
            {
                CampusId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CampusName = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Campuses", x => x.CampusId);
            });

        migrationBuilder.CreateTable(
            name: "Categories",
            columns: table => new
            {
                CategoryId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CategoryName = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Categories", x => x.CategoryId);
            });

        migrationBuilder.CreateTable(
            name: "AspNetRoleClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserLogins",
            columns: table => new
            {
                LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                table.ForeignKey(
                    name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserRoles",
            columns: table => new
            {
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserTokens",
            columns: table => new
            {
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                table.ForeignKey(
                    name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Admins",
            columns: table => new
            {
                AdminId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                CampusId = table.Column<int>(type: "int", nullable: false),
                FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Admins", x => x.AdminId);
                table.ForeignKey(
                    name: "FK_Admins_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Admins_Campuses_CampusId",
                    column: x => x.CampusId,
                    principalTable: "Campuses",
                    principalColumn: "CampusId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Venues",
            columns: table => new
            {
                VenueId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                VenueName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CampusId = table.Column<int>(type: "int", nullable: false),
                VenueDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Venues", x => x.VenueId);
                table.ForeignKey(
                    name: "FK_Venues_Campuses_CampusId",
                    column: x => x.CampusId,
                    principalTable: "Campuses",
                    principalColumn: "CampusId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Attendees",
            columns: table => new
            {
                StudentNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                CampusId = table.Column<int>(type: "int", nullable: false),
                FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                PupEmail = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                PersonalEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Program = table.Column<string>(type: "nvarchar(max)", nullable: false),
                YearLevel = table.Column<int>(type: "int", nullable: false),
                Block = table.Column<string>(type: "nvarchar(max)", nullable: false),
                VerificationDocument = table.Column<string>(type: "nvarchar(max)", nullable: true),
                VerificationStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                VerifiedById = table.Column<int>(type: "int", nullable: true),
                VerifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Attendees", x => x.StudentNumber);
                table.ForeignKey(
                    name: "FK_Attendees_Admins_VerifiedById",
                    column: x => x.VerifiedById,
                    principalTable: "Admins",
                    principalColumn: "AdminId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Attendees_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Attendees_Campuses_CampusId",
                    column: x => x.CampusId,
                    principalTable: "Campuses",
                    principalColumn: "CampusId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Organizers",
            columns: table => new
            {
                OrganizerId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                OrganizerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                College = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CampusId = table.Column<int>(type: "int", nullable: false),
                VerificationStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                VerifiedById = table.Column<int>(type: "int", nullable: true),
                VerifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Organizers", x => x.OrganizerId);
                table.ForeignKey(
                    name: "FK_Organizers_Admins_VerifiedById",
                    column: x => x.VerifiedById,
                    principalTable: "Admins",
                    principalColumn: "AdminId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Organizers_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Organizers_Campuses_CampusId",
                    column: x => x.CampusId,
                    principalTable: "Campuses",
                    principalColumn: "CampusId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Seats",
            columns: table => new
            {
                SeatId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                VenueId = table.Column<int>(type: "int", nullable: false),
                Section = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                RowLabel = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                SeatNumber = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Seats", x => x.SeatId);
                table.ForeignKey(
                    name: "FK_Seats_Venues_VenueId",
                    column: x => x.VenueId,
                    principalTable: "Venues",
                    principalColumn: "VenueId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Events",
            columns: table => new
            {
                EventId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                OrganizerId = table.Column<int>(type: "int", nullable: false),
                VenueId = table.Column<int>(type: "int", nullable: false),
                CategoryId = table.Column<int>(type: "int", nullable: false),
                EventName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                EventDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                EligibilityDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                StartDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                EventStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                RegistrationDeadline = table.Column<DateTime>(type: "datetime2", nullable: false),
                Capacity = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Events", x => x.EventId);
                table.ForeignKey(
                    name: "FK_Events_Categories_CategoryId",
                    column: x => x.CategoryId,
                    principalTable: "Categories",
                    principalColumn: "CategoryId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Events_Organizers_OrganizerId",
                    column: x => x.OrganizerId,
                    principalTable: "Organizers",
                    principalColumn: "OrganizerId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Events_Venues_VenueId",
                    column: x => x.VenueId,
                    principalTable: "Venues",
                    principalColumn: "VenueId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Orders",
            columns: table => new
            {
                OrderId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                StudentNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                AttendeeStudentNumber = table.Column<string>(type: "nvarchar(20)", nullable: true),
                EventId = table.Column<int>(type: "int", nullable: false),
                OrderReferenceCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                OrderDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                OrderAmount = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                PaymentDueAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                OrderStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Orders", x => x.OrderId);
                table.ForeignKey(
                    name: "FK_Orders_Attendees_AttendeeStudentNumber",
                    column: x => x.AttendeeStudentNumber,
                    principalTable: "Attendees",
                    principalColumn: "StudentNumber",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Orders_Events_EventId",
                    column: x => x.EventId,
                    principalTable: "Events",
                    principalColumn: "EventId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "TicketTypes",
            columns: table => new
            {
                TicketTypeId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                EventId = table.Column<int>(type: "int", nullable: false),
                TicketTier = table.Column<string>(type: "nvarchar(max)", nullable: false),
                TicketTierDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Price = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                QuantityTotal = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TicketTypes", x => x.TicketTypeId);
                table.ForeignKey(
                    name: "FK_TicketTypes_Events_EventId",
                    column: x => x.EventId,
                    principalTable: "Events",
                    principalColumn: "EventId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Payments",
            columns: table => new
            {
                PaymentId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                OrderId = table.Column<int>(type: "int", nullable: false),
                AmountPaid = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                ReferenceCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ProofOfPayment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PaidAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                PaymentMethod = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                PaymentStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                VerifiedById = table.Column<int>(type: "int", nullable: true),
                VerifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Payments", x => x.PaymentId);
                table.ForeignKey(
                    name: "FK_Payments_Orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "Orders",
                    principalColumn: "OrderId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Payments_Organizers_VerifiedById",
                    column: x => x.VerifiedById,
                    principalTable: "Organizers",
                    principalColumn: "OrganizerId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "EventSeats",
            columns: table => new
            {
                EventSeatId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                EventId = table.Column<int>(type: "int", nullable: false),
                SeatId = table.Column<int>(type: "int", nullable: false),
                TicketTypeId = table.Column<int>(type: "int", nullable: false),
                AvailabilityStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                ReservedUntil = table.Column<DateTime>(type: "datetime2", nullable: true),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EventSeats", x => x.EventSeatId);
                table.ForeignKey(
                    name: "FK_EventSeats_Events_EventId",
                    column: x => x.EventId,
                    principalTable: "Events",
                    principalColumn: "EventId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_EventSeats_Seats_SeatId",
                    column: x => x.SeatId,
                    principalTable: "Seats",
                    principalColumn: "SeatId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_EventSeats_TicketTypes_TicketTypeId",
                    column: x => x.TicketTypeId,
                    principalTable: "TicketTypes",
                    principalColumn: "TicketTypeId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "OrderItems",
            columns: table => new
            {
                OrderItemId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                OrderId = table.Column<int>(type: "int", nullable: false),
                TicketTypeId = table.Column<int>(type: "int", nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                UnitPrice = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrderItems", x => x.OrderItemId);
                table.ForeignKey(
                    name: "FK_OrderItems_Orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "Orders",
                    principalColumn: "OrderId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_OrderItems_TicketTypes_TicketTypeId",
                    column: x => x.TicketTypeId,
                    principalTable: "TicketTypes",
                    principalColumn: "TicketTypeId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Registrations",
            columns: table => new
            {
                RegistrationId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                OrderItemId = table.Column<int>(type: "int", nullable: false),
                EventId = table.Column<int>(type: "int", nullable: false),
                StudentNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                AttendeeStudentNumber = table.Column<string>(type: "nvarchar(20)", nullable: true),
                EventSeatId = table.Column<int>(type: "int", nullable: false),
                RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                RegistrationStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                CancelledAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Registrations", x => x.RegistrationId);
                table.ForeignKey(
                    name: "FK_Registrations_Attendees_AttendeeStudentNumber",
                    column: x => x.AttendeeStudentNumber,
                    principalTable: "Attendees",
                    principalColumn: "StudentNumber",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Registrations_EventSeats_EventSeatId",
                    column: x => x.EventSeatId,
                    principalTable: "EventSeats",
                    principalColumn: "EventSeatId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Registrations_Events_EventId",
                    column: x => x.EventId,
                    principalTable: "Events",
                    principalColumn: "EventId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Registrations_OrderItems_OrderItemId",
                    column: x => x.OrderItemId,
                    principalTable: "OrderItems",
                    principalColumn: "OrderItemId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Tickets",
            columns: table => new
            {
                TicketId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RegistrationId = table.Column<int>(type: "int", nullable: false),
                TicketCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                QrCodeToken = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                TicketStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                IssuedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                CancelledAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Tickets", x => x.TicketId);
                table.ForeignKey(
                    name: "FK_Tickets_Registrations_RegistrationId",
                    column: x => x.RegistrationId,
                    principalTable: "Registrations",
                    principalColumn: "RegistrationId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "CheckIns",
            columns: table => new
            {
                CheckInId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                TicketId = table.Column<int>(type: "int", nullable: true),
                CheckInTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                ScannedById = table.Column<int>(type: "int", nullable: false),
                ScanResult = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CheckIns", x => x.CheckInId);
                table.ForeignKey(
                    name: "FK_CheckIns_Organizers_ScannedById",
                    column: x => x.ScannedById,
                    principalTable: "Organizers",
                    principalColumn: "OrganizerId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_CheckIns_Tickets_TicketId",
                    column: x => x.TicketId,
                    principalTable: "Tickets",
                    principalColumn: "TicketId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Admins_CampusId",
            table: "Admins",
            column: "CampusId");

        migrationBuilder.CreateIndex(
            name: "IX_Admins_UserId",
            table: "Admins",
            column: "UserId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AspNetRoleClaims_RoleId",
            table: "AspNetRoleClaims",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "RoleNameIndex",
            table: "AspNetRoles",
            column: "NormalizedName",
            unique: true,
            filter: "[NormalizedName] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserClaims_UserId",
            table: "AspNetUserClaims",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserLogins_UserId",
            table: "AspNetUserLogins",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserRoles_RoleId",
            table: "AspNetUserRoles",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "EmailIndex",
            table: "AspNetUsers",
            column: "NormalizedEmail");

        migrationBuilder.CreateIndex(
            name: "UserNameIndex",
            table: "AspNetUsers",
            column: "NormalizedUserName",
            unique: true,
            filter: "[NormalizedUserName] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Attendees_CampusId",
            table: "Attendees",
            column: "CampusId");

        migrationBuilder.CreateIndex(
            name: "IX_Attendees_PupEmail",
            table: "Attendees",
            column: "PupEmail",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Attendees_UserId",
            table: "Attendees",
            column: "UserId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Attendees_VerifiedById",
            table: "Attendees",
            column: "VerifiedById");

        migrationBuilder.CreateIndex(
            name: "IX_CheckIns_ScannedById",
            table: "CheckIns",
            column: "ScannedById");

        migrationBuilder.CreateIndex(
            name: "IX_CheckIns_TicketId",
            table: "CheckIns",
            column: "TicketId");

        migrationBuilder.CreateIndex(
            name: "IX_Events_CategoryId",
            table: "Events",
            column: "CategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_Events_OrganizerId",
            table: "Events",
            column: "OrganizerId");

        migrationBuilder.CreateIndex(
            name: "IX_Events_VenueId",
            table: "Events",
            column: "VenueId");

        migrationBuilder.CreateIndex(
            name: "IX_EventSeats_EventId_SeatId",
            table: "EventSeats",
            columns: new[] { "EventId", "SeatId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_EventSeats_SeatId",
            table: "EventSeats",
            column: "SeatId");

        migrationBuilder.CreateIndex(
            name: "IX_EventSeats_TicketTypeId",
            table: "EventSeats",
            column: "TicketTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_OrderItems_OrderId",
            table: "OrderItems",
            column: "OrderId");

        migrationBuilder.CreateIndex(
            name: "IX_OrderItems_TicketTypeId",
            table: "OrderItems",
            column: "TicketTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_AttendeeStudentNumber",
            table: "Orders",
            column: "AttendeeStudentNumber");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_EventId",
            table: "Orders",
            column: "EventId");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_OrderReferenceCode",
            table: "Orders",
            column: "OrderReferenceCode",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Organizers_CampusId",
            table: "Organizers",
            column: "CampusId");

        migrationBuilder.CreateIndex(
            name: "IX_Organizers_UserId",
            table: "Organizers",
            column: "UserId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Organizers_VerifiedById",
            table: "Organizers",
            column: "VerifiedById");

        migrationBuilder.CreateIndex(
            name: "IX_Payments_OrderId",
            table: "Payments",
            column: "OrderId");

        migrationBuilder.CreateIndex(
            name: "IX_Payments_VerifiedById",
            table: "Payments",
            column: "VerifiedById");

        migrationBuilder.CreateIndex(
            name: "IX_Registrations_AttendeeStudentNumber",
            table: "Registrations",
            column: "AttendeeStudentNumber");

        migrationBuilder.CreateIndex(
            name: "IX_Registrations_EventId_StudentNumber",
            table: "Registrations",
            columns: new[] { "EventId", "StudentNumber" },
            unique: true,
            filter: "[RegistrationStatus] <> 'Cancelled'");

        migrationBuilder.CreateIndex(
            name: "IX_Registrations_EventSeatId",
            table: "Registrations",
            column: "EventSeatId",
            unique: true,
            filter: "[RegistrationStatus] <> 'Cancelled'");

        migrationBuilder.CreateIndex(
            name: "IX_Registrations_OrderItemId",
            table: "Registrations",
            column: "OrderItemId");

        migrationBuilder.CreateIndex(
            name: "IX_Seats_VenueId_Section_RowLabel_SeatNumber",
            table: "Seats",
            columns: new[] { "VenueId", "Section", "RowLabel", "SeatNumber" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Tickets_QrCodeToken",
            table: "Tickets",
            column: "QrCodeToken",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Tickets_RegistrationId",
            table: "Tickets",
            column: "RegistrationId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Tickets_TicketCode",
            table: "Tickets",
            column: "TicketCode",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TicketTypes_EventId",
            table: "TicketTypes",
            column: "EventId");

        migrationBuilder.CreateIndex(
            name: "IX_Venues_CampusId",
            table: "Venues",
            column: "CampusId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AspNetRoleClaims");

        migrationBuilder.DropTable(
            name: "AspNetUserClaims");

        migrationBuilder.DropTable(
            name: "AspNetUserLogins");

        migrationBuilder.DropTable(
            name: "AspNetUserRoles");

        migrationBuilder.DropTable(
            name: "AspNetUserTokens");

        migrationBuilder.DropTable(
            name: "CheckIns");

        migrationBuilder.DropTable(
            name: "Payments");

        migrationBuilder.DropTable(
            name: "AspNetRoles");

        migrationBuilder.DropTable(
            name: "Tickets");

        migrationBuilder.DropTable(
            name: "Registrations");

        migrationBuilder.DropTable(
            name: "EventSeats");

        migrationBuilder.DropTable(
            name: "OrderItems");

        migrationBuilder.DropTable(
            name: "Seats");

        migrationBuilder.DropTable(
            name: "Orders");

        migrationBuilder.DropTable(
            name: "TicketTypes");

        migrationBuilder.DropTable(
            name: "Attendees");

        migrationBuilder.DropTable(
            name: "Events");

        migrationBuilder.DropTable(
            name: "Categories");

        migrationBuilder.DropTable(
            name: "Organizers");

        migrationBuilder.DropTable(
            name: "Venues");

        migrationBuilder.DropTable(
            name: "Admins");

        migrationBuilder.DropTable(
            name: "AspNetUsers");

        migrationBuilder.DropTable(
            name: "Campuses");
    }
}
