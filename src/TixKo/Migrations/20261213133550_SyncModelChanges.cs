using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TixKo.Migrations;

/// <inheritdoc />
public partial class _20261213133550_SyncModelChanges : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Orders_Attendees_AttendeeStudentNumber",
            table: "Orders");

        migrationBuilder.DropForeignKey(
            name: "FK_Registrations_Attendees_AttendeeStudentNumber",
            table: "Registrations");

        migrationBuilder.DropIndex(
            name: "IX_Registrations_AttendeeStudentNumber",
            table: "Registrations");

        migrationBuilder.DropIndex(
            name: "IX_Orders_AttendeeStudentNumber",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "AttendeeStudentNumber",
            table: "Registrations");

        migrationBuilder.DropColumn(
            name: "AttendeeStudentNumber",
            table: "Orders");

        migrationBuilder.CreateIndex(
            name: "IX_Registrations_StudentNumber",
            table: "Registrations",
            column: "StudentNumber");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_StudentNumber",
            table: "Orders",
            column: "StudentNumber");

        migrationBuilder.AddForeignKey(
            name: "FK_Orders_Attendees_StudentNumber",
            table: "Orders",
            column: "StudentNumber",
            principalTable: "Attendees",
            principalColumn: "StudentNumber",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Registrations_Attendees_StudentNumber",
            table: "Registrations",
            column: "StudentNumber",
            principalTable: "Attendees",
            principalColumn: "StudentNumber",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Orders_Attendees_StudentNumber",
            table: "Orders");

        migrationBuilder.DropForeignKey(
            name: "FK_Registrations_Attendees_StudentNumber",
            table: "Registrations");

        migrationBuilder.DropIndex(
            name: "IX_Registrations_StudentNumber",
            table: "Registrations");

        migrationBuilder.DropIndex(
            name: "IX_Orders_StudentNumber",
            table: "Orders");

        migrationBuilder.AddColumn<string>(
            name: "AttendeeStudentNumber",
            table: "Registrations",
            type: "nvarchar(20)",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "AttendeeStudentNumber",
            table: "Orders",
            type: "nvarchar(20)",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Registrations_AttendeeStudentNumber",
            table: "Registrations",
            column: "AttendeeStudentNumber");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_AttendeeStudentNumber",
            table: "Orders",
            column: "AttendeeStudentNumber");

        migrationBuilder.AddForeignKey(
            name: "FK_Orders_Attendees_AttendeeStudentNumber",
            table: "Orders",
            column: "AttendeeStudentNumber",
            principalTable: "Attendees",
            principalColumn: "StudentNumber",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Registrations_Attendees_AttendeeStudentNumber",
            table: "Registrations",
            column: "AttendeeStudentNumber",
            principalTable: "Attendees",
            principalColumn: "StudentNumber",
            onDelete: ReferentialAction.Restrict);
    }
}
