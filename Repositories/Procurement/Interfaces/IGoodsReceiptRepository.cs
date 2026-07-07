using System.Linq;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;
using BusinessObjects.Procurement;

namespace Repositories.Procurement.Interfaces
{
    public interface IGoodsReceiptRepository : IGenericRepository<GoodsReceipt>
    {
        IQueryable<GoodsReceipt> GetGoodsReceiptsWithDetails();
        void UpdateGoodsReceipt(GoodsReceipt receipt);
    }
}