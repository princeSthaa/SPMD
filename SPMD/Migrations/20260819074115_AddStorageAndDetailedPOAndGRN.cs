using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SPMD.Migrations
{
    /// <inheritdoc />
    public partial class AddStorageAndDetailedPOAndGRN : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DestinationStore",
                table: "PurchaseOrder",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "DiscountPercentage",
                table: "PurchaseOrder",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "FreightTerms",
                table: "PurchaseOrder",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PaymentMethod",
                table: "PurchaseOrder",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PaymentTerms",
                table: "PurchaseOrder",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "QuotationNumber",
                table: "PurchaseOrder",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ShippingFee",
                table: "PurchaseOrder",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "ShippingMethod",
                table: "PurchaseOrder",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StorageTemperatureClass",
                table: "PurchaseOrder",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "TaxRate",
                table: "PurchaseOrder",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<string>(
                name: "SupplierInvoiceNumber",
                table: "GoodsReceipt",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeliveryChallanNumber",
                table: "GoodsReceipt",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneralRemarks",
                table: "GoodsReceipt",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SupplierInvoiceDate",
                table: "GoodsReceipt",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalReturnedAmount",
                table: "GoodsReceipt",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "GoodsReceiptReturn",
                columns: table => new
                {
                    GoodsReceiptReturnId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenantId = table.Column<int>(type: "int", nullable: false),
                    GoodsReceiptId = table.Column<int>(type: "int", nullable: false),
                    PurchaseOrderItemId = table.Column<int>(type: "int", nullable: true),
                    MedicineId = table.Column<int>(type: "int", nullable: false),
                    QuantityOrdered = table.Column<int>(type: "int", nullable: false),
                    QuantityAccepted = table.Column<int>(type: "int", nullable: false),
                    QuantityReturned = table.Column<int>(type: "int", nullable: false),
                    UnitCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Reason = table.Column<int>(type: "int", nullable: false),
                    ReturnRemarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ReportedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReportedByUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodsReceiptReturn", x => x.GoodsReceiptReturnId);
                    table.ForeignKey(
                        name: "FK_GoodsReceiptReturn_GoodsReceipt_GoodsReceiptId",
                        column: x => x.GoodsReceiptId,
                        principalTable: "GoodsReceipt",
                        principalColumn: "GoodsReceiptId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GoodsReceiptReturn_Medicine_MedicineId",
                        column: x => x.MedicineId,
                        principalTable: "Medicine",
                        principalColumn: "MedicineId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GoodsReceiptReturn_PurchaseOrderItem_PurchaseOrderItemId",
                        column: x => x.PurchaseOrderItemId,
                        principalTable: "PurchaseOrderItem",
                        principalColumn: "PurchaseOrderItemId");
                    table.ForeignKey(
                        name: "FK_GoodsReceiptReturn_Tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "Tenants",
                        principalColumn: "TenantId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsReceiptReturn_User_ReportedByUserId",
                        column: x => x.ReportedByUserId,
                        principalTable: "User",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "StorageLocation",
                columns: table => new
                {
                    StorageLocationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenantId = table.Column<int>(type: "int", nullable: false),
                    Warehouse = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Floor = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Room = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Rack = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Shelf = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LocationCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TemperatureClass = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StorageLocation", x => x.StorageLocationId);
                    table.ForeignKey(
                        name: "FK_StorageLocation_Tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "Tenants",
                        principalColumn: "TenantId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BatchStorageAllocation",
                columns: table => new
                {
                    BatchStorageAllocationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenantId = table.Column<int>(type: "int", nullable: false),
                    MedicineBatchId = table.Column<int>(type: "int", nullable: false),
                    StorageLocationId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    AllocatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AllocatedByUserId = table.Column<int>(type: "int", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BatchStorageAllocation", x => x.BatchStorageAllocationId);
                    table.ForeignKey(
                        name: "FK_BatchStorageAllocation_MedicineBatch_MedicineBatchId",
                        column: x => x.MedicineBatchId,
                        principalTable: "MedicineBatch",
                        principalColumn: "MedicineBatchId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BatchStorageAllocation_StorageLocation_StorageLocationId",
                        column: x => x.StorageLocationId,
                        principalTable: "StorageLocation",
                        principalColumn: "StorageLocationId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BatchStorageAllocation_Tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "Tenants",
                        principalColumn: "TenantId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BatchStorageAllocation_User_AllocatedByUserId",
                        column: x => x.AllocatedByUserId,
                        principalTable: "User",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BatchStorageAllocation_AllocatedByUserId",
                table: "BatchStorageAllocation",
                column: "AllocatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchStorageAllocation_MedicineBatchId",
                table: "BatchStorageAllocation",
                column: "MedicineBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchStorageAllocation_StorageLocationId",
                table: "BatchStorageAllocation",
                column: "StorageLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchStorageAllocation_TenantId",
                table: "BatchStorageAllocation",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiptReturn_GoodsReceiptId",
                table: "GoodsReceiptReturn",
                column: "GoodsReceiptId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiptReturn_MedicineId",
                table: "GoodsReceiptReturn",
                column: "MedicineId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiptReturn_PurchaseOrderItemId",
                table: "GoodsReceiptReturn",
                column: "PurchaseOrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiptReturn_ReportedByUserId",
                table: "GoodsReceiptReturn",
                column: "ReportedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiptReturn_TenantId",
                table: "GoodsReceiptReturn",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_StorageLocation_TenantId",
                table: "StorageLocation",
                column: "TenantId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BatchStorageAllocation");

            migrationBuilder.DropTable(
                name: "GoodsReceiptReturn");

            migrationBuilder.DropTable(
                name: "StorageLocation");

            migrationBuilder.DropColumn(
                name: "DestinationStore",
                table: "PurchaseOrder");

            migrationBuilder.DropColumn(
                name: "DiscountPercentage",
                table: "PurchaseOrder");

            migrationBuilder.DropColumn(
                name: "FreightTerms",
                table: "PurchaseOrder");

            migrationBuilder.DropColumn(
                name: "PaymentMethod",
                table: "PurchaseOrder");

            migrationBuilder.DropColumn(
                name: "PaymentTerms",
                table: "PurchaseOrder");

            migrationBuilder.DropColumn(
                name: "QuotationNumber",
                table: "PurchaseOrder");

            migrationBuilder.DropColumn(
                name: "ShippingFee",
                table: "PurchaseOrder");

            migrationBuilder.DropColumn(
                name: "ShippingMethod",
                table: "PurchaseOrder");

            migrationBuilder.DropColumn(
                name: "StorageTemperatureClass",
                table: "PurchaseOrder");

            migrationBuilder.DropColumn(
                name: "TaxRate",
                table: "PurchaseOrder");

            migrationBuilder.DropColumn(
                name: "DeliveryChallanNumber",
                table: "GoodsReceipt");

            migrationBuilder.DropColumn(
                name: "GeneralRemarks",
                table: "GoodsReceipt");

            migrationBuilder.DropColumn(
                name: "SupplierInvoiceDate",
                table: "GoodsReceipt");

            migrationBuilder.DropColumn(
                name: "TotalReturnedAmount",
                table: "GoodsReceipt");

            migrationBuilder.AlterColumn<string>(
                name: "SupplierInvoiceNumber",
                table: "GoodsReceipt",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);
        }
    }
}
