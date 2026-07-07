using AutoMapper;
using MCAPI.Application.DTOs;
using MCAPI.Application.IRepository;
using MCAPI.Application.IServices;
using MCAPI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCAPI.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IRoleRepository _roleRepository;
        public UserService(IUserRepository userRepository, IMapper mapper, IUserRoleRepository userRoleRepository, IRoleRepository roleRepository) { 
        _mapper = mapper;
            _userRepository = userRepository;
            _userRoleRepository = userRoleRepository;
            _roleRepository = roleRepository;
        }

        public async Task<UserDTO> Add(UserDTO userDto)
        {
            try {
                UserDTO createdUserDTO = null;
                var user = _mapper.Map<User>(userDto);
                
              if(await _userRepository.ExistAsync(user))
                {
                    return createdUserDTO;
                }
                var createdUser = await _userRepository.Add(user);
                var role = await _roleRepository.GetRole("user");
                UserRole userRole = new()
                {
                    RoleId = role.Id,
                    UserId = createdUser.Id,
                };
                await _userRoleRepository.AddUserRoleAsync(userRole);
                createdUserDTO =  await Get(createdUser.Id);
                return createdUserDTO;
            }

            catch { throw; }
           
        }

        public async Task<IEnumerable<UserDTO>> GetUserAsync()
        {
            var user = await _userRepository.GetUserAsync();
            return _mapper.Map<IEnumerable<UserDTO>>(user);
        }

        public async Task<UserDTO> Get(Guid Id)
        {
            var user = await _userRepository.Get(Id);
            return _mapper.Map<UserDTO>(user);
        }


        public async Task<UserDTO> Get(LoginDTO userDTO)
        {
            var user = _mapper.Map<User>(userDTO);
            var appUser = await _userRepository.Get(user);
            return _mapper.Map<UserDTO>(appUser);
        }


    }
}
