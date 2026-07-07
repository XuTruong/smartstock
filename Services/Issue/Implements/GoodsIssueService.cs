using Microsoft.Extensions.Logging;
using Services.Issue.Interfaces;
using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using Repositories.Issue.Interfaces;
using BusinessObjects.Issue;
using BusinessObjects.Stock;
using BusinessObjects.Stock.Enums;
using BusinessObjects.Issue.Enums;
using BusinessObjects.Exceptions;
using BusinessObjects.Constants;
using Services.Stock.Interfaces;
using Services.Product.Interfaces;
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using System.Transactions;
using DataAccessLayer;

namespace Services.Issue.Implements
{
    public class GoodsIssueService : GenericService<GoodsIssue>, IGoodsIssueService
    {
        private readonly IGoodsIssueRepository _repository;
        private readonly IStockBalanceService _stockBalanceService;
        private readonly IStockMovementService _stockMovementService;
        private readonly ISerialService _serialService;
        private readonly IBatchService _batchService;
        private readonly IProductVariantService _variantService;
        private readonly IProductUnitService _unitService;
        private readonly IMapper _mapper;

        public GoodsIssueService(
            IGoodsIssueRepository repository, 
            IStockBalanceService stockBalanceService,
            IStockMovementService stockMovementService,
            ISerialService serialService,
            IBatchService batchService,
            IProductVariantService variantService,
            IProductUnitService unitService,
            IMapper mapper,
            ILogger<GoodsIssueService> logger) : base(repository, logger)
        {
            _repository = repository;
            _stockBalanceService = stockBalanceService;
            _stockMovementService = stockMovementService;
            _serialService = serialService;
            _batchService = batchService;
            _variantService = variantService;
            _unitService = unitService;
            _mapper = mapper;
        }

        public void UpdateWithDetails(GoodsIssue issue, List<GoodsIssueDetail> newDetails)
        {
            _repository.UpdateWithDetails(issue, newDetails);
        }

        public int CreateIssue<TDto>(TDto issueDto, int userId, string role)
        {
            var issue = _mapper.Map<GoodsIssue>(issueDto);
            var isAutoApprove = role == "Admin" || role == "Manager";
            
            issue.IssueCode = "GI-" + DateTime.Now.ToString("yyyyMMddHHmmss");
            issue.Status = isAutoApprove ? IssueStatus.APPROVED : IssueStatus.DRAFT;
            issue.CreatedBy = userId;
            issue.CreatedAt = DateTime.Now;
            issue.ApprovedBy = isAutoApprove ? userId : (int?)null;
            issue.ApprovedAt = isAutoApprove ? DateTime.Now : (DateTime?)null;

            if (issue.Details != null)
            {
                var variantIds = issue.Details.Select(d => d.VariantID).Distinct().ToList();
                ValidateStockNotLockedForInventoryCount(variantIds);

                var detailsList = issue.Details.ToList();
                ProcessIssueDetails(detailsList);
                issue.Details = detailsList;
            }

            issue.TotalAmount = issue.Details?.Sum(d => d.Quantity * d.UnitPrice) ?? 0;

            _repository.Add(issue);

            if (isAutoApprove && issue.Details != null)
            {
                foreach (var detail in issue.Details)
                {
                    if (detail.Serials != null)
                    {
                        foreach (var s in detail.Serials)
                        {
                            var serial = _serialService.GetById(s.SerialID);
                            if (serial != null && serial.Status == SerialStatus.AVAILABLE)
                            {
                                serial.Status = SerialStatus.RESERVED;
                                _serialService.Update(serial);
                            }
                        }
                    }
                }
            }

            return issue.IssueID;
        }

        public void UpdateIssue<TDto>(int id, TDto issueUpdateDto, int userId, string role)
        {
            var issueUpdate = _mapper.Map<GoodsIssue>(issueUpdateDto);
            var existing = _repository.GetById(id);
            if (existing == null) throw new BusinessException(BusinessMessages.ISSUE_NOT_FOUND);

            if (existing.Status != IssueStatus.DRAFT)
            {
                throw new BusinessException(BusinessMessages.ISSUE_ONLY_EDIT_DRAFT);
            }

            if (role == "Staff" && existing.CreatedBy != userId)
            {
                throw new BusinessException(BusinessMessages.ISSUE_ONLY_CREATOR_EDIT);
            }

            existing.IssueDate = issueUpdate.IssueDate;
            existing.ReceiverName = issueUpdate.ReceiverName;
            existing.Reason = issueUpdate.Reason;

            if (issueUpdate.Details != null)
            {
                var variantIds = issueUpdate.Details.Select(d => d.VariantID).Distinct().ToList();
                ValidateStockNotLockedForInventoryCount(variantIds);

                var detailsList = issueUpdate.Details.ToList();
                foreach (var d in detailsList) d.IssueID = id;
                ProcessIssueDetails(detailsList);
                issueUpdate.Details = detailsList;
            }
            existing.TotalAmount = issueUpdate.Details?.Sum(d => d.Quantity * d.UnitPrice) ?? 0;

            _repository.UpdateWithDetails(existing, issueUpdate.Details.ToList());
        }

        public void SubmitIssue(int id, int userId)
        {
            var issue = _repository.GetById(id);
            if (issue == null) throw new BusinessException(BusinessMessages.ISSUE_NOT_FOUND);

            if (issue.Status != IssueStatus.DRAFT)
            {
                throw new BusinessException(BusinessMessages.ISSUE_ONLY_SUBMIT_DRAFT);
            }

            issue.Status = IssueStatus.PENDING;
            _repository.Update(issue);
        }

        public void ApproveIssue(int id, int userId)
        {
            var issue = _repository.GetAll().Include(i => i.Details).ThenInclude(d => d.Serials).FirstOrDefault(i => i.IssueID == id);
            if (issue == null) throw new BusinessException(BusinessMessages.ISSUE_NOT_FOUND);

            if (issue.Status != IssueStatus.DRAFT && issue.Status != IssueStatus.PENDING)
            {
                throw new BusinessException(BusinessMessages.ISSUE_ONLY_APPROVE_DRAFT_PENDING);
            }

            if (issue.Details != null)
            {
                var variantIds = issue.Details.Select(d => d.VariantID).Distinct().ToList();
                ValidateStockNotLockedForInventoryCount(variantIds);
            }

            foreach (var detail in issue.Details)
            {
                if (detail.Serials != null)
                {
                    foreach (var s in detail.Serials)
                    {
                        var serial = _serialService.GetById(s.SerialID);
                        if (serial == null || serial.Status != SerialStatus.AVAILABLE)
                        {
                            throw new BusinessException(string.Format(BusinessMessages.SERIAL_NOT_AVAILABLE, serial?.SerialNumber ?? "Unknown"));
                        }
                        serial.Status = SerialStatus.RESERVED;
                        _serialService.Update(serial);
                    }
                }
            }

            issue.ApprovedBy = userId;
            issue.ApprovedAt = DateTime.Now;
            issue.Status = IssueStatus.APPROVED;
            _repository.Update(issue);
        }

        public void CancelIssue(int id, int userId)
        {
            var issue = _repository.GetAll().Include(i => i.Details).ThenInclude(d => d.Serials).FirstOrDefault(i => i.IssueID == id);
            if (issue == null) throw new BusinessException(BusinessMessages.ISSUE_NOT_FOUND);

            if (issue.Status == IssueStatus.POSTED || issue.Status == IssueStatus.REJECTED)
            {
                throw new BusinessException("Không thể hủy phiếu đã xuất kho hoặc đã hủy/từ chối.");
            }

            if (issue.Status == IssueStatus.APPROVED)
            {
                foreach (var detail in issue.Details)
                {
                    if (detail.Serials != null)
                    {
                        foreach (var s in detail.Serials)
                        {
                            var serial = _serialService.GetById(s.SerialID);
                            if (serial != null && serial.Status == SerialStatus.RESERVED)
                            {
                                serial.Status = SerialStatus.AVAILABLE;
                                _serialService.Update(serial);
                            }
                        }
                    }
                }
            }

            issue.Status = IssueStatus.REJECTED;
            issue.Reason += BusinessMessages.ISSUE_CANCELLED_REMARK;
            _repository.Update(issue);
        }

        public void RejectIssue(int id, string reason, int userId)
        {
            var issue = _repository.GetAll().Include(i => i.Details).ThenInclude(d => d.Serials).FirstOrDefault(i => i.IssueID == id);
            if (issue == null) throw new BusinessException(BusinessMessages.ISSUE_NOT_FOUND);

            if (issue.Status == IssueStatus.POSTED || issue.Status == IssueStatus.REJECTED)
            {
                throw new BusinessException("Không thể từ chối phiếu đã xuất kho hoặc đã hủy/từ chối.");
            }

            if (issue.Status == IssueStatus.APPROVED)
            {
                foreach (var detail in issue.Details)
                {
                    if (detail.Serials != null)
                    {
                        foreach (var s in detail.Serials)
                        {
                            var serial = _serialService.GetById(s.SerialID);
                            if (serial != null && serial.Status == SerialStatus.RESERVED)
                            {
                                serial.Status = SerialStatus.AVAILABLE;
                                _serialService.Update(serial);
                            }
                        }
                    }
                }
            }

            issue.Status = IssueStatus.REJECTED;
            issue.Reason = reason;
            _repository.Update(issue);
        }

        public void PostIssue(int id, int userId)
        {
            using (var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted }))
            {
                var issue = _repository.GetAll()
                    .Include(i => i.Details)
                        .ThenInclude(d => d.Serials)
                    .Include(i => i.Details)
                        .ThenInclude(d => d.Allocations)
                    .FirstOrDefault(i => i.IssueID == id);

                if (issue == null) throw new BusinessException(BusinessMessages.ISSUE_NOT_FOUND);

                if (issue.Status != IssueStatus.APPROVED)
                {
                    throw new BusinessException(BusinessMessages.ISSUE_ONLY_POST_APPROVED);
                }

                if (issue.Details != null)
                {
                    var variantIds = issue.Details.Select(d => d.VariantID).Distinct().ToList();
                    ValidateStockNotLockedForInventoryCount(variantIds);
                }

                foreach (var detail in issue.Details)
                {
                    if (detail.Allocations == null || !detail.Allocations.Any()) 
                        throw new BusinessException($"Chi tiết phiếu xuất chưa được phân bổ (VariantID: {detail.VariantID}).");

                    foreach (var allocation in detail.Allocations)
                    {
                        var balance = _stockBalanceService.GetAll()
                            .FirstOrDefault(b => b.VariantID == detail.VariantID && b.LocationID == detail.LocationID && b.BatchID == allocation.BatchID);

                        if (balance == null)
                        {
                            throw new BusinessException(string.Format(BusinessMessages.STOCK_NOT_FOUND_FOR_LOCATION, detail.VariantID));
                        }

                        if (balance.Quantity < allocation.Quantity)
                        {
                            throw new BusinessException(string.Format(BusinessMessages.STOCK_NOT_ENOUGH, detail.VariantID, balance.Quantity, allocation.Quantity));
                        }

                        balance.Quantity -= allocation.Quantity;
                        balance.LastUpdated = DateTime.Now;
                        if (balance.Quantity == 0)
                        {
                            _stockBalanceService.Delete(balance.StockBalanceID);
                        }
                        else
                        {
                            _stockBalanceService.Update(balance);
                        }

                        if (allocation.BatchID.HasValue && balance.Quantity == 0)
                        {
                            var totalBatchQty = _stockBalanceService.GetAll()
                                .Where(b => b.BatchID == allocation.BatchID.Value)
                                .Sum(b => b.Quantity);
                                
                            if (totalBatchQty == 0)
                            {
                                var batch = _batchService.GetById(allocation.BatchID.Value);
                                if (batch != null)
                                {
                                    batch.Status = BatchStatus.LOCKED;
                                    _batchService.Update(batch);
                                }
                            }
                        }

                        var movement = new StockMovement
                        {
                            VariantID = detail.VariantID,
                            BatchID = allocation.BatchID,
                            MovementType = MovementType.ISSUE,
                            ReferenceType = ReferenceType.ISSUE,
                            ReferenceID = issue.IssueID,
                            ReferenceCode = issue.IssueCode,
                            Quantity = allocation.Quantity,
                            QuantityBefore = balance.Quantity + allocation.Quantity,
                            QuantityAfter = balance.Quantity,
                            Variance = -allocation.Quantity,
                            FromLocationID = detail.LocationID,
                            CreatedBy = userId == 0 ? 1 : userId,
                            CreatedAt = DateTime.Now,
                            Remark = "Xuất kho " + issue.IssueCode
                        };
                        _stockMovementService.Add(movement);
                    }

                    // Process serials separately since they belong to the detail, not individual allocations
                    if (detail.Serials != null && detail.Serials.Any())
                    {
                        foreach (var issueDetailSerial in detail.Serials)
                        {
                            var serial = _serialService.GetById(issueDetailSerial.SerialID);
                            if (serial == null || (serial.Status != SerialStatus.AVAILABLE && serial.Status != SerialStatus.RESERVED))
                            {
                                throw new BusinessException(string.Format(BusinessMessages.SERIAL_NOT_AVAILABLE, serial?.SerialNumber ?? "Unknown"));
                            }

                            serial.Status = SerialStatus.SOLD;
                            _serialService.Update(serial);
                            
                            // Log serial movement specifically if needed, here we just updated status
                            // The stock quantity reduction is already handled by allocations above
                        }
                    }
                }

                issue.Status = IssueStatus.POSTED;
                _repository.Update(issue);
                
                scope.Complete();
            }
        }

        private void ProcessIssueDetails(List<GoodsIssueDetail> details)
        {
            var processedDetails = new List<GoodsIssueDetail>();
            foreach (var detail in details)
            {
                var variant = _variantService.GetAll().Include(v => v.Product).FirstOrDefault(v => v.VariantID == detail.VariantID);
                if (variant == null) throw new BusinessException($"Không tìm thấy sản phẩm biến thể {detail.VariantID}");
                
                var tracking = variant.Product?.TrackingMethod ?? BusinessObjects.Product.Enums.TrackingMethod.NONE;

                detail.ConversionRate = 1;
                var productUnit = _unitService.GetAll().FirstOrDefault(u => u.VariantID == detail.VariantID && u.UnitID == detail.UnitID);
                if (productUnit != null && productUnit.ConversionFactor != 1)
                {
                    detail.ConversionRate = productUnit.ConversionFactor;
                }
                detail.UnitPrice = variant.CostPrice * detail.ConversionRate;
                detail.InventoryQuantity = detail.Quantity * (int)detail.ConversionRate;
                
                if (detail.Allocations == null) detail.Allocations = new List<GoodsIssueBatchAllocation>();

                if (tracking == BusinessObjects.Product.Enums.TrackingMethod.BATCH || tracking == BusinessObjects.Product.Enums.TrackingMethod.BATCH_AND_SERIAL)
                {
                    if (tracking == BusinessObjects.Product.Enums.TrackingMethod.BATCH_AND_SERIAL)
                    {
                        if (detail.TempSerialCodes == null || detail.TempSerialCodes.Count != detail.InventoryQuantity)
                            throw new BusinessException($"Với phương thức Lô & Serial, bạn phải cung cấp chính xác {detail.InventoryQuantity} mã Serial.");
                        
                        if (detail.Serials == null) detail.Serials = new List<IssueDetailSerial>();
                        foreach (var code in detail.TempSerialCodes)
                        {
                            var s = _serialService.GetAll().FirstOrDefault(x => x.SerialNumber == code && x.VariantID == detail.VariantID);
                            if (s == null) throw new BusinessException($"Không tìm thấy Serial {code}");
                            if (s.Status != BusinessObjects.Stock.Enums.SerialStatus.AVAILABLE) throw new BusinessException($"Serial {code} đang không Available");
                            
                            if (detail.TempBatchID.HasValue && s.BatchID != detail.TempBatchID.Value)
                                throw new BusinessException($"Serial {code} không thuộc Lô đã chọn.");
                                
                            if (details.Any(d => d != detail && d.TempSerialCodes != null && d.TempSerialCodes.Contains(code))) 
                            {
                                throw new BusinessException($"Serial {code} bị trùng lặp ở nhiều dòng khác nhau.");
                            }
                            if (!detail.Serials.Any(x => x.SerialID == s.SerialID)) detail.Serials.Add(new IssueDetailSerial { SerialID = s.SerialID });
                        }
                    }

                    int remainingQty = detail.InventoryQuantity;
                    var balancesQuery = _stockBalanceService.GetAll()
                        .Where(b => b.VariantID == detail.VariantID && b.Quantity > 0)
                        .Include(b => b.Batch)
                        .AsQueryable();

                    if (detail.TempBatchID.HasValue && detail.TempBatchID.Value > 0)
                    {
                        balancesQuery = balancesQuery.Where(b => b.BatchID == detail.TempBatchID.Value);
                    }

                    var balances = balancesQuery.OrderBy(b => b.Batch != null ? b.Batch.ReceivedDate : DateTime.MinValue).ToList();

                    foreach (var balance in balances)
                    {
                        if (remainingQty <= 0) break;

                        int allocateQty = Math.Min(balance.Quantity, remainingQty);

                        var splitDetail = new GoodsIssueDetail
                        {
                            VariantID = detail.VariantID,
                            LocationID = balance.LocationID,
                            UnitID = detail.UnitID,
                            Quantity = (int)(allocateQty / detail.ConversionRate), 
                            UnitPrice = detail.UnitPrice,
                            ConversionRate = detail.ConversionRate,
                            InventoryQuantity = allocateQty,
                            TempBatchID = balance.BatchID,
                            Allocations = new List<GoodsIssueBatchAllocation>
                            {
                                new GoodsIssueBatchAllocation
                                {
                                    BatchID = balance.BatchID,
                                    Quantity = allocateQty
                                }
                            }
                        };

                        if (tracking == BusinessObjects.Product.Enums.TrackingMethod.BATCH_AND_SERIAL && detail.Serials != null)
                        {
                            splitDetail.Serials = new List<IssueDetailSerial>();
                            var serialsForThisBatch = detail.Serials
                                .Where(s => _serialService.GetById(s.SerialID)?.BatchID == balance.BatchID)
                                .Take(allocateQty)
                                .ToList();
                                
                            if (serialsForThisBatch.Count < allocateQty)
                            {
                                throw new BusinessException($"Không đủ mã Serial đã nhập cho Lô {balance.Batch?.BatchNumber}. Cần {allocateQty}, nhưng chỉ nhập {serialsForThisBatch.Count}.");
                            }
                            
                            foreach(var s in serialsForThisBatch)
                            {
                                splitDetail.Serials.Add(new IssueDetailSerial { SerialID = s.SerialID });
                                detail.Serials.Remove(s); 
                            }
                        }

                        processedDetails.Add(splitDetail);
                        remainingQty -= allocateQty;
                    }

                    if (remainingQty > 0)
                    {
                        throw new BusinessException($"Không đủ tồn kho để xuất. Còn thiếu {remainingQty} sản phẩm (ID: {detail.VariantID}).");
                    }
                }
                else
                {
                    if (detail.LocationID <= 0) throw new BusinessException($"Với phương thức NONE/SERIAL, phải chọn vị trí xuất (VariantID: {detail.VariantID}).");
                    
                    if (tracking == BusinessObjects.Product.Enums.TrackingMethod.SERIAL)
                    {
                        if (detail.TempSerialCodes == null || detail.TempSerialCodes.Count != detail.InventoryQuantity)
                            throw new BusinessException($"Với phương thức SERIAL, bạn phải cung cấp chính xác {detail.InventoryQuantity} mã Serial.");
                            
                        if (detail.Serials == null) detail.Serials = new List<IssueDetailSerial>();
                        foreach (var code in detail.TempSerialCodes)
                        {
                            var s = _serialService.GetAll().FirstOrDefault(x => x.SerialNumber == code && x.VariantID == detail.VariantID);
                            if (s == null) throw new BusinessException($"Không tìm thấy Serial {code}");
                            if (s.Status != BusinessObjects.Stock.Enums.SerialStatus.AVAILABLE) throw new BusinessException($"Serial {code} đang không Available");
                            
                            // VALIDATE LOCATION
                            if (s.LocationID.HasValue && s.LocationID.Value != detail.LocationID)
                            {
                                throw new BusinessException($"Serial {code} hiện đang nằm ở vị trí khác (LocationID: {s.LocationID}), không thể xuất từ vị trí đã chọn (LocationID: {detail.LocationID}).");
                            }

                            if (details.Any(d => d != detail && d.TempSerialCodes != null && d.TempSerialCodes.Contains(code))) 
                            {
                                throw new BusinessException($"Serial {code} bị trùng lặp ở nhiều dòng khác nhau.");
                            }
                            if (!detail.Serials.Any(x => x.SerialID == s.SerialID)) detail.Serials.Add(new IssueDetailSerial { SerialID = s.SerialID });
                        }
                    }

                    detail.Allocations.Add(new GoodsIssueBatchAllocation
                    {
                        BatchID = null,
                        Quantity = detail.InventoryQuantity
                    });
                    
                    processedDetails.Add(detail);
                }
            }
            
            details.Clear();
            details.AddRange(processedDetails);
        }

        private void ValidateStockNotLockedForInventoryCount(IEnumerable<int> variantIds)
        {
            using var db = new SmartStockContext();
            
            var blockedVariantIds = db.InventoryCountDetails
                .Where(d => variantIds.Contains(d.VariantID) 
                    && d.InventoryCountSession.Status != BusinessObjects.Inventory.Enums.InventoryCountStatus.POSTED 
                    && d.InventoryCountSession.Status != BusinessObjects.Inventory.Enums.InventoryCountStatus.CANCELLED
                    && d.ActualQuantity != d.SystemQuantity)
                .Select(d => d.VariantID)
                .Distinct()
                .ToList();

            if (blockedVariantIds.Any())
            {
                var variantNames = db.ProductVariants
                    .Include(v => v.Product)
                    .Where(v => blockedVariantIds.Contains(v.VariantID))
                    .Select(v => $"{v.Product.ProductName} ({v.SKU})")
                    .ToList();

                throw new BusinessException($"Không thể xuất kho sản phẩm: {string.Join(", ", variantNames)}. Sản phẩm này đang nằm trong phiếu kiểm kê chưa đồng bộ (có chênh lệch số lượng thực tế và hệ thống).");
            }
        }
    }
}