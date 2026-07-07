using MCAPI.Application.IRepository;
using MCAPI.Application.IServices;
using MCAPI.Core.Models;
using MCAPI.Application.DTOs;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCAPI.Application.Services
{
    public class UserRoleService : IUserRoleService
    {
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;

        public UserRoleService(IUserRoleRepository userRoleRepository, IMapper mapper, IUserService userService)
        {
            _mapper = mapper;
            _userRoleRepository = userRoleRepository;
            _userService = userService;
        }

       public async Task<UserRole> AddUserRoleAsync(UserRole userRole)
        {
          return await  _userRoleRepository.AddUserRoleAsync(userRole);

        }

        public async Task<List<String>> GetUserRolesAsync(LoginDTO userDto)
        {
            
            //get id with user email
            var userLogin = await _userService.Get(userDto);
            var user = _mapper.Map<User>(userLogin);
            return await _userRoleRepository.GetUserRolesAsync(user);
        }
    }
}
