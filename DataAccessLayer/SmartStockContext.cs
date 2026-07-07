using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using BusinessObjects.Identity;
using BusinessObjects.Product;
using BusinessObjects.Warehouse;
using BusinessObjects.Procurement;
using BusinessObjects.Issue;
using BusinessObjects.Stock;
using BusinessObjects.Inventory;
using BusinessObjects.Adjustment;
using BusinessObjects.Audit;

namespace DataAccessLayer
{
    public class SmartStockContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<UserDevice> UserDevices { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        
        public DbSet<BusinessObjects.Product.Product> Products { get; set; }
        public DbSet<ProductVariant> ProductVariants { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<ProductUnit> ProductUnits { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        
        public DbSet<BusinessObjects.Warehouse.Warehouse> Warehouses { get; set; }
        public DbSet<StorageLocation> StorageLocations { get; set; }
        public DbSet<BusinessObjects.Warehouse.IncidentReport> IncidentReports { get; set; }
        
        public DbSet<GoodsReceipt> GoodsReceipts { get; set; }
        public DbSet<GoodsReceiptDetail> GoodsReceiptDetails { get; set; }
        public DbSet<ReceiptDetailSerial> ReceiptDetailSerials { get; set; }
        
        public DbSet<GoodsIssue> GoodsIssues { get; set; }
        public DbSet<GoodsIssueDetail> GoodsIssueDetails { get; set; }
        public DbSet<IssueDetailSerial> IssueDetailSerials { get; set; }
        public DbSet<GoodsIssueBatchAllocation> GoodsIssueBatchAllocations { get; set; }
        
        public DbSet<Batch> Batches { get; set; }
        public DbSet<Serial> Serials { get; set; }
        public DbSet<StockBalance> StockBalances { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; }
        
        public DbSet<InventoryCountSession> InventoryCountSessions { get; set; }
        public DbSet<InventoryCountDetail> InventoryCountDetails { get; set; }
        public DbSet<InventoryCountEvidence> InventoryCountEvidences { get; set; }
        
        public DbSet<StockAdjustment> StockAdjustments { get; set; }
        
        public DbSet<AuditLog> AuditLogs { get; set; }

        private string GetConnectionString()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", true, true)
                .Build();
            return configuration["ConnectionStrings:Dev"];
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(GetConnectionString());
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Disable cascading deletes globally to avoid FK cycle errors in SQL Server
            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.NoAction;
            }

            modelBuilder.Entity<StorageLocation>()
                .HasIndex(s => new { s.WarehouseID, s.LocationCode })
                .IsUnique();
        }
    }
}