using System.Linq;
using System.Collections.Generic;

namespace Services.Base.Interfaces
{
    public interface IGenericService<T> where T : class
    {
        IQueryable<T> GetAll();
        T GetById(object id);
        void Add(T entity);
        void Update(T entity);
        void Delete(object id);
    }
}