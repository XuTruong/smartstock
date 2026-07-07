using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class InitProductVariant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Brands",
                columns: table => new
                {
                    BrandID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BrandName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Brands", x => x.BrandID);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryID);
                });

            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    PermissionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PermissionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.PermissionID);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    RoleID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.RoleID);
                });

            migrationBuilder.CreateTable(
                name: "Suppliers",
                columns: table => new
                {
                    SupplierID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SupplierName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suppliers", x => x.SupplierID);
                });

            migrationBuilder.CreateTable(
                name: "Units",
                columns: table => new
                {
                    UnitID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UnitName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Symbol = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Units", x => x.UnitID);
                });

            migrationBuilder.CreateTable(
                name: "Warehouses",
                columns: table => new
                {
                    WarehouseID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WarehouseName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Warehouses", x => x.WarehouseID);
                });

            migrationBuilder.CreateTable(
                name: "RolePermissions",
                columns: table => new
                {
                    RolePermissionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleID = table.Column<int>(type: "int", nullable: false),
                    PermissionID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermissions", x => x.RolePermissionID);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Permissions_PermissionID",
                        column: x => x.PermissionID,
                        principalTable: "Permissions",
                        principalColumn: "PermissionID");
                    table.ForeignKey(
                        name: "FK_RolePermissions_Roles_RoleID",
                        column: x => x.RoleID,
                        principalTable: "Roles",
                        principalColumn: "RoleID");
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleID = table.Column<int>(type: "int", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserID);
                    table.ForeignKey(
                        name: "FK_Users_Roles_RoleID",
                        column: x => x.RoleID,
                        principalTable: "Roles",
                        principalColumn: "RoleID");
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryID = table.Column<int>(type: "int", nullable: false),
                    BrandID = table.Column<int>(type: "int", nullable: false),
                    BaseUnitID = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrackingMethod = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductID);
                    table.ForeignKey(
                        name: "FK_Products_Brands_BrandID",
                        column: x => x.BrandID,
                        principalTable: "Brands",
                        principalColumn: "BrandID");
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryID",
                        column: x => x.CategoryID,
                        principalTable: "Categories",
                        principalColumn: "CategoryID");
                    table.ForeignKey(
                        name: "FK_Products_Units_BaseUnitID",
                        column: x => x.BaseUnitID,
                        principalTable: "Units",
                        principalColumn: "UnitID");
                });

            migrationBuilder.CreateTable(
                name: "StorageLocations",
                columns: table => new
                {
                    LocationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WarehouseID = table.Column<int>(type: "int", nullable: false),
                    Zone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rack = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Shelf = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Bin = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LocationCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StorageLocations", x => x.LocationID);
                    table.ForeignKey(
                        name: "FK_StorageLocations_Warehouses_WarehouseID",
                        column: x => x.WarehouseID,
                        principalTable: "Warehouses",
                        principalColumn: "WarehouseID");
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    AuditLogID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    ActionType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EntityName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EntityID = table.Column<int>(type: "int", nullable: false),
                    OldValue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NewValue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IPAddress = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.AuditLogID);
                    table.ForeignKey(
                        name: "FK_AuditLogs_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "GoodsIssues",
                columns: table => new
                {
                    IssueID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ApprovedBy = table.Column<int>(type: "int", nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IssueCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IssueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReceiverName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodsIssues", x => x.IssueID);
                    table.ForeignKey(
                        name: "FK_GoodsIssues_Users_ApprovedBy",
                        column: x => x.ApprovedBy,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_GoodsIssues_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "GoodsReceipts",
                columns: table => new
                {
                    ReceiptID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SupplierID = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ApprovedBy = table.Column<int>(type: "int", nullable: true),
                    ReceiptCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReceiptDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodsReceipts", x => x.ReceiptID);
                    table.ForeignKey(
                        name: "FK_GoodsReceipts_Suppliers_SupplierID",
                        column: x => x.SupplierID,
                        principalTable: "Suppliers",
                        principalColumn: "SupplierID");
                    table.ForeignKey(
                        name: "FK_GoodsReceipts_Users_ApprovedBy",
                        column: x => x.ApprovedBy,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_GoodsReceipts_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "InventoryCountSessions",
                columns: table => new
                {
                    SessionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WarehouseID = table.Column<int>(type: "int", nullable: false),
                    SessionCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CountType = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CountDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RejectReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PostedBy = table.Column<int>(type: "int", nullable: true),
                    PostedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    AssignedTo = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryCountSessions", x => x.SessionID);
                    table.ForeignKey(
                        name: "FK_InventoryCountSessions_Users_AssignedTo",
                        column: x => x.AssignedTo,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_InventoryCountSessions_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_InventoryCountSessions_Users_PostedBy",
                        column: x => x.PostedBy,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_InventoryCountSessions_Users_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_InventoryCountSessions_Warehouses_WarehouseID",
                        column: x => x.WarehouseID,
                        principalTable: "Warehouses",
                        principalColumn: "WarehouseID");
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    NotificationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    ReferenceID = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.NotificationID);
                    table.ForeignKey(
                        name: "FK_Notifications_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "UserDevices",
                columns: table => new
                {
                    DeviceID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    DeviceToken = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DeviceType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastActive = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserDevices", x => x.DeviceID);
                    table.ForeignKey(
                        name: "FK_UserDevices_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "ProductVariants",
                columns: table => new
                {
                    VariantID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductID = table.Column<int>(type: "int", nullable: false),
                    VariantName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SKU = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Barcode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MinimumStockLevel = table.Column<int>(type: "int", nullable: false),
                    CostPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductVariants", x => x.VariantID);
                    table.ForeignKey(
                        name: "FK_ProductVariants_Products_ProductID",
                        column: x => x.ProductID,
                        principalTable: "Products",
                        principalColumn: "ProductID");
                });

            migrationBuilder.CreateTable(
                name: "GoodsReceiptDetails",
                columns: table => new
                {
                    ReceiptDetailID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReceiptID = table.Column<int>(type: "int", nullable: false),
                    VariantID = table.Column<int>(type: "int", nullable: false),
                    LocationID = table.Column<int>(type: "int", nullable: false),
                    UnitID = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodsReceiptDetails", x => x.ReceiptDetailID);
                    table.ForeignKey(
                        name: "FK_GoodsReceiptDetails_GoodsReceipts_ReceiptID",
                        column: x => x.ReceiptID,
                        principalTable: "GoodsReceipts",
                        principalColumn: "ReceiptID");
                    table.ForeignKey(
                        name: "FK_GoodsReceiptDetails_ProductVariants_VariantID",
                        column: x => x.VariantID,
                        principalTable: "ProductVariants",
                        principalColumn: "VariantID");
                    table.ForeignKey(
                        name: "FK_GoodsReceiptDetails_StorageLocations_LocationID",
                        column: x => x.LocationID,
                        principalTable: "StorageLocations",
                        principalColumn: "LocationID");
                    table.ForeignKey(
                        name: "FK_GoodsReceiptDetails_Units_UnitID",
                        column: x => x.UnitID,
                        principalTable: "Units",
                        principalColumn: "UnitID");
                });

            migrationBuilder.CreateTable(
                name: "IncidentReports",
                columns: table => new
                {
                    IncidentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReportedBy = table.Column<int>(type: "int", nullable: false),
                    WarehouseID = table.Column<int>(type: "int", nullable: false),
                    LocationID = table.Column<int>(type: "int", nullable: true),
                    VariantID = table.Column<int>(type: "int", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Severity = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncidentReports", x => x.IncidentID);
                    table.ForeignKey(
                        name: "FK_IncidentReports_ProductVariants_VariantID",
                        column: x => x.VariantID,
                        principalTable: "ProductVariants",
                        principalColumn: "VariantID");
                    table.ForeignKey(
                        name: "FK_IncidentReports_StorageLocations_LocationID",
                        column: x => x.LocationID,
                        principalTable: "StorageLocations",
                        principalColumn: "LocationID");
                    table.ForeignKey(
                        name: "FK_IncidentReports_Users_ReportedBy",
                        column: x => x.ReportedBy,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_IncidentReports_Warehouses_WarehouseID",
                        column: x => x.WarehouseID,
                        principalTable: "Warehouses",
                        principalColumn: "WarehouseID");
                });

            migrationBuilder.CreateTable(
                name: "ProductUnits",
                columns: table => new
                {
                    ProductUnitID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VariantID = table.Column<int>(type: "int", nullable: false),
                    UnitID = table.Column<int>(type: "int", nullable: false),
                    ConversionFactor = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ProductID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductUnits", x => x.ProductUnitID);
                    table.ForeignKey(
                        name: "FK_ProductUnits_ProductVariants_VariantID",
                        column: x => x.VariantID,
                        principalTable: "ProductVariants",
                        principalColumn: "VariantID");
                    table.ForeignKey(
                        name: "FK_ProductUnits_Products_ProductID",
                        column: x => x.ProductID,
                        principalTable: "Products",
                        principalColumn: "ProductID");
                    table.ForeignKey(
                        name: "FK_ProductUnits_Units_UnitID",
                        column: x => x.UnitID,
                        principalTable: "Units",
                        principalColumn: "UnitID");
                });

            migrationBuilder.CreateTable(
                name: "Batches",
                columns: table => new
                {
                    BatchID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VariantID = table.Column<int>(type: "int", nullable: false),
                    ReceiptDetailID = table.Column<int>(type: "int", nullable: false),
                    BatchNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReceivedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ManufactureDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Batches", x => x.BatchID);
                    table.ForeignKey(
                        name: "FK_Batches_GoodsReceiptDetails_ReceiptDetailID",
                        column: x => x.ReceiptDetailID,
                        principalTable: "GoodsReceiptDetails",
                        principalColumn: "ReceiptDetailID");
                    table.ForeignKey(
                        name: "FK_Batches_ProductVariants_VariantID",
                        column: x => x.VariantID,
                        principalTable: "ProductVariants",
                        principalColumn: "VariantID");
                });

            migrationBuilder.CreateTable(
                name: "GoodsIssueDetails",
                columns: table => new
                {
                    IssueDetailID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BatchID = table.Column<int>(type: "int", nullable: true),
                    IssueID = table.Column<int>(type: "int", nullable: false),
                    VariantID = table.Column<int>(type: "int", nullable: false),
                    LocationID = table.Column<int>(type: "int", nullable: false),
                    UnitID = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodsIssueDetails", x => x.IssueDetailID);
                    table.ForeignKey(
                        name: "FK_GoodsIssueDetails_Batches_BatchID",
                        column: x => x.BatchID,
                        principalTable: "Batches",
                        principalColumn: "BatchID");
                    table.ForeignKey(
                        name: "FK_GoodsIssueDetails_GoodsIssues_IssueID",
                        column: x => x.IssueID,
                        principalTable: "GoodsIssues",
                        principalColumn: "IssueID");
                    table.ForeignKey(
                        name: "FK_GoodsIssueDetails_ProductVariants_VariantID",
                        column: x => x.VariantID,
                        principalTable: "ProductVariants",
                        principalColumn: "VariantID");
                    table.ForeignKey(
                        name: "FK_GoodsIssueDetails_StorageLocations_LocationID",
                        column: x => x.LocationID,
                        principalTable: "StorageLocations",
                        principalColumn: "LocationID");
                    table.ForeignKey(
                        name: "FK_GoodsIssueDetails_Units_UnitID",
                        column: x => x.UnitID,
                        principalTable: "Units",
                        principalColumn: "UnitID");
                });

            migrationBuilder.CreateTable(
                name: "Serials",
                columns: table => new
                {
                    SerialID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VariantID = table.Column<int>(type: "int", nullable: false),
                    BatchID = table.Column<int>(type: "int", nullable: true),
                    SerialNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReceivedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Serials", x => x.SerialID);
                    table.ForeignKey(
                        name: "FK_Serials_Batches_BatchID",
                        column: x => x.BatchID,
                        principalTable: "Batches",
                        principalColumn: "BatchID");
                    table.ForeignKey(
                        name: "FK_Serials_ProductVariants_VariantID",
                        column: x => x.VariantID,
                        principalTable: "ProductVariants",
                        principalColumn: "VariantID");
                });

            migrationBuilder.CreateTable(
                name: "StockBalances",
                columns: table => new
                {
                    StockBalanceID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VariantID = table.Column<int>(type: "int", nullable: false),
                    BatchID = table.Column<int>(type: "int", nullable: true),
                    LocationID = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockBalances", x => x.StockBalanceID);
                    table.ForeignKey(
                        name: "FK_StockBalances_Batches_BatchID",
                        column: x => x.BatchID,
                        principalTable: "Batches",
                        principalColumn: "BatchID");
                    table.ForeignKey(
                        name: "FK_StockBalances_ProductVariants_VariantID",
                        column: x => x.VariantID,
                        principalTable: "ProductVariants",
                        principalColumn: "VariantID");
                    table.ForeignKey(
                        name: "FK_StockBalances_StorageLocations_LocationID",
                        column: x => x.LocationID,
                        principalTable: "StorageLocations",
                        principalColumn: "LocationID");
                });

            migrationBuilder.CreateTable(
                name: "InventoryCountDetails",
                columns: table => new
                {
                    CountDetailID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SessionID = table.Column<int>(type: "int", nullable: false),
                    VariantID = table.Column<int>(type: "int", nullable: false),
                    BatchID = table.Column<int>(type: "int", nullable: true),
                    SerialID = table.Column<int>(type: "int", nullable: true),
                    LocationID = table.Column<int>(type: "int", nullable: false),
                    SystemQuantity = table.Column<int>(type: "int", nullable: false),
                    ActualQuantity = table.Column<int>(type: "int", nullable: false),
                    DifferenceQuantity = table.Column<int>(type: "int", nullable: false),
                    Variance = table.Column<int>(type: "int", nullable: false),
                    VarianceReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CountedBy = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryCountDetails", x => x.CountDetailID);
                    table.ForeignKey(
                        name: "FK_InventoryCountDetails_Batches_BatchID",
                        column: x => x.BatchID,
                        principalTable: "Batches",
                        principalColumn: "BatchID");
                    table.ForeignKey(
                        name: "FK_InventoryCountDetails_InventoryCountSessions_SessionID",
                        column: x => x.SessionID,
                        principalTable: "InventoryCountSessions",
                        principalColumn: "SessionID");
                    table.ForeignKey(
                        name: "FK_InventoryCountDetails_ProductVariants_VariantID",
                        column: x => x.VariantID,
                        principalTable: "ProductVariants",
                        principalColumn: "VariantID");
                    table.ForeignKey(
                        name: "FK_InventoryCountDetails_Serials_SerialID",
                        column: x => x.SerialID,
                        principalTable: "Serials",
                        principalColumn: "SerialID");
                    table.ForeignKey(
                        name: "FK_InventoryCountDetails_StorageLocations_LocationID",
                        column: x => x.LocationID,
                        principalTable: "StorageLocations",
                        principalColumn: "LocationID");
                    table.ForeignKey(
                        name: "FK_InventoryCountDetails_Users_CountedBy",
                        column: x => x.CountedBy,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "IssueDetailSerials",
                columns: table => new
                {
                    IssueDetailSerialID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IssueDetailID = table.Column<int>(type: "int", nullable: false),
                    SerialID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IssueDetailSerials", x => x.IssueDetailSerialID);
                    table.ForeignKey(
                        name: "FK_IssueDetailSerials_GoodsIssueDetails_IssueDetailID",
                        column: x => x.IssueDetailID,
                        principalTable: "GoodsIssueDetails",
                        principalColumn: "IssueDetailID");
                    table.ForeignKey(
                        name: "FK_IssueDetailSerials_Serials_SerialID",
                        column: x => x.SerialID,
                        principalTable: "Serials",
                        principalColumn: "SerialID");
                });

            migrationBuilder.CreateTable(
                name: "ReceiptDetailSerials",
                columns: table => new
                {
                    ReceiptDetailSerialID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReceiptDetailID = table.Column<int>(type: "int", nullable: false),
                    SerialID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceiptDetailSerials", x => x.ReceiptDetailSerialID);
                    table.ForeignKey(
                        name: "FK_ReceiptDetailSerials_GoodsReceiptDetails_ReceiptDetailID",
                        column: x => x.ReceiptDetailID,
                        principalTable: "GoodsReceiptDetails",
                        principalColumn: "ReceiptDetailID");
                    table.ForeignKey(
                        name: "FK_ReceiptDetailSerials_Serials_SerialID",
                        column: x => x.SerialID,
                        principalTable: "Serials",
                        principalColumn: "SerialID");
                });

            migrationBuilder.CreateTable(
                name: "StockAdjustments",
                columns: table => new
                {
                    AdjustmentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VariantID = table.Column<int>(type: "int", nullable: false),
                    BatchID = table.Column<int>(type: "int", nullable: true),
                    SerialID = table.Column<int>(type: "int", nullable: true),
                    LocationID = table.Column<int>(type: "int", nullable: false),
                    QuantityChanged = table.Column<int>(type: "int", nullable: false),
                    AdjustmentType = table.Column<int>(type: "int", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ApprovedBy = table.Column<int>(type: "int", nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockAdjustments", x => x.AdjustmentID);
                    table.ForeignKey(
                        name: "FK_StockAdjustments_Batches_BatchID",
                        column: x => x.BatchID,
                        principalTable: "Batches",
                        principalColumn: "BatchID");
                    table.ForeignKey(
                        name: "FK_StockAdjustments_ProductVariants_VariantID",
                        column: x => x.VariantID,
                        principalTable: "ProductVariants",
                        principalColumn: "VariantID");
                    table.ForeignKey(
                        name: "FK_StockAdjustments_Serials_SerialID",
                        column: x => x.SerialID,
                        principalTable: "Serials",
                        principalColumn: "SerialID");
                    table.ForeignKey(
                        name: "FK_StockAdjustments_StorageLocations_LocationID",
                        column: x => x.LocationID,
                        principalTable: "StorageLocations",
                        principalColumn: "LocationID");
                    table.ForeignKey(
                        name: "FK_StockAdjustments_Users_ApprovedBy",
                        column: x => x.ApprovedBy,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_StockAdjustments_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "StockMovements",
                columns: table => new
                {
                    MovementID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VariantID = table.Column<int>(type: "int", nullable: false),
                    BatchID = table.Column<int>(type: "int", nullable: true),
                    SerialID = table.Column<int>(type: "int", nullable: true),
                    MovementType = table.Column<int>(type: "int", nullable: false),
                    ReferenceType = table.Column<int>(type: "int", nullable: false),
                    ReferenceID = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuantityBefore = table.Column<int>(type: "int", nullable: true),
                    QuantityAfter = table.Column<int>(type: "int", nullable: true),
                    Variance = table.Column<int>(type: "int", nullable: true),
                    ReferenceCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FromLocationID = table.Column<int>(type: "int", nullable: true),
                    ToLocationID = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockMovements", x => x.MovementID);
                    table.ForeignKey(
                        name: "FK_StockMovements_Batches_BatchID",
                        column: x => x.BatchID,
                        principalTable: "Batches",
                        principalColumn: "BatchID");
                    table.ForeignKey(
                        name: "FK_StockMovements_ProductVariants_VariantID",
                        column: x => x.VariantID,
                        principalTable: "ProductVariants",
                        principalColumn: "VariantID");
                    table.ForeignKey(
                        name: "FK_StockMovements_Serials_SerialID",
                        column: x => x.SerialID,
                        principalTable: "Serials",
                        principalColumn: "SerialID");
                    table.ForeignKey(
                        name: "FK_StockMovements_StorageLocations_FromLocationID",
                        column: x => x.FromLocationID,
                        principalTable: "StorageLocations",
                        principalColumn: "LocationID");
                    table.ForeignKey(
                        name: "FK_StockMovements_StorageLocations_ToLocationID",
                        column: x => x.ToLocationID,
                        principalTable: "StorageLocations",
                        principalColumn: "LocationID");
                    table.ForeignKey(
                        name: "FK_StockMovements_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "InventoryCountEvidences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountDetailID = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryCountEvidences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryCountEvidences_InventoryCountDetails_CountDetailID",
                        column: x => x.CountDetailID,
                        principalTable: "InventoryCountDetails",
                        principalColumn: "CountDetailID");
                    table.ForeignKey(
                        name: "FK_InventoryCountEvidences_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserID",
                table: "AuditLogs",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Batches_ReceiptDetailID",
                table: "Batches",
                column: "ReceiptDetailID");

            migrationBuilder.CreateIndex(
                name: "IX_Batches_VariantID",
                table: "Batches",
                column: "VariantID");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsIssueDetails_BatchID",
                table: "GoodsIssueDetails",
                column: "BatchID");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsIssueDetails_IssueID",
                table: "GoodsIssueDetails",
                column: "IssueID");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsIssueDetails_LocationID",
                table: "GoodsIssueDetails",
                column: "LocationID");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsIssueDetails_UnitID",
                table: "GoodsIssueDetails",
                column: "UnitID");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsIssueDetails_VariantID",
                table: "GoodsIssueDetails",
                column: "VariantID");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsIssues_ApprovedBy",
                table: "GoodsIssues",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsIssues_CreatedBy",
                table: "GoodsIssues",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiptDetails_LocationID",
                table: "GoodsReceiptDetails",
                column: "LocationID");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiptDetails_ReceiptID",
                table: "GoodsReceiptDetails",
                column: "ReceiptID");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiptDetails_UnitID",
                table: "GoodsReceiptDetails",
                column: "UnitID");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiptDetails_VariantID",
                table: "GoodsReceiptDetails",
                column: "VariantID");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceipts_ApprovedBy",
                table: "GoodsReceipts",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceipts_CreatedBy",
                table: "GoodsReceipts",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceipts_SupplierID",
                table: "GoodsReceipts",
                column: "SupplierID");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentReports_LocationID",
                table: "IncidentReports",
                column: "LocationID");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentReports_ReportedBy",
                table: "IncidentReports",
                column: "ReportedBy");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentReports_VariantID",
                table: "IncidentReports",
                column: "VariantID");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentReports_WarehouseID",
                table: "IncidentReports",
                column: "WarehouseID");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryCountDetails_BatchID",
                table: "InventoryCountDetails",
                column: "BatchID");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryCountDetails_CountedBy",
                table: "InventoryCountDetails",
                column: "CountedBy");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryCountDetails_LocationID",
                table: "InventoryCountDetails",
                column: "LocationID");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryCountDetails_SerialID",
                table: "InventoryCountDetails",
                column: "SerialID");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryCountDetails_SessionID",
                table: "InventoryCountDetails",
                column: "SessionID");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryCountDetails_VariantID",
                table: "InventoryCountDetails",
                column: "VariantID");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryCountEvidences_CountDetailID",
                table: "InventoryCountEvidences",
                column: "CountDetailID");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryCountEvidences_CreatedBy",
                table: "InventoryCountEvidences",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryCountSessions_AssignedTo",
                table: "InventoryCountSessions",
                column: "AssignedTo");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryCountSessions_CreatedBy",
                table: "InventoryCountSessions",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryCountSessions_PostedBy",
                table: "InventoryCountSessions",
                column: "PostedBy");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryCountSessions_UpdatedBy",
                table: "InventoryCountSessions",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryCountSessions_WarehouseID",
                table: "InventoryCountSessions",
                column: "WarehouseID");

            migrationBuilder.CreateIndex(
                name: "IX_IssueDetailSerials_IssueDetailID",
                table: "IssueDetailSerials",
                column: "IssueDetailID");

            migrationBuilder.CreateIndex(
                name: "IX_IssueDetailSerials_SerialID",
                table: "IssueDetailSerials",
                column: "SerialID");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UserID",
                table: "Notifications",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Products_BaseUnitID",
                table: "Products",
                column: "BaseUnitID");

            migrationBuilder.CreateIndex(
                name: "IX_Products_BrandID",
                table: "Products",
                column: "BrandID");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryID",
                table: "Products",
                column: "CategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductUnits_ProductID",
                table: "ProductUnits",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductUnits_UnitID",
                table: "ProductUnits",
                column: "UnitID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductUnits_VariantID",
                table: "ProductUnits",
                column: "VariantID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductVariants_ProductID",
                table: "ProductVariants",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptDetailSerials_ReceiptDetailID",
                table: "ReceiptDetailSerials",
                column: "ReceiptDetailID");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptDetailSerials_SerialID",
                table: "ReceiptDetailSerials",
                column: "SerialID");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_PermissionID",
                table: "RolePermissions",
                column: "PermissionID");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_RoleID",
                table: "RolePermissions",
                column: "RoleID");

            migrationBuilder.CreateIndex(
                name: "IX_Serials_BatchID",
                table: "Serials",
                column: "BatchID");

            migrationBuilder.CreateIndex(
                name: "IX_Serials_VariantID",
                table: "Serials",
                column: "VariantID");

            migrationBuilder.CreateIndex(
                name: "IX_StockAdjustments_ApprovedBy",
                table: "StockAdjustments",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_StockAdjustments_BatchID",
                table: "StockAdjustments",
                column: "BatchID");

            migrationBuilder.CreateIndex(
                name: "IX_StockAdjustments_CreatedBy",
                table: "StockAdjustments",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_StockAdjustments_LocationID",
                table: "StockAdjustments",
                column: "LocationID");

            migrationBuilder.CreateIndex(
                name: "IX_StockAdjustments_SerialID",
                table: "StockAdjustments",
                column: "SerialID");

            migrationBuilder.CreateIndex(
                name: "IX_StockAdjustments_VariantID",
                table: "StockAdjustments",
                column: "VariantID");

            migrationBuilder.CreateIndex(
                name: "IX_StockBalances_BatchID",
                table: "StockBalances",
                column: "BatchID");

            migrationBuilder.CreateIndex(
                name: "IX_StockBalances_LocationID",
                table: "StockBalances",
                column: "LocationID");

            migrationBuilder.CreateIndex(
                name: "IX_StockBalances_VariantID",
                table: "StockBalances",
                column: "VariantID");

            migrationBuilder.CreateIndex(
                name: "IX_StockMovements_BatchID",
                table: "StockMovements",
                column: "BatchID");

            migrationBuilder.CreateIndex(
                name: "IX_StockMovements_CreatedBy",
                table: "StockMovements",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_StockMovements_FromLocationID",
                table: "StockMovements",
                column: "FromLocationID");

            migrationBuilder.CreateIndex(
                name: "IX_StockMovements_SerialID",
                table: "StockMovements",
                column: "SerialID");

            migrationBuilder.CreateIndex(
                name: "IX_StockMovements_ToLocationID",
                table: "StockMovements",
                column: "ToLocationID");

            migrationBuilder.CreateIndex(
                name: "IX_StockMovements_VariantID",
                table: "StockMovements",
                column: "VariantID");

            migrationBuilder.CreateIndex(
                name: "IX_StorageLocations_WarehouseID",
                table: "StorageLocations",
                column: "WarehouseID");

            migrationBuilder.CreateIndex(
                name: "IX_UserDevices_UserID",
                table: "UserDevices",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleID",
                table: "Users",
                column: "RoleID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "IncidentReports");

            migrationBuilder.DropTable(
                name: "InventoryCountEvidences");

            migrationBuilder.DropTable(
                name: "IssueDetailSerials");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "ProductUnits");

            migrationBuilder.DropTable(
                name: "ReceiptDetailSerials");

            migrationBuilder.DropTable(
                name: "RolePermissions");

            migrationBuilder.DropTable(
                name: "StockAdjustments");

            migrationBuilder.DropTable(
                name: "StockBalances");

            migrationBuilder.DropTable(
                name: "StockMovements");

            migrationBuilder.DropTable(
                name: "UserDevices");

            migrationBuilder.DropTable(
                name: "InventoryCountDetails");

            migrationBuilder.DropTable(
                name: "GoodsIssueDetails");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DropTable(
                name: "InventoryCountSessions");

            migrationBuilder.DropTable(
                name: "Serials");

            migrationBuilder.DropTable(
                name: "GoodsIssues");

            migrationBuilder.DropTable(
                name: "Batches");

            migrationBuilder.DropTable(
                name: "GoodsReceiptDetails");

            migrationBuilder.DropTable(
                name: "GoodsReceipts");

            migrationBuilder.DropTable(
                name: "ProductVariants");

            migrationBuilder.DropTable(
                name: "StorageLocations");

            migrationBuilder.DropTable(
                name: "Suppliers");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Warehouses");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Brands");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Units");
        }
    }
}
