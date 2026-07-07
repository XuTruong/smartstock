using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Repositories.Base.Interfaces;
using Services.Base.Interfaces;

namespace Services.Base.Implements
{
    public class GenericService<T> : IGenericService<T> where T : class
    {
        protected readonly IGenericRepository<T> _repository;
        protected readonly ILogger<GenericService<T>> _logger;

        public GenericService(IGenericRepository<T> repository, ILogger<GenericService<T>> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public virtual IQueryable<T> GetAll()
        {
            try { return _repository.GetAll(); }
            catch (Exception ex) { _logger.LogError(ex, "Error in GetAll"); throw new Exception("Error in GetAll", ex); }
        }

        public virtual T GetById(object id)
        {
            try { return _repository.GetById(id); }
            catch (Exception ex) { _logger.LogError(ex, "Error in GetById"); throw new Exception("Error in GetById", ex); }
        }

        public virtual void Add(T entity)
        {
            try { _repository.Add(entity); }
            catch (Exception ex) { _logger.LogError(ex, "Error in Add"); throw new Exception("Error in Add", ex); }
        }

        public virtual void Update(T entity)
        {
            try { _repository.Update(entity); }
            catch (Exception ex) { _logger.LogError(ex, "Error in Update"); throw new Exception("Error in Update", ex); }
        }

        public virtual void Delete(object id)
        {
            try { _repository.Delete(id); }
            catch (Exception ex) { _logger.LogError(ex, "Error in Delete"); throw new Exception("Error in Delete", ex); }
        }
    }
}