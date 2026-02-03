using AutoMapper;
using MCAPI.Application.DTOs;
using MCAPI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCAPI.Application.Profiles
{
    public class LoginProfile : Profile
    {
        public LoginProfile() {
            CreateMap<User, LoginDTO>();
            CreateMap<LoginDTO, User>();
        }
    }
}
