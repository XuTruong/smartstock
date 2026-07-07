using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Services.Base.Interfaces;
using Services.Base.Implements;
using Repositories.Inventory.Interfaces;
using BusinessObjects.Inventory;
using BusinessObjects.Inventory.Enums;
using BusinessObjects.Stock;
using BusinessObjects.Stock.Enums;
using BusinessObjects.Product.Enums;
using DataAccessLayer;
using Services.Inventory.Interfaces;

namespace Services.Inventory.Implements
{
    public class InventoryCountSessionService : GenericService<InventoryCountSession>, IInventoryCountSessionService
    {
        private readonly IInventoryCountSessionRepository _repository;

        public InventoryCountSessionService(IInventoryCountSessionRepository repository, ILogger<InventoryCountSessionService> logger) : base(repository, logger)
        {
            _repository = repository;
        }

        public IQueryable<InventoryCountSession> GetSessionsWithDetails()
        {
            return _repository.GetSessionsWithDetails();
        }

        private void ValidateSessionOverlap(SmartStockContext db, InventoryCountSession session)
        {
            // Check for active sessions on overlapping data scope
            var activeSessions = db.InventoryCountSessions
                .Include(s => s.Details)
                .Where(s => s.WarehouseID == session.WarehouseID &&
                            s.SessionID != session.SessionID && // exclude self
                            (s.Status == InventoryCountStatus.DRAFT ||
                             s.Status == InventoryCountStatus.PENDING ||
                             s.Status == InventoryCountStatus.APPROVED))
                .ToList();

            if (activeSessions.Any())
            {
                foreach (var detail in session.Details)
                {
                    foreach (var activeSession in activeSessions)
                    {
                        var conflict = activeSession.Details.FirstOrDefault(ad => 
                            ad.VariantID == detail.VariantID && 
                            ad.LocationID == detail.LocationID && 
                            (detail.BatchID == null ? ad.BatchID == null : ad.BatchID == detail.BatchID));
                        if (conflict != null)
                        {
                            var varObj = db.ProductVariants.Include(pv => pv.Product).FirstOrDefault(pv => pv.VariantID == detail.VariantID);
                            var locObj = db.StorageLocations.FirstOrDefault(sl => sl.LocationID == detail.LocationID);
                            var prodName = varObj != null ? $"{varObj.Product.ProductName} - {varObj.VariantName}" : "Sản phẩm";
                            var locCode = locObj != null ? locObj.LocationCode : "vị trí";
                            throw new Exception($"Sản phẩm '{prodName}' tại vị trí '{locCode}' đã nằm trong một phiên kiểm kê đang hoạt động khác ({activeSession.SessionCode}).");
                        }
                    }
                }
            }
        }

        private int GetSystemQuantity(SmartStockContext db, InventoryCountDetail detail)
        {
            var variant = db.ProductVariants
                .Include(pv => pv.Product)
                .FirstOrDefault(pv => pv.VariantID == detail.VariantID);
            var trackingMethod = variant?.Product?.TrackingMethod ?? TrackingMethod.NONE;

            if ((trackingMethod == TrackingMethod.SERIAL || trackingMethod == TrackingMethod.BATCH_AND_SERIAL) && detail.SerialID.HasValue)
            {
                bool exists = db.Serials.Any(s => 
                    s.SerialID == detail.SerialID.Value && 
                    s.LocationID == detail.LocationID && 
                    (detail.BatchID == null ? s.BatchID == null : s.BatchID == detail.BatchID) && 
                    s.Status == SerialStatus.AVAILABLE);
                return exists ? 1 : 0;
            }
            else
            {
                var balance = db.StockBalances.FirstOrDefault(sb =>
                    sb.VariantID == detail.VariantID &&
                    sb.LocationID == detail.LocationID &&
                    (detail.BatchID == null ? sb.BatchID == null : sb.BatchID == detail.BatchID));
                return balance?.Quantity ?? 0;
            }
        }

        public void CreateSession(InventoryCountSession session, int userId)
        {
            using var db = new SmartStockContext();

            // Validate duplicate count session scope
            ValidateSessionOverlap(db, session);

            // Set parent fields
            session.Status = InventoryCountStatus.DRAFT;
            session.CreatedBy = userId;
            session.CreatedAt = DateTime.UtcNow.AddHours(7);
            if (string.IsNullOrWhiteSpace(session.SessionCode))
            {
                session.SessionCode = $"INV-{DateTime.UtcNow.AddHours(7):yyyyMMdd}-{new Random().Next(1000, 9999)}";
            }
            if (session.Description == null) session.Description = "";

            // Populate system quantities and calculate variances
            foreach (var detail in session.Details)
            {
                detail.SystemQuantity = GetSystemQuantity(db, detail);
                detail.Variance = detail.ActualQuantity - detail.SystemQuantity;
                detail.DifferenceQuantity = detail.Variance;
                detail.CountedBy = userId;
                if (detail.Note == null) detail.Note = "";
                if (detail.ImageUrl == null) detail.ImageUrl = "";
            }

            db.InventoryCountSessions.Add(session);
            db.SaveChanges();
        }

        public void UpdateSession(int id, InventoryCountSession session, int userId, string userRole)
        {
            using var db = new SmartStockContext();

            // Validate duplicate count session scope
            session.SessionID = id;
            ValidateSessionOverlap(db, session);

            var existing = db.InventoryCountSessions
                .Include(s => s.Details)
                .FirstOrDefault(s => s.SessionID == id);

            if (existing == null)
                throw new Exception("Count session not found.");

            if (existing.Status != InventoryCountStatus.DRAFT)
                throw new Exception("Only DRAFT sessions can be edited.");

            if (userRole == "Staff" && existing.CreatedBy != userId)
                throw new Exception("You can only edit your own count sessions.");

            // Update parent properties
            existing.CountDate = session.CountDate;
            existing.Note = session.Note;
            existing.Description = session.Description ?? "";
            existing.WarehouseID = session.WarehouseID;
            existing.CountType = session.CountType;
            existing.UpdatedBy = userId;
            existing.UpdatedAt = DateTime.UtcNow.AddHours(7);

            // Merge details to preserve matching records and their associated evidences
            var incomingDetails = session.Details.ToList();

            // 1. Remove details not present in incoming list
            var detailsToRemove = existing.Details.Where(d => 
                !incomingDetails.Any(i => 
                    i.VariantID == d.VariantID && 
                    i.LocationID == d.LocationID && 
                    (i.BatchID == null ? d.BatchID == null : d.BatchID == i.BatchID) &&
                    (i.SerialID == null ? d.SerialID == null : d.SerialID == i.SerialID))).ToList();
            foreach (var d in detailsToRemove)
            {
                // Remove evidences first to prevent foreign key violations due to NoAction delete behavior
                var detailEvidences = db.InventoryCountEvidences.Where(e => e.CountDetailID == d.CountDetailID).ToList();
                db.InventoryCountEvidences.RemoveRange(detailEvidences);

                db.InventoryCountDetails.Remove(d);
            }

            // 2. Update existing details or add new ones
            foreach (var incoming in incomingDetails)
            {
                var existingDetail = existing.Details.FirstOrDefault(d => 
                    d.VariantID == incoming.VariantID && 
                    d.LocationID == incoming.LocationID &&
                    (incoming.BatchID == null ? d.BatchID == null : d.BatchID == incoming.BatchID) &&
                    (incoming.SerialID == null ? d.SerialID == null : d.SerialID == incoming.SerialID));

                var systemQty = GetSystemQuantity(db, incoming);
                var variance = incoming.ActualQuantity - systemQty;

                if (existingDetail != null)
                {
                    // Update fields, keeping the entity reference (and its FK relationships)
                    existingDetail.SystemQuantity = systemQty;
                    existingDetail.ActualQuantity = incoming.ActualQuantity;
                    existingDetail.DifferenceQuantity = variance;
                    existingDetail.Variance = variance;
                    existingDetail.VarianceReason = incoming.VarianceReason;
                    existingDetail.Note = incoming.Note ?? "";
                    existingDetail.CountedBy = userId;
                }
                else
                {
                    // Add new detail row
                    existing.Details.Add(new InventoryCountDetail
                    {
                        VariantID = incoming.VariantID,
                        LocationID = incoming.LocationID,
                        BatchID = incoming.BatchID,
                        SerialID = incoming.SerialID,
                        SystemQuantity = systemQty,
                        ActualQuantity = incoming.ActualQuantity,
                        DifferenceQuantity = variance,
                        Variance = variance,
                        VarianceReason = incoming.VarianceReason,
                        Note = incoming.Note ?? "",
                        CountedBy = userId,
                        ImageUrl = ""
                    });
                }
            }

            db.SaveChanges();
        }

        public void SubmitSession(int id, int userId)
        {
            using var db = new SmartStockContext();
            var session = db.InventoryCountSessions.Find(id);
            if (session == null) throw new Exception("Count session not found.");
            if (session.Status != InventoryCountStatus.DRAFT)
                throw new Exception("Only DRAFT sessions can be submitted.");

            session.Status = InventoryCountStatus.PENDING;
            session.UpdatedBy = userId;
            session.UpdatedAt = DateTime.UtcNow.AddHours(7);
            db.SaveChanges();
        }

        public void ApproveSession(int id, int userId)
        {
            using var db = new SmartStockContext();
            var session = db.InventoryCountSessions.Find(id);
            if (session == null) throw new Exception("Count session not found.");
            if (session.Status != InventoryCountStatus.PENDING)
                throw new Exception("Only PENDING sessions can be approved.");

            session.Status = InventoryCountStatus.APPROVED;
            session.UpdatedBy = userId;
            session.UpdatedAt = DateTime.UtcNow.AddHours(7);
            db.SaveChanges();
        }

        public void RejectSession(int id, int userId, string rejectReason)
        {
            if (string.IsNullOrWhiteSpace(rejectReason))
                throw new Exception("Reject reason is required.");

            using var db = new SmartStockContext();
            var session = db.InventoryCountSessions.Find(id);
            if (session == null) throw new Exception("Count session not found.");
            if (session.Status != InventoryCountStatus.PENDING)
                throw new Exception("Only PENDING sessions can be rejected.");

            session.Status = InventoryCountStatus.REJECTED;
            session.RejectReason = rejectReason;
            session.UpdatedBy = userId;
            session.UpdatedAt = DateTime.UtcNow.AddHours(7);
            db.SaveChanges();
        }

        public void CancelSession(int id, int userId)
        {
            using var db = new SmartStockContext();
            var session = db.InventoryCountSessions.Find(id);
            if (session == null) throw new Exception("Count session not found.");
            if (session.Status != InventoryCountStatus.DRAFT && session.Status != InventoryCountStatus.PENDING)
                throw new Exception("Only DRAFT or PENDING sessions can be cancelled.");

            session.Status = InventoryCountStatus.CANCELLED;
            session.UpdatedBy = userId;
            session.UpdatedAt = DateTime.UtcNow.AddHours(7);
            db.SaveChanges();
        }

        public void PostAdjustment(int id, int userId)
        {
            using var db = new SmartStockContext();
            var session = db.InventoryCountSessions
                .Include(s => s.Details)
                .FirstOrDefault(s => s.SessionID == id);

            if (session == null)
                throw new Exception("Count session not found.");

            if (session.Status != InventoryCountStatus.APPROVED)
                throw new Exception("Only APPROVED sessions can be posted to inventory.");

            // 1. Process serial updates and movements for all details
            foreach (var detail in session.Details)
            {
                var variant = db.ProductVariants
                    .Include(pv => pv.Product)
                    .FirstOrDefault(pv => pv.VariantID == detail.VariantID);
                var trackingMethod = variant?.Product?.TrackingMethod ?? TrackingMethod.NONE;

                int variance = detail.ActualQuantity - detail.SystemQuantity;
                int? oldSerialLocationId = null;
                if ((trackingMethod == TrackingMethod.SERIAL || trackingMethod == TrackingMethod.BATCH_AND_SERIAL) && detail.SerialID.HasValue)
                {
                    var serial = db.Serials.FirstOrDefault(s => s.SerialID == detail.SerialID.Value);
                    if (serial != null)
                    {
                        oldSerialLocationId = serial.LocationID;
                        if (variance < 0) // Shortage (Lost)
                        {
                            bool isFoundElsewhere = session.Details.Any(d => d.SerialID == detail.SerialID && d.ActualQuantity > 0 && d.CountDetailID != detail.CountDetailID);
                            if (!isFoundElsewhere)
                            {
                                serial.Status = SerialStatus.CANCELLED;
                                serial.LocationID = null;
                            }
                        }
                        else if (variance > 0) // Surplus (Found)
                        {
                            serial.Status = SerialStatus.AVAILABLE;
                            serial.LocationID = detail.LocationID;
                        }
                    }
                }

                // Write StockMovement logs if variance != 0
                if (variance != 0)
                {
                    bool skipLog = false;
                    int? fromLoc = null;
                    int? toLoc = null;
                    MovementType mType = MovementType.STOCK_COUNT_ADJUSTMENT;
                    int? loggedVariance = variance;

                    if ((trackingMethod == TrackingMethod.SERIAL || trackingMethod == TrackingMethod.BATCH_AND_SERIAL) && detail.SerialID.HasValue)
                    {
                        if (variance < 0)
                        {
                            bool isFoundElsewhere = session.Details.Any(d => d.SerialID == detail.SerialID && d.ActualQuantity > 0 && d.CountDetailID != detail.CountDetailID);
                            if (isFoundElsewhere)
                            {
                                skipLog = true; // Will be logged as TRANSFER by the found detail
                            }
                            else
                            {
                                fromLoc = detail.LocationID;
                                toLoc = null;
                            }
                        }
                        else if (variance > 0)
                        {
                            if (oldSerialLocationId.HasValue && oldSerialLocationId.Value != detail.LocationID)
                            {
                                mType = MovementType.TRANSFER;
                                fromLoc = oldSerialLocationId.Value;
                                toLoc = detail.LocationID;
                                loggedVariance = 0; // Transfer does not change overall inventory balance
                            }
                            else
                            {
                                fromLoc = null;
                                toLoc = detail.LocationID;
                            }
                        }
                    }
                    else
                    {
                        // NONE or BATCH
                        if (variance < 0)
                        {
                            fromLoc = detail.LocationID;
                            toLoc = null;
                        }
                        else
                        {
                            fromLoc = null;
                            toLoc = detail.LocationID;
                        }
                    }

                    if (!skipLog)
                    {
                        var movement = new StockMovement
                        {
                            VariantID = detail.VariantID,
                            BatchID = detail.BatchID,
                            SerialID = detail.SerialID,
                            MovementType = mType,
                            ReferenceType = ReferenceType.COUNT,
                            ReferenceID = session.SessionID,
                            Quantity = Math.Abs(variance),
                            QuantityBefore = detail.SystemQuantity,
                            QuantityAfter = detail.ActualQuantity,
                            Variance = loggedVariance,
                            ReferenceCode = session.SessionCode,
                            Remark = detail.Note ?? (mType == MovementType.TRANSFER ? "SERIAL_TRANSFER_BY_COUNT" : "STOCK_COUNT_ADJUSTMENT"),
                            CreatedBy = userId,
                            CreatedAt = DateTime.UtcNow.AddHours(7),
                            FromLocationID = fromLoc,
                            ToLocationID = toLoc
                        };

                        db.StockMovements.Add(movement);
                    }
                }
            }

            // 2. Group details by (VariantID, LocationID, BatchID) and update StockBalances
            var groups = session.Details.GroupBy(d => new { d.VariantID, d.LocationID, d.BatchID });
            foreach (var group in groups)
            {
                var balance = db.StockBalances.FirstOrDefault(sb =>
                    sb.VariantID == group.Key.VariantID &&
                    sb.LocationID == group.Key.LocationID &&
                    (group.Key.BatchID == null ? sb.BatchID == null : sb.BatchID == group.Key.BatchID));

                int currentQty = balance?.Quantity ?? 0;
                int netChange = group.Sum(d => d.ActualQuantity - d.SystemQuantity);
                int totalActualQty = Math.Max(0, currentQty + netChange);

                if (balance != null)
                {
                    if (totalActualQty == 0)
                    {
                        db.StockBalances.Remove(balance);
                    }
                    else
                    {
                        balance.Quantity = totalActualQty;
                        balance.LastUpdated = DateTime.UtcNow.AddHours(7);
                    }
                }
                else
                {
                    if (totalActualQty > 0)
                    {
                        db.StockBalances.Add(new StockBalance
                        {
                            VariantID = group.Key.VariantID,
                            LocationID = group.Key.LocationID,
                            BatchID = group.Key.BatchID,
                            Quantity = totalActualQty,
                            LastUpdated = DateTime.UtcNow.AddHours(7)
                        });
                    }
                }
            }

            session.Status = InventoryCountStatus.POSTED;
            session.PostedBy = userId;
            session.PostedAt = DateTime.UtcNow.AddHours(7);
            session.UpdatedBy = userId;
            session.UpdatedAt = DateTime.UtcNow.AddHours(7);

            db.SaveChanges();
        }
    }
}