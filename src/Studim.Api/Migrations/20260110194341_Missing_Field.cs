using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Studim.Api.Migrations
{
    /// <inheritdoc />
    public partial class Missing_Field : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "CuratorId",
                table: "Students",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "DateOfBirth",
                table: "Students",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "Students",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateOnly>(
                name: "DeadlineAt",
                table: "DocumentTypes",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Stage",
                table: "DocumentTypes",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Students_CuratorId",
                table: "Students",
                column: "CuratorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Curators_CuratorId",
                table: "Students",
                column: "CuratorId",
                principalTable: "Curators",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Curators_CuratorId",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_CuratorId",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "CuratorId",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "DateOfBirth",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "DeadlineAt",
                table: "DocumentTypes");

            migrationBuilder.DropColumn(
                name: "Stage",
                table: "DocumentTypes");
        }
    }
}
