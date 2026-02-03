using MCAPI.Core.Models;
using MCAPI.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCAPI.Application.IServices
{
    public interface IUserRoleService
    {
        Task<UserRole> AddUserRoleAsync(UserRole userRole);

        Task<List<String>> GetUserRolesAsync(LoginDTO userDto);
    }
}
