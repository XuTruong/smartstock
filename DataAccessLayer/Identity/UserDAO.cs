using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using DataAccessLayer.Base;
using BusinessObjects.Identity;

namespace DataAccessLayer.Identity
{
    public class UserDAO : GenericDAO<User>
    {
        public static User GetUserByEmail(string email)
        {
            try
            {
                using var db = new SmartStockContext();
                return db.Users
                    .Include(u => u.Role)
                    .FirstOrDefault(u => u.Email == email);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
