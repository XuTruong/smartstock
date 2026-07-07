using Repositories.Identity.Interfaces;
using System.Collections.Generic;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;
using DataAccessLayer.Identity;
using BusinessObjects.Identity;

namespace Repositories.Identity.Implements
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        // Inherits GetAll, GetById, Add, Update, Delete which call GenericDAO<T>.Instance
        // To use specific DAO methods, you can call UserDAO.Instance
        public User GetUserByEmail(string email)
        {
            return UserDAO.GetUserByEmail(email);
        }
    }
}