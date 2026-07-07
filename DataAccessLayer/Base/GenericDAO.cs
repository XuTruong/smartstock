using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Base
{
    public class GenericDAO<T> where T : class
    {
        public static IQueryable<T> GetAll()
        {
            try
            {
                var db = new SmartStockContext();
                return db.Set<T>();
            }
            catch (Exception)
            {
                return Enumerable.Empty<T>().AsQueryable();
            }
        }

        public static T GetById(object id)
        {
            try
            {
                using var db = new SmartStockContext();
                return db.Set<T>().Find(id);
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public static void Add(T entity)
        {
            try
            {
                using var context = new SmartStockContext();
                context.Set<T>().Add(entity);
                context.SaveChanges();
            }
            catch (Exception e)
            {
                var msg = e.InnerException != null ? e.InnerException.Message : e.Message;
                throw new Exception(msg, e);
            }
        }

        public static void Update(T entity)
        {
            try
            {
                using var context = new SmartStockContext();
                context.Entry<T>(entity).State = EntityState.Modified;
                context.SaveChanges();
            }
            catch (Exception e)
            {
                var msg = e.InnerException != null ? e.InnerException.Message : e.Message;
                throw new Exception(msg, e);
            }
        }

        public static void Delete(object id)
        {
            try
            {
                using var context = new SmartStockContext();
                var p1 = context.Set<T>().Find(id);
                if (p1 != null)
                {
                    context.Set<T>().Remove(p1);
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                var msg = e.InnerException != null ? e.InnerException.Message : e.Message;
                throw new Exception(msg, e);
            }
        }
    }
}