using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SPMD.Migrations
{
    /// <inheritdoc />
    public partial class ProcurementUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "BatchNumber",
                table: "MedicineBatch",
                newName: "SystemBatchNumber");

            migrationBuilder.RenameColumn(
                name: "GenericName",
                table: "Medicine",
                newName: "UPC");

            migrationBuilder.RenameColumn(
                name: "Brand",
                table: "Medicine",
                newName: "TaxCategory");

            migrationBuilder.AddColumn<int>(
                name: "GoodsReceiptId",
                table: "MedicineBatch",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InitialQuantity",
                table: "MedicineBatch",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "MedicineBatch",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ManufacturerBatchNumber",
                table: "MedicineBatch",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ManufacturingDate",
                table: "MedicineBatch",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SellingPrice",
                table: "MedicineBatch",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "MedicineBatch",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SupplierId",
                table: "MedicineBatch",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BrandId",
                table: "Medicine",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "Medicine",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GenericNameId",
                table: "Medicine",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsHazardous",
                table: "Medicine",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPrescriptionRequired",
                table: "Medicine",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ManufacturerId",
                table: "Medicine",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NDC",
                table: "Medicine",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PackSize",
                table: "Medicine",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RouteOfAdministration",
                table: "Medicine",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ScheduleLevel",
                table: "Medicine",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StorageConditions",
                table: "Medicine",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TargetStockLevel",
                table: "Medicine",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Brand",
                columns: table => new
                {
                    BrandId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ManufacturerId = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Brand", x => x.BrandId);
                    table.ForeignKey(
                        name: "FK_Brand_Manufacturer_ManufacturerId",
                        column: x => x.ManufacturerId,
                        principalTable: "Manufacturer",
                        principalColumn: "ManufacturerId");
                });

            migrationBuilder.CreateTable(
                name: "GenericName",
                columns: table => new
                {
                    GenericNameId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ScientificName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ATCCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PregnancyCategory = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TherapeuticClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SideEffects = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Contraindications = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GenericName", x => x.GenericNameId);
                });

            migrationBuilder.CreateTable(
                name: "MedicineCategory",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicineCategory", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Supplier",
                columns: table => new
                {
                    SupplierId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactPerson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TaxId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DrugLicenseNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AltPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AddressLine1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ZipCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentTerms = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LeadTimeDays = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Supplier", x => x.SupplierId);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseOrder",
                columns: table => new
                {
                    PurchaseOrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SupplierId = table.Column<int>(type: "int", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpectedDeliveryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ShippingTerms = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseOrder", x => x.PurchaseOrderId);
                    table.ForeignKey(
                        name: "FK_PurchaseOrder_Supplier_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Supplier",
                        principalColumn: "SupplierId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrder_User_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "User",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GoodsReceipt",
                columns: table => new
                {
                    GoodsReceiptId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReceiptNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PurchaseOrderId = table.Column<int>(type: "int", nullable: true),
                    SupplierId = table.Column<int>(type: "int", nullable: false),
                    SupplierInvoiceNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReceivedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReceivedByUserId = table.Column<int>(type: "int", nullable: false),
                    TotalInvoiceAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodsReceipt", x => x.GoodsReceiptId);
                    table.ForeignKey(
                        name: "FK_GoodsReceipt_PurchaseOrder_PurchaseOrderId",
                        column: x => x.PurchaseOrderId,
                        principalTable: "PurchaseOrder",
                        principalColumn: "PurchaseOrderId");
                    table.ForeignKey(
                        name: "FK_GoodsReceipt_Supplier_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Supplier",
                        principalColumn: "SupplierId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsReceipt_User_ReceivedByUserId",
                        column: x => x.ReceivedByUserId,
                        principalTable: "User",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseOrderItem",
                columns: table => new
                {
                    PurchaseOrderItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PurchaseOrderId = table.Column<int>(type: "int", nullable: false),
                    MedicineId = table.Column<int>(type: "int", nullable: false),
                    QuantityOrdered = table.Column<int>(type: "int", nullable: false),
                    QuantityReceived = table.Column<int>(type: "int", nullable: false),
                    UnitCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseOrderItem", x => x.PurchaseOrderItemId);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderItem_Medicine_MedicineId",
                        column: x => x.MedicineId,
                        principalTable: "Medicine",
                        principalColumn: "MedicineId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderItem_PurchaseOrder_PurchaseOrderId",
                        column: x => x.PurchaseOrderId,
                        principalTable: "PurchaseOrder",
                        principalColumn: "PurchaseOrderId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MedicineBatch_GoodsReceiptId",
                table: "MedicineBatch",
                column: "GoodsReceiptId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicineBatch_SupplierId",
                table: "MedicineBatch",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_Medicine_BrandId",
                table: "Medicine",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_Medicine_CategoryId",
                table: "Medicine",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Medicine_GenericNameId",
                table: "Medicine",
                column: "GenericNameId");

            migrationBuilder.CreateIndex(
                name: "IX_Medicine_ManufacturerId",
                table: "Medicine",
                column: "ManufacturerId");

            migrationBuilder.CreateIndex(
                name: "IX_Brand_ManufacturerId",
                table: "Brand",
                column: "ManufacturerId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceipt_PurchaseOrderId",
                table: "GoodsReceipt",
                column: "PurchaseOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceipt_ReceivedByUserId",
                table: "GoodsReceipt",
                column: "ReceivedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceipt_SupplierId",
                table: "GoodsReceipt",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrder_CreatedByUserId",
                table: "PurchaseOrder",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrder_SupplierId",
                table: "PurchaseOrder",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderItem_MedicineId",
                table: "PurchaseOrderItem",
                column: "MedicineId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderItem_PurchaseOrderId",
                table: "PurchaseOrderItem",
                column: "PurchaseOrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Medicine_Brand_BrandId",
                table: "Medicine",
                column: "BrandId",
                principalTable: "Brand",
                principalColumn: "BrandId");

            migrationBuilder.AddForeignKey(
                name: "FK_Medicine_GenericName_GenericNameId",
                table: "Medicine",
                column: "GenericNameId",
                principalTable: "GenericName",
                principalColumn: "GenericNameId");

            migrationBuilder.AddForeignKey(
                name: "FK_Medicine_Manufacturer_ManufacturerId",
                table: "Medicine",
                column: "ManufacturerId",
                principalTable: "Manufacturer",
                principalColumn: "ManufacturerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Medicine_MedicineCategory_CategoryId",
                table: "Medicine",
                column: "CategoryId",
                principalTable: "MedicineCategory",
                principalColumn: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_MedicineBatch_GoodsReceipt_GoodsReceiptId",
                table: "MedicineBatch",
                column: "GoodsReceiptId",
                principalTable: "GoodsReceipt",
                principalColumn: "GoodsReceiptId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicineBatch_Supplier_SupplierId",
                table: "MedicineBatch",
                column: "SupplierId",
                principalTable: "Supplier",
                principalColumn: "SupplierId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Medicine_Brand_BrandId",
                table: "Medicine");

            migrationBuilder.DropForeignKey(
                name: "FK_Medicine_GenericName_GenericNameId",
                table: "Medicine");

            migrationBuilder.DropForeignKey(
                name: "FK_Medicine_Manufacturer_ManufacturerId",
                table: "Medicine");

            migrationBuilder.DropForeignKey(
                name: "FK_Medicine_MedicineCategory_CategoryId",
                table: "Medicine");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicineBatch_GoodsReceipt_GoodsReceiptId",
                table: "MedicineBatch");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicineBatch_Supplier_SupplierId",
                table: "MedicineBatch");

            migrationBuilder.DropTable(
                name: "Brand");

            migrationBuilder.DropTable(
                name: "GenericName");

            migrationBuilder.DropTable(
                name: "GoodsReceipt");

            migrationBuilder.DropTable(
                name: "MedicineCategory");

            migrationBuilder.DropTable(
                name: "PurchaseOrderItem");

            migrationBuilder.DropTable(
                name: "PurchaseOrder");

            migrationBuilder.DropTable(
                name: "Supplier");

            migrationBuilder.DropIndex(
                name: "IX_MedicineBatch_GoodsReceiptId",
                table: "MedicineBatch");

            migrationBuilder.DropIndex(
                name: "IX_MedicineBatch_SupplierId",
                table: "MedicineBatch");

            migrationBuilder.DropIndex(
                name: "IX_Medicine_BrandId",
                table: "Medicine");

            migrationBuilder.DropIndex(
                name: "IX_Medicine_CategoryId",
                table: "Medicine");

            migrationBuilder.DropIndex(
                name: "IX_Medicine_GenericNameId",
                table: "Medicine");

            migrationBuilder.DropIndex(
                name: "IX_Medicine_ManufacturerId",
                table: "Medicine");

            migrationBuilder.DropColumn(
                name: "GoodsReceiptId",
                table: "MedicineBatch");

            migrationBuilder.DropColumn(
                name: "InitialQuantity",
                table: "MedicineBatch");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "MedicineBatch");

            migrationBuilder.DropColumn(
                name: "ManufacturerBatchNumber",
                table: "MedicineBatch");

            migrationBuilder.DropColumn(
                name: "ManufacturingDate",
                table: "MedicineBatch");

            migrationBuilder.DropColumn(
                name: "SellingPrice",
                table: "MedicineBatch");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "MedicineBatch");

            migrationBuilder.DropColumn(
                name: "SupplierId",
                table: "MedicineBatch");

            migrationBuilder.DropColumn(
                name: "BrandId",
                table: "Medicine");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Medicine");

            migrationBuilder.DropColumn(
                name: "GenericNameId",
                table: "Medicine");

            migrationBuilder.DropColumn(
                name: "IsHazardous",
                table: "Medicine");

            migrationBuilder.DropColumn(
                name: "IsPrescriptionRequired",
                table: "Medicine");

            migrationBuilder.DropColumn(
                name: "ManufacturerId",
                table: "Medicine");

            migrationBuilder.DropColumn(
                name: "NDC",
                table: "Medicine");

            migrationBuilder.DropColumn(
                name: "PackSize",
                table: "Medicine");

            migrationBuilder.DropColumn(
                name: "RouteOfAdministration",
                table: "Medicine");

            migrationBuilder.DropColumn(
                name: "ScheduleLevel",
                table: "Medicine");

            migrationBuilder.DropColumn(
                name: "StorageConditions",
                table: "Medicine");

            migrationBuilder.DropColumn(
                name: "TargetStockLevel",
                table: "Medicine");

            migrationBuilder.RenameColumn(
                name: "SystemBatchNumber",
                table: "MedicineBatch",
                newName: "BatchNumber");

            migrationBuilder.RenameColumn(
                name: "UPC",
                table: "Medicine",
                newName: "GenericName");

            migrationBuilder.RenameColumn(
                name: "TaxCategory",
                table: "Medicine",
                newName: "Brand");
        }
    }
}
