using Repositories.Base.Interfaces;
using System.Linq;
using System.Collections.Generic;
using DataAccessLayer.Base;       

namespace Repositories.Base.Implements
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        public virtual IQueryable<T> GetAll() => GenericDAO<T>.GetAll();
        public virtual T GetById(object id) => GenericDAO<T>.GetById(id);
        public virtual void Add(T entity) => GenericDAO<T>.Add(entity);
        public virtual void Update(T entity) => GenericDAO<T>.Update(entity);
        public virtual void Delete(object id) => GenericDAO<T>.Delete(id);
    }
}