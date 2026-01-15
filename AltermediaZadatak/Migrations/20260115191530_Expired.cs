using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AltermediaZadatak.Migrations
{
    /// <inheritdoc />
    public partial class Expired : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "Expired",
                table: "NewspaperLocks",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Expired",
                table: "NewspaperLocks");
        }
    }
}
