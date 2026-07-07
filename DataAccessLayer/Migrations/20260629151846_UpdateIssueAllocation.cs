using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class UpdateIssueAllocation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GoodsIssueDetails_Batches_BatchID",
                table: "GoodsIssueDetails");

            migrationBuilder.DropIndex(
                name: "IX_GoodsIssueDetails_BatchID",
                table: "GoodsIssueDetails");

            migrationBuilder.DropColumn(
                name: "BatchID",
                table: "GoodsIssueDetails");

            migrationBuilder.AddColumn<decimal>(
                name: "UnitCost",
                table: "StockBalances",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ConversionRate",
                table: "GoodsReceiptDetails",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "InventoryQuantity",
                table: "GoodsReceiptDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "InventoryUnitPrice",
                table: "GoodsReceiptDetails",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ConversionRate",
                table: "GoodsIssueDetails",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "InventoryQuantity",
                table: "GoodsIssueDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "GoodsIssueBatchAllocations",
                columns: table => new
                {
                    AllocationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IssueDetailID = table.Column<int>(type: "int", nullable: false),
                    BatchID = table.Column<int>(type: "int", nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodsIssueBatchAllocations", x => x.AllocationID);
                    table.ForeignKey(
                        name: "FK_GoodsIssueBatchAllocations_Batches_BatchID",
                        column: x => x.BatchID,
                        principalTable: "Batches",
                        principalColumn: "BatchID");
                    table.ForeignKey(
                        name: "FK_GoodsIssueBatchAllocations_GoodsIssueDetails_IssueDetailID",
                        column: x => x.IssueDetailID,
                        principalTable: "GoodsIssueDetails",
                        principalColumn: "IssueDetailID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_GoodsIssueBatchAllocations_BatchID",
                table: "GoodsIssueBatchAllocations",
                column: "BatchID");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsIssueBatchAllocations_IssueDetailID",
                table: "GoodsIssueBatchAllocations",
                column: "IssueDetailID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GoodsIssueBatchAllocations");

            migrationBuilder.DropColumn(
                name: "UnitCost",
                table: "StockBalances");

            migrationBuilder.DropColumn(
                name: "ConversionRate",
                table: "GoodsReceiptDetails");

            migrationBuilder.DropColumn(
                name: "InventoryQuantity",
                table: "GoodsReceiptDetails");

            migrationBuilder.DropColumn(
                name: "InventoryUnitPrice",
                table: "GoodsReceiptDetails");

            migrationBuilder.DropColumn(
                name: "ConversionRate",
                table: "GoodsIssueDetails");

            migrationBuilder.DropColumn(
                name: "InventoryQuantity",
                table: "GoodsIssueDetails");

            migrationBuilder.AddColumn<int>(
                name: "BatchID",
                table: "GoodsIssueDetails",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_GoodsIssueDetails_BatchID",
                table: "GoodsIssueDetails",
                column: "BatchID");

            migrationBuilder.AddForeignKey(
                name: "FK_GoodsIssueDetails_Batches_BatchID",
                table: "GoodsIssueDetails",
                column: "BatchID",
                principalTable: "Batches",
                principalColumn: "BatchID");
        }
    }
}
