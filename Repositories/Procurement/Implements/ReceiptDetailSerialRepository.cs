using Repositories.Procurement.Interfaces;
using System.Collections.Generic;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;
using DataAccessLayer.Procurement;
using BusinessObjects.Procurement;

namespace Repositories.Procurement.Implements
{
    public class ReceiptDetailSerialRepository : GenericRepository<ReceiptDetailSerial>, IReceiptDetailSerialRepository
    {
        // Inherits GetAll, GetById, Add, Update, Delete which call GenericDAO<T>.Instance
        // To use specific DAO methods, you can call ReceiptDetailSerialDAO.Instance
    }
}