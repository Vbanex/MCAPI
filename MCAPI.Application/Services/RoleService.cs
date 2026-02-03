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
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;
        public RoleService(IRoleRepository roleRepository) { 
            _roleRepository = roleRepository;
        }

        public async Task<IEnumerable<Role>> GetRoleAsync()
        {
            return await _roleRepository.GetRoleAsync();
        }


        public async Task<Role> GetRole(string name)
        {
            return await _roleRepository.GetRole(name);
        }
    }
}
