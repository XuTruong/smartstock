using BusinessObjects.Identity.Enums;
using Microsoft.Extensions.Logging;
using Services.Identity.Interfaces;
using System.Collections.Generic;
using System.Linq;
using Services.Base.Interfaces;
using Services.Base.Implements;
using Repositories.Identity.Interfaces;
using BusinessObjects.Identity;
using BusinessObjects.Exceptions;
using BusinessObjects.Constants;
using Microsoft.EntityFrameworkCore;

namespace Services.Identity.Implements
{
    public class UserService : GenericService<User>, IUserService
    {
        private readonly IUserRepository _repository;
        private readonly IRoleRepository _roleRepository;

        public UserService(IUserRepository repository, IRoleRepository roleRepository, ILogger<UserService> logger) : base(repository, logger)
        {
            _repository = repository;
            _roleRepository = roleRepository;
        }

        public void UpdateProfile(int userId, string fullName, string? phone, string? avatarUrl)
        {
            var user = _repository.GetById(userId);
            if (user == null)
            {
                throw new BusinessException(BusinessMessages.AUTH_USER_NOT_FOUND);
            }

            if (!string.IsNullOrEmpty(phone))
            {
                var existingUserWithPhone = _repository.GetAll().FirstOrDefault(u => u.Phone == phone && u.UserID != userId);
                if (existingUserWithPhone != null)
                {
                    throw new BusinessException(BusinessMessages.AUTH_PHONE_EXISTS);
                }
            }

            user.FullName = fullName;
            user.Phone = phone;
            user.AvatarUrl = avatarUrl;
            _repository.Update(user);
        }

        public void ChangePassword(int userId, string oldPassword, string newPassword)
        {
            var user = _repository.GetById(userId);
            if (user == null)
            {
                throw new BusinessException(BusinessMessages.AUTH_USER_NOT_FOUND);
            }

            if (!BCrypt.Net.BCrypt.Verify(oldPassword, user.PasswordHash))
            {
                throw new BusinessException(BusinessMessages.AUTH_INCORRECT_PASSWORD);
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            _repository.Update(user);
        }

        public (IEnumerable<User> Data, int TotalCount) GetUsers(int page, int pageSize, string? keyword, string? status)
        {
            var query = _repository.GetAll().Include(u => u.Role).AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.ToLower().Trim();
                query = query.Where(u => 
                    (u.FullName != null && u.FullName.ToLower().Contains(kw)) ||
                    (u.Email != null && u.Email.ToLower().Contains(kw)));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                if (Enum.TryParse<UserStatus>(status, true, out var statusEnum))
            {
                query = query.Where(u => u.Status == statusEnum);
            }
            }

            int totalCount = query.Count();

            var data = query
                .OrderByDescending(u => u.UserID)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return (data, totalCount);
        }

        public void CreateUser(User user, string plainPassword)
        {
            var emailExists = _repository.GetAll().Any(u => u.Email == user.Email);
            if (emailExists) throw new BusinessException(BusinessMessages.AUTH_EMAIL_EXISTS);

            if (!string.IsNullOrEmpty(user.Phone))
            {
                var phoneExists = _repository.GetAll().Any(u => u.Phone == user.Phone);
                if (phoneExists) throw new BusinessException(BusinessMessages.AUTH_PHONE_EXISTS);
            }

            var roleExists = _roleRepository.GetAll().Any(r => r.RoleID == user.RoleID);
            if (!roleExists) throw new BusinessException(BusinessMessages.ROLE_NOT_FOUND);

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(plainPassword);
            user.Status = UserStatus.ACTIVE;
            user.CreatedAt = DateTime.UtcNow;

            _repository.Add(user);
        }

        public void UpdateUserAdmin(int adminId, int userId, string fullName, string? phone, int roleId, int status, string? avatarUrl)
        {
            var user = _repository.GetById(userId);
            if (user == null) throw new BusinessException(BusinessMessages.AUTH_USER_NOT_FOUND);

            var newStatus = (UserStatus)status;
            bool newStatusIsActive = newStatus == UserStatus.ACTIVE;
            bool currentStatusIsActive = user.Status == UserStatus.ACTIVE;

            // "Admin cannot lock their own account"
            if (adminId == userId && !newStatusIsActive && currentStatusIsActive)
            {
                throw new BusinessException(BusinessMessages.ADMIN_CANNOT_LOCK_SELF);
            }

            var roleExists = _roleRepository.GetAll().Any(r => r.RoleID == roleId);
            if (!roleExists) throw new BusinessException(BusinessMessages.ROLE_NOT_FOUND);

            if (!string.IsNullOrEmpty(phone) && phone != user.Phone)
            {
                var phoneExists = _repository.GetAll().Any(u => u.Phone == phone && u.UserID != userId);
                if (phoneExists) throw new BusinessException(BusinessMessages.AUTH_PHONE_EXISTS);
            }

            user.FullName = fullName;
            user.Phone = phone;
            user.AvatarUrl = avatarUrl;
            user.RoleID = roleId;
            user.Status = newStatus;

            _repository.Update(user);
        }
    }
}


