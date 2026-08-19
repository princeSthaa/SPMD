using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SPMD.Migrations
{
    /// <inheritdoc />
    public partial class SyncAuditProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DispensingRecord_Doctors_DoctorId",
                table: "DispensingRecord");

            migrationBuilder.DropForeignKey(
                name: "FK_DispensingRecord_User_DispensedByUserId",
                table: "DispensingRecord");

            migrationBuilder.AddForeignKey(
                name: "FK_DispensingRecord_Doctors_DoctorId",
                table: "DispensingRecord",
                column: "DoctorId",
                principalTable: "Doctors",
                principalColumn: "DoctorId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DispensingRecord_User_DispensedByUserId",
                table: "DispensingRecord",
                column: "DispensedByUserId",
                principalTable: "User",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DispensingRecord_Doctors_DoctorId",
                table: "DispensingRecord");

            migrationBuilder.DropForeignKey(
                name: "FK_DispensingRecord_User_DispensedByUserId",
                table: "DispensingRecord");

            migrationBuilder.AddForeignKey(
                name: "FK_DispensingRecord_Doctors_DoctorId",
                table: "DispensingRecord",
                column: "DoctorId",
                principalTable: "Doctors",
                principalColumn: "DoctorId");

            migrationBuilder.AddForeignKey(
                name: "FK_DispensingRecord_User_DispensedByUserId",
                table: "DispensingRecord",
                column: "DispensedByUserId",
                principalTable: "User",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
