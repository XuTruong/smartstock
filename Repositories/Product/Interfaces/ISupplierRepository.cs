using System.Collections.Generic;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;
using BusinessObjects.Product;

namespace Repositories.Product.Interfaces
{
    public interface ISupplierRepository : IGenericRepository<Supplier>
    {
    }
}