using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SPMD.Migrations
{
    /// <inheritdoc />
    public partial class RefineDispensingAndConcurrency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM [DispensingRecord]");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "PrescriptionItem",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "MedicineBatch",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AlterColumn<int>(
                name: "PharmacistId",
                table: "DispensingRecord",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "DispensedByUserId",
                table: "DispensingRecord",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DoctorId",
                table: "DispensingRecord",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DispensingRecord_DispensedByUserId",
                table: "DispensingRecord",
                column: "DispensedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_DispensingRecord_DoctorId",
                table: "DispensingRecord",
                column: "DoctorId");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DispensingRecord_Doctors_DoctorId",
                table: "DispensingRecord");

            migrationBuilder.DropForeignKey(
                name: "FK_DispensingRecord_User_DispensedByUserId",
                table: "DispensingRecord");

            migrationBuilder.DropIndex(
                name: "IX_DispensingRecord_DispensedByUserId",
                table: "DispensingRecord");

            migrationBuilder.DropIndex(
                name: "IX_DispensingRecord_DoctorId",
                table: "DispensingRecord");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "PrescriptionItem");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "MedicineBatch");

            migrationBuilder.DropColumn(
                name: "DispensedByUserId",
                table: "DispensingRecord");

            migrationBuilder.DropColumn(
                name: "DoctorId",
                table: "DispensingRecord");

            migrationBuilder.AlterColumn<int>(
                name: "PharmacistId",
                table: "DispensingRecord",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
