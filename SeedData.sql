-- =======================================================
-- SCRIPT RESET VÀ KHỞI TẠO LẠI DỮ LIỆU SẢN PHẨM & KHO
-- (BẢO TOÀN DANH SÁCH TÀI KHOẢN NGƯỜI DÙNG - USER & ROLE)
-- =======================================================

-- 1. TẮT TẠM THỜI RÀNG BUỘC KHÓA NGOẠI ĐỂ DỌN DẸP DỮ LIỆU
EXEC sp_MSforeachtable "ALTER TABLE ? NOCHECK CONSTRAINT all"

-- 2. XÓA DỮ LIỆU CŨ TỪ CÁC BẢNG LIÊN QUAN ĐẾN KHO VÀ SẢN PHẨM
DELETE FROM AuditLogs;
DELETE FROM StockAdjustments;
DELETE FROM InventoryCountEvidences;
DELETE FROM InventoryCountDetails;
DELETE FROM InventoryCountSessions;
DELETE FROM StockMovements;
DELETE FROM StockBalances;
DELETE FROM IssueDetailSerials;
DELETE FROM GoodsIssueDetails;
DELETE FROM GoodsIssues;
DELETE FROM ReceiptDetailSerials;
DELETE FROM Serials;
DELETE FROM Batches;
DELETE FROM GoodsReceiptDetails;
DELETE FROM GoodsReceipts;
DELETE FROM IncidentReports;
DELETE FROM StorageLocations;
DELETE FROM Warehouses;
DELETE FROM ProductUnits;
DELETE FROM ProductVariants;
DELETE FROM Products;
DELETE FROM Suppliers;
DELETE FROM Units;
DELETE FROM Brands;
DELETE FROM Categories;

-- 3. BẬT LẠI RÀNG BUỘC KHÓA NGOẠI
EXEC sp_MSforeachtable "ALTER TABLE ? WITH CHECK CHECK CONSTRAINT all"

-- 4. RESET LẠI GIÁ TRỊ IDENTITY (AUTO-INCREMENT) VỀ 0
DBCC CHECKIDENT ('Categories', RESEED, 0);
DBCC CHECKIDENT ('Brands', RESEED, 0);
DBCC CHECKIDENT ('Suppliers', RESEED, 0);
DBCC CHECKIDENT ('Units', RESEED, 0);
DBCC CHECKIDENT ('Products', RESEED, 0);
DBCC CHECKIDENT ('ProductVariants', RESEED, 0);
DBCC CHECKIDENT ('ProductUnits', RESEED, 0);
DBCC CHECKIDENT ('Warehouses', RESEED, 0);
DBCC CHECKIDENT ('StorageLocations', RESEED, 0);
DBCC CHECKIDENT ('GoodsReceipts', RESEED, 0);
DBCC CHECKIDENT ('GoodsReceiptDetails', RESEED, 0);
DBCC CHECKIDENT ('Batches', RESEED, 0);
DBCC CHECKIDENT ('Serials', RESEED, 0);
DBCC CHECKIDENT ('ReceiptDetailSerials', RESEED, 0);
DBCC CHECKIDENT ('StockBalances', RESEED, 0);
DBCC CHECKIDENT ('StockMovements', RESEED, 0);
DBCC CHECKIDENT ('GoodsIssues', RESEED, 0);
DBCC CHECKIDENT ('GoodsIssueDetails', RESEED, 0);
DBCC CHECKIDENT ('IssueDetailSerials', RESEED, 0);
DBCC CHECKIDENT ('InventoryCountSessions', RESEED, 0);
DBCC CHECKIDENT ('InventoryCountDetails', RESEED, 0);
DBCC CHECKIDENT ('StockAdjustments', RESEED, 0);
DBCC CHECKIDENT ('AuditLogs', RESEED, 0);

-- =======================================================
-- BẮT ĐẦU CHÈN DỮ LIỆU MẪU MỚI (CHUẨN LOGIC)
-- =======================================================

-- 4.1. Insert Categories
SET IDENTITY_INSERT Categories ON;
INSERT INTO Categories (CategoryID, CategoryName, Description) VALUES 
(1, N'Điện thoại', N'Các loại điện thoại thông minh'),
(2, N'Laptop', N'Máy tính xách tay'),
(3, N'Đồng hồ thông minh', N'Đồng hồ SmartWatch'),
(4, N'Phụ kiện', N'Phụ kiện công nghệ các loại'),
(5, N'Dược phẩm & Y tế', N'Các sản phẩm y tế và chăm sóc sức khỏe');
SET IDENTITY_INSERT Categories OFF;

-- 4.2. Insert Brands
SET IDENTITY_INSERT Brands ON;
INSERT INTO Brands (BrandID, BrandName, Country) VALUES 
(1, 'Apple', 'USA'),
(2, 'Samsung', 'Korea'),
(3, 'Dell', 'USA'),
(4, 'Sony', 'Japan'),
(5, 'Pharmedic', 'Vietnam');
SET IDENTITY_INSERT Brands OFF;

-- 4.3. Insert Suppliers (NHÀ CUNG CẤP)
SET IDENTITY_INSERT Suppliers ON;
INSERT INTO Suppliers (SupplierID, SupplierName, Phone, Email, Address, Status) VALUES 
(1, N'Công ty TNHH Apple Việt Nam', '02811112222', 'contact@apple.vn', N'Quận 1, TP.HCM', 'Active'),
(2, N'Đại lý Samsung Toàn Quốc', '02433334444', 'sales@samsung.vn', N'Ba Đình, Hà Nội', 'Active'),
(3, N'Công ty TNHH Phân phối Dell', '02855556666', 'dist@dell.vn', N'Quận 3, TP.HCM', 'Active'),
(4, N'Dược phẩm TW1', '02499998888', 'sales@tw1.com', N'Hoàn Kiếm, Hà Nội', 'Active');
SET IDENTITY_INSERT Suppliers OFF;

-- 4.4. Insert Units
SET IDENTITY_INSERT Units ON;
INSERT INTO Units (UnitID, UnitName, Symbol) VALUES 
(1, N'Cái', 'CAI'),
(2, N'Chiếc', 'CHIEC'),
(3, N'Hộp', 'HOP'),
(4, N'Thùng', 'THUNG');
SET IDENTITY_INSERT Units OFF;

-- 4.5. Insert Products (Sản phẩm cha)
-- TrackingMethod: 0 = NONE, 1 = BATCH, 2 = SERIAL, 3 = BATCH_AND_SERIAL
SET IDENTITY_INSERT Products ON;
INSERT INTO Products (ProductID, CategoryID, BrandID, BaseUnitID, ImageUrl, SKU, Barcode, ProductName, TrackingMethod, MinimumStockLevel, Description, Status) VALUES 
(1, 1, 1, 1, 'https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?w=300', 'IP14-PRO-256', '8806092123456', N'iPhone 14 Pro 256GB', 0, 10, N'iPhone 14 Pro 256GB Chính hãng', 'Active'),
(2, 2, 3, 2, 'https://images.unsplash.com/photo-1593642632823-8f785ba67e45?w=300', 'DELL-XPS-15', '8806092123457', N'Dell XPS 15 9520', 2, 5, N'Laptop Dell XPS 15 Core i7 (SERIAL)', 'Active'),
(3, 3, 1, 1, 'https://images.unsplash.com/photo-1508685096489-7aacd43bd3b1?w=300', 'AW-S8-45', '8806092123458', N'Apple Watch Series 8 45mm', 0, 20, N'Đồng hồ Apple Watch Nhôm', 'Active'),
(4, 4, 4, 1, 'https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=300', 'SONY-WH1000XM5', '8806092123459', N'Tai nghe Sony WH-1000XM5', 0, 15, N'Tai nghe chống ồn Sony', 'Active'),
(5, 1, 2, 1, 'https://images.unsplash.com/photo-1610945265064-0e34e5519bbf?w=300', 'SS-S23-ULTRA', '8806092123460', N'Samsung Galaxy S23 Ultra', 0, 10, N'Samsung Galaxy S23 Ultra 512GB', 'Active'),
(6, 5, 5, 1, 'https://images.unsplash.com/photo-1584017911766-d451b3d0e843?w=300', 'VITAMIN-BATCH', '8806092123461', N'Thuốc bổ tổng hợp Vitamin C', 1, 30, N'Hộp Vitamin C (Quản lý theo BATCH/Lô)', 'Active'),
(7, 5, 5, 1, 'https://images.unsplash.com/photo-1584308666744-24d5c474f2ae?w=300', 'MED-BATCH-SERIAL', '8806092123462', N'Thiết bị y tế Máy đo huyết áp điện tử', 3, 5, N'Máy đo huyết áp cao cấp (Quản lý theo BATCH & SERIAL)', 'Active');
SET IDENTITY_INSERT Products OFF;

-- 4.6. Insert ProductVariants (Các biến thể thực tế lưu kho)
SET IDENTITY_INSERT ProductVariants ON;
INSERT INTO ProductVariants (VariantID, ProductID, VariantName, SKU, Barcode, MinimumStockLevel, CostPrice, ImageUrl, Status) VALUES
(1, 1, N'iPhone 14 Pro 256GB - Màu Đen', 'IP14-PRO-256-BLK', '8806092123456', 10, 20000000, 'https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?w=300', 1),
(2, 2, N'Dell XPS 15 9520 - Bạc', 'DELL-XPS-15-SLV', '8806092123457', 5, 40000000, 'https://images.unsplash.com/photo-1593642632823-8f785ba67e45?w=300', 1),
(3, 3, N'Apple Watch Series 8 45mm - GPS', 'AW-S8-45-GPS', '8806092123458', 20, 8000000, 'https://images.unsplash.com/photo-1508685096489-7aacd43bd3b1?w=300', 1),
(4, 4, N'Tai nghe Sony WH-1000XM5 - Đen', 'SONY-WH1000XM5-BLK', '8806092123459', 15, 6000000, 'https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=300', 1),
(5, 5, N'Samsung Galaxy S23 Ultra - Xanh Phantom', 'SS-S23-ULTRA-GRN', '8806092123460', 10, 25000000, 'https://images.unsplash.com/photo-1610945265064-0e34e5519bbf?w=300', 1),
(6, 6, N'Thuốc bổ tổng hợp Vitamin C - 100 viên', 'VITAMIN-C-100', '8806092123461', 30, 500000, 'https://images.unsplash.com/photo-1584017911766-d451b3d0e843?w=300', 1),
(7, 7, N'Máy đo huyết áp điện tử - Omron', 'MED-OMRON-BP', '8806092123462', 5, 15000000, 'https://images.unsplash.com/photo-1584308666744-24d5c474f2ae?w=300', 1);
SET IDENTITY_INSERT ProductVariants OFF;

-- 4.7. Insert ProductUnits (Quy đổi đơn vị tính)
SET IDENTITY_INSERT ProductUnits ON;
INSERT INTO ProductUnits (ProductUnitID, ProductID, UnitID, ConversionFactor) VALUES
(1, 1, 4, 10.0), -- 1 Thùng iPhone = 10 Cái
(2, 4, 3, 5.0),  -- 1 Hộp Tai nghe = 5 Cái
(3, 6, 3, 12.0); -- 1 Hộp Vitamin = 12 Cái
SET IDENTITY_INSERT ProductUnits OFF;

-- 4.8. Insert Warehouses
SET IDENTITY_INSERT Warehouses ON;
INSERT INTO Warehouses (WarehouseID, WarehouseName, Address, Status) VALUES 
(1, N'Kho Tổng Miền Nam', N'Quận 7, TP.HCM', 'Active'),
(2, N'Kho Tổng Miền Bắc', N'Từ Liêm, Hà Nội', 'Active'),
(3, N'Kho Dự Phòng', N'Bình Dương', 'Active');
SET IDENTITY_INSERT Warehouses OFF;

-- 4.9. Insert StorageLocations
SET IDENTITY_INSERT StorageLocations ON;
INSERT INTO StorageLocations (LocationID, WarehouseID, Zone, Rack, Shelf, Bin, LocationCode, Status) VALUES 
(1, 1, 'A', '01', '01', '01', 'WH1-A01', 'Active'),
(2, 1, 'A', '01', '02', '01', 'WH1-A02', 'Active'),
(3, 2, 'B', '01', '01', '01', 'WH2-B01', 'Active'),
(4, 3, 'C', '01', '01', '01', 'WH3-C01', 'Active');
SET IDENTITY_INSERT StorageLocations OFF;

-- 4.10. Insert GoodsReceipts (Phiếu nhập kho)
-- Status: 0=DRAFT, 1=PENDING, 2=APPROVED, 3=REJECTED, 4=POSTED
SET IDENTITY_INSERT GoodsReceipts ON;
INSERT INTO GoodsReceipts (ReceiptID, SupplierID, CreatedBy, ApprovedBy, ReceiptCode, ReceiptDate, Status, Note, CreatedAt, ApprovedAt) VALUES 
(1, 1, 2, NULL, 'NK-20231020-001', '2023-10-20 08:30:00', 0, N'Nhập hàng nháp thử nghiệm', GETDATE(), NULL),
(2, 2, 2, 1, 'NK-20231021-002', '2023-10-21 09:00:00', 4, N'Nhập lô hàng Samsung & Thuốc y tế', GETDATE(), GETDATE()),
(3, 3, 3, 1, 'NK-20231022-003', '2023-10-22 10:00:00', 4, N'Nhập Dell XPS (Serial)', GETDATE(), GETDATE());
SET IDENTITY_INSERT GoodsReceipts OFF;

-- 4.11. Insert GoodsReceiptDetails (Chi tiết phiếu nhập - Trực thuộc VariantID)
SET IDENTITY_INSERT GoodsReceiptDetails ON;
INSERT INTO GoodsReceiptDetails (ReceiptDetailID, ReceiptID, VariantID, LocationID, UnitID, Quantity, UnitPrice) VALUES 
(1, 1, 1, 1, 1, 50, 20000000),  -- iPhone 14 Pro
(2, 2, 5, 1, 1, 100, 25000000), -- S23 Ultra
(3, 3, 2, 3, 2, 2, 40000000),   -- Dell XPS (Serial, Qty: 2)
(4, 2, 6, 1, 1, 100, 500000),   -- Hộp Vitamin (Batch, Qty: 100)
(5, 2, 7, 1, 1, 5, 15000000);   -- Máy đo huyết áp (Batch & Serial, Qty: 5)
SET IDENTITY_INSERT GoodsReceiptDetails OFF;

-- 4.12. Insert Batches (Lô hàng - Trực thuộc VariantID)
SET IDENTITY_INSERT Batches ON;
INSERT INTO Batches (BatchID, VariantID, ReceiptDetailID, BatchNumber, ReceivedDate, ManufactureDate, ExpiryDate, Status) VALUES
(1, 6, 4, 'B-VITAMIN-001', '2023-10-21', '2023-09-01', '2025-09-01', 1), -- Active
(2, 7, 5, 'B-MED-002', '2023-10-21', '2023-10-01', '2026-10-01', 1);     -- Active
SET IDENTITY_INSERT Batches OFF;

-- 4.13. Insert Serials (Số serial - Trực thuộc VariantID và liên kết BatchID nếu có)
SET IDENTITY_INSERT Serials ON;
INSERT INTO Serials (SerialID, VariantID, BatchID, SerialNumber, ReceivedDate, Status) VALUES
(1, 2, NULL, 'SN-DELL-0001', '2023-10-22', 1), -- Dell XPS (Available)
(2, 2, NULL, 'SN-DELL-0002', '2023-10-22', 1), -- Dell XPS (Available)
(3, 7, 2, 'SN-MED-0001', '2023-10-21', 1),     -- Máy đo huyết áp (Available, Batch 2)
(4, 7, 2, 'SN-MED-0002', '2023-10-21', 1),
(5, 7, 2, 'SN-MED-0003', '2023-10-21', 1),
(6, 7, 2, 'SN-MED-0004', '2023-10-21', 1),
(7, 7, 2, 'SN-MED-0005', '2023-10-21', 1);
SET IDENTITY_INSERT Serials OFF;

-- 4.14. Insert ReceiptDetailSerials (Bảng trung gian liên kết)
SET IDENTITY_INSERT ReceiptDetailSerials ON;
INSERT INTO ReceiptDetailSerials (ReceiptDetailSerialID, ReceiptDetailID, SerialID) VALUES
(1, 3, 1), -- Dell XPS
(2, 3, 2), -- Dell XPS
(3, 5, 3), -- Omron BP SN1
(4, 5, 4),
(5, 5, 5),
(6, 5, 6),
(7, 5, 7);
SET IDENTITY_INSERT ReceiptDetailSerials OFF;

-- 4.15. Insert StockBalances (Số lượng tồn kho thực tế - Trực thuộc VariantID)
SET IDENTITY_INSERT StockBalances ON;
INSERT INTO StockBalances (StockBalanceID, VariantID, BatchID, LocationID, Quantity, LastUpdated) VALUES 
(1, 1, NULL, 1, 50, GETDATE()),   -- iPhone 14 Pro (NONE)
(2, 2, NULL, 3, 2, GETDATE()),    -- Dell XPS (SERIAL)
(3, 3, NULL, 1, 10, GETDATE()),   -- Apple Watch (NONE)
(4, 4, NULL, 2, 15, GETDATE()),   -- Tai nghe Sony (NONE)
(5, 5, NULL, 1, 100, GETDATE()),  -- Samsung S23 (NONE)
(6, 6, 1, 1, 100, GETDATE()),     -- Vitamin (BATCH)
(7, 7, 2, 1, 5, GETDATE());       -- Máy đo huyết áp (BATCH_AND_SERIAL)
SET IDENTITY_INSERT StockBalances OFF;

-- 4.16. Insert StockMovements (Lịch sử giao dịch tồn kho - Trực thuộc VariantID)
-- MovementType: 0=RECEIPT, 1=ISSUE, 2=TRANSFER, 3=ADJUSTMENT, 4=COUNT
-- ReferenceType: 0=RECEIPT, 1=ISSUE, 2=ADJUSTMENT, 3=COUNT
SET IDENTITY_INSERT StockMovements ON;
INSERT INTO StockMovements (MovementID, VariantID, BatchID, SerialID, MovementType, ReferenceType, ReferenceID, ReferenceCode, Quantity, Remark, FromLocationID, ToLocationID, CreatedBy, CreatedAt, QuantityBefore, QuantityAfter, Variance) VALUES
(1, 5, NULL, NULL, 0, 0, 2, 'NK-20231021-002', 100, N'Nhập kho S23 Ultra', NULL, 1, 2, GETDATE(), 0, 100, 100),
(2, 2, NULL, 1, 0, 0, 3, 'NK-20231022-003', 1, N'Nhập kho Dell XPS SN-DELL-0001', NULL, 3, 3, GETDATE(), 0, 1, 1),
(3, 2, NULL, 2, 0, 0, 3, 'NK-20231022-003', 1, N'Nhập kho Dell XPS SN-DELL-0002', NULL, 3, 3, GETDATE(), 1, 2, 1),
(4, 6, 1, NULL, 0, 0, 2, 'NK-20231021-002', 100, N'Nhập kho Vitamin Lô B-VITAMIN-001', NULL, 1, 2, GETDATE(), 0, 100, 100),
(5, 7, 2, 3, 0, 0, 2, 'NK-20231021-002', 1, N'Nhập kho Omron BP SN-MED-0001', NULL, 1, 2, GETDATE(), 0, 1, 1),
(6, 7, 2, 4, 0, 0, 2, 'NK-20231021-002', 1, N'Nhập kho Omron BP SN-MED-0002', NULL, 1, 2, GETDATE(), 1, 2, 1),
(7, 7, 2, 5, 0, 0, 2, 'NK-20231021-002', 1, N'Nhập kho Omron BP SN-MED-0003', NULL, 1, 2, GETDATE(), 2, 3, 1),
(8, 7, 2, 6, 0, 0, 2, 'NK-20231021-002', 1, N'Nhập kho Omron BP SN-MED-0004', NULL, 1, 2, GETDATE(), 3, 4, 1),
(9, 7, 2, 7, 0, 0, 2, 'NK-20231021-002', 1, N'Nhập kho Omron BP SN-MED-0005', NULL, 1, 2, GETDATE(), 4, 5, 1);
SET IDENTITY_INSERT StockMovements OFF;

-- 4.17. Insert GoodsIssues (Phiếu xuất kho)
SET IDENTITY_INSERT GoodsIssues ON;
INSERT INTO GoodsIssues (IssueID, IssueCode, IssueDate, ReceiverName, Reason, Status, CreatedBy, CreatedAt, ApprovedBy, ApprovedAt) VALUES 
(1, N'XK-20231024-001', '2023-10-24 10:00:00', N'Đại lý Miền Bắc', N'Xuất hàng thử nghiệm', 0, 2, GETDATE(), NULL, NULL);
SET IDENTITY_INSERT GoodsIssues OFF;

-- 4.18. Insert GoodsIssueDetails (Chi tiết phiếu xuất)
SET IDENTITY_INSERT GoodsIssueDetails ON;
INSERT INTO GoodsIssueDetails (IssueDetailID, IssueID, VariantID, LocationID, UnitID, Quantity, BatchID) VALUES 
(1, 1, 1, 1, 1, 10, NULL); -- Xuất 10 iPhone từ vị trí 1
SET IDENTITY_INSERT GoodsIssueDetails OFF;
