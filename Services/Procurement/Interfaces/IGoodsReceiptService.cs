using System.Linq;
using Services.Base.Interfaces;
using Services.Base.Implements;
using BusinessObjects.Procurement;

namespace Services.Procurement.Interfaces
{
    public interface IGoodsReceiptService : IGenericService<GoodsReceipt>
    {
        IQueryable<GoodsReceipt> GetGoodsReceiptsWithDetails();
        void CreateGoodsReceipt(GoodsReceipt receipt);
        void UpdateGoodsReceipt(GoodsReceipt receipt);
        void SubmitGoodsReceipt(int id);
    }
}