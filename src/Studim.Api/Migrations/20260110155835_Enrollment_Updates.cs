using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Studim.Api.Migrations
{
    /// <inheritdoc />
    public partial class Enrollment_Updates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Enrollments_Universities_UniversityId",
                table: "Enrollments");

            migrationBuilder.RenameColumn(
                name: "UniversityId",
                table: "Enrollments",
                newName: "SpecializationId");

            migrationBuilder.RenameIndex(
                name: "IX_Enrollments_UniversityId",
                table: "Enrollments",
                newName: "IX_Enrollments_SpecializationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollments_Specializations_SpecializationId",
                table: "Enrollments",
                column: "SpecializationId",
                principalTable: "Specializations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Enrollments_Specializations_SpecializationId",
                table: "Enrollments");

            migrationBuilder.RenameColumn(
                name: "SpecializationId",
                table: "Enrollments",
                newName: "UniversityId");

            migrationBuilder.RenameIndex(
                name: "IX_Enrollments_SpecializationId",
                table: "Enrollments",
                newName: "IX_Enrollments_UniversityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollments_Universities_UniversityId",
                table: "Enrollments",
                column: "UniversityId",
                principalTable: "Universities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
