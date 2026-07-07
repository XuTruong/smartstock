using System.Collections.Generic;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;
using BusinessObjects.Identity;

namespace Repositories.Identity.Interfaces
{
    public interface IUserRepository : IGenericRepository<User>
    {
        User GetUserByEmail(string email);
    }
}