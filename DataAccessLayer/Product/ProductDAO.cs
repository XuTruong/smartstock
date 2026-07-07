using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using DataAccessLayer.Base;


namespace DataAccessLayer.Product
{
    public class ProductDAO : GenericDAO<BusinessObjects.Product.Product>
    {
        public static IQueryable<BusinessObjects.Product.Product> GetProductsWithDetails()
        {
            var db = new SmartStockContext();
            return db.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.BaseUnit);
        }
    }
}
