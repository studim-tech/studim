using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Studim.Api.Migrations
{
    /// <inheritdoc />
    public partial class curator_user_relations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Curators_CuratorId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_CuratorId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CuratorId",
                table: "Users");

            migrationBuilder.AddColumn<long>(
                name: "UserId",
                table: "Curators",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_Curators_UserId",
                table: "Curators",
                column: "UserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Curators_Users_UserId",
                table: "Curators",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Curators_Users_UserId",
                table: "Curators");

            migrationBuilder.DropIndex(
                name: "IX_Curators_UserId",
                table: "Curators");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Curators");

            migrationBuilder.AddColumn<long>(
                name: "CuratorId",
                table: "Users",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_CuratorId",
                table: "Users",
                column: "CuratorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Curators_CuratorId",
                table: "Users",
                column: "CuratorId",
                principalTable: "Curators",
                principalColumn: "Id");
        }
    }
}
