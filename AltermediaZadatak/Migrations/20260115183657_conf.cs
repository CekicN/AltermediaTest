using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AltermediaZadatak.Migrations
{
    /// <inheritdoc />
    public partial class conf : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NewspaperLocks_Newspapers_UserId",
                table: "NewspaperLocks");

            migrationBuilder.CreateIndex(
                name: "IX_NewspaperLocks_NewspaperId",
                table: "NewspaperLocks",
                column: "NewspaperId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_NewspaperLocks_Newspapers_NewspaperId",
                table: "NewspaperLocks",
                column: "NewspaperId",
                principalTable: "Newspapers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NewspaperLocks_Newspapers_NewspaperId",
                table: "NewspaperLocks");

            migrationBuilder.DropIndex(
                name: "IX_NewspaperLocks_NewspaperId",
                table: "NewspaperLocks");

            migrationBuilder.AddForeignKey(
                name: "FK_NewspaperLocks_Newspapers_UserId",
                table: "NewspaperLocks",
                column: "UserId",
                principalTable: "Newspapers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
