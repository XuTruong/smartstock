using System;
using System.Collections.Generic;
using System.Linq;
using BusinessObjects.Identity.Enums;
using BusinessObjects.Product.Enums;
using BusinessObjects.Warehouse.Enums;
using Microsoft.EntityFrameworkCore;
using BusinessObjects.Identity;
using BusinessObjects.Stock;
using BusinessObjects.Stock.Enums;
using BusinessObjects.Product;
using BusinessObjects.Product.Enums;
using BusinessObjects.Warehouse;
using BusinessObjects.Procurement;
using BusinessObjects.Procurement.Enums;
using BusinessObjects.Issue;
using BusinessObjects.Issue.Enums;
using BusinessObjects.Inventory;
using BusinessObjects.Inventory.Enums;
using BusinessObjects.Adjustment;
using BusinessObjects.Adjustment.Enums;
using BusinessObjects.Audit;

namespace DataAccessLayer
{
    public static class DbInitializer
    {
        public static void Initialize(SmartStockContext context)
        {
            // Uncomment the line below if you want to wipe the entire database and recreate/reseed it on startup
            // context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            // 1. Seed Roles (Do not modify - keep exactly as they are)
            if (!context.Roles.Any())
            {
                context.Roles.AddRange(
                    new Role { RoleID = 1, RoleName = "Admin", Description = "System Administrator with full access" },
                    new Role { RoleID = 2, RoleName = "Staff", Description = "Warehouse Staff with operational access" },
                    new Role { RoleID = 3, RoleName = "Manager", Description = "Warehouse Manager" }
                );
                SaveWithIdentityInsert(context, "Roles");
            }

            // 2. Seed Users (Do not modify - keep exactly as they are)
            if (!context.Users.Any())
            {
                context.Users.AddRange(
                    new User
                    {
                        UserID = 1,
                        RoleID = 1,
                        FullName = "System Admin",
                        Email = "admin@smartstock.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Duc12345678@"),
                        Phone = "0123456789",
                        Status = UserStatus.ACTIVE,
                        CreatedAt = DateTime.UtcNow
                    },
                    new User
                    {
                        UserID = 2,
                        RoleID = 2,
                        FullName = "Warehouse Staff",
                        Email = "staff@smartstock.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Duc12345678@"),
                        Phone = "0987654321",
                        Status = UserStatus.ACTIVE,
                        CreatedAt = DateTime.UtcNow
                    },
                    new User
                    {
                        UserID = 3,
                        RoleID = 3,
                        FullName = "Warehouse Manager",
                        Email = "manager@smartstock.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Duc12345678@"),
                        Phone = "0112233445",
                        Status = UserStatus.ACTIVE,
                        CreatedAt = DateTime.UtcNow
                    }
                );
                SaveWithIdentityInsert(context, "Users");
            }

            // 3. Seed Permissions
            if (!context.Permissions.Any())
            {
                context.Permissions.AddRange(
                    new Permission { PermissionID = 1, PermissionName = "ViewProducts", Description = "Xem danh sách sản phẩm" },
                    new Permission { PermissionID = 2, PermissionName = "ManageProducts", Description = "Thêm, sửa, xóa sản phẩm" },
                    new Permission { PermissionID = 3, PermissionName = "ViewReceipts", Description = "Xem phiếu nhập kho" },
                    new Permission { PermissionID = 4, PermissionName = "ManageReceipts", Description = "Tạo, sửa phiếu nhập kho" },
                    new Permission { PermissionID = 5, PermissionName = "ApproveReceipts", Description = "Duyệt phiếu nhập kho" },
                    new Permission { PermissionID = 6, PermissionName = "ViewIssues", Description = "Xem phiếu xuất kho" },
                    new Permission { PermissionID = 7, PermissionName = "ManageIssues", Description = "Tạo, sửa phiếu xuất kho" },
                    new Permission { PermissionID = 8, PermissionName = "ViewInventory", Description = "Xem báo cáo và kiểm kho" },
                    new Permission { PermissionID = 9, PermissionName = "ManageInventory", Description = "Thực hiện kiểm kê điều chỉnh" }
                );
                SaveWithIdentityInsert(context, "Permissions");
            }

            // 4. Seed RolePermissions
            if (!context.RolePermissions.Any())
            {
                context.RolePermissions.AddRange(
                    // Admin gets all permissions (1-9)
                    new RolePermission { RolePermissionID = 1, RoleID = 1, PermissionID = 1 },
                    new RolePermission { RolePermissionID = 2, RoleID = 1, PermissionID = 2 },
                    new RolePermission { RolePermissionID = 3, RoleID = 1, PermissionID = 3 },
                    new RolePermission { RolePermissionID = 4, RoleID = 1, PermissionID = 4 },
                    new RolePermission { RolePermissionID = 5, RoleID = 1, PermissionID = 5 },
                    new RolePermission { RolePermissionID = 6, RoleID = 1, PermissionID = 6 },
                    new RolePermission { RolePermissionID = 7, RoleID = 1, PermissionID = 7 },
                    new RolePermission { RolePermissionID = 8, RoleID = 1, PermissionID = 8 },
                    new RolePermission { RolePermissionID = 9, RoleID = 1, PermissionID = 9 },
                    // Manager gets operational and approval permissions
                    new RolePermission { RolePermissionID = 10, RoleID = 3, PermissionID = 1 },
                    new RolePermission { RolePermissionID = 11, RoleID = 3, PermissionID = 3 },
                    new RolePermission { RolePermissionID = 12, RoleID = 3, PermissionID = 4 },
                    new RolePermission { RolePermissionID = 13, RoleID = 3, PermissionID = 5 },
                    new RolePermission { RolePermissionID = 14, RoleID = 3, PermissionID = 6 },
                    new RolePermission { RolePermissionID = 15, RoleID = 3, PermissionID = 7 },
                    new RolePermission { RolePermissionID = 16, RoleID = 3, PermissionID = 8 },
                    new RolePermission { RolePermissionID = 17, RoleID = 3, PermissionID = 9 },
                    // Staff gets view and manage (no approval)
                    new RolePermission { RolePermissionID = 18, RoleID = 2, PermissionID = 1 },
                    new RolePermission { RolePermissionID = 19, RoleID = 2, PermissionID = 3 },
                    new RolePermission { RolePermissionID = 20, RoleID = 2, PermissionID = 4 },
                    new RolePermission { RolePermissionID = 21, RoleID = 2, PermissionID = 6 },
                    new RolePermission { RolePermissionID = 22, RoleID = 2, PermissionID = 7 },
                    new RolePermission { RolePermissionID = 23, RoleID = 2, PermissionID = 8 }
                );
                SaveWithIdentityInsert(context, "RolePermissions");
            }

            // 5. Seed UserDevices
            if (!context.UserDevices.Any())
            {
                context.UserDevices.AddRange(
                    new UserDevice { DeviceID = 1, UserID = 2, DeviceToken = "token_staff_iphone_123", DeviceType = "iOS", LastActive = DateTime.UtcNow },
                    new UserDevice { DeviceID = 2, UserID = 3, DeviceToken = "token_manager_android_456", DeviceType = "Android", LastActive = DateTime.UtcNow }
                );
                SaveWithIdentityInsert(context, "UserDevices");
            }

            // 6. Seed Notifications
            if (!context.Notifications.Any())
            {
                context.Notifications.AddRange(
                    new Notification { NotificationID = 1, UserID = 2, Title = "Phiếu nhập kho mới", Content = "Phiếu nhập kho GR-2026-0002 đã được tạo thành công.", Type = "Receipt", IsRead = false, ReferenceID = 2, CreatedAt = DateTime.UtcNow.AddHours(-1) },
                    new Notification { NotificationID = 2, UserID = 3, Title = "Yêu cầu duyệt phiếu", Content = "Có phiếu nhập kho GR-2026-0002 đang chờ bạn phê duyệt.", Type = "Receipt", IsRead = false, ReferenceID = 2, CreatedAt = DateTime.UtcNow.AddHours(-1) }
                );
                SaveWithIdentityInsert(context, "Notifications");
            }


            // Seeding Warehouses, StorageLocations, Category, Brand, Unit, and Suppliers as requested


            // 7. Seed Warehouses
            if (!context.Warehouses.Any(w => w.WarehouseID == 1))
            {
                context.Warehouses.Add(new BusinessObjects.Warehouse.Warehouse {
                    WarehouseID = 1,
                    WarehouseName = "Central Warehouse (KV1)",
                    Address = "123 Stock Road, HCMC",
                    Status = WarehouseStatus.ACTIVE
                });
                SaveWithIdentityInsert(context, "Warehouses");
            }
            if (!context.Warehouses.Any(w => w.WarehouseID == 2))
            {
                context.Warehouses.AddRange(
                    new BusinessObjects.Warehouse.Warehouse {
                        WarehouseID = 2,
                        WarehouseName = "Northern Branch Warehouse (KV2)",
                        Address = "456 Hoang Hoa Tham, Hanoi",
                        Status = WarehouseStatus.ACTIVE
                    },
                    new BusinessObjects.Warehouse.Warehouse {
                        WarehouseID = 3,
                        WarehouseName = "Southern Backup Warehouse (KV3)",
                        Address = "789 Mau Than, Can Tho",
                        Status = WarehouseStatus.ACTIVE
                    }
                );
                SaveWithIdentityInsert(context, "Warehouses");
            }

            // 8. Seed StorageLocations
            if (!context.StorageLocations.Any(l => l.LocationID == 1))
            {
                context.StorageLocations.AddRange(
                    new BusinessObjects.Warehouse.StorageLocation {
                        LocationID = 1,
                        WarehouseID = 1,
                        Zone = "A",
                        Rack = "01",
                        Shelf = "01",
                        Bin = "01",
                        LocationCode = "A-01-01-01",
                        Status = StorageLocationStatus.ACTIVE
                    },
                    new BusinessObjects.Warehouse.StorageLocation {
                        LocationID = 2,
                        WarehouseID = 1,
                        Zone = "B",
                        Rack = "02",
                        Shelf = "02",
                        Bin = "02",
                        LocationCode = "B-02-02-02",
                        Status = StorageLocationStatus.ACTIVE
                    }
                );
                SaveWithIdentityInsert(context, "StorageLocations");
            }
            if (!context.StorageLocations.Any(l => l.LocationID == 3))
            {
                context.StorageLocations.AddRange(
                    new BusinessObjects.Warehouse.StorageLocation {
                        LocationID = 3,
                        WarehouseID = 1,
                        Zone = "C",
                        Rack = "03",
                        Shelf = "03",
                        Bin = "03",
                        LocationCode = "C-03-03-03",
                        Status = StorageLocationStatus.ACTIVE
                    },
                    new BusinessObjects.Warehouse.StorageLocation {
                        LocationID = 4,
                        WarehouseID = 1,
                        Zone = "D",
                        Rack = "04",
                        Shelf = "04",
                        Bin = "04",
                        LocationCode = "D-04-04-04",
                        Status = StorageLocationStatus.ACTIVE
                    },
                    new BusinessObjects.Warehouse.StorageLocation {
                        LocationID = 5,
                        WarehouseID = 2,
                        Zone = "A",
                        Rack = "01",
                        Shelf = "01",
                        Bin = "01",
                        LocationCode = "A-01-01-01",
                        Status = StorageLocationStatus.ACTIVE
                    },
                    new BusinessObjects.Warehouse.StorageLocation {
                        LocationID = 6,
                        WarehouseID = 2,
                        Zone = "B",
                        Rack = "02",
                        Shelf = "02",
                        Bin = "02",
                        LocationCode = "B-02-02-02",
                        Status = StorageLocationStatus.ACTIVE
                    },
                    new BusinessObjects.Warehouse.StorageLocation {
                        LocationID = 7,
                        WarehouseID = 3,
                        Zone = "A",
                        Rack = "01",
                        Shelf = "01",
                        Bin = "01",
                        LocationCode = "A-01-01-01",
                        Status = StorageLocationStatus.ACTIVE
                    },
                    new BusinessObjects.Warehouse.StorageLocation {
                        LocationID = 8,
                        WarehouseID = 3,
                        Zone = "B",
                        Rack = "02",
                        Shelf = "02",
                        Bin = "02",
                        LocationCode = "B-02-02-02",
                        Status = StorageLocationStatus.ACTIVE
                    }
                );
                SaveWithIdentityInsert(context, "StorageLocations");
            }

            // 9. Seed Category
            if (!context.Categories.Any(c => c.CategoryID == 1))
            {
                context.Categories.Add(new BusinessObjects.Product.Category
                {
                    CategoryID = 1,
                    CategoryName = "Laptop & Computer Components",
                    Description = "Latop vi xử lý, thế hệ mới"
                });
                SaveWithIdentityInsert(context, "Categories");
            }
            if (!context.Categories.Any(c => c.CategoryID == 2))
            {
                context.Categories.AddRange(
                    new BusinessObjects.Product.Category { CategoryID = 2, CategoryName = "RAM, Storage, Keyboards, Mice", Description = "RAM, Storage, Keyboards, Mice" },
                    new BusinessObjects.Product.Category { CategoryID = 3, CategoryName = "Mouses", Description = "Mouses" }
                );
                SaveWithIdentityInsert(context, "Categories");
            }

            // 10. Seed Brand
            if (!context.Brands.Any(b => b.BrandID == 1))
            {
                context.Brands.Add(new BusinessObjects.Product.Brand
                {
                    BrandID = 1,
                    BrandName = "Intel",
                    Country = "USA"
                });
                SaveWithIdentityInsert(context, "Brands");
            }
            if (!context.Brands.Any(b => b.BrandID == 2))
            {
                context.Brands.AddRange(
                    new BusinessObjects.Product.Brand { BrandID = 2, BrandName = "ASUS", Country = "Taiwan" },
                    new BusinessObjects.Product.Brand { BrandID = 3, BrandName = "Cisco", Country = "USA" },
                    new BusinessObjects.Product.Brand { BrandID = 4, BrandName = "Kingston", Country = "USA" }
                );
                SaveWithIdentityInsert(context, "Brands");
            }

            // 11. Seed Unit
            if (!context.Units.Any(u => u.UnitID == 1))
            {
                context.Units.Add(new BusinessObjects.Product.Unit
                {
                    UnitID = 1,
                    UnitName = "Piece",
                    Symbol = "Pcs"
                });
                SaveWithIdentityInsert(context, "Units");
            }
            if (!context.Units.Any(u => u.UnitID == 2))
            {
                context.Units.AddRange(
                    new BusinessObjects.Product.Unit { UnitID = 2, UnitName = "Box", Symbol = "Box" },
                    new BusinessObjects.Product.Unit { UnitID = 3, UnitName = "Pack", Symbol = "Pack" }
                );
                SaveWithIdentityInsert(context, "Units");
            }

            // 15. Seed Suppliers
            if (!context.Suppliers.Any())
            {
                context.Suppliers.AddRange(
                    new Supplier { SupplierID = 1, SupplierName = "Phong Vu Computer", Phone = "19006035", Email = "contact@phongvu.vn", Address = "230 Nguyen Thi Minh Khai, HCMC", Status = SupplierStatus.ACTIVE },
                    new Supplier { SupplierID = 2, SupplierName = "FPT Synnex", Phone = "02473006006", Email = "fptsynnex@fpt.com.vn", Address = "FPT Tower, Cau Giay, Hanoi", Status = SupplierStatus.ACTIVE },
                    new Supplier { SupplierID = 3, SupplierName = "Viettel Distribution", Phone = "02462555460", Email = "distribution@viettel.com.vn", Address = "1 Giang Van Minh, Hanoi", Status = SupplierStatus.ACTIVE }
                );
                SaveWithIdentityInsert(context, "Suppliers");
            }

            // Bypassing all subsequent product and transactional seed data
            return;


            // 12. Seed Products
            if (!context.Products.Any(p => p.ProductID == 1))
            {
                context.Products.AddRange(
                    new BusinessObjects.Product.Product {
                        ProductID = 1,
                        CategoryID = 1,
                        BrandID = 1,
                        BaseUnitID = 1,
                        ProductName = "Intel Core i7-12700K Processor",
                        ImageUrl = "https://images.unsplash.com/photo-1591799264318-7e6ef8ddb7ea?w=300",
                        TrackingMethod = TrackingMethod.NONE,
                        Description = "Intel Core i7 12th Gen LGA1700 CPU",
                        Status = ProductStatus.ACTIVE
                    },
                    new BusinessObjects.Product.Product {
                        ProductID = 2,
                        CategoryID = 1,
                        BrandID = 1,
                        BaseUnitID = 1,
                        ProductName = "ASUS ROG Strix Z690-E Gaming Motherboard",
                        ImageUrl = "https://images.unsplash.com/photo-1562976540-1502c2145186?w=300",
                        TrackingMethod = TrackingMethod.NONE,
                        Description = "ASUS ROG Intel Z690 ATX Motherboard",
                        Status = ProductStatus.ACTIVE
                    }
                );
                SaveWithIdentityInsert(context, "Products");
            }
            if (!context.Products.Any(p => p.ProductID == 3))
            {
                context.Products.AddRange(
                    new BusinessObjects.Product.Product {
                        ProductID = 3,
                        CategoryID = 2,
                        BrandID = 4,
                        BaseUnitID = 1,
                        ProductName = "Kingston Fury Beast 16GB DDR5 RAM",
                        ImageUrl = "https://images.unsplash.com/photo-1542751371-adc38448a05e?w=300",
                        TrackingMethod = TrackingMethod.BATCH,
                        Description = "Kingston Fury Beast 16GB DDR5 5200MHz RAM",
                        Status = ProductStatus.ACTIVE
                    },
                    new BusinessObjects.Product.Product {
                        ProductID = 4,
                        CategoryID = 3,
                        BrandID = 3,
                        BaseUnitID = 1,
                        ProductName = "Cisco Catalyst 2960 Switch",
                        ImageUrl = "https://images.unsplash.com/photo-1544244015-0df4b3ffc6b0?w=300",
                        TrackingMethod = TrackingMethod.SERIAL,
                        Description = "Cisco Catalyst 2960 24-Port Fast Ethernet Switch",
                        Status = ProductStatus.ACTIVE
                    },
                    new BusinessObjects.Product.Product {
                        ProductID = 5,
                        CategoryID = 1,
                        BrandID = 2,
                        BaseUnitID = 1,
                        ProductName = "Medical Ventilator MV-200",
                        ImageUrl = "https://images.unsplash.com/photo-1584308666744-24d5c474f2ae?w=300",
                        TrackingMethod = TrackingMethod.BATCH_AND_SERIAL,
                        Description = "High-end medical ventilator tracked by Batch and Serial",
                        Status = ProductStatus.ACTIVE
                    }
                );
                SaveWithIdentityInsert(context, "Products");
            }

            // 13. Seed ProductVariants
            if (!context.ProductVariants.Any(v => v.VariantID == 1))
            {
                context.ProductVariants.AddRange(
                    new BusinessObjects.Product.ProductVariant {
                        VariantID = 1,
                        ProductID = 1,
                        VariantName = "Standard",
                        SKU = "CPU-INT-i7-12",
                        Barcode = "8806092104523",
                        MinimumStockLevel = 10,
                        CostPrice = 7500000m,
                        ImageUrl = "https://images.unsplash.com/photo-1591799264318-7e6ef8ddb7ea?w=300",
                        Status = ProductVariantStatus.ACTIVE
                    },
                    new BusinessObjects.Product.ProductVariant {
                        VariantID = 2,
                        ProductID = 2,
                        VariantName = "Standard",
                        SKU = "MB-ASU-Z690",
                        Barcode = "8806092104524",
                        MinimumStockLevel = 5,
                        CostPrice = 9000000m,
                        ImageUrl = "https://images.unsplash.com/photo-1562976540-1502c2145186?w=300",
                        Status = ProductVariantStatus.ACTIVE
                    }
                );
                SaveWithIdentityInsert(context, "ProductVariants");
            }
            if (!context.ProductVariants.Any(v => v.VariantID == 3))
            {
                context.ProductVariants.AddRange(
                    new BusinessObjects.Product.ProductVariant {
                        VariantID = 3,
                        ProductID = 3,
                        VariantName = "Standard",
                        SKU = "RAM-KIN-16D5",
                        Barcode = "8806092104525",
                        MinimumStockLevel = 20,
                        CostPrice = 1500000m,
                        ImageUrl = "https://images.unsplash.com/photo-1542751371-adc38448a05e?w=300",
                        Status = ProductVariantStatus.ACTIVE
                    },
                    new BusinessObjects.Product.ProductVariant {
                        VariantID = 4,
                        ProductID = 4,
                        VariantName = "Standard",
                        SKU = "SW-CIS-2960",
                        Barcode = "8806092104526",
                        MinimumStockLevel = 3,
                        CostPrice = 12000000m,
                        ImageUrl = "https://images.unsplash.com/photo-1544244015-0df4b3ffc6b0?w=300",
                        Status = ProductVariantStatus.ACTIVE
                    },
                    new BusinessObjects.Product.ProductVariant {
                        VariantID = 5,
                        ProductID = 5,
                        VariantName = "Standard",
                        SKU = "MED-VENT-200",
                        Barcode = "8806092104527",
                        MinimumStockLevel = 2,
                        CostPrice = 15000000m,
                        ImageUrl = "https://images.unsplash.com/photo-1584308666744-24d5c474f2ae?w=300",
                        Status = ProductVariantStatus.ACTIVE
                    }
                );
                SaveWithIdentityInsert(context, "ProductVariants");
            }

            // 14. Seed ProductUnits
            if (!context.ProductUnits.Any())
            {
                context.ProductUnits.AddRange(
                    new ProductUnit { ProductUnitID = 1, VariantID = 1, UnitID = 2, ConversionFactor = 10 },
                    new ProductUnit { ProductUnitID = 2, VariantID = 3, UnitID = 2, ConversionFactor = 20 }
                );
                SaveWithIdentityInsert(context, "ProductUnits");
            }

            // 15. Seed Suppliers (Moved up before Products)

            // 16. Seed IncidentReports
            if (!context.IncidentReports.Any())
            {
                context.IncidentReports.AddRange(
                    new IncidentReport
                    {
                        IncidentID = 1,
                        ReportedBy = 2, // Staff
                        WarehouseID = 1,
                        LocationID = 1,
                        VariantID = 1,
                        Title = "Vỏ hộp CPU móp méo",
                        Description = "Hộp đựng của bộ vi xử lý Intel i7 bị móp góc nhẹ khi dỡ hàng, kiểm tra chip bên trong vẫn nguyên vẹn.",
                        ImageUrl = "",
                        Severity = "Low",
                        Status = IncidentStatus.PENDING,
                        CreatedAt = DateTime.UtcNow.AddDays(-5),
                        UpdatedAt = DateTime.UtcNow.AddDays(-5)
                    },
                    new IncidentReport
                    {
                        IncidentID = 2,
                        ReportedBy = 2, // Staff
                        WarehouseID = 2,
                        LocationID = 5,
                        VariantID = 3,
                        Title = "Vỡ vỏ hộp RAM",
                        Description = "Hộp mica bảo vệ RAM Kingston bị nứt vỡ trong quá trình sắp xếp kệ hàng.",
                        ImageUrl = "",
                        Severity = "Medium",
                        Status = IncidentStatus.RESOLVED,
                        CreatedAt = DateTime.UtcNow.AddDays(-2),
                        UpdatedAt = DateTime.UtcNow.AddDays(-1)
                    }
                );
                SaveWithIdentityInsert(context, "IncidentReports");
            }

            // 17. Seed GoodsReceipts & GoodsReceiptDetails
            if (!context.GoodsReceipts.Any())
            {
                context.GoodsReceipts.AddRange(
                    new GoodsReceipt
                    {
                        ReceiptID = 1,
                        SupplierID = 1,
                        CreatedBy = 2, // Staff
                        ApprovedBy = 3, // Manager
                        ReceiptCode = "GR-2026-0001",
                        ReceiptDate = DateTime.UtcNow.AddDays(-10),
                        Status = ReceiptStatus.APPROVED,
                        Note = "Nhập hàng bộ vi xử lý và mainboard tháng 6",
                        CreatedAt = DateTime.UtcNow.AddDays(-10),
                        ApprovedAt = DateTime.UtcNow.AddDays(-10)
                    },
                    new GoodsReceipt
                    {
                        ReceiptID = 2,
                        SupplierID = 2,
                        CreatedBy = 2,
                        ReceiptCode = "GR-2026-0002",
                        ReceiptDate = DateTime.UtcNow.AddDays(-2),
                        Status = ReceiptStatus.PENDING,
                        Note = "Nhập RAM Kingston và Switch Cisco dự phòng",
                        CreatedAt = DateTime.UtcNow.AddDays(-2)
                    }
                );
                SaveWithIdentityInsert(context, "GoodsReceipts");
            }

            if (!context.GoodsReceiptDetails.Any())
            {
                context.GoodsReceiptDetails.AddRange(
                    // Details for Receipt 1
                    new GoodsReceiptDetail
                    {
                        ReceiptDetailID = 1,
                        ReceiptID = 1,
                        VariantID = 1,
                        LocationID = 1,
                        UnitID = 1,
                        Quantity = 100,
                        UnitPrice = 7200000m,
                        ConversionRate = 1,
                        InventoryQuantity = 100,
                        InventoryUnitPrice = 7200000m
                    },
                    new GoodsReceiptDetail
                    {
                        ReceiptDetailID = 2,
                        ReceiptID = 1,
                        VariantID = 2,
                        LocationID = 2,
                        UnitID = 1,
                        Quantity = 45,
                        UnitPrice = 8800000m,
                        ConversionRate = 1,
                        InventoryQuantity = 45,
                        InventoryUnitPrice = 8800000m
                    },
                    // Details for Receipt 2
                    new GoodsReceiptDetail
                    {
                        ReceiptDetailID = 3,
                        ReceiptID = 2,
                        VariantID = 3,
                        LocationID = 3,
                        UnitID = 1,
                        Quantity = 50,
                        UnitPrice = 1400000m,
                        ConversionRate = 1,
                        InventoryQuantity = 50,
                        InventoryUnitPrice = 1400000m
                    },
                    new GoodsReceiptDetail
                    {
                        ReceiptDetailID = 4,
                        ReceiptID = 2,
                        VariantID = 4,
                        LocationID = 4,
                        UnitID = 1,
                        Quantity = 4,
                        UnitPrice = 11500000m,
                        ConversionRate = 1,
                        InventoryQuantity = 4,
                        InventoryUnitPrice = 11500000m
                    }
                );
                SaveWithIdentityInsert(context, "GoodsReceiptDetails");
            }

            // 18. Seed Batches & Serials
            if (!context.Batches.Any())
            {
                context.Batches.AddRange(
                    new Batch
                    {
                        BatchID = 1,
                        VariantID = 3, // Kingston RAM (Batch tracking)
                        ReceiptDetailID = 3,
                        BatchNumber = "BAT-KIN-RAM2026-01",
                        ReceivedDate = DateTime.UtcNow.AddDays(-2),
                        ManufactureDate = DateTime.UtcNow.AddDays(-60),
                        ExpiryDate = DateTime.UtcNow.AddDays(1000),
                        Status = BatchStatus.ACTIVE
                    }
                );
                SaveWithIdentityInsert(context, "Batches");
            }

            if (!context.Serials.Any())
            {
                context.Serials.AddRange(
                    new Serial
                    {
                        SerialID = 1,
                        VariantID = 4, // Cisco Switch (Serial tracking)
                        BatchID = null,
                        SerialNumber = "CISCO2960-SN0001",
                        ReceivedDate = DateTime.UtcNow.AddDays(-2),
                        Status = SerialStatus.AVAILABLE
                    },
                    new Serial
                    {
                        SerialID = 2,
                        VariantID = 4,
                        BatchID = null,
                        SerialNumber = "CISCO2960-SN0002",
                        ReceivedDate = DateTime.UtcNow.AddDays(-2),
                        Status = SerialStatus.AVAILABLE
                    },
                    new Serial
                    {
                        SerialID = 3,
                        VariantID = 4,
                        BatchID = null,
                        SerialNumber = "CISCO2960-SN0003",
                        ReceivedDate = DateTime.UtcNow.AddDays(-2),
                        Status = SerialStatus.AVAILABLE
                    },
                    new Serial
                    {
                        SerialID = 4,
                        VariantID = 4,
                        BatchID = null,
                        SerialNumber = "CISCO2960-SN0004",
                        ReceivedDate = DateTime.UtcNow.AddDays(-2),
                        Status = SerialStatus.SOLD // Will be issued below
                    }
                );
                SaveWithIdentityInsert(context, "Serials");
            }

            if (!context.ReceiptDetailSerials.Any())
            {
                context.ReceiptDetailSerials.AddRange(
                    new ReceiptDetailSerial { ReceiptDetailSerialID = 1, ReceiptDetailID = 4, SerialID = 1 },
                    new ReceiptDetailSerial { ReceiptDetailSerialID = 2, ReceiptDetailID = 4, SerialID = 2 },
                    new ReceiptDetailSerial { ReceiptDetailSerialID = 3, ReceiptDetailID = 4, SerialID = 3 },
                    new ReceiptDetailSerial { ReceiptDetailSerialID = 4, ReceiptDetailID = 4, SerialID = 4 }
                );
                SaveWithIdentityInsert(context, "ReceiptDetailSerials");
            }

            // 19. Seed GoodsIssues, GoodsIssueDetails, IssueDetailSerials
            if (!context.GoodsIssues.Any())
            {
                context.GoodsIssues.AddRange(
                    new GoodsIssue
                    {
                        IssueID = 1,
                        CreatedBy = 2, // Staff
                        ApprovedBy = 3, // Manager
                        ApprovedAt = DateTime.UtcNow.AddDays(-1),
                        IssueCode = "GI-2026-0001",
                        IssueDate = DateTime.UtcNow.AddDays(-1),
                        ReceiverName = "Nguyen Van A (Tech Dept)",
                        Reason = "Cung cấp Switch mạng cho văn phòng mới",
                        Status = IssueStatus.APPROVED,
                        CreatedAt = DateTime.UtcNow.AddDays(-1)
                    }
                );
                SaveWithIdentityInsert(context, "GoodsIssues");
            }

            if (!context.GoodsIssueDetails.Any())
            {
                context.GoodsIssueDetails.AddRange(
                    new GoodsIssueDetail
                    {
                        IssueDetailID = 1,
                        IssueID = 1,
                        VariantID = 4, // Cisco Switch
                        LocationID = 4,
                        UnitID = 1,
                        Quantity = 1,
                        UnitPrice = 11500000m,
                        ConversionRate = 1,
                        InventoryQuantity = 1
                    }
                );
                SaveWithIdentityInsert(context, "GoodsIssueDetails");
            }

            if (!context.IssueDetailSerials.Any())
            {
                context.IssueDetailSerials.AddRange(
                    new IssueDetailSerial
                    {
                        IssueDetailSerialID = 1,
                        IssueDetailID = 1,
                        SerialID = 4 // SN0004
                    }
                );
                SaveWithIdentityInsert(context, "IssueDetailSerials");
            }

            // 20. Seed Stock Balances
            if (!context.StockBalances.Any(sb => sb.StockBalanceID == 1))
            {
                context.StockBalances.AddRange(
                    new StockBalance { StockBalanceID = 1, VariantID = 1, LocationID = 1, Quantity = 100, LastUpdated = DateTime.UtcNow },
                    new StockBalance { StockBalanceID = 2, VariantID = 2, LocationID = 2, Quantity = 45, LastUpdated = DateTime.UtcNow }
                );
                SaveWithIdentityInsert(context, "StockBalances");
            }
            if (!context.StockBalances.Any(sb => sb.StockBalanceID == 3))
            {
                context.StockBalances.AddRange(
                    new StockBalance { StockBalanceID = 3, VariantID = 3, LocationID = 3, Quantity = 50, LastUpdated = DateTime.UtcNow },
                    new StockBalance { StockBalanceID = 4, VariantID = 4, LocationID = 4, Quantity = 3, LastUpdated = DateTime.UtcNow }, // 4 received, 1 issued -> 3 remaining
                    new StockBalance { StockBalanceID = 5, VariantID = 4, LocationID = 5, Quantity = 0, LastUpdated = DateTime.UtcNow }
                );
                SaveWithIdentityInsert(context, "StockBalances");
            }

            // 21. Seed Stock Movements
            if (!context.StockMovements.Any())
            {
                context.StockMovements.AddRange(
                    new StockMovement
                    {
                        MovementID = 1,
                        VariantID = 1,
                        BatchID = null,
                        SerialID = null,
                        MovementType = MovementType.RECEIPT,
                        ReferenceType = ReferenceType.RECEIPT,
                        ReferenceID = 1,
                        ReferenceCode = "GR-2026-0001",
                        Quantity = 100,
                        QuantityBefore = 0,
                        QuantityAfter = 100,
                        Variance = 100,
                        FromLocationID = null,
                        ToLocationID = 1,
                        CreatedBy = 2,
                        CreatedAt = DateTime.UtcNow.AddDays(-10),
                        Remark = "Nhập kho ban đầu"
                    },
                    new StockMovement
                    {
                        MovementID = 2,
                        VariantID = 2,
                        BatchID = null,
                        SerialID = null,
                        MovementType = MovementType.RECEIPT,
                        ReferenceType = ReferenceType.RECEIPT,
                        ReferenceID = 1,
                        ReferenceCode = "GR-2026-0001",
                        Quantity = 45,
                        QuantityBefore = 0,
                        QuantityAfter = 45,
                        Variance = 45,
                        FromLocationID = null,
                        ToLocationID = 2,
                        CreatedBy = 2,
                        CreatedAt = DateTime.UtcNow.AddDays(-10),
                        Remark = "Nhập kho ban đầu"
                    },
                    new StockMovement
                    {
                        MovementID = 3,
                        VariantID = 4,
                        BatchID = null,
                        SerialID = 1,
                        MovementType = MovementType.RECEIPT,
                        ReferenceType = ReferenceType.RECEIPT,
                        ReferenceID = 2,
                        ReferenceCode = "GR-2026-0002",
                        Quantity = 4,
                        QuantityBefore = 0,
                        QuantityAfter = 4,
                        Variance = 4,
                        FromLocationID = null,
                        ToLocationID = 4,
                        CreatedBy = 2,
                        CreatedAt = DateTime.UtcNow.AddDays(-2),
                        Remark = "Nhập kho thiết bị Switch"
                    },
                    new StockMovement
                    {
                        MovementID = 4,
                        VariantID = 4,
                        BatchID = null,
                        SerialID = 4,
                        MovementType = MovementType.ISSUE,
                        ReferenceType = ReferenceType.ISSUE,
                        ReferenceID = 1,
                        ReferenceCode = "GI-2026-0001",
                        Quantity = 1,
                        QuantityBefore = 4,
                        QuantityAfter = 3,
                        Variance = -1,
                        FromLocationID = 4,
                        ToLocationID = null,
                        CreatedBy = 2,
                        CreatedAt = DateTime.UtcNow.AddDays(-1),
                        Remark = "Xuất lắp đặt Switch mạng"
                    }
                );
                SaveWithIdentityInsert(context, "StockMovements");
            }

            // 22. Seed InventoryCountSessions, Details, Evidences
            if (!context.InventoryCountSessions.Any())
            {
                context.InventoryCountSessions.AddRange(
                    new InventoryCountSession
                    {
                        SessionID = 1,
                        WarehouseID = 1,
                        SessionCode = "ICS-2026-0001",
                        CountType = CountType.PRODUCT,
                        Status = InventoryCountStatus.APPROVED,
                        Description = "Kiểm kê CPU và Mainboard định kỳ hàng tháng",
                        CountDate = DateTime.UtcNow.AddDays(-1),
                        CreatedBy = 2,
                        CreatedAt = DateTime.UtcNow.AddDays(-1),
                        PostedBy = 3,
                        PostedAt = DateTime.UtcNow.AddDays(-1)
                    }
                );
                SaveWithIdentityInsert(context, "InventoryCountSessions");
            }

            if (!context.InventoryCountDetails.Any())
            {
                context.InventoryCountDetails.AddRange(
                    new InventoryCountDetail
                    {
                        CountDetailID = 1,
                        SessionID = 1,
                        VariantID = 1, // CPU
                        LocationID = 1,
                        SystemQuantity = 100,
                        ActualQuantity = 99,
                        DifferenceQuantity = -1,
                        Variance = -1,
                        VarianceReason = "Lỗi hao hụt kiểm đếm",
                        CountedBy = 2,
                        Note = "Kiểm đếm 99 chiếc CPU",
                        ImageUrl = ""
                    },
                    new InventoryCountDetail
                    {
                        CountDetailID = 2,
                        SessionID = 1,
                        VariantID = 2, // Motherboard
                        LocationID = 2,
                        SystemQuantity = 45,
                        ActualQuantity = 45,
                        DifferenceQuantity = 0,
                        Variance = 0,
                        CountedBy = 2,
                        Note = "Khớp số lượng 45 chiếc",
                        ImageUrl = ""
                    }
                );
                SaveWithIdentityInsert(context, "InventoryCountDetails");
            }

            if (!context.InventoryCountEvidences.Any())
            {
                context.InventoryCountEvidences.AddRange(
                    new InventoryCountEvidence
                    {
                        Id = 1,
                        CountDetailID = 1,
                        ImageUrl = "https://images.unsplash.com/photo-1591799264318-7e6ef8ddb7ea?w=600",
                        Description = "Ảnh chụp kệ CPU A-01-01 kiểm kê",
                        CreatedBy = 2,
                        CreatedAt = DateTime.UtcNow.AddDays(-1)
                    }
                );
                SaveWithIdentityInsert(context, "InventoryCountEvidences");
            }

            // 23. Seed StockAdjustments
            if (!context.StockAdjustments.Any())
            {
                context.StockAdjustments.AddRange(
                    new StockAdjustment
                    {
                        AdjustmentID = 1,
                        VariantID = 1, // CPU
                        LocationID = 1,
                        QuantityChanged = -1,
                        AdjustmentType = AdjustmentType.DECREASE,
                        Reason = "Điều chỉnh số lượng CPU hao hụt sau kiểm kê ICS-2026-0001",
                        CreatedBy = 2,
                        ApprovedBy = 3,
                        ApprovedAt = DateTime.UtcNow,
                        Status = AdjustmentStatus.APPROVED,
                        CreatedAt = DateTime.UtcNow
                    }
                );
                SaveWithIdentityInsert(context, "StockAdjustments");
            }

            // 24. Seed AuditLogs
            if (!context.AuditLogs.Any())
            {
                context.AuditLogs.AddRange(
                    new AuditLog
                    {
                        AuditLogID = 1,
                        UserID = 2,
                        ActionType = "INSERT",
                        EntityName = "GoodsReceipt",
                        EntityID = 2,
                        OldValue = "",
                        NewValue = "ReceiptCode: GR-2026-0002, Status: Pending",
                        CreatedAt = DateTime.UtcNow.AddDays(-2),
                        IPAddress = "127.0.0.1"
                    },
                    new AuditLog
                    {
                        AuditLogID = 2,
                        UserID = 3,
                        ActionType = "UPDATE",
                        EntityName = "StockAdjustment",
                        EntityID = 1,
                        OldValue = "Status: Pending",
                        NewValue = "Status: Approved",
                        CreatedAt = DateTime.UtcNow,
                        IPAddress = "127.0.0.1"
                    }
                );
                SaveWithIdentityInsert(context, "AuditLogs");
            }
        }

        private static void SaveWithIdentityInsert(SmartStockContext context, string tableName)
        {
            context.Database.OpenConnection();
            try
            {
                context.Database.ExecuteSqlRaw($"SET IDENTITY_INSERT {tableName} ON");
                context.SaveChanges();
                context.Database.ExecuteSqlRaw($"SET IDENTITY_INSERT {tableName} OFF");
            }
            finally
            {
                context.Database.CloseConnection();
            }
        }
    }
}


