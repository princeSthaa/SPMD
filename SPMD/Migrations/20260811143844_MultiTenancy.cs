using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SPMD.Migrations
{
    /// <inheritdoc />
    public partial class MultiTenancy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "User",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "Supplier",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "PurchaseOrderItem",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "PurchaseOrder",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "PrescriptionItem",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "Prescription",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "Pharmacist",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "Patient",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "MedicineRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "MedicineCategory",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "MedicineBatch",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "Medicine",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "Manufacturer",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "GoodsReceipt",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "GenericName",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "DrugInteractions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "Doctors",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "DispensingRecord",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "Brand",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "AuditLog",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "AllergyRecord",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Tenants",
                columns: table => new
                {
                    TenantId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tenants", x => x.TenantId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_User_TenantId",
                table: "User",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Supplier_TenantId",
                table: "Supplier",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderItem_TenantId",
                table: "PurchaseOrderItem",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrder_TenantId",
                table: "PurchaseOrder",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_PrescriptionItem_TenantId",
                table: "PrescriptionItem",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Prescription_TenantId",
                table: "Prescription",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Pharmacist_TenantId",
                table: "Pharmacist",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Patient_TenantId",
                table: "Patient",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicineRequests_TenantId",
                table: "MedicineRequests",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicineCategory_TenantId",
                table: "MedicineCategory",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicineBatch_TenantId",
                table: "MedicineBatch",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Medicine_TenantId",
                table: "Medicine",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Manufacturer_TenantId",
                table: "Manufacturer",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceipt_TenantId",
                table: "GoodsReceipt",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_GenericName_TenantId",
                table: "GenericName",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_DrugInteractions_TenantId",
                table: "DrugInteractions",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_TenantId",
                table: "Doctors",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_DispensingRecord_TenantId",
                table: "DispensingRecord",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Brand_TenantId",
                table: "Brand",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLog_TenantId",
                table: "AuditLog",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_AllergyRecord_TenantId",
                table: "AllergyRecord",
                column: "TenantId");

            migrationBuilder.AddForeignKey(
                name: "FK_AllergyRecord_Tenants_TenantId",
                table: "AllergyRecord",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "TenantId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AuditLog_Tenants_TenantId",
                table: "AuditLog",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "TenantId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Brand_Tenants_TenantId",
                table: "Brand",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "TenantId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DispensingRecord_Tenants_TenantId",
                table: "DispensingRecord",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "TenantId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Doctors_Tenants_TenantId",
                table: "Doctors",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "TenantId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DrugInteractions_Tenants_TenantId",
                table: "DrugInteractions",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "TenantId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GenericName_Tenants_TenantId",
                table: "GenericName",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "TenantId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GoodsReceipt_Tenants_TenantId",
                table: "GoodsReceipt",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "TenantId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Manufacturer_Tenants_TenantId",
                table: "Manufacturer",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "TenantId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Medicine_Tenants_TenantId",
                table: "Medicine",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "TenantId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicineBatch_Tenants_TenantId",
                table: "MedicineBatch",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "TenantId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicineCategory_Tenants_TenantId",
                table: "MedicineCategory",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "TenantId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicineRequests_Tenants_TenantId",
                table: "MedicineRequests",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "TenantId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Patient_Tenants_TenantId",
                table: "Patient",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "TenantId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Pharmacist_Tenants_TenantId",
                table: "Pharmacist",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "TenantId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Prescription_Tenants_TenantId",
                table: "Prescription",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "TenantId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PrescriptionItem_Tenants_TenantId",
                table: "PrescriptionItem",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "TenantId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrder_Tenants_TenantId",
                table: "PurchaseOrder",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "TenantId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrderItem_Tenants_TenantId",
                table: "PurchaseOrderItem",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "TenantId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Supplier_Tenants_TenantId",
                table: "Supplier",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "TenantId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_User_Tenants_TenantId",
                table: "User",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "TenantId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AllergyRecord_Tenants_TenantId",
                table: "AllergyRecord");

            migrationBuilder.DropForeignKey(
                name: "FK_AuditLog_Tenants_TenantId",
                table: "AuditLog");

            migrationBuilder.DropForeignKey(
                name: "FK_Brand_Tenants_TenantId",
                table: "Brand");

            migrationBuilder.DropForeignKey(
                name: "FK_DispensingRecord_Tenants_TenantId",
                table: "DispensingRecord");

            migrationBuilder.DropForeignKey(
                name: "FK_Doctors_Tenants_TenantId",
                table: "Doctors");

            migrationBuilder.DropForeignKey(
                name: "FK_DrugInteractions_Tenants_TenantId",
                table: "DrugInteractions");

            migrationBuilder.DropForeignKey(
                name: "FK_GenericName_Tenants_TenantId",
                table: "GenericName");

            migrationBuilder.DropForeignKey(
                name: "FK_GoodsReceipt_Tenants_TenantId",
                table: "GoodsReceipt");

            migrationBuilder.DropForeignKey(
                name: "FK_Manufacturer_Tenants_TenantId",
                table: "Manufacturer");

            migrationBuilder.DropForeignKey(
                name: "FK_Medicine_Tenants_TenantId",
                table: "Medicine");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicineBatch_Tenants_TenantId",
                table: "MedicineBatch");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicineCategory_Tenants_TenantId",
                table: "MedicineCategory");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicineRequests_Tenants_TenantId",
                table: "MedicineRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_Patient_Tenants_TenantId",
                table: "Patient");

            migrationBuilder.DropForeignKey(
                name: "FK_Pharmacist_Tenants_TenantId",
                table: "Pharmacist");

            migrationBuilder.DropForeignKey(
                name: "FK_Prescription_Tenants_TenantId",
                table: "Prescription");

            migrationBuilder.DropForeignKey(
                name: "FK_PrescriptionItem_Tenants_TenantId",
                table: "PrescriptionItem");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrder_Tenants_TenantId",
                table: "PurchaseOrder");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrderItem_Tenants_TenantId",
                table: "PurchaseOrderItem");

            migrationBuilder.DropForeignKey(
                name: "FK_Supplier_Tenants_TenantId",
                table: "Supplier");

            migrationBuilder.DropForeignKey(
                name: "FK_User_Tenants_TenantId",
                table: "User");

            migrationBuilder.DropTable(
                name: "Tenants");

            migrationBuilder.DropIndex(
                name: "IX_User_TenantId",
                table: "User");

            migrationBuilder.DropIndex(
                name: "IX_Supplier_TenantId",
                table: "Supplier");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseOrderItem_TenantId",
                table: "PurchaseOrderItem");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseOrder_TenantId",
                table: "PurchaseOrder");

            migrationBuilder.DropIndex(
                name: "IX_PrescriptionItem_TenantId",
                table: "PrescriptionItem");

            migrationBuilder.DropIndex(
                name: "IX_Prescription_TenantId",
                table: "Prescription");

            migrationBuilder.DropIndex(
                name: "IX_Pharmacist_TenantId",
                table: "Pharmacist");

            migrationBuilder.DropIndex(
                name: "IX_Patient_TenantId",
                table: "Patient");

            migrationBuilder.DropIndex(
                name: "IX_MedicineRequests_TenantId",
                table: "MedicineRequests");

            migrationBuilder.DropIndex(
                name: "IX_MedicineCategory_TenantId",
                table: "MedicineCategory");

            migrationBuilder.DropIndex(
                name: "IX_MedicineBatch_TenantId",
                table: "MedicineBatch");

            migrationBuilder.DropIndex(
                name: "IX_Medicine_TenantId",
                table: "Medicine");

            migrationBuilder.DropIndex(
                name: "IX_Manufacturer_TenantId",
                table: "Manufacturer");

            migrationBuilder.DropIndex(
                name: "IX_GoodsReceipt_TenantId",
                table: "GoodsReceipt");

            migrationBuilder.DropIndex(
                name: "IX_GenericName_TenantId",
                table: "GenericName");

            migrationBuilder.DropIndex(
                name: "IX_DrugInteractions_TenantId",
                table: "DrugInteractions");

            migrationBuilder.DropIndex(
                name: "IX_Doctors_TenantId",
                table: "Doctors");

            migrationBuilder.DropIndex(
                name: "IX_DispensingRecord_TenantId",
                table: "DispensingRecord");

            migrationBuilder.DropIndex(
                name: "IX_Brand_TenantId",
                table: "Brand");

            migrationBuilder.DropIndex(
                name: "IX_AuditLog_TenantId",
                table: "AuditLog");

            migrationBuilder.DropIndex(
                name: "IX_AllergyRecord_TenantId",
                table: "AllergyRecord");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "User");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "Supplier");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "PurchaseOrderItem");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "PurchaseOrder");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "PrescriptionItem");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "Prescription");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "Pharmacist");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "Patient");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "MedicineRequests");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "MedicineCategory");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "MedicineBatch");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "Medicine");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "Manufacturer");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "GoodsReceipt");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "GenericName");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "DrugInteractions");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "DispensingRecord");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "Brand");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "AuditLog");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "AllergyRecord");
        }
    }
}
