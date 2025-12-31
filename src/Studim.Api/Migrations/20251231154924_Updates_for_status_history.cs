using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Studim.Api.Migrations
{
    /// <inheritdoc />
    public partial class Updates_for_status_history : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ChangedAt",
                table: "StudentStatusHistory",
                newName: "CreatedAt");

            migrationBuilder.RenameIndex(
                name: "IX_StudentStatusHistory_ChangedAt",
                table: "StudentStatusHistory",
                newName: "IX_StudentStatusHistory_CreatedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "StudentStatusHistory",
                newName: "ChangedAt");

            migrationBuilder.RenameIndex(
                name: "IX_StudentStatusHistory_CreatedAt",
                table: "StudentStatusHistory",
                newName: "IX_StudentStatusHistory_ChangedAt");
        }
    }
}
