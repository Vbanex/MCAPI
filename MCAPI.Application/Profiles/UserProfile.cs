
using AutoMapper;
using MCAPI.Core.Models;
using MCAPI;
using MCAPI.Application.DTOs;


namespace MCAPI.Application.Profiles
{
    public class UserProfile : Profile
    {
        public UserProfile() {
            CreateMap<User, UserDTO>();
            CreateMap<UserDTO, User>();
        }
      
    }
}
