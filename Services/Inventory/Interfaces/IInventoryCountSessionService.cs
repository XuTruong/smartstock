using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using BusinessObjects.Inventory;

namespace Services.Inventory.Interfaces
{
    public interface IInventoryCountSessionService : IGenericService<InventoryCountSession>
    {
        IQueryable<InventoryCountSession> GetSessionsWithDetails();
        void CreateSession(InventoryCountSession session, int userId);
        void UpdateSession(int id, InventoryCountSession session, int userId, string userRole);
        void SubmitSession(int id, int userId);
        void ApproveSession(int id, int userId);
        void RejectSession(int id, int userId, string rejectReason);
        void CancelSession(int id, int userId);
        void PostAdjustment(int id, int userId);
    }
}