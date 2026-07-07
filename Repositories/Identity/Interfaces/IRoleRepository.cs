using System.Collections.Generic;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;
using BusinessObjects.Identity;

namespace Repositories.Identity.Interfaces
{
    public interface IRoleRepository : IGenericRepository<Role>
    {
    }
}