using System.Linq;
using Repositories.Procurement.Interfaces;
using System.Collections.Generic;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;
using DataAccessLayer.Procurement;
using BusinessObjects.Procurement;

namespace Repositories.Procurement.Implements
{
    public class GoodsReceiptRepository : GenericRepository<GoodsReceipt>, IGoodsReceiptRepository
    {
        public IQueryable<GoodsReceipt> GetGoodsReceiptsWithDetails()
        {
            return GoodsReceiptDAO.GetGoodsReceiptsWithDetails();
        }

        public void UpdateGoodsReceipt(GoodsReceipt receipt)
        {
            GoodsReceiptDAO.UpdateGoodsReceiptWithDetails(receipt);
        }
    }
}