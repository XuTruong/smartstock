using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using BusinessObjects.Identity;

namespace Services.Identity.Interfaces
{
    public interface IUserService : IGenericService<User>
    {
        void UpdateProfile(int userId, string fullName, string? phone, string? avatarUrl);
        void ChangePassword(int userId, string oldPassword, string newPassword);
        (IEnumerable<User> Data, int TotalCount) GetUsers(int page, int pageSize, string? keyword, string? status);
        void CreateUser(User user, string plainPassword);
        void UpdateUserAdmin(int adminId, int userId, string fullName, string? phone, int roleId, int status, string? avatarUrl);
    }
}