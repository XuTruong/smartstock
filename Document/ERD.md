Table Role {
  RoleID int [pk, increment]
  RoleName varchar [unique]
  Description text
}

Table User {
  UserID int [pk, increment]
  RoleID int [ref: > Role.RoleID]

  FullName varchar
  Email varchar [unique]
  PasswordHash varchar
  Phone varchar [unique]
  AvatarUrl varchar
  Status UserStatus
  CreatedAt datetime

  Note: '''
  Status:
  PENDING = 0: Registered but not approved
  ACTIVE = 1: Normal active state
  LOCKED = 2: Temporarily locked
  BANNED = 3: Permanently banned
  DELETED = 4: Soft deleted
  '''
}

Table Permission {
  PermissionID int [pk, increment]
  PermissionName varchar [unique]
  Description text
}

Table RolePermission {
  RolePermissionID int [pk, increment]
  RoleID int [ref: > Role.RoleID]
  PermissionID int [ref: > Permission.PermissionID]
}

Table Category {
  CategoryID int [pk, increment]
  CategoryName varchar [unique]
  Description text
}

Table Brand {
  BrandID int [pk, increment]
  BrandName varchar [unique]
  Country varchar
}

Table Supplier {
  SupplierID int [pk, increment]
  SupplierName varchar [unique]
  Phone varchar
  Email varchar
  Address text
  Status SupplierStatus

  Note: '''
  Status:
  INACTIVE = 0: Stopped trading
  ACTIVE = 1: Active trading
  BLACKLISTED = 2: Blacklisted
  '''
}

Table Unit {
  UnitID int [pk, increment]
  UnitName varchar [unique]
  Symbol varchar
}

Table Product {
  ProductID int [pk, increment]

  CategoryID int [ref: > Category.CategoryID]
  BrandID int [ref: > Brand.BrandID]

  BaseUnitID int [ref: > Unit.UnitID]

  ImageUrl varchar
  ProductName varchar

  TrackingMethod TrackingMethod

  Description text
  Status ProductStatus

  Note:
    '''
    TrackingMethod determines inventory tracking:
    NONE = no tracking,
    BATCH = batch tracking,
    SERIAL = serial tracking.
    
    Status:
    DRAFT = 0: Draft, not for sale
    ACTIVE = 1: Active and selling
    INACTIVE = 2: Temporarily inactive
    DISCONTINUED = 3: Permanently discontinued
    '''
}

Table ProductVariant {
  VariantID int [pk, increment]
  ProductID int [ref: > Product.ProductID]

  VariantName varchar
  SKU varchar
  Barcode varchar

  MinimumStockLevel int
  CostPrice decimal
  ImageUrl varchar
  Status ProductVariantStatus

  Indexes {
    (SKU) [unique]
    (Barcode) [unique]
  }
  Note:
    '''
    SKU and Barcode must be unique globally.
    ProductVariant represents the physical stock-keeping unit (SKU).
    CostPrice: Moving Average Cost.
    Formula: (Total Value of Old Stock + Total Value of New Receipt) / (Old Stock Quantity + New Receipt Quantity).
    Used to calculate total inventory asset value and record cost of goods sold (COGS) upon issue.
    
    Status:
    INACTIVE = 0: Inactive
    ACTIVE = 1: Active
    '''
}

Table ProductUnit {
  ProductUnitID int [pk, increment]

  VariantID int [ref: > ProductVariant.VariantID]
  UnitID int [ref: > Unit.UnitID]

  ConversionFactor decimal
  Note:
  '''
  ConversionFactor must be greater than 0.
  '''
}

Table Warehouse {
  WarehouseID int [pk, increment]

  WarehouseName varchar [unique]
  Address text
  Status WarehouseStatus

  Note: '''
  Status:
  INACTIVE = 0: Inactive
  ACTIVE = 1: Active
  MAINTENANCE = 2: Under maintenance
  '''
}

Table StorageLocation {
  LocationID int [pk, increment]

  WarehouseID int [ref: > Warehouse.WarehouseID]

  Zone varchar
  Rack varchar
  Shelf varchar
  Bin varchar

  LocationCode varchar
  Status StorageLocationStatus
  Indexes {
  (WarehouseID, LocationCode) [unique]
  }

  Note: '''
  Status:
  INACTIVE = 0: Not in use
  ACTIVE = 1: In use
  FULL = 2: Storage is full
  MAINTENANCE = 3: Under maintenance
  '''
}

Table GoodsReceipt {
  ReceiptID int [pk, increment]

  SupplierID int [ref: > Supplier.SupplierID]
  CreatedBy int [ref: > User.UserID]
  ApprovedBy int [ref: > User.UserID, null]
  ReceiptCode varchar [unique]
  ReceiptDate datetime
  Status ReceiptStatus
  Note text
  CreatedAt datetime
  ApprovedAt datetime
  TotalAmount decimal

    Note: '''
  Status:
  DRAFT = Created but not submitted
  PENDING = Waiting for approval
  APPROVED = Approved and ready to post
  REJECTED = Rejected by approver
  POSTED = Stock updated
  '''
}

Table GoodsReceiptDetail {
  ReceiptDetailID int [pk, increment]
  ReceiptID int [ref: > GoodsReceipt.ReceiptID]
  VariantID int [ref: > ProductVariant.VariantID]
  LocationID int [ref: > StorageLocation.LocationID]
  UnitID int [ref: > Unit.UnitID]

  Quantity int
  UnitPrice decimal

  ConversionRate decimal
  InventoryQuantity int
  InventoryUnitPrice decimal

  Note: '''
  Quantity > 0.
  UnitPrice >= 0.
  InventoryQuantity = Quantity * ConversionRate.
  InventoryUnitPrice = UnitPrice / ConversionRate.
  '''
}

Table GoodsIssue {
  IssueID int [pk, increment]
  CreatedBy int [ref: > User.UserID]
  ApprovedBy int [ref: > User.UserID, null]
  ApprovedAt datetime
  IssueCode varchar [unique]
  IssueDate datetime
  ReceiverName varchar
  Reason text
  Status IssueStatus
  TotalAmount decimal
  CreatedAt datetime
  Note: '''
  Quantity > 0.
  Issued quantity cannot exceed available stock.
  
  Status:
  DRAFT = Created but not submitted
  APPROVED = Approved and ready to pick
  PICKING = Currently being picked by mobile app
  PICKED = Picking completed, ready to post
  REJECTED = Rejected by approver
  POSTED = Stock deducted
  '''
}

Table GoodsIssueDetail {
  IssueDetailID int [pk, increment]
  IssueID int [ref: > GoodsIssue.IssueID]
  VariantID int [ref: > ProductVariant.VariantID]
  LocationID int [ref: > StorageLocation.LocationID]
  UnitID int [ref: > Unit.UnitID]

  Quantity int
  UnitPrice decimal

  ConversionRate decimal
  InventoryQuantity int
}

Table GoodsIssueBatchAllocation {
  AllocationID int [pk, increment]
  IssueDetailID int [ref: > GoodsIssueDetail.IssueDetailID]
  BatchID int [ref: > Batch.BatchID, null]
  Quantity int

  Note: '''
  Quantity is in Base Unit.
  BatchID can be null if tracking method is NONE.
  '''
}

Table Batch {
  BatchID int [pk, increment]
  VariantID int [ref: > ProductVariant.VariantID]
  ReceiptDetailID int [ref: > GoodsReceiptDetail.ReceiptDetailID]
  
  BatchNumber varchar
  ReceivedDate datetime
  ManufactureDate datetime
  ExpiryDate datetime
  Status BatchStatus
  Indexes {
  (VariantID, BatchNumber) [unique]
  }
  Note: '''
  BatchNumber must be unique within a variant.
  ExpiryDate must be later than ManufactureDate.
  
  Status:
  ACTIVE = Available for use
  EXPIRED = Past expiry date
  LOCKED = Temporarily blocked
  DRAFT = Draft
  CANCELLED = Cancelled
  '''
}

Table Serial {
  SerialID int [pk, increment]

  VariantID int [ref: > ProductVariant.VariantID]
  BatchID int [ref: > Batch.BatchID, null]
  LocationID int [ref: > Location.LocationID, null]

  SerialNumber varchar [unique]

  ReceivedDate datetime
  Status SerialStatus

  Note: '''
  SerialNumber is globally unique.
  One serial represents exactly one physical item.
  
  Status:
  AVAILABLE = Available for issue
  RESERVED = Reserved for transaction
  SOLD = Already issued
  DAMAGED = Damaged item
  DRAFT = Draft
  CANCELLED = Cancelled
  '''
}

Table StockBalance {
  StockBalanceID int [pk, increment]

  VariantID int [ref: > ProductVariant.VariantID]
  BatchID int [ref: > Batch.BatchID, null]
  LocationID int [ref: > StorageLocation.LocationID]

  Quantity int
  UnitCost decimal
  LastUpdated datetime
  
  Indexes {
    (VariantID, BatchID, LocationID) [unique]
  }

  Note: '''
  One record per Variant-Batch-Location combination.
  Quantity cannot be negative.
  UnitCost stores the cost per base unit (Moving Average or Batch Specific).

  StockBalance stores the current inventory quantity.
  All inventory changes must be recorded in StockMovement first,
  then reflected in StockBalance.
  '''
}

Table StockMovement {
  MovementID int [pk, increment]

  VariantID int [ref: > ProductVariant.VariantID]
  BatchID int [ref: > Batch.BatchID, null]
  SerialID int [ref: > Serial.SerialID, null]

  MovementType MovementType
  ReferenceType ReferenceType
  ReferenceID int

  Quantity int
  Remark text
  FromLocationID int [ref: > StorageLocation.LocationID, null]
  ToLocationID int [ref: > StorageLocation.LocationID, null]

  CreatedBy int [ref: > User.UserID]
  CreatedAt datetime
    Note: '''
  Inventory transaction history.
  
  Quantity must be greater than 0.
  Stock direction is determined by MovementType.
  Every inventory change must generate a stock movement record.
  
  MovementType:
  RECEIPT = Stock In
  ISSUE = Stock Out
  TRANSFER = Location Transfer
  ADJUSTMENT = Manual Adjustment
  COUNT = Count Reconciliation

  ReferenceType:
  RECEIPT = Goods Receipt
  ISSUE = Goods Issue
  ADJUSTMENT = Stock Adjustment
  COUNT = Inventory Count

  Every stock increase, decrease, transfer,
  adjustment, or count variance must create
  a StockMovement record.

  StockMovement is the source of inventory audit trail.
  '''
}

Table InventoryCountSession {
  SessionID int [pk, increment]
  WarehouseID int [ref: > Warehouse.WarehouseID]
  SessionCode varchar [unique]
  CountType CountType
  Status InventoryCountStatus
  Description text
  StartDate datetime
  EndDate datetime
  CreatedBy int [ref: > User.UserID]
  AssignedTo int [ref: > User.UserID, null]
  CreatedAt datetime
  Note: '''
  Only one active count session per warehouse at a time.

  CountType:
  FULL = Entire warehouse
  PARTIAL = Selected inventory
  LOCATION = Specific locations
  PRODUCT = Specific products

  Status:
  DRAFT = Created
  IN_PROGRESS = Counting
  COMPLETED = Finished
  CANCELLED = Cancelled
  '''
}

Table InventoryCountDetail {
  CountDetailID int [pk, increment]

  SessionID int [ref: > InventoryCountSession.SessionID]

  VariantID int [ref: > ProductVariant.VariantID]
  BatchID int [ref: > Batch.BatchID, null]
  SerialID int [ref: > Serial.SerialID, null]
  LocationID int [ref: > StorageLocation.LocationID]

  SystemQuantity int
  ActualQuantity int
  DifferenceQuantity int
  CountedBy int [ref: > User.UserID]
  ImageUrl varchar
  Note text
  Note: '''
  DifferenceQuantity = ActualQuantity - SystemQuantity.
  '''
}

Table StockAdjustment {
  AdjustmentID int [pk, increment]

  VariantID int [ref: > ProductVariant.VariantID]
  BatchID int [ref: > Batch.BatchID, null]
  SerialID int [ref: > Serial.SerialID, null]
  LocationID int [ref: > StorageLocation.LocationID]
  QuantityChanged int
  AdjustmentType AdjustmentType
  Reason text

  CreatedBy int [ref: > User.UserID]
  ApprovedBy int [ref: > User.UserID]
  ApprovedAt datetime
  Status AdjustmentStatus
  CreatedAt datetime

  Note: '''
  QuantityChanged cannot be 0.
  Adjustment requires approval before posting.
  
  AdjustmentType:
  INCREASE = Increase stock
  DECREASE = Decrease stock

  Status:
  PENDING = Waiting for approval
  APPROVED = Approved
  REJECTED = Rejected
  POSTED = Applied to inventory

  Once POSTED:
  A StockMovement record must be created.
  StockBalance must be updated.
  '''
}

Table AuditLog {
  AuditLogID int [pk, increment]
  UserID int [ref: > User.UserID]
  ActionType varchar
  EntityName varchar
  EntityID int
  OldValue text
  NewValue text
  CreatedAt datetime
  IPAddress varchar
}

Table ReceiptDetailSerial {  
  ReceiptDetailSerialID int [pk, increment]  
  ReceiptDetailID int [ref: > GoodsReceiptDetail.ReceiptDetailID]  
  SerialID int [ref: > Serial.SerialID]  
  Indexes {
  (ReceiptDetailID, SerialID) [unique]
  }
  Note: '''
  A serial can only be assigned once per receipt detail.
  '''
}

Table IssueDetailSerial {  
 IssueDetailSerialID int [pk, increment]  
 IssueDetailID int [ref: > GoodsIssueDetail.IssueDetailID]  
 SerialID int [ref: > Serial.SerialID]  
 Indexes {
  (IssueDetailID, SerialID) [unique]
 }
  Note: '''
  A serial can only be assigned once per issue detail.
  '''
}
Enum TrackingMethod {
  NONE
  BATCH
  SERIAL
  BATCH_AND_SERIAL
}

Enum MovementType {
  RECEIPT
  ISSUE
  TRANSFER
  ADJUSTMENT
  COUNT
}

Enum ReferenceType {
  RECEIPT
  ISSUE
  ADJUSTMENT
  COUNT
}

Enum ReceiptStatus {
  DRAFT
  PENDING
  APPROVED
  REJECTED
  POSTED
}

Enum IssueStatus {
  DRAFT
  APPROVED
  PICKING
  PICKED
  REJECTED
  POSTED
}

Enum AdjustmentStatus {
  PENDING
  APPROVED
  REJECTED
  POSTED
}

Enum InventoryCountStatus {
  DRAFT
  IN_PROGRESS
  COMPLETED
  CANCELLED
}

Enum CountType {
  FULL
  PARTIAL
  LOCATION
  PRODUCT
}

Enum SerialStatus {
  DRAFT
  AVAILABLE
  RESERVED
  SOLD
  DAMAGED
  CANCELLED
}

Enum BatchStatus {
  DRAFT
  ACTIVE
  EXPIRED
  LOCKED
  CANCELLED
}

Enum AdjustmentType {
  INCREASE
  DECREASE
}

Table IncidentReport {
  IncidentID int [pk, increment]
  ReportedBy int [ref: > User.UserID]
  WarehouseID int [ref: > Warehouse.WarehouseID]
  LocationID int [ref: > StorageLocation.LocationID, null]
  VariantID int [ref: > ProductVariant.VariantID, null]

  Title varchar
  Description text
  ImageUrl varchar
  Severity varchar
  Status IncidentStatus
  CreatedAt datetime
  UpdatedAt datetime

  Note: '''
  Status:
  PENDING = 0: Pending review
  IN_PROGRESS = 1: Being handled
  RESOLVED = 2: Resolved
  CLOSED = 3: Closed
  REJECTED = 4: Rejected
  '''
}

Table Notification {
  NotificationID int [pk, increment]
  UserID int [ref: > User.UserID]
  Title varchar
  Content text
  Type varchar
  IsRead boolean
  ReferenceID int
  CreatedAt datetime
}

Table UserDevice {
  DeviceID int [pk, increment]
  UserID int [ref: > User.UserID]
  DeviceToken varchar [unique]
  DeviceType varchar
  LastActive datetime
}

Enum UserStatus {
  PENDING
  ACTIVE
  LOCKED
  BANNED
  DELETED
}

Enum ProductStatus {
  DRAFT
  ACTIVE
  INACTIVE
  DISCONTINUED
}

Enum ProductVariantStatus {
  INACTIVE
  ACTIVE
}

Enum SupplierStatus {
  INACTIVE
  ACTIVE
  BLACKLISTED
}

Enum WarehouseStatus {
  INACTIVE
  ACTIVE
  MAINTENANCE
}

Enum StorageLocationStatus {
  INACTIVE
  ACTIVE
  FULL
  MAINTENANCE
}

Enum IncidentStatus {
  PENDING
  IN_PROGRESS
  RESOLVED
  CLOSED
  REJECTED
}

Table PickingTask {
  TaskID int [pk, increment]
  TaskCode varchar [unique]
  AssignedTo int [ref: > User.UserID, null]
  Status PickingTaskStatus
  CreatedBy int [ref: > User.UserID]
  CreatedAt datetime
  StartedAt datetime
  CompletedAt datetime
  
  Note: '''
  Status:
  PENDING = Waiting for assignment
  IN_PROGRESS = Picking in progress
  COMPLETED = Picking completed
  CANCELLED = Cancelled
  '''
}

Table PickingTaskIssue {
  TaskIssueID int [pk, increment]
  TaskID int [ref: > PickingTask.TaskID]
  IssueID int [ref: > GoodsIssue.IssueID]
  
  Indexes {
    (TaskID, IssueID) [unique]
  }
}

Table PickingDetail {
  PickingDetailID int [pk, increment]
  TaskID int [ref: > PickingTask.TaskID]
  IssueDetailID int [ref: > GoodsIssueDetail.IssueDetailID]
  
  VariantID int [ref: > ProductVariant.VariantID]
  LocationID int [ref: > StorageLocation.LocationID]
  BatchID int [ref: > Batch.BatchID, null]
  
  ExpectedQuantity int
  PickedQuantity int
  
  Status PickingDetailStatus
  
  Note: '''
  Status:
  PENDING = Not yet picked
  PICKED = Fully picked
  SHORT_PICKED = Partially picked/Missing in reality
  '''
}

Table PickingDetailSerial {
  PickingDetailSerialID int [pk, increment]
  PickingDetailID int [ref: > PickingDetail.PickingDetailID]
  SerialID int [ref: > Serial.SerialID]
  
  Indexes {
    (PickingDetailID, SerialID) [unique]
  }
}

Enum PickingTaskStatus {
  PENDING
  IN_PROGRESS
  COMPLETED
  CANCELLED
}

Enum PickingDetailStatus {
  PENDING
  PICKED
  SHORT_PICKED
}
