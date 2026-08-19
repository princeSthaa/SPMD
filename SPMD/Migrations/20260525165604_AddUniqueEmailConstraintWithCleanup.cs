using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SPMD.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueEmailConstraintWithCleanup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM [DispensingRecord]");
            migrationBuilder.Sql("DELETE FROM [AuditLog]");
            migrationBuilder.Sql("DELETE FROM [PrescriptionItem]");
            migrationBuilder.Sql("DELETE FROM [Prescription]");
            migrationBuilder.Sql("DELETE FROM [MedicineRequests]");
            migrationBuilder.Sql("DELETE FROM [AllergyRecord]");
            migrationBuilder.Sql("DELETE FROM [Patient]");
            migrationBuilder.Sql("DELETE FROM [Doctors]");
            migrationBuilder.Sql("DELETE FROM [Pharmacist]");
            migrationBuilder.Sql("DELETE FROM [User]");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "User",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_User_Email",
                table: "User",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_User_Email",
                table: "User");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "User",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
