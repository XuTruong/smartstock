using AutoMapper;
using BusinessObjects.Identity;
using SmartStockWebAPI.DTOs.Auth;

namespace SmartStockWebAPI.Mappers
{
    public class AuthMapper : Profile
    {
        public AuthMapper()
        {
            CreateMap<User, UserResponseDTO>()
                .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Role != null ? src.Role.RoleName : null));
        }
    }
}
