using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Studim.Api.Migrations
{
    /// <inheritdoc />
    public partial class change_invitation_relations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Invitations_InvitationId",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_InvitationId",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Invitations_Token",
                table: "Invitations");

            migrationBuilder.DropColumn(
                name: "InvitationId",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "Token",
                table: "Invitations");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Invitations",
                newName: "State");

            migrationBuilder.AddColumn<long>(
                name: "InvitationId",
                table: "Users",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_Users_InvitationId",
                table: "Users",
                column: "InvitationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Invitations_InvitationId",
                table: "Users",
                column: "InvitationId",
                principalTable: "Invitations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Invitations_InvitationId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_InvitationId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "InvitationId",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "State",
                table: "Invitations",
                newName: "Status");

            migrationBuilder.AddColumn<long>(
                name: "InvitationId",
                table: "Students",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "Token",
                table: "Invitations",
                type: "character varying(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Students_InvitationId",
                table: "Students",
                column: "InvitationId");

            migrationBuilder.CreateIndex(
                name: "IX_Invitations_Token",
                table: "Invitations",
                column: "Token",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Invitations_InvitationId",
                table: "Students",
                column: "InvitationId",
                principalTable: "Invitations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
