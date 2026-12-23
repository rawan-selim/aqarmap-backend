using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AqarmapApi.Migrations
{
    /// <inheritdoc />
    public partial class AddCityCountyAndUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AppointmentDate",
                table: "ViewingAppointments");

            migrationBuilder.RenameColumn(
                name: "Location",
                table: "Properties",
                newName: "Neighborhood");

            migrationBuilder.AddColumn<DateOnly>(
                name: "PreferredDate",
                table: "ViewingAppointments",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<string>(
                name: "TimeSlot",
                table: "ViewingAppointments",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "Properties",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PreferredDate",
                table: "ViewingAppointments");

            migrationBuilder.DropColumn(
                name: "TimeSlot",
                table: "ViewingAppointments");

            migrationBuilder.DropColumn(
                name: "City",
                table: "Properties");

            migrationBuilder.RenameColumn(
                name: "Neighborhood",
                table: "Properties",
                newName: "Location");

            migrationBuilder.AddColumn<DateTime>(
                name: "AppointmentDate",
                table: "ViewingAppointments",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
