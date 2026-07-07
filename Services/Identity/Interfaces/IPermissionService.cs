using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using BusinessObjects.Identity;

namespace Services.Identity.Interfaces
{
    public interface IPermissionService : IGenericService<Permission>
    {
    }
}