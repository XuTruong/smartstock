using BusinessObjects.Identity.Enums;
using AutoMapper;
using BusinessObjects.Constants;
using BusinessObjects.Exceptions;
using BusinessObjects.Identity;
using Repositories.Identity.Interfaces;
using Services.Identity.Interfaces;

namespace Services.Identity.Implements
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public AuthService(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public User Login(string email, string password)
        {
            var user = _userRepository.GetUserByEmail(email);
            
            // Validate user and hashed password
            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                throw new BusinessException(BusinessMessages.AUTH_INVALID_CREDENTIALS);
            }

            // Check if account is locked
            if (user.Status == UserStatus.LOCKED)
            {
                throw new BusinessException(BusinessMessages.AUTH_ACCOUNT_LOCKED);
            }

            return user;
        }

        public TDto Login<TDto>(string email, string password)
        {
            var user = Login(email, password);
            return _mapper.Map<TDto>(user);
        }
    }
}


